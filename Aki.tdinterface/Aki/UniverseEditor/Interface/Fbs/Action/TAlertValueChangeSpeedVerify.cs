using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TAlertValueChangeSpeedVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAlertValueChangeSpeed)typeId switch
		{
			TAlertValueChangeSpeed.IAddOrSubAlertValueChangeSpeed => IAddOrSubAlertValueChangeSpeedVerify.Verify(verifier, tablePos), 
			TAlertValueChangeSpeed.ICustomAlertValueChangeSpeed => ICustomAlertValueChangeSpeedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
