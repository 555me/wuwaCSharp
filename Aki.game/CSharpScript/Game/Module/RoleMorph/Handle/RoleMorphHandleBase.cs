using CSharpScript.Game.Module.BattleUi;

namespace CSharpScript.Game.Module.RoleMorph.Handle;

public class RoleMorphHandleBase
{
	protected BattleUiRoleData? RoleData;

	public void InitRoleData(BattleUiRoleData roleData)
	{
		RoleData = roleData;
	}

	public virtual void BeginMorph()
	{
	}

	public virtual void EndMorph()
	{
	}
}
