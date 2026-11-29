using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicChangeNextAndLockTargetState : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeNextAndLockTargetState Instance;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public virtual string TargetState => Instance.TargetState;

	public static IHitLogicChangeNextAndLockTargetState Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeNextAndLockTargetState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicChangeNextAndLockTargetState
		{
			Instance = instance.Value
		};
	}
}
