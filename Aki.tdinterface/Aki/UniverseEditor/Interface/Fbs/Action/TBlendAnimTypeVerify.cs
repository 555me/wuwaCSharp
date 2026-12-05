using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TBlendAnimTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TBlendAnimType)typeId switch
		{
			TBlendAnimType.ISetAnimSequenceBlendAnimType => ISetAnimSequenceBlendAnimTypeVerify.Verify(verifier, tablePos), 
			TBlendAnimType.ISetStateMachineBlendAnimType => ISetStateMachineBlendAnimTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
