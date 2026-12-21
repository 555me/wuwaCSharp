using System;

namespace CSharpScript.Game.Module.HudUnit.HudUnit.Mecha;

public class NormalMechaHudUnitData : MechaHudUnitDataBase
{
	public bool ShouldHudVisible = true;

	public bool IsExplore;

	public bool IsAnnihilate;

	public bool IsTPSLock;

	public bool IsLongPressLock;

	public bool IsSprint;

	public bool IsLevelDSubtitleShowing;

	public bool InFight;

	public bool InAir;

	public bool IsForeground;

	public int DriverRoleId;

	public int RoleId;

	public Nullable HudConfig;

	public int HudConfigRoleId;

	public EntityHandle? EntityHandle;

	public EMechaMoveState MoveState;
}
