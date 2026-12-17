import pandas as pd
from common import DATA, REPORTS, OUTPUT, execute


def run():
    summary = pd.read_csv(DATA / "dashboard_summary.csv").iloc[0]
    models = pd.read_csv(DATA / "sales_by_model.csv")
    regions = pd.read_csv(DATA / "sales_by_region.csv")
    customers = pd.read_csv(DATA / "customer_segments.csv")
    maintenance = pd.read_csv(DATA / "maintenance_summary.csv")
    sales_metrics = pd.read_csv(REPORTS / "sales_model_metrics.csv")
    maintenance_metrics = pd.read_csv(REPORTS / "maintenance_model_metrics.csv")
    selected_sales = sales_metrics[sales_metrics["Model"] != "Mean Baseline"].sort_values("RMSE").iloc[0]
    selected_maintenance = maintenance_metrics.sort_values("F1", ascending=False).iloc[0]
    lines = [
        "AERION Drone Analytics Report",
        "Perceptoner Defence Systems",
        "",
        "Dataset Records: " + str(int(summary["record_count"])),
        "Total Sales Volume: " + format(int(summary["sales_volume_total"]), ","),
        "Average Customer Rating: " + format(float(summary["average_customer_rating"]), ".2f"),
        "Top Selling Model: " + str(models.iloc[0]["Model"]),
        "Top Sales Region: " + str(regions.iloc[0]["Sales_Region"]),
        "High Attention Records: " + str(int(summary["high_attention_count"])),
        "",
        "Customer Rating Segments"
    ]
    for _, row in customers.iterrows():
        lines.append(str(row["Customer_Segment"]) + ": " + str(int(row["Drone_Records"])))
    lines.extend(["", "Maintenance Screening"])
    for _, row in maintenance.iterrows():
        lines.append(str(row["Maintenance_Attention_Level"]) + ": " + str(int(row["Drone_Records"])))
    lines.extend([
        "",
        "Sales Regression Model: " + str(selected_sales["Model"]),
        "Sales Model R2: " + format(float(selected_sales["R2"]), ".4f"),
        "Maintenance Classification Model: " + str(selected_maintenance["Model"]),
        "Maintenance Model F1: " + format(float(selected_maintenance["F1"]), ".4f"),
        "",
        "Business Insights",
        "Review sales volume patterns by drone model and region.",
        "Use customer ratings to prioritise customer feedback reviews.",
        "Use maintenance screening for inspection prioritisation.",
        "Use predictive model outputs for experimental analysis only."
    ])
    text = "\n".join(lines) + "\n"
    (OUTPUT / "analytics_report.txt").write_text(text, encoding="utf-8")
    print(text)


if __name__ == "__main__":
    execute(run, "report_error.txt")
