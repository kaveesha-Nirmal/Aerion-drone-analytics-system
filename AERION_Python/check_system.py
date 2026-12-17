import pandas as pd
from common import DATA, MODELS, REPORTS, OUTPUT, load_model, execute


def run():
    required = [
        DATA / "drone_processed.csv",
        DATA / "dashboard_summary.csv",
        DATA / "sales_by_model.csv",
        DATA / "sales_by_region.csv",
        DATA / "sales_by_date.csv",
        DATA / "maintenance_summary.csv",
        DATA / "customer_segments.csv",
        MODELS / "sales_pipeline.joblib",
        MODELS / "maintenance_pipeline.joblib",
        REPORTS / "sales_model_metrics.csv",
        REPORTS / "maintenance_model_metrics.csv"
    ]
    checks = [(path.name, path.exists()) for path in required]
    data = pd.read_csv(DATA / "drone_processed.csv")
    summary = pd.read_csv(DATA / "dashboard_summary.csv").iloc[0]
    checks.append(("Record count", len(data) == int(summary["record_count"])))
    checks.append(("Total sales", int(data["Sales_Volume"].sum()) == int(summary["sales_volume_total"])))
    checks.append(("Customer segment total", len(data) == int(pd.read_csv(DATA / "customer_segments.csv")["Drone_Records"].sum())))
    sales_model = load_model("sales_pipeline.joblib")
    maintenance_model = load_model("maintenance_pipeline.joblib")
    sales_data = pd.DataFrame([{"Model": "PD-100", "Customer_Rating": 4.5, "Maintenance_Count": 2, "Flight_Hours": 180, "Battery_Cycles": 70, "Max_Engine_Temp": 88}])
    maintenance_data = sales_data[["Model", "Flight_Hours", "Battery_Cycles", "Max_Engine_Temp"]]
    checks.append(("Sales model prediction", len(sales_model.predict(sales_data)) == 1))
    checks.append(("Maintenance model prediction", len(maintenance_model.predict(maintenance_data)) == 1))
    report = pd.DataFrame(checks, columns=["Test", "Passed"])
    report.to_csv(OUTPUT / "system_check.csv", index=False)
    print(report.to_string(index=False))
    print("FINAL STATUS:", "SUCCESS" if report["Passed"].all() else "FAILED")
    if not report["Passed"].all():
        raise ValueError("One or more system checks failed")


if __name__ == "__main__":
    execute(run, "system_error.txt")
