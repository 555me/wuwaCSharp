using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcPerformComponentT
{
	public bool Disabled { get; set; }

	public IBaseRoleNpcPerformT SpecialNpcPerformConfig { get; set; }

	public bool IsStare { get; set; }

	public INpcHitShowT NpcHitShow { get; set; }

	public bool IsShowStrike { get; set; }

	public INpcBumpShowT NpcBumpShow { get; set; }

	public INpcAwakeShowT ShowOnAwake { get; set; }

	public TNpcStandbyShowOptionUnion ShowOnStandby { get; set; }

	public INpcPerformOnInteractT ShowOnInteract { get; set; }

	public List<IConditionalNpcPerformOnInteractT> ConditionalShowOnInteracts { get; set; }

	public TNpcUiInteractOptionUnion ShowOnUiInteract { get; set; }

	public List<TNpcRideInVehiclePerformTypeUnion> ShowOnRideInVehicle { get; set; }

	public INpcPerformOnMonsterClosebyT NpcMonsterClosePerform { get; set; }

	public INpcPerformStateT NpcPerformState { get; set; }

	public INpcDeathInteractT DeathInteract { get; set; }

	public bool FixedPosition { get; set; }

	public string DefaultAbpState { get; set; }

	public int DefaultFaceExpressionId { get; set; }

	public INpcDefaultPerformT DefaultPerform { get; set; }

	public List<TNpcSpecialMarkUnion> NpcSpecialMarks { get; set; }

	public List<EExtraMovementAbility> ExtraMovementAbilities { get; set; }

	public byte NullMask { get; set; }

	public INpcPerformComponentT()
	{
		Disabled = false;
		SpecialNpcPerformConfig = null;
		IsStare = false;
		NpcHitShow = null;
		IsShowStrike = false;
		NpcBumpShow = null;
		ShowOnAwake = null;
		ShowOnStandby = null;
		ShowOnInteract = null;
		ConditionalShowOnInteracts = null;
		ShowOnUiInteract = null;
		ShowOnRideInVehicle = null;
		NpcMonsterClosePerform = null;
		NpcPerformState = null;
		DeathInteract = null;
		FixedPosition = false;
		DefaultAbpState = null;
		DefaultFaceExpressionId = 0;
		DefaultPerform = null;
		NpcSpecialMarks = null;
		ExtraMovementAbilities = null;
		NullMask = 0;
	}
}
