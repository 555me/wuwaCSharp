using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMontageConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMontageConfig_Union)typeId switch
		{
			IMontageConfig_Union.IMontageConfig => IMontageConfigVerify.Verify(verifier, tablePos), 
			IMontageConfig_Union.IMontageAsset => IMontageAssetVerify.Verify(verifier, tablePos), 
			IMontageConfig_Union.IMontageRegistered => IMontageRegisteredVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
