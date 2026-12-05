using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVarContext_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVarContext_Union)typeId switch
		{
			IVarContext_Union.IVarContext => IVarContextVerify.Verify(verifier, tablePos), 
			IVarContext_Union.IEntityVarContext => IEntityVarContextVerify.Verify(verifier, tablePos), 
			IVarContext_Union.IQuestVarContext => IQuestVarContextVerify.Verify(verifier, tablePos), 
			IVarContext_Union.ILevelPlayVarContext => ILevelPlayVarContextVerify.Verify(verifier, tablePos), 
			IVarContext_Union.IEntityTemplateContext => IEntityTemplateContextVerify.Verify(verifier, tablePos), 
			IVarContext_Union.IBehaviorTreeFragmentContext => IBehaviorTreeFragmentContextVerify.Verify(verifier, tablePos), 
			IVarContext_Union.ICommonBtContext => ICommonBtContextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
