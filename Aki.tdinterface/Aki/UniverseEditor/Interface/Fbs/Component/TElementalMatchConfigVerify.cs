using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TElementalMatchConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TElementalMatchConfig)typeId switch
		{
			TElementalMatchConfig.IFireElementalMatch => IFireElementalMatchVerify.Verify(verifier, tablePos), 
			TElementalMatchConfig.IWaterElementalMatch => IWaterElementalMatchVerify.Verify(verifier, tablePos), 
			TElementalMatchConfig.IWoodElementalMatch => IWoodElementalMatchVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
