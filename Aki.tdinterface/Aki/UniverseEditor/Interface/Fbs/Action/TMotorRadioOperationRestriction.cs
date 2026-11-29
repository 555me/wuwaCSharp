namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum TMotorRadioOperationRestriction : byte
{
	NONE,
	IDisableAllMotorRadioOperation,
	IDisableInRangeMotorRadioOperation,
	IEnableAllMotorRadioOperation,
	IEnableInRangeMotorRadioOperation
}
