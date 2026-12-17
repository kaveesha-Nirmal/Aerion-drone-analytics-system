from datetime import datetime
import pandas as pd
from common import read_values, number, whole_number, save_result, load_model, execute, REPORTS


def run():
    model, hours, cycles, temperature, count, last_date = read_values("maintenance_input.txt", 6)
    if model not in ["PD-100", "PD-200", "PD-300"]:
        raise ValueError("Select a valid drone model")
    datetime.strptime(last_date, "%m/%d/%Y")
    hours = number(hours, "Flight Hours", 0)
    cycles = number(cycles, "Battery Cycles", 0)
    temperature = number(temperature, "Engine Temperature", 0)
    count = whole_number(count, "Maintenance Count")
    score = int(hours >= 250) + int(cycles >= 85) + int(temperature >= 91) + int(count >= 3)
    attention = "Normal" if score == 0 else "Inspection Recommended" if score == 1 else "High Attention"
    reasons = []
    if hours >= 250:
        reasons.append("High flight hours")
    if cycles >= 85:
        reasons.append("High battery cycles")
    if temperature >= 91:
        reasons.append("High engine temperature")
    if count >= 3:
        reasons.append("Frequent maintenance history")
    actions = {"Normal": "Continue routine monitoring", "Inspection Recommended": "Plan a routine inspection", "High Attention": "Prioritise an engineering inspection"}
    data = pd.DataFrame([{"Model": model, "Flight_Hours": hours, "Battery_Cycles": cycles, "Max_Engine_Temp": temperature}])
    pipeline = load_model("maintenance_pipeline.joblib")
    predicted = int(pipeline.predict(data)[0])
    probability = float(pipeline.predict_proba(data)[0].max())
    metrics = pd.read_csv(REPORTS / "maintenance_model_metrics.csv")
    model_names = {"KNeighborsClassifier": "K-Nearest Neighbors", "RandomForestClassifier": "Random Forest", "LogisticRegression": "Logistic Regression"}
    name = model_names.get(pipeline.named_steps["model"].__class__.__name__, "Classification Model")
    matched = metrics.loc[metrics["Model"] == name]
    f1 = round(float(matched.iloc[0]["F1"]), 4) if len(matched) else "N/A"
    save_result("maintenance_output.txt", {
        "Status": "SUCCESS",
        "AttentionLevel": attention,
        "RiskScore": score,
        "RiskFactors": ", ".join(reasons) if reasons else "No screening flags",
        "Recommendation": actions[attention],
        "HistoryPrediction": "Frequent" if predicted == 1 else "Less frequent",
        "HistoryProbability": round(probability, 2),
        "Model": name,
        "ModelF1": f1,
        "AssessmentType": "Illustrative screening and historical classification"
    })


if __name__ == "__main__":
    execute(run, "maintenance_output.txt")
