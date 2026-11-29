using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IProgressBarControl_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IProgressBarControl_Union)typeId switch
		{
			IProgressBarControl_Union.IProgressBarControl => IProgressBarControlVerify.Verify(verifier, tablePos), 
			IProgressBarControl_Union.ICaptureStrategicPoint => ICaptureStrategicPointVerify.Verify(verifier, tablePos), 
			IProgressBarControl_Union.ICaptureStrategicPoint2 => ICaptureStrategicPoint2Verify.Verify(verifier, tablePos), 
			IProgressBarControl_Union.IChargingDevice => IChargingDeviceVerify.Verify(verifier, tablePos), 
			IProgressBarControl_Union.ITimedStrikeDevice => ITimedStrikeDeviceVerify.Verify(verifier, tablePos), 
			IProgressBarControl_Union.IMatchTargetChargingDevice => IMatchTargetChargingDeviceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
