namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IEnergyFishSplineStateT
{
	public EEnergyFishState Type { get; set; }

	public int SplineId { get; set; }

	public float NiagaraOrbitSpeed { get; set; }

	public bool NiagaraOrbitDirection { get; set; }

	public float NiagaraOrbitTrackWidth { get; set; }

	public float NiagaraOrbitTrackHeight { get; set; }

	public float NiagaraOrbitCaptureStrength { get; set; }

	public byte NullMask { get; set; }

	public IEnergyFishSplineStateT()
	{
		Type = EEnergyFishState.Spline;
		SplineId = 0;
		NiagaraOrbitSpeed = 0f;
		NiagaraOrbitDirection = false;
		NiagaraOrbitTrackWidth = 0f;
		NiagaraOrbitTrackHeight = 0f;
		NiagaraOrbitCaptureStrength = 0f;
		NullMask = 0;
	}
}
