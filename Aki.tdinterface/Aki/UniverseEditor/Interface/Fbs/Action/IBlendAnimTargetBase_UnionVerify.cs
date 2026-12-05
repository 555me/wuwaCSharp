using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IBlendAnimTargetBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBlendAnimTargetBase_Union)typeId switch
		{
			IBlendAnimTargetBase_Union.IBlendAnimTargetBase => IBlendAnimTargetBaseVerify.Verify(verifier, tablePos), 
			IBlendAnimTargetBase_Union.IPlayerBlendAnimTarget => IPlayerBlendAnimTargetVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
