using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicChangeTargetState_SetValue
{
	public EHitLogicType Type;

	public List<IConditionHitConfigWithBullet> TargetBulletHitConfigs;

	public List<IConditionHitConfig> OtherBulletsHitConfig;
}
