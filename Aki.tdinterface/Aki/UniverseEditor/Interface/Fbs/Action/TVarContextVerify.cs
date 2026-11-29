using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TVarContextVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVarContext)typeId switch
		{
			TVarContext.IBehaviorTreeFragmentContext => IBehaviorTreeFragmentContextVerify.Verify(verifier, tablePos), 
			TVarContext.ICommonBtContext => ICommonBtContextVerify.Verify(verifier, tablePos), 
			TVarContext.IEntityTemplateContext => IEntityTemplateContextVerify.Verify(verifier, tablePos), 
			TVarContext.IEntityVarContext => IEntityVarContextVerify.Verify(verifier, tablePos), 
			TVarContext.ILevelPlayVarContext => ILevelPlayVarContextVerify.Verify(verifier, tablePos), 
			TVarContext.IQuestVarContext => IQuestVarContextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
