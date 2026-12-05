using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHitLogicChangeNextState : IHitLogicType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeNextState Instance;

	public override EHitLogicType Type => (EHitLogicType)Instance.Type;

	public static IHitLogicChangeNextState Create(Aki.UniverseEditor.Interface.Fbs.Component.IHitLogicChangeNextState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHitLogicChangeNextState
		{
			Instance = instance.Value
		};
	}
}
