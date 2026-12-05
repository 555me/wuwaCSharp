using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IFlowTemplateTransitionEffect_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFlowTemplateTransitionEffect_Union)typeId switch
		{
			IFlowTemplateTransitionEffect_Union.IFlowTemplateTransitionEffect => IFlowTemplateTransitionEffectVerify.Verify(verifier, tablePos), 
			IFlowTemplateTransitionEffect_Union.IFlowTemplateBlurTransitionEffect => IFlowTemplateBlurTransitionEffectVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
