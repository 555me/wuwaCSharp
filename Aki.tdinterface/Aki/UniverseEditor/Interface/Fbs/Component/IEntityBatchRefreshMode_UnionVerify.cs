using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IEntityBatchRefreshMode_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEntityBatchRefreshMode_Union)typeId switch
		{
			IEntityBatchRefreshMode_Union.IEntityBatchRefreshMode => IEntityBatchRefreshModeVerify.Verify(verifier, tablePos), 
			IEntityBatchRefreshMode_Union.ISequenceBatchRefresh => ISequenceBatchRefreshVerify.Verify(verifier, tablePos), 
			IEntityBatchRefreshMode_Union.IRandomBatchRefresh => IRandomBatchRefreshVerify.Verify(verifier, tablePos), 
			IEntityBatchRefreshMode_Union.IRandomBatchPoolRefresh => IRandomBatchPoolRefreshVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
