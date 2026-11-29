using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IElementalMatchBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IElementalMatchBase_Union)typeId switch
		{
			IElementalMatchBase_Union.IElementalMatchBase => IElementalMatchBaseVerify.Verify(verifier, tablePos), 
			IElementalMatchBase_Union.IFireElementalMatch => IFireElementalMatchVerify.Verify(verifier, tablePos), 
			IElementalMatchBase_Union.IWaterElementalMatch => IWaterElementalMatchVerify.Verify(verifier, tablePos), 
			IElementalMatchBase_Union.IWoodElementalMatch => IWoodElementalMatchVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
