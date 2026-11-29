using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ICharacterConnectorRange_SetValue
{
	public ECharacterConnectorLogicType Type;

	public IConnectorEffectConfig EffectConfig;

	public int EnterRange;

	public int LeaveRange;

	public List<int>? TagConditions;

	public List<IDynamicEntityMatch>? MatchConditions;

	public List<IDynamicEntityMatch>? KeepConditions;
}
