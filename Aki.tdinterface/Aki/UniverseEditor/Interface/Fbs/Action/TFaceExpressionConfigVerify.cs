using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TFaceExpressionConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFaceExpressionConfig)typeId switch
		{
			TFaceExpressionConfig.IFaceExpressionAnimSequenceConfig => IFaceExpressionAnimSequenceConfigVerify.Verify(verifier, tablePos), 
			TFaceExpressionConfig.IFaceExpressionMorphConfig => IFaceExpressionMorphConfigVerify.Verify(verifier, tablePos), 
			TFaceExpressionConfig.IFaceExpressionTextureConfig => IFaceExpressionTextureConfigVerify.Verify(verifier, tablePos), 
			TFaceExpressionConfig.IFaceExpressionTextureMultiSlotConfig => IFaceExpressionTextureMultiSlotConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
