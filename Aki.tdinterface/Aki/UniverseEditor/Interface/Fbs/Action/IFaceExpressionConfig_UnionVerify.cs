using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFaceExpressionConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFaceExpressionConfig_Union)typeId switch
		{
			IFaceExpressionConfig_Union.IFaceExpressionConfig => IFaceExpressionConfigVerify.Verify(verifier, tablePos), 
			IFaceExpressionConfig_Union.IFaceExpressionMorphConfig => IFaceExpressionMorphConfigVerify.Verify(verifier, tablePos), 
			IFaceExpressionConfig_Union.IFaceExpressionTextureConfig => IFaceExpressionTextureConfigVerify.Verify(verifier, tablePos), 
			IFaceExpressionConfig_Union.IFaceExpressionAnimSequenceConfig => IFaceExpressionAnimSequenceConfigVerify.Verify(verifier, tablePos), 
			IFaceExpressionConfig_Union.IFaceExpressionTextureMultiSlotConfig => IFaceExpressionTextureMultiSlotConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
