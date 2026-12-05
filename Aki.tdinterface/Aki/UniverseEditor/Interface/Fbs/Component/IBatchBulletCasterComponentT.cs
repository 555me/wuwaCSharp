using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBatchBulletCasterComponentT
{
	public bool Disabled { get; set; }

	public string WarningEffect { get; set; }

	public EBatchBulletMovementType MovementType { get; set; }

	public List<IPosRotT> BulletList { get; set; }

	public List<IBatchBulletItemT> BatchList { get; set; }

	public byte NullMask { get; set; }

	public IBatchBulletCasterComponentT()
	{
		Disabled = false;
		WarningEffect = null;
		MovementType = EBatchBulletMovementType.Sprint;
		BulletList = null;
		BatchList = null;
		NullMask = 0;
	}
}
