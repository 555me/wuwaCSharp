using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IExploreSkillQuantumDiffusion_SetValue
{
	public EExploreSkillInteractType Type;

	public bool? NeedFollowShooter;

	public List<ActionInfo>? Actions;
}
