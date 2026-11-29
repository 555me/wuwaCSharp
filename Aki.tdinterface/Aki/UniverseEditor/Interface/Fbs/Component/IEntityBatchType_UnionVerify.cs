using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IEntityBatchType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IEntityBatchType_Union)typeId switch
		{
			IEntityBatchType_Union.IEntityBatchType => IEntityBatchTypeVerify.Verify(verifier, tablePos), 
			IEntityBatchType_Union.IEntityListBatch => IEntityListBatchVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
