using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMotorSoarInWindFieldControlTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMotorSoarInWindFieldControlType)typeId switch
		{
			TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldEnterWindField => IMotorSoarInWindFieldEnterWindFieldVerify.Verify(verifier, tablePos), 
			TMotorSoarInWindFieldControlType.IMotorSoarInWindFieldExitWindField => IMotorSoarInWindFieldExitWindFieldVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
