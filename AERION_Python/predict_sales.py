import pandas as pd
from common import read_values, number, whole_number, save_result, load_model, execute, REPORTS


def run():
    model, rating, count, hours, cycles, temperature = read_values("sales_input.txt", 6)
    if model not in ["PD-100", "PD-200", "PD-300"]:
        raise ValueError("Select a valid drone model")
    data = pd.DataFrame([{
        "Model": model,
        "Customer_Rating": number(rating, "Customer Rating", 1, 5),
        "Maintenance_Count": whole_number(count, "Maintenance Count"),
        "Flight_Hours": number(hours, "Flight Hours", 0),
        "Battery_Cycles": number(cycles, "Battery Cycles", 0),
        "Max_Engine_Temp": number(temperature, "Engine Temperature", 0)
    }])
    pipeline = load_model("sales_pipeline.joblib")
    prediction = float(pipeline.predict(data)[0])
    metrics = pd.read_csv(REPORTS / "sales_model_metrics.csv")
    selected_name = pipeline.named_steps["model"].__class__.__name__
    model_names = {"LinearRegression": "Linear Regression", "RandomForestRegressor": "Random Forest", "SVR": "Support Vector Regression"}
    name = model_names.get(selected_name, selected_name)
    matched = metrics.loc[metrics["Model"] == name]
    rmse = round(float(matched.iloc[0]["RMSE"]), 2) if len(matched) else "N/A"
    r2 = round(float(matched.iloc[0]["R2"]), 4) if len(matched) else "N/A"
    factors = pd.read_csv(REPORTS / "sales_feature_importance.csv")
    factors = factors.sort_values("Importance", key=lambda values: values.abs(), ascending=False)
    save_result("sales_output.txt", {
        "Status": "SUCCESS",
        "PredictedSalesVolume": round(prediction, 2),
        "Model": name,
        "RMSE": rmse,
        "R2": r2,
        "TopFeatures": ", ".join(factors["Feature"].head(3).astype(str)),
        "PredictionType": "Experimental sales volume estimate"
    })


if __name__ == "__main__":
    execute(run, "sales_output.txt")
