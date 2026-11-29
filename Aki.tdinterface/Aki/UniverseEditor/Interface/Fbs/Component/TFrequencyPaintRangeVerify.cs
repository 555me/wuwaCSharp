using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TFrequencyPaintRangeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TFrequencyPaintRange)typeId switch
		{
			TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_IBoxTriggerShape => IBoxTriggerShapeVerify.Verify(verifier, tablePos), 
			TFrequencyPaintRange.Aki_UniverseEditor_Interface_Fbs_Shape_ISphereTriggerShape => ISphereTriggerShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
