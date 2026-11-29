using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TEntityBatchRefreshVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TEntityBatchRefresh)typeId switch
		{
			TEntityBatchRefresh.IRandomBatchPoolRefresh => IRandomBatchPoolRefreshVerify.Verify(verifier, tablePos), 
			TEntityBatchRefresh.IRandomBatchRefresh => IRandomBatchRefreshVerify.Verify(verifier, tablePos), 
			TEntityBatchRefresh.ISequenceBatchRefresh => ISequenceBatchRefreshVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
