using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TUnlockSystemOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TUnlockSystemOption)typeId switch
		{
			TUnlockSystemOption.IUnlockAchievementSystemItem => IUnlockAchievementSystemItemVerify.Verify(verifier, tablePos), 
			TUnlockSystemOption.IUnlockAtlasSystemItem => IUnlockAtlasSystemItemVerify.Verify(verifier, tablePos), 
			TUnlockSystemOption.IUnLockCookSystemItem => IUnLockCookSystemItemVerify.Verify(verifier, tablePos), 
			TUnlockSystemOption.IUnLockDangoCollectSystemItem => IUnLockDangoCollectSystemItemVerify.Verify(verifier, tablePos), 
			TUnlockSystemOption.IUnlockPhotoMemoryCollectSystemItem => IUnlockPhotoMemoryCollectSystemItemVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
