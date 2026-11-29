using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class ILevelPlayRefresh_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILevelPlayRefresh_Union)typeId switch
		{
			ILevelPlayRefresh_Union.ILevelPlayRefresh => ILevelPlayRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.INoneRefresh => INoneRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.ICompletedRefresh => ICompletedRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.IChildDestroyRefresh => IChildDestroyRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.IChildDestroyOrAwardedRefresh => IChildDestroyOrAwardedRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.IFixedDateTimeRefresh => IFixedDateTimeRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.ICustomRefresh => ICustomRefreshVerify.Verify(verifier, tablePos), 
			ILevelPlayRefresh_Union.ICustomOnlineRefresh => ICustomOnlineRefreshVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
