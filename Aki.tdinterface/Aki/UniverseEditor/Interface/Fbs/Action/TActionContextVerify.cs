using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TActionContextVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TActionContext)typeId switch
		{
			TActionContext.ICommonBtActionContext => ICommonBtActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.ICsvActionContext => ICsvActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.IEntityActionContext => IEntityActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.IFlowActionContext => IFlowActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.IGmActionContext => IGmActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.ILevelPlayActionContext => ILevelPlayActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.IQuestActionContext => IQuestActionContextVerify.Verify(verifier, tablePos), 
			TActionContext.IToolEditorActionContext => IToolEditorActionContextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
