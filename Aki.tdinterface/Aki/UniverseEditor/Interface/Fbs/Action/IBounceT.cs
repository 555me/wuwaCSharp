using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBounceT
{
	public ELeisureInteract Type { get; set; }

	public TCommonTargetUnion Target { get; set; }

	public int Height { get; set; }

	public float Time { get; set; }

	public string MotionCurve { get; set; }

	public byte NullMask { get; set; }

	public IBounceT()
	{
		Type = ELeisureInteract.CustomSkill;
		Target = null;
		Height = 0;
		Time = 0f;
		MotionCurve = null;
		NullMask = 0;
	}
}
