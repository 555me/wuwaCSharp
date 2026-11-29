using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IMonsterNpcInteractionConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMonsterNpcInteractionConfig_Union)typeId switch
		{
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionConfig => IMonsterNpcInteractionConfigVerify.Verify(verifier, tablePos), 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionWallRun => IMonsterNpcInteractionWallRunVerify.Verify(verifier, tablePos), 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionHook => IMonsterNpcInteractionHookVerify.Verify(verifier, tablePos), 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionSwordRiding => IMonsterNpcInteractionSwordRidingVerify.Verify(verifier, tablePos), 
			IMonsterNpcInteractionConfig_Union.IMonsterNpcInteractionGazePerform => IMonsterNpcInteractionGazePerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
