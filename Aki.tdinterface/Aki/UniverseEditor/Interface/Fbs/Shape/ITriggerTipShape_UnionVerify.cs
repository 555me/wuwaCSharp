using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public static class ITriggerTipShape_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITriggerTipShape_Union)typeId switch
		{
			ITriggerTipShape_Union.ITriggerTipShape => ITriggerTipShapeVerify.Verify(verifier, tablePos), 
			ITriggerTipShape_Union.IBoxTriggerTipShape => IBoxTriggerTipShapeVerify.Verify(verifier, tablePos), 
			ITriggerTipShape_Union.ISphereTriggerTipShape => ISphereTriggerTipShapeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
