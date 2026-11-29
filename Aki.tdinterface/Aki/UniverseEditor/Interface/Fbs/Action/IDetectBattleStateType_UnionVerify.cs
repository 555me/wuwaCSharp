using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IDetectBattleStateType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDetectBattleStateType_Union)typeId switch
		{
			IDetectBattleStateType_Union.IDetectBattleStateType => IDetectBattleStateTypeVerify.Verify(verifier, tablePos), 
			IDetectBattleStateType_Union.IDetectBattleTag => IDetectBattleTagVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
