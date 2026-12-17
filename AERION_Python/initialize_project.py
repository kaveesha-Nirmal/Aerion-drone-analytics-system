from train_models import run as train_models
from check_system import run as check_system
from load_analytics import run as load_analytics
from predict_sales import run as predict_sales
from predict_maintenance import run as predict_maintenance
from customer_segmentation import run as customer_segmentation
from generate_report import run as generate_report
from common import execute


def run():
    train_models()
    check_system()
    load_analytics()
    predict_sales()
    predict_maintenance()
    customer_segmentation()
    generate_report()
    print("AERION PROJECT STATUS: SUCCESS")


if __name__ == "__main__":
    execute(run, "initialization_error.txt")
