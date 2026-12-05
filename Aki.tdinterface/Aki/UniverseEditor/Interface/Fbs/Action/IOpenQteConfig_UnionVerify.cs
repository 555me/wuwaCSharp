using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IOpenQteConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IOpenQteConfig_Union)typeId switch
		{
			IOpenQteConfig_Union.IOpenQteConfig => IOpenQteConfigVerify.Verify(verifier, tablePos), 
			IOpenQteConfig_Union.IOpenPanelQteQte => IOpenPanelQteQteVerify.Verify(verifier, tablePos), 
			IOpenQteConfig_Union.IOpenLevelQte => IOpenLevelQteVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
