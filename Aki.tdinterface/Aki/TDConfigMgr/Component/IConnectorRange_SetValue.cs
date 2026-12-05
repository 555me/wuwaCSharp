using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IConnectorRange_SetValue
{
	public EConnectorLogicType Type;

	public IConnectorEffectConfig EffectConfig;

	public string ActiveState;

	public int EnterRange;

	public int LeaveRange;

	public List<IDynamicEntityMatch>? MatchConditions;

	public List<IDynamicEntityMatch>? KeepConditions;

	public string ConnectedState;

	public string DisconnectedState;
}
