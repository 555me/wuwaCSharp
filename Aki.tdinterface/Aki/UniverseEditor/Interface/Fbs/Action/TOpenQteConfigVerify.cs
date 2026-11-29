using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TOpenQteConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TOpenQteConfig)typeId switch
		{
			TOpenQteConfig.IOpenLevelQte => IOpenLevelQteVerify.Verify(verifier, tablePos), 
			TOpenQteConfig.IOpenPanelQteQte => IOpenPanelQteQteVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
