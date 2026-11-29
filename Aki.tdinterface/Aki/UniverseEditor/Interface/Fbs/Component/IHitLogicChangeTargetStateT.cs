using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHitLogicChangeTargetStateT
{
	public EHitLogicType Type { get; set; }

	public List<IConditionHitConfigWithBulletT> TargetBulletHitConfigs { get; set; }

	public List<IConditionHitConfigT> OtherBulletsHitConfig { get; set; }

	public IHitLogicChangeTargetStateT()
	{
		Type = EHitLogicType.ChangeNextState;
		TargetBulletHitConfigs = null;
		OtherBulletsHitConfig = null;
	}
}
