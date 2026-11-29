using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActionContextType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActionContextType_Union)typeId switch
		{
			IActionContextType_Union.IActionContextType => IActionContextTypeVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.IEntityActionContext => IEntityActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.IFlowActionContext => IFlowActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.ILevelPlayActionContext => ILevelPlayActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.ICommonBtActionContext => ICommonBtActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.IQuestActionContext => IQuestActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.IGmActionContext => IGmActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.IToolEditorActionContext => IToolEditorActionContextVerify.Verify(verifier, tablePos), 
			IActionContextType_Union.ICsvActionContext => ICsvActionContextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
