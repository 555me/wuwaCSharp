using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IVarValidateConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVarValidateConfig_Union)typeId switch
		{
			IVarValidateConfig_Union.IVarValidateConfig => IVarValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarIntValidateConfig => IVarIntValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarFloatValidateConfig => IVarFloatValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarStringValidateConfig => IVarStringValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarBooleanValidateConfig => IVarBooleanValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarEntityValidateConfig => IVarEntityValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarQuestValidateConfig => IVarQuestValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarQuestStateValidateConfig => IVarQuestStateValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarTransformValidateConfig => IVarTransformValidateConfigVerify.Verify(verifier, tablePos), 
			IVarValidateConfig_Union.IVarPrefabValidateConfig => IVarPrefabValidateConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
