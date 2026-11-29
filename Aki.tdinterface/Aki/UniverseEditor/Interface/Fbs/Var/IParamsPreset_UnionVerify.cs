using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class IParamsPreset_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IParamsPreset_Union)typeId switch
		{
			IParamsPreset_Union.IParamsPreset => IParamsPresetVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IDecalParams => IDecalParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IRushWarningEffectParams => IRushWarningEffectParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.ITimeDisplayMaterialParams => ITimeDisplayMaterialParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IScoreDisplayMaterialParams => IScoreDisplayMaterialParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.ILightPlateParams => ILightPlateParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IFireBoxLampParams => IFireBoxLampParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IWoodenBoxProliferateParams => IWoodenBoxProliferateParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IFishParams => IFishParamsVerify.Verify(verifier, tablePos), 
			IParamsPreset_Union.IEnergyFishParams => IEnergyFishParamsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
