using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientTpToStreamingTargetPointT
{
	public EClientTeleportType Type { get; set; }

	public IClientTpToStreamingTargetSuccessEffectT StreamingSuccessEffect { get; set; }

	public TTeleportTransitionOptionUnion StreamingTimeoutEffect { get; set; }

	public IVectorInfoT LocationOffset { get; set; }

	public IVectorInfoT RotationOffset { get; set; }

	public IClientTpToStreamingTargetPointT()
	{
		Type = EClientTeleportType.RelativeEntityPos;
		StreamingSuccessEffect = null;
		StreamingTimeoutEffect = null;
		LocationOffset = null;
		RotationOffset = null;
	}
}
