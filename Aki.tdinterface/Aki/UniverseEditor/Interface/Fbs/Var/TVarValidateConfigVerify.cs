using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TVarValidateConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVarValidateConfig)typeId switch
		{
			TVarValidateConfig.IVarBooleanValidateConfig => IVarBooleanValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarEntityValidateConfig => IVarEntityValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarFloatValidateConfig => IVarFloatValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarIntValidateConfig => IVarIntValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarPrefabValidateConfig => IVarPrefabValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarQuestStateValidateConfig => IVarQuestStateValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarQuestValidateConfig => IVarQuestValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarStringValidateConfig => IVarStringValidateConfigVerify.Verify(verifier, tablePos), 
			TVarValidateConfig.IVarTransformValidateConfig => IVarTransformValidateConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
