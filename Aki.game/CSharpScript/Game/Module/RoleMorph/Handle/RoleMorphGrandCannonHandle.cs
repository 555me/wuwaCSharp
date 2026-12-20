using CSharpScript.Game.Module.BattleUi;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleMorph.Handle;

public class RoleMorphGrandCannonHandle : RoleMorphHandleBase
{
	private const string CONFIG_ROW_NAME = "5073";

	public override void BeginMorph()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		BattleUiRoleData? roleData = RoleData;
		if (roleData != null && roleData.EntityHandle?.Valid == true)
		{
			CharacterSpecialSkillComponent component = ((Entity)RoleData.EntityHandle.Entity).GetComponent<CharacterSpecialSkillComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				FKuroCodeFunctionPayload val = new FKuroCodeFunctionPayload();
				val.StringValues.Add("ConfigRowName", "5073");
				component.BeginCodeAbility("TargetSelection", val);
				HudUnitController.Instance.TryCreateHud(EHudUnitType.TargetSelectionAim);
			}
		}
	}

	public override void EndMorph()
	{
		HudUnitController.Instance.TryDestroyHud(EHudUnitType.TargetSelectionAim);
		BattleUiRoleData? roleData = RoleData;
		if (roleData != null && roleData.EntityHandle?.Valid == true)
		{
			CharacterSpecialSkillComponent component = ((Entity)RoleData.EntityHandle.Entity).GetComponent<CharacterSpecialSkillComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				component.EndCodeAbility("TargetSelection", "EndMorph");
			}
		}
	}
}
