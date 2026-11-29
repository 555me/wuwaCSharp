using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class TTriggerTipShapeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTriggerTipShape)typeId switch
		{
			TTriggerTipShape.IBoxTriggerTipShape => IBoxTriggerTipShapeVerify.Verify(verifier, tablePos), 
			TTriggerTipShape.ISphereTriggerTipShape => ISphereTriggerTipShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
