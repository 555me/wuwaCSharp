using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITextUiConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITextUiConfig_Union)typeId switch
		{
			ITextUiConfig_Union.ITextUiConfig => ITextUiConfigVerify.Verify(verifier, tablePos), 
			ITextUiConfig_Union.IAstrologyTextUiConfig => IAstrologyTextUiConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
