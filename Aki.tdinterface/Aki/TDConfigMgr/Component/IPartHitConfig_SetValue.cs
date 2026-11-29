using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IPartHitConfig_SetValue
{
	public string PartName;

	public IHitBulletType? HitBullets;

	public List<ActionInfo>? Actions;
}
