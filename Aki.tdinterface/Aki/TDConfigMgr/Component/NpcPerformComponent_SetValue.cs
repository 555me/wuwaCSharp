using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class NpcPerformComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public IBaseRoleNpcPerform? SpecialNpcPerformConfig;

	public bool IsStare;

	public INpcHitShow? NpcHitShow;

	public bool IsShowStrike;

	public INpcBumpShow? NpcBumpShow;

	public INpcAwakeShow? ShowOnAwake;

	public INpcStandbyShowMode? ShowOnStandby;

	public INpcPerformOnInteract? ShowOnInteract;

	public List<IConditionalNpcPerformOnInteract>? ConditionalShowOnInteracts;

	public INpcUiInteractType? ShowOnUiInteract;

	public List<INpcRideInVehiclePerformType>? ShowOnRideInVehicle;

	public INpcPerformOnMonsterCloseby? NpcMonsterClosePerform;

	public INpcPerformState? NpcPerformState;

	public INpcDeathInteract? DeathInteract;

	public bool? FixedPosition;

	public string? DefaultAbpState;

	public int? DefaultFaceExpressionId;

	public INpcDefaultPerform? DefaultPerform;

	public List<INpcSpecialMarkBase>? NpcSpecialMarks;

	public List<EExtraMovementAbility>? ExtraMovementAbilities;
}
