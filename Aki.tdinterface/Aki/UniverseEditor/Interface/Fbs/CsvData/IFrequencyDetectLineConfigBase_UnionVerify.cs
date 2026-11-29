using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class IFrequencyDetectLineConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFrequencyDetectLineConfigBase_Union)typeId switch
		{
			IFrequencyDetectLineConfigBase_Union.IFrequencyDetectLineConfigBase => IFrequencyDetectLineConfigBaseVerify.Verify(verifier, tablePos), 
			IFrequencyDetectLineConfigBase_Union.IFrequencyDetectAiLineConfig => IFrequencyDetectAiLineConfigVerify.Verify(verifier, tablePos), 
			IFrequencyDetectLineConfigBase_Union.IFrequencyDetectPlayerLineConfig => IFrequencyDetectPlayerLineConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
