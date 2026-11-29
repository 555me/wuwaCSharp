using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAdjustPlayerCameraGravityT
{
	public TGravityDirectionUnion GravityDirection { get; set; }

	public float LerpTime { get; set; }

	public string LerpCurve { get; set; }

	public IAdjustPlayerCameraGravityT()
	{
		GravityDirection = null;
		LerpTime = 0f;
		LerpCurve = null;
	}
}
