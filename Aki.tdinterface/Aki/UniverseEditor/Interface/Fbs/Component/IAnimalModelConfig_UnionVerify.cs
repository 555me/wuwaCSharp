using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAnimalModelConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAnimalModelConfig_Union)typeId switch
		{
			IAnimalModelConfig_Union.IAnimalModelConfig => IAnimalModelConfigVerify.Verify(verifier, tablePos), 
			IAnimalModelConfig_Union.IMeshAnimalModel => IMeshAnimalModelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
