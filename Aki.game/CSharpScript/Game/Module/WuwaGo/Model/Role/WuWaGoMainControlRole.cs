using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.Role;

public class WuWaGoMainControlRole : WuWaGoRole
{
	public bool IsAcceptingInput;

	public int DeathCount;

	public override bool Actionable => true;

	public override bool MoveAbility => true;

	public WuWaGoMainControlRole(Vector coordinate, Rotator rotator)
		: base((EWuWaGoRoleType)0, coordinate, rotator)
	{
	}
}
