using System.Collections.Generic;

namespace CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;

public class MechaLockHudData : MechaHudUnitDataBase
{
	public EntityHandle? TargetEntity;

	public string? TargetSocketName;

	public List<(EntityHandle, string?)> NewLockOnInfos = new List<(EntityHandle, string)>();

	public List<(int, string?)> ExpiredLockOnInfos = new List<(int, string)>();

	public bool ClearAllFlag;

	public float LockOnRemainingPercent;

	public int LockLevel;
}
