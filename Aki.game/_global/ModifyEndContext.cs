using AkiClient.Game.Aki.Character.BaseCharacter.Camera;

public class ModifyEndContext
{
	public ECameraModifier_Settings_ArmLengthDynamicValueType ArmLengthDynamicValueType;

	public int SkillId;

	public void Clear()
	{
		SkillId = 0;
	}
}
