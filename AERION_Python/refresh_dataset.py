import sys
from pathlib import Path
import numpy as np
import pandas as pd
from common import DATA, REPORTS, OUTPUT, execute

REQUIRED = ["Drone_ID", "Model", "Production_Date", "Sale_Date", "Sales_Region", "Price", "Sales_Volume", "Customer_Rating", "Maintenance_Count", "Flight_Hours", "Battery_Cycles", "Last_Maintenance_Date", "Max_Engine_Temp"]
DATES = ["Production_Date", "Sale_Date", "Last_Maintenance_Date"]
NUMERIC = ["Price", "Sales_Volume", "Customer_Rating", "Maintenance_Count", "Flight_Hours", "Battery_Cycles", "Max_Engine_Temp"]


def run():
    source = Path(sys.argv[1]) if len(sys.argv) > 1 else DATA / "drone_cleaned.csv"
    if not source.is_file():
        raise ValueError("Selected dataset was not found")
    df = pd.read_csv(source)
    missing = [column for column in REQUIRED if column not in df.columns]
    if missing:
        raise ValueError("Missing required columns: " + ", ".join(missing))
    df = df[REQUIRED].copy()
    if len(df) == 0 or df.isna().any().any() or df["Drone_ID"].duplicated().any():
        raise ValueError("Dataset is empty or contains missing values or repeated drone IDs")
    for column in DATES:
        df[column] = pd.to_datetime(df[column], format="%m/%d/%Y", errors="raise")
    for column in NUMERIC:
        df[column] = pd.to_numeric(df[column], errors="raise")
    invalid = (df["Price"] <= 0) | (df["Sales_Volume"] < 0) | (~df["Customer_Rating"].between(1, 5)) | (df["Maintenance_Count"] < 0) | (df["Flight_Hours"] < 0) | (df["Battery_Cycles"] < 0) | (df["Max_Engine_Temp"] < 0)
    if invalid.any() or (df["Sale_Date"] < df["Production_Date"]).any():
        raise ValueError("Dataset contains invalid numerical or date values")
    processed = df.copy()
    processed["Drone_Age_Days"] = (df["Sale_Date"] - df["Production_Date"]).dt.days
    processed["Maintenance_Gap_Days"] = (df["Last_Maintenance_Date"] - df["Sale_Date"]).dt.days
    processed["Service_Ratio"] = processed["Maintenance_Gap_Days"].div(df["Maintenance_Count"].replace(0, np.nan))
    processed["Maintenance_Required"] = np.where((df["Maintenance_Count"] == 0) | (processed["Service_Ratio"] > 90), "Yes", "No")
    processed["Customer_Segment"] = np.select([df["Customer_Rating"] >= 4.7, df["Customer_Rating"] >= 4.4], ["Highly Satisfied", "Satisfied"], default="Needs Attention")
    processed["Sale_Year"] = df["Sale_Date"].dt.year
    processed["Sale_Month"] = df["Sale_Date"].dt.month
    processed["Sale_YearMonth"] = df["Sale_Date"].dt.strftime("%Y-%m")
    processed["Maintenance_Rate_100H"] = 100 * df["Maintenance_Count"].div(df["Flight_Hours"].replace(0, np.nan))
    processed["Maintenance_History_Flag"] = (df["Maintenance_Count"] >= 3).astype(int)
    processed["Operational_Risk_Score"] = ((df["Flight_Hours"] >= 250).astype(int) + (df["Battery_Cycles"] >= 85).astype(int) + (df["Max_Engine_Temp"] >= 91).astype(int) + (df["Maintenance_Count"] >= 3).astype(int))
    processed["Maintenance_Attention_Level"] = np.select([processed["Operational_Risk_Score"] == 0, processed["Operational_Risk_Score"] == 1], ["Normal", "Inspection Recommended"], default="High Attention")
    clean = df.copy()
    for column in DATES:
        clean[column] = clean[column].dt.strftime("%m/%d/%Y")
        processed[column] = processed[column].dt.strftime("%m/%d/%Y")
    summary = pd.DataFrame([{
        "record_count": len(processed),
        "sales_volume_total": int(processed["Sales_Volume"].sum()),
        "average_sales_volume": float(processed["Sales_Volume"].mean()),
        "average_customer_rating": float(processed["Customer_Rating"].mean()),
        "drone_model_count": int(processed["Model"].nunique()),
        "region_count": int(processed["Sales_Region"].nunique()),
        "high_attention_count": int((processed["Maintenance_Attention_Level"] == "High Attention").sum())
    }])
    by_model = processed.groupby("Model", as_index=False).agg(Drone_Records=("Drone_ID", "count"), Total_Sales_Volume=("Sales_Volume", "sum"), Average_Sales_Volume=("Sales_Volume", "mean"), Average_Rating=("Customer_Rating", "mean")).sort_values("Total_Sales_Volume", ascending=False)
    by_region = processed.groupby("Sales_Region", as_index=False).agg(Drone_Records=("Drone_ID", "count"), Total_Sales_Volume=("Sales_Volume", "sum"), Average_Sales_Volume=("Sales_Volume", "mean")).sort_values("Total_Sales_Volume", ascending=False)
    by_date = processed.groupby("Sale_Date", as_index=False).agg(Drone_Records=("Drone_ID", "count"), Total_Sales_Volume=("Sales_Volume", "sum"), Average_Sales_Volume=("Sales_Volume", "mean"))
    by_date["sort_date"] = pd.to_datetime(by_date["Sale_Date"], format="%m/%d/%Y")
    by_date = by_date.sort_values("sort_date").drop(columns="sort_date")
    by_month = processed.groupby("Sale_YearMonth", as_index=False).agg(Drone_Records=("Drone_ID", "count"), Total_Sales_Volume=("Sales_Volume", "sum")).sort_values("Sale_YearMonth")
    maintenance = processed.groupby("Maintenance_Attention_Level", as_index=False).agg(Drone_Records=("Drone_ID", "count"), Average_Flight_Hours=("Flight_Hours", "mean"), Average_Battery_Cycles=("Battery_Cycles", "mean"), Average_Engine_Temperature=("Max_Engine_Temp", "mean"))
    customers = processed.groupby("Customer_Segment", as_index=False).agg(Drone_Records=("Drone_ID", "count"), Average_Rating=("Customer_Rating", "mean"), Total_Sales_Volume=("Sales_Volume", "sum"))
    order = ["Needs Attention", "Satisfied", "Highly Satisfied"]
    customers["Customer_Segment"] = pd.Categorical(customers["Customer_Segment"], categories=order, ordered=True)
    customers = customers.sort_values("Customer_Segment")
    counts = processed["Customer_Segment"].value_counts().reindex(order, fill_value=0)
    customer_dist = pd.DataFrame({"Segment": counts.index, "Records": counts.values, "Percentage": (100 * counts.values / len(processed)).round(2)})
    operations = processed.groupby("Model", as_index=False).agg(Average_Flight_Hours=("Flight_Hours", "mean"), Average_Battery_Cycles=("Battery_Cycles", "mean"), Average_Engine_Temperature=("Max_Engine_Temp", "mean"), Average_Maintenance_Count=("Maintenance_Count", "mean"))
    outputs = {
        "drone_cleaned.csv": clean,
        "drone_processed.csv": processed,
        "dashboard_summary.csv": summary,
        "sales_by_model.csv": by_model,
        "sales_by_region.csv": by_region,
        "sales_by_date.csv": by_date,
        "monthly_sales.csv": by_month,
        "maintenance_summary.csv": maintenance,
        "customer_segments.csv": customers,
        "customer_segment_distribution.csv": customer_dist,
        "model_operational_summary.csv": operations
    }
    for filename, table in outputs.items():
        table.to_csv(DATA / filename, index=False)
    pd.DataFrame([{"Stage": "Source rows", "Count": len(df)}, {"Stage": "Excluded rows", "Count": 0}, {"Stage": "Clean rows", "Count": len(clean)}, {"Stage": "Check total", "Count": len(clean)}]).to_csv(REPORTS / "quality_reconciliation.csv", index=False)
    print("DATASET UPDATED")
    print("Records:", len(df))
    print("Total Sales Volume:", int(df["Sales_Volume"].sum()))
    print("CSV files updated:", len(outputs))
    from train_models import run as train_models
    train_models()
    print("Trained models updated")


if __name__ == "__main__":
    execute(run, "refresh_error.txt")
