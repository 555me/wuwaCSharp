using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IUnlockSystemItemType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IUnlockSystemItemType_Union)typeId switch
		{
			IUnlockSystemItemType_Union.IUnlockSystemItemType => IUnlockSystemItemTypeVerify.Verify(verifier, tablePos), 
			IUnlockSystemItemType_Union.IUnLockCookSystemItem => IUnLockCookSystemItemVerify.Verify(verifier, tablePos), 
			IUnlockSystemItemType_Union.IUnlockAtlasSystemItem => IUnlockAtlasSystemItemVerify.Verify(verifier, tablePos), 
			IUnlockSystemItemType_Union.IUnlockAchievementSystemItem => IUnlockAchievementSystemItemVerify.Verify(verifier, tablePos), 
			IUnlockSystemItemType_Union.IUnlockPhotoMemoryCollectSystemItem => IUnlockPhotoMemoryCollectSystemItemVerify.Verify(verifier, tablePos), 
			IUnlockSystemItemType_Union.IUnLockDangoCollectSystemItem => IUnLockDangoCollectSystemItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
