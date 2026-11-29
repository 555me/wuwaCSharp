namespace CSharpScript.Game.Module.BattleUi.SpecialRoleData;

public class BattleUiSpecialRoleDataBase
{
	protected BattleUiRoleData? RoleData;

	public virtual void Init(BattleUiRoleData roleData)
	{
		RoleData = roleData;
		OnInit();
	}

	public virtual void Clear()
	{
		OnClear();
		RoleData = null;
	}

	public virtual void OnChangeRole(bool isCurEntity)
	{
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnClear()
	{
	}
}
