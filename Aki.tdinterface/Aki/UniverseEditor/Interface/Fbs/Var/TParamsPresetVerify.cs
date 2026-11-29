using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TParamsPresetVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TParamsPreset)typeId switch
		{
			TParamsPreset.IDecalParams => IDecalParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.IEnergyFishParams => IEnergyFishParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.IFireBoxLampParams => IFireBoxLampParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.IFishParams => IFishParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.ILightPlateParams => ILightPlateParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.IRushWarningEffectParams => IRushWarningEffectParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.IScoreDisplayMaterialParams => IScoreDisplayMaterialParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.ITimeDisplayMaterialParams => ITimeDisplayMaterialParamsVerify.Verify(verifier, tablePos), 
			TParamsPreset.IWoodenBoxProliferateParams => IWoodenBoxProliferateParamsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
