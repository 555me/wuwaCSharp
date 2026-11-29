using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public static class TTargetTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTargetType)typeId switch
		{
			TTargetType.ITargetLevelEntity => ITargetLevelEntityVerify.Verify(verifier, tablePos), 
			TTargetType.ITargetPlay => ITargetPlayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
