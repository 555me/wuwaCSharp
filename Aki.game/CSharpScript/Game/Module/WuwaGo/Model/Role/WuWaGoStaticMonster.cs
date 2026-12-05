using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.Role;

public class WuWaGoStaticMonster : WuWaGoRole
{
	public override bool Actionable => true;

	public override bool MoveAbility => false;

	public WuWaGoStaticMonster(Vector coordinate, Rotator rotator)
		: base((EWuWaGoRoleType)1, coordinate, rotator)
	{
	}
}
