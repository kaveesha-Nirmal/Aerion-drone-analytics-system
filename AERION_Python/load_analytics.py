import pandas as pd
from common import DATA, save_result, execute


def run():
    summary = pd.read_csv(DATA / "dashboard_summary.csv").iloc[0]
    by_model = pd.read_csv(DATA / "sales_by_model.csv")
    by_region = pd.read_csv(DATA / "sales_by_region.csv")
    by_date = pd.read_csv(DATA / "sales_by_date.csv")
    save_result("dashboard_output.txt", {
        "Status": "SUCCESS",
        "Records": int(summary["record_count"]),
        "TotalSalesVolume": int(summary["sales_volume_total"]),
        "AverageSalesVolume": round(float(summary["average_sales_volume"]), 2),
        "AverageRating": round(float(summary["average_customer_rating"]), 2),
        "DroneModels": int(summary["drone_model_count"]),
        "Regions": int(summary["region_count"]),
        "HighAttention": int(summary["high_attention_count"]),
        "TopModel": str(by_model.iloc[0]["Model"]),
        "TopRegion": str(by_region.iloc[0]["Sales_Region"]),
        "SaleDates": len(by_date)
    })


if __name__ == "__main__":
    execute(run, "dashboard_output.txt")
