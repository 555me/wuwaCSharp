using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

public class ResetFinalArmLengthToDynamicValueData(SCameraModifier_Settings_ArmLengthDynamicValue data)
{
	public ECameraModifier_Settings_ArmLengthDynamicValueType ArmLengthDynamicValueType = TEnumAsByte<ECameraModifier_Settings_ArmLengthDynamicValueType>.op_Implicit(data.ArmLengthDynamicValueType);

	public int SkillId = data.SkillId;

	public float ArmLength = data.ArmLength;
}
