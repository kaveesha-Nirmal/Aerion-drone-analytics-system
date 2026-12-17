import pandas as pd
from common import read_values, number, save_result, execute, DATA


def run():
    rating = number(read_values("customer_input.txt", 1)[0], "Customer Rating", 1, 5)
    segment = "Highly Satisfied" if rating >= 4.7 else "Satisfied" if rating >= 4.4 else "Needs Attention"
    messages = {"Highly Satisfied": "Strong customer satisfaction", "Satisfied": "Positive customer feedback", "Needs Attention": "Review customer feedback"}
    distribution = pd.read_csv(DATA / "customer_segment_distribution.csv")
    group = distribution.loc[distribution["Segment"] == segment]
    records = int(group.iloc[0]["Records"]) if len(group) else 0
    save_result("customer_output.txt", {
        "Status": "SUCCESS",
        "CustomerRating": rating,
        "CustomerSegment": segment,
        "Description": messages[segment],
        "SegmentRecords": records,
        "SegmentType": "Rating based classification"
    })


if __name__ == "__main__":
    execute(run, "customer_output.txt")
