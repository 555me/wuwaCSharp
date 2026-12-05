using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAlertValueSpeedChangeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAlertValueSpeedChangeType_Union)typeId switch
		{
			IAlertValueSpeedChangeType_Union.IAlertValueSpeedChangeType => IAlertValueSpeedChangeTypeVerify.Verify(verifier, tablePos), 
			IAlertValueSpeedChangeType_Union.IAddOrSubAlertValueChangeSpeed => IAddOrSubAlertValueChangeSpeedVerify.Verify(verifier, tablePos), 
			IAlertValueSpeedChangeType_Union.ICustomAlertValueChangeSpeed => ICustomAlertValueChangeSpeedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
