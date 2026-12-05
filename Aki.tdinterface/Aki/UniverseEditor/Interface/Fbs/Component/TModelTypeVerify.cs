using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TModelTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TModelType)typeId switch
		{
			TModelType.IAnimalModel => IAnimalModelVerify.Verify(verifier, tablePos), 
			TModelType.ILevelPrefab => ILevelPrefabVerify.Verify(verifier, tablePos), 
			TModelType.IModelId => IModelIdVerify.Verify(verifier, tablePos), 
			TModelType.INpcModel => INpcModelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
