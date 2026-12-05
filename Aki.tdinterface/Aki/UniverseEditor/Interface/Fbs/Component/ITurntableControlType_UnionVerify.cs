using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ITurntableControlType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITurntableControlType_Union)typeId switch
		{
			ITurntableControlType_Union.ITurntableControlType => ITurntableControlTypeVerify.Verify(verifier, tablePos), 
			ITurntableControlType_Union.IFreeAngleTurntable => IFreeAngleTurntableVerify.Verify(verifier, tablePos), 
			ITurntableControlType_Union.IFixedAngleTurntable => IFixedAngleTurntableVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
