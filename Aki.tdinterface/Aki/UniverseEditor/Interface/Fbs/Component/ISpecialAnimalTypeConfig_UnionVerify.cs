using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISpecialAnimalTypeConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpecialAnimalTypeConfig_Union)typeId switch
		{
			ISpecialAnimalTypeConfig_Union.ISpecialAnimalTypeConfig => ISpecialAnimalTypeConfigVerify.Verify(verifier, tablePos), 
			ISpecialAnimalTypeConfig_Union.ICollectAnimalConfig => ICollectAnimalConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
