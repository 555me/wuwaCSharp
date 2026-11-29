using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetMotorSpeedType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetMotorSpeedType_Union)typeId switch
		{
			ISetMotorSpeedType_Union.ISetMotorSpeedType => ISetMotorSpeedTypeVerify.Verify(verifier, tablePos), 
			ISetMotorSpeedType_Union.ISetMotorSpeedTargetSpeed => ISetMotorSpeedTargetSpeedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
