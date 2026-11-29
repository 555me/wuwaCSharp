using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IWoodenBoxProliferateSpawnConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWoodenBoxProliferateSpawnConfig_Union)typeId switch
		{
			IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferateSpawnConfig => IWoodenBoxProliferateSpawnConfigVerify.Verify(verifier, tablePos), 
			IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferateRandomInRange => IWoodenBoxProliferateRandomInRangeVerify.Verify(verifier, tablePos), 
			IWoodenBoxProliferateSpawnConfig_Union.IWoodenBoxProliferatePositionList => IWoodenBoxProliferatePositionListVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
