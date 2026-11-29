using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISetRegionConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISetRegionConfig_Union)typeId switch
		{
			ISetRegionConfig_Union.ISetRegionConfig => ISetRegionConfigVerify.Verify(verifier, tablePos), 
			ISetRegionConfig_Union.ISetRegionMpc => ISetRegionMpcVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
