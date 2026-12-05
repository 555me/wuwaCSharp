using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IBlendAnimTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBlendAnimTypeBase_Union)typeId switch
		{
			IBlendAnimTypeBase_Union.IBlendAnimTypeBase => IBlendAnimTypeBaseVerify.Verify(verifier, tablePos), 
			IBlendAnimTypeBase_Union.ISetStateMachineBlendAnimType => ISetStateMachineBlendAnimTypeVerify.Verify(verifier, tablePos), 
			IBlendAnimTypeBase_Union.ISetAnimSequenceBlendAnimType => ISetAnimSequenceBlendAnimTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
