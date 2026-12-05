using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TMonsterNpcInteractionConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMonsterNpcInteractionConfig)typeId switch
		{
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionGazePerform => IMonsterNpcInteractionGazePerformVerify.Verify(verifier, tablePos), 
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionHook => IMonsterNpcInteractionHookVerify.Verify(verifier, tablePos), 
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionSwordRiding => IMonsterNpcInteractionSwordRidingVerify.Verify(verifier, tablePos), 
			TMonsterNpcInteractionConfig.IMonsterNpcInteractionWallRun => IMonsterNpcInteractionWallRunVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
