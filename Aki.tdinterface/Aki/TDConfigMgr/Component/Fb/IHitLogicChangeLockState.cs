using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicChangeLockState : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeLockState Instance;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public static IHitLogicChangeLockState Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeLockState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicChangeLockState
		{
			Instance = instance.Value
		};
	}
}
