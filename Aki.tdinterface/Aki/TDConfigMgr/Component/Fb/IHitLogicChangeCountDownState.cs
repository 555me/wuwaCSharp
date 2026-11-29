using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicChangeCountDownState : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeCountDownState Instance;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public static IHitLogicChangeCountDownState Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeCountDownState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicChangeCountDownState
		{
			Instance = instance.Value
		};
	}
}
