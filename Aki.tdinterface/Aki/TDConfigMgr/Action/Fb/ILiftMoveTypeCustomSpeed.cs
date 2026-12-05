using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILiftMoveTypeCustomSpeed : ILiftMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeCustomSpeed Instance;

	public override ELiftMoveType Type => (ELiftMoveType)Instance.Type;

	public virtual float TotalTime => Instance.TotalTime;

	public virtual string TimePathCurve => Instance.TimePathCurve;

	public static ILiftMoveTypeCustomSpeed Create(Aki.UniverseEditor.Interface.Fbs.Action.ILiftMoveTypeCustomSpeed? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILiftMoveTypeCustomSpeed
		{
			Instance = instance.Value
		};
	}
}
