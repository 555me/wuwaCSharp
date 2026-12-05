using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPreprocessOperationConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPreprocessOperationConfig_Union)typeId switch
		{
			IPreprocessOperationConfig_Union.IPreprocessOperationConfig => IPreprocessOperationConfigVerify.Verify(verifier, tablePos), 
			IPreprocessOperationConfig_Union.IFloatingSubtitleLanguageDiff => IFloatingSubtitleLanguageDiffVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
