from fastapi import FastAPI
from pydantic import BaseModel, Field
from pathlib import Path
from fastapi.responses import FileResponse
import json
import subprocess

app = FastAPI()

@app.get("/")
def home():
    return FileResponse("static/index.html")

GEOM_PROJECT = Path.home() / "Documents" / "PeacockLab" / "peacock-bot" / "peacock-geom"
SPEC_PATH = GEOM_PROJECT / "Specs" / "current_spec.json"


class PromptRequest(BaseModel):
    prompt: str = Field(..., description="Natural language geometry request")


class ModelSpec(BaseModel):
    partType: str = "manifold"
    mainLengthMm: float = 120
    mainRadiusMm: float = 10
    outletCount: int = 3
    outletSpacingMm: float = 22
    outletLengthMm: float = 35
    outletRadiusMm: float = 5
    capEnds: bool = True


def prompt_to_spec(prompt: str) -> ModelSpec:
    p = prompt.lower()

    spec = ModelSpec()

    if "pipe" in p:
        spec.partType = "pipe"
        spec.outletCount = 0
        spec.outletSpacingMm = 0
        spec.outletLengthMm = 0
        spec.outletRadiusMm = 0

    elif "tower" in p:
        spec.partType = "tower"
        spec.outletCount = 0
        spec.outletSpacingMm = 0
        spec.outletLengthMm = 0
        spec.outletRadiusMm = 0

    else:
        spec.partType = "manifold"

    if "small" in p:
        spec.mainLengthMm = 80
        spec.mainRadiusMm = 8

    if "large" in p:
        spec.mainLengthMm = 180
        spec.mainRadiusMm = 16

    if "2 outlet" in p or "two outlet" in p:
        spec.outletCount = 2
    elif "3 outlet" in p or "three outlet" in p:
        spec.outletCount = 3
    elif "4 outlet" in p or "four outlet" in p:
        spec.outletCount = 4
    elif "5 outlet" in p or "five outlet" in p:
        spec.outletCount = 5

    if "long outlets" in p:
        spec.outletLengthMm = 60

    if "thick outlets" in p:
        spec.outletRadiusMm = 8

    return spec


@app.get("/health")
def health():
    return {"ok": True}


@app.post("/generate")
def generate(req: PromptRequest):
    spec = prompt_to_spec(req.prompt)
    SPEC_PATH.write_text(json.dumps(spec.model_dump(), indent=2))

    return {
        "status": "spec_written",
        "spec_path": str(SPEC_PATH),
        "spec": spec.model_dump()
    }


@app.post("/generate-and-run")
def generate_and_run(req: PromptRequest):
    spec = prompt_to_spec(req.prompt)
    SPEC_PATH.write_text(json.dumps(spec.model_dump(), indent=2))

    result = subprocess.run(
        ["dotnet", "run"],
        cwd=str(GEOM_PROJECT),
        capture_output=True,
        text=True
    )

    return {
        "status": "completed",
        "returncode": result.returncode,
        "stdout": result.stdout,
        "stderr": result.stderr,
        "spec": spec.model_dump()
    }
