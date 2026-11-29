using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcModelConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcModelConfig_Union)typeId switch
		{
			INpcModelConfig_Union.INpcModelConfig => INpcModelConfigVerify.Verify(verifier, tablePos), 
			INpcModelConfig_Union.IMeshNpcModel => IMeshNpcModelVerify.Verify(verifier, tablePos), 
			INpcModelConfig_Union.IDaNpcModel => IDaNpcModelVerify.Verify(verifier, tablePos), 
			INpcModelConfig_Union.ICombineDaNpcModel => ICombineDaNpcModelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
