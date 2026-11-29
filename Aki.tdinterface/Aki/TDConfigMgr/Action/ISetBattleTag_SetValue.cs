using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetBattleTag_SetValue
{
	public ESetBattleStateType Type;

	public List<ISetEntityTag> SetTags;
}
