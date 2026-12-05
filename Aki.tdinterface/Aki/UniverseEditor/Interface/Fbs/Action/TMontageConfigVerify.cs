using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMontageConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMontageConfig)typeId switch
		{
			TMontageConfig.IMontageAsset => IMontageAssetVerify.Verify(verifier, tablePos), 
			TMontageConfig.IMontageRegistered => IMontageRegisteredVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
