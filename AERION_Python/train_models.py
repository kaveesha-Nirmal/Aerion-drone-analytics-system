from pathlib import Path
import sys
import joblib
import numpy as np
import pandas as pd
import sklearn
from sklearn.model_selection import train_test_split
from sklearn.compose import ColumnTransformer
from sklearn.pipeline import Pipeline
from sklearn.preprocessing import OneHotEncoder, StandardScaler
from sklearn.impute import SimpleImputer
from sklearn.dummy import DummyRegressor, DummyClassifier
from sklearn.linear_model import LinearRegression, LogisticRegression
from sklearn.ensemble import RandomForestRegressor, RandomForestClassifier
from sklearn.svm import SVR
from sklearn.neighbors import KNeighborsClassifier
from sklearn.metrics import mean_absolute_error, mean_squared_error, r2_score
from sklearn.metrics import accuracy_score, precision_score, recall_score, f1_score, roc_auc_score
from sklearn.inspection import permutation_importance
from common import DATA, MODELS, REPORTS, execute

RANDOM_STATE = 24
SALES_FEATURES = ["Model", "Customer_Rating", "Maintenance_Count", "Flight_Hours", "Battery_Cycles", "Max_Engine_Temp"]
MAINTENANCE_FEATURES = ["Model", "Flight_Hours", "Battery_Cycles", "Max_Engine_Temp"]


def preprocessing(features):
    return ColumnTransformer([
        ("model", Pipeline([
            ("imputer", SimpleImputer(strategy="most_frequent")),
            ("encoder", OneHotEncoder(handle_unknown="ignore"))
        ]), ["Model"]),
        ("numeric", Pipeline([
            ("imputer", SimpleImputer(strategy="median")),
            ("scaler", StandardScaler())
        ]), [column for column in features if column != "Model"])
    ])


def sales_training(data):
    x = data[SALES_FEATURES]
    y = data["Sales_Volume"]
    x_train, x_test, y_train, y_test = train_test_split(x, y, test_size=0.2, random_state=RANDOM_STATE)
    algorithms = {
        "Mean Baseline": DummyRegressor(strategy="mean"),
        "Linear Regression": LinearRegression(),
        "Random Forest": RandomForestRegressor(n_estimators=120, random_state=RANDOM_STATE, n_jobs=-1),
        "Support Vector Regression": SVR(kernel="rbf", C=10, epsilon=0.2)
    }
    trained = {}
    rows = []
    for name, algorithm in algorithms.items():
        model = Pipeline([("preprocessor", preprocessing(SALES_FEATURES)), ("model", algorithm)])
        model.fit(x_train, y_train)
        predicted = model.predict(x_test)
        trained[name] = model
        rows.append({
            "Model": name,
            "MAE": mean_absolute_error(y_test, predicted),
            "RMSE": np.sqrt(mean_squared_error(y_test, predicted)),
            "R2": r2_score(y_test, predicted)
        })
    metrics = pd.DataFrame(rows).sort_values("RMSE").reset_index(drop=True)
    eligible = metrics[metrics["Model"] != "Mean Baseline"]
    selected = str(eligible.iloc[0]["Model"])
    model = trained[selected]
    predictions = model.predict(x_test)
    comparison = pd.DataFrame({
        "Actual_Sales_Volume": y_test.to_numpy(),
        "Predicted_Sales_Volume": np.round(predictions, 2),
        "Absolute_Error": np.abs(y_test.to_numpy() - predictions)
    })
    importance = permutation_importance(model, x_test, y_test, n_repeats=5, random_state=RANDOM_STATE, scoring="neg_mean_absolute_error")
    importance_data = pd.DataFrame({"Feature": SALES_FEATURES, "Importance": importance.importances_mean}).sort_values("Importance", ascending=False)
    metrics.to_csv(REPORTS / "sales_model_metrics.csv", index=False)
    comparison.to_csv(REPORTS / "sales_actual_predictions.csv", index=False)
    importance_data.to_csv(REPORTS / "sales_feature_importance.csv", index=False)
    joblib.dump(model, MODELS / "sales_pipeline.joblib")
    print("SALES MODEL:", selected)
    print(metrics.round(4).to_string(index=False))


def maintenance_training(data):
    x = data[MAINTENANCE_FEATURES]
    y = data["Maintenance_History_Flag"]
    if y.nunique() != 2:
        raise ValueError("Maintenance classification requires two target classes")
    x_train, x_test, y_train, y_test = train_test_split(x, y, test_size=0.2, random_state=RANDOM_STATE, stratify=y)
    algorithms = {
        "Majority Baseline": DummyClassifier(strategy="most_frequent"),
        "Logistic Regression": LogisticRegression(max_iter=2000, random_state=RANDOM_STATE),
        "Random Forest": RandomForestClassifier(n_estimators=120, random_state=RANDOM_STATE, n_jobs=-1),
        "K-Nearest Neighbors": KNeighborsClassifier(n_neighbors=5)
    }
    trained = {}
    rows = []
    for name, algorithm in algorithms.items():
        model = Pipeline([("preprocessor", preprocessing(MAINTENANCE_FEATURES)), ("model", algorithm)])
        model.fit(x_train, y_train)
        predicted = model.predict(x_test)
        probability = model.predict_proba(x_test)[:, 1]
        trained[name] = model
        rows.append({
            "Model": name,
            "Accuracy": accuracy_score(y_test, predicted),
            "Precision": precision_score(y_test, predicted, zero_division=0),
            "Recall": recall_score(y_test, predicted, zero_division=0),
            "F1": f1_score(y_test, predicted, zero_division=0),
            "ROC_AUC": roc_auc_score(y_test, probability)
        })
    metrics = pd.DataFrame(rows).sort_values("F1", ascending=False).reset_index(drop=True)
    eligible = metrics[metrics["Model"] != "Majority Baseline"].sort_values(["F1", "Accuracy"], ascending=False)
    selected = str(eligible.iloc[0]["Model"])
    model = trained[selected]
    importance = permutation_importance(model, x_test, y_test, n_repeats=5, random_state=RANDOM_STATE, scoring="f1")
    importance_data = pd.DataFrame({"Feature": MAINTENANCE_FEATURES, "Importance": importance.importances_mean}).sort_values("Importance", ascending=False)
    metrics.to_csv(REPORTS / "maintenance_model_metrics.csv", index=False)
    importance_data.to_csv(REPORTS / "maintenance_feature_importance.csv", index=False)
    joblib.dump(model, MODELS / "maintenance_pipeline.joblib")
    print("MAINTENANCE MODEL:", selected)
    print(metrics.round(4).to_string(index=False))


def run():
    data_file = DATA / "drone_processed.csv"
    if not data_file.is_file():
        raise FileNotFoundError("drone_processed.csv is missing")
    data = pd.read_csv(data_file)
    required = SALES_FEATURES + ["Sales_Volume", "Maintenance_History_Flag"]
    missing = [field for field in required if field not in data.columns]
    if missing:
        raise ValueError("Missing columns: " + ", ".join(missing))
    MODELS.mkdir(exist_ok=True)
    REPORTS.mkdir(exist_ok=True)
    sales_training(data)
    maintenance_training(data)
    pd.DataFrame({
        "Module": ["Sales Prediction"] * len(SALES_FEATURES) + ["Maintenance History Classification"] * len(MAINTENANCE_FEATURES),
        "Input Field": SALES_FEATURES + MAINTENANCE_FEATURES
    }).to_csv(REPORTS / "model_input_fields.csv", index=False)
    (MODELS / "model_environment.txt").write_text("Python=" + sys.version.split()[0] + "\nScikitLearn=" + sklearn.__version__ + "\n", encoding="utf-8")
    print("MODELS READY")
    print("PYTHON:", sys.version.split()[0])
    print("SCIKIT-LEARN:", sklearn.__version__)


if __name__ == "__main__":
    execute(run, "training_error.txt")
