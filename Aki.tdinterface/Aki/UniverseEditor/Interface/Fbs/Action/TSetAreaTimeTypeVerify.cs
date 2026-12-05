using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSetAreaTimeTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSetAreaTimeType)typeId switch
		{
			TSetAreaTimeType.ISetAreaTimeLock => ISetAreaTimeLockVerify.Verify(verifier, tablePos), 
			TSetAreaTimeType.ISetAreaTimeUnLock => ISetAreaTimeUnLockVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
