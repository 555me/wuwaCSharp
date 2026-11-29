using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IFoxJumpInteractPoint_SetValue
{
	public EExploreSkillInteractType Type;

	public int LockConfigId;

	public List<ActionInfo> Actions;

	public IFoxJumpInteractPointRelationType PositionConfig;
}
