namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataLuPa : BattleUiSpecialRoleDataBase
{
	protected override void OnInit()
	{
		BattleUiRoleData? roleData = RoleData;
		if (roleData != null && roleData.ActorComp?.IsAutonomousProxy == true)
		{
			HudUnitController.Instance.TryCreateHud(EHudUnitType.LuPaAim);
		}
	}

	protected override void OnClear()
	{
		BattleUiRoleData? roleData = RoleData;
		if (roleData != null && roleData.ActorComp?.IsAutonomousProxy == true)
		{
			HudUnitController.Instance.TryDestroyHud(EHudUnitType.LuPaAim);
		}
	}
}
