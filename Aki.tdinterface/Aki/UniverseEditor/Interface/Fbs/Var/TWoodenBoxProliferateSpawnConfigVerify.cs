using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TWoodenBoxProliferateSpawnConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TWoodenBoxProliferateSpawnConfig)typeId switch
		{
			TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferatePositionList => IWoodenBoxProliferatePositionListVerify.Verify(verifier, tablePos), 
			TWoodenBoxProliferateSpawnConfig.IWoodenBoxProliferateRandomInRange => IWoodenBoxProliferateRandomInRangeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
