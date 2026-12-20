using CSharpScript.Game.Ui;

public class MechaSkillInputViewData : UiViewData
{
	public int RoleId;

	public bool IsTrial;

	public MechaSkillInputViewData(int roleId, bool isTrial)
	{
		RoleId = roleId;
		IsTrial = isTrial;
	}
}
