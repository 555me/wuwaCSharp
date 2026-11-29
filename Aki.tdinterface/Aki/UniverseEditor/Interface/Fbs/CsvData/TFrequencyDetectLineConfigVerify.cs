using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public static class TFrequencyDetectLineConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFrequencyDetectLineConfig)typeId switch
		{
			TFrequencyDetectLineConfig.IFrequencyDetectAiLineConfig => IFrequencyDetectAiLineConfigVerify.Verify(verifier, tablePos), 
			TFrequencyDetectLineConfig.IFrequencyDetectPlayerLineConfig => IFrequencyDetectPlayerLineConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
