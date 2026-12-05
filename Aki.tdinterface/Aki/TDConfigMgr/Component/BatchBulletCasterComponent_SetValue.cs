using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class BatchBulletCasterComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public string WarningEffect;

	public EBatchBulletMovementType? MovementType;

	public List<IPosRot> BulletList;

	public List<IBatchBulletItem> BatchList;
}
