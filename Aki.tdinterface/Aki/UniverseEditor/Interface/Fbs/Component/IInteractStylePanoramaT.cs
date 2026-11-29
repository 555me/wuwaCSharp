using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInteractStylePanoramaT
{
	public EInteractStyleType Type { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public int TriggerRange { get; set; }

	public int TriggerAngle { get; set; }

	public int ProtectRange { get; set; }

	public byte NullMask { get; set; }

	public IInteractStylePanoramaT()
	{
		Type = EInteractStyleType.Panorama;
		TargetPos = null;
		TriggerRange = 0;
		TriggerAngle = 0;
		ProtectRange = 0;
		NullMask = 0;
	}
}
