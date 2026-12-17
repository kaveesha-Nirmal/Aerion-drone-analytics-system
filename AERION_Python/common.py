from pathlib import Path
import math
import sys
import joblib
import sklearn

ROOT = Path(__file__).resolve().parent
DATA = ROOT / "Data"
MODELS = ROOT / "Models"
REPORTS = ROOT / "Reports"
INPUT = ROOT / "Input"
OUTPUT = ROOT / "Output"
OUTPUT.mkdir(exist_ok=True)


def read_values(filename, expected):
    path = INPUT / filename
    if not path.is_file():
        raise ValueError("Input file not found: " + filename)
    values = [value.strip() for value in path.read_text(encoding="utf-8").strip().split(",")]
    if len(values) != expected:
        raise ValueError("Expected " + str(expected) + " input values in " + filename)
    return values


def number(value, name, minimum=None, maximum=None):
    result = float(value)
    if not math.isfinite(result):
        raise ValueError(name + " must be a finite number")
    if minimum is not None and result < minimum:
        raise ValueError(name + " is below the accepted range")
    if maximum is not None and result > maximum:
        raise ValueError(name + " is above the accepted range")
    return result


def whole_number(value, name, minimum=0):
    result = number(value, name, minimum)
    if not result.is_integer():
        raise ValueError(name + " must be a whole number")
    return int(result)


def save_result(filename, entries):
    text = "\n".join(str(key) + "=" + str(value) for key, value in entries.items())
    (OUTPUT / filename).write_text(text + "\n", encoding="utf-8")
    print(text)


def load_model(filename):
    expected = MODELS / "model_environment.txt"
    path = MODELS / filename
    if not expected.is_file() or not path.is_file():
        raise RuntimeError("Models are not ready. Run initialize_project.py")
    settings = dict(line.split("=", 1) for line in expected.read_text(encoding="utf-8").splitlines() if "=" in line)
    if settings.get("ScikitLearn") != sklearn.__version__:
        raise RuntimeError("Model version does not match installed Scikit-learn. Run initialize_project.py")
    return joblib.load(path)


def execute(function, output_name):
    try:
        function()
    except Exception as error:
        message = str(error).replace("\n", " ")
        save_result(output_name, {"Status": "ERROR", "Message": message})
        sys.exit(1)
