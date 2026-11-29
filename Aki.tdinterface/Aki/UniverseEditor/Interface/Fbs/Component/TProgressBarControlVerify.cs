using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TProgressBarControlVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TProgressBarControl)typeId switch
		{
			TProgressBarControl.ICaptureStrategicPoint => ICaptureStrategicPointVerify.Verify(verifier, tablePos), 
			TProgressBarControl.ICaptureStrategicPoint2 => ICaptureStrategicPoint2Verify.Verify(verifier, tablePos), 
			TProgressBarControl.IChargingDevice => IChargingDeviceVerify.Verify(verifier, tablePos), 
			TProgressBarControl.IMatchTargetChargingDevice => IMatchTargetChargingDeviceVerify.Verify(verifier, tablePos), 
			TProgressBarControl.ITimedStrikeDevice => ITimedStrikeDeviceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
