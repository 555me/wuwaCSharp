using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMotorSoarInWindFieldControlType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMotorSoarInWindFieldControlType_Union)typeId switch
		{
			IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldControlType => IMotorSoarInWindFieldControlTypeVerify.Verify(verifier, tablePos), 
			IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldEnterWindField => IMotorSoarInWindFieldEnterWindFieldVerify.Verify(verifier, tablePos), 
			IMotorSoarInWindFieldControlType_Union.IMotorSoarInWindFieldExitWindField => IMotorSoarInWindFieldExitWindFieldVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
