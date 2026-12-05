using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetAreaTimeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetAreaTimeBase_Union)typeId switch
		{
			ISetAreaTimeBase_Union.ISetAreaTimeBase => ISetAreaTimeBaseVerify.Verify(verifier, tablePos), 
			ISetAreaTimeBase_Union.ISetAreaTimeLock => ISetAreaTimeLockVerify.Verify(verifier, tablePos), 
			ISetAreaTimeBase_Union.ISetAreaTimeUnLock => ISetAreaTimeUnLockVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
