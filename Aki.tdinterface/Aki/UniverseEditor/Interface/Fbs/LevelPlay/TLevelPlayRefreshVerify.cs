using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public static class TLevelPlayRefreshVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLevelPlayRefresh)typeId switch
		{
			TLevelPlayRefresh.IChildDestroyOrAwardedRefresh => IChildDestroyOrAwardedRefreshVerify.Verify(verifier, tablePos), 
			TLevelPlayRefresh.IChildDestroyRefresh => IChildDestroyRefreshVerify.Verify(verifier, tablePos), 
			TLevelPlayRefresh.ICompletedRefresh => ICompletedRefreshVerify.Verify(verifier, tablePos), 
			TLevelPlayRefresh.ICustomOnlineRefresh => ICustomOnlineRefreshVerify.Verify(verifier, tablePos), 
			TLevelPlayRefresh.ICustomRefresh => ICustomRefreshVerify.Verify(verifier, tablePos), 
			TLevelPlayRefresh.IFixedDateTimeRefresh => IFixedDateTimeRefreshVerify.Verify(verifier, tablePos), 
			TLevelPlayRefresh.INoneRefresh => INoneRefreshVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
