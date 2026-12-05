namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum IMotorRadioOperationRestriction_Union : byte
{
	NONE,
	IMotorRadioOperationRestriction,
	IEnableAllMotorRadioOperation,
	IDisableAllMotorRadioOperation,
	IEnableInRangeMotorRadioOperation,
	IDisableInRangeMotorRadioOperation
}
