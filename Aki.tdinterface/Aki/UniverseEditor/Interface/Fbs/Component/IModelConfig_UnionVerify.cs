using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IModelConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IModelConfig_Union)typeId switch
		{
			IModelConfig_Union.IModelConfig => IModelConfigVerify.Verify(verifier, tablePos), 
			IModelConfig_Union.ILevelPrefab => ILevelPrefabVerify.Verify(verifier, tablePos), 
			IModelConfig_Union.IModelId => IModelIdVerify.Verify(verifier, tablePos), 
			IModelConfig_Union.INpcModel => INpcModelVerify.Verify(verifier, tablePos), 
			IModelConfig_Union.IAnimalModel => IAnimalModelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
