using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IMonsterSummonInteractPoint_SetValue
{
	public EExploreSkillInteractType Type;

	public float Range;

	public List<ActionInfo>? Actions;
}
