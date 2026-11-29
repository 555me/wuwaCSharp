using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class TSpecialGamePlayConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSpecialGamePlayConfig)typeId switch
		{
			TSpecialGamePlayConfig.IEavesdropGamePlayConfig => IEavesdropGamePlayConfigVerify.Verify(verifier, tablePos), 
			TSpecialGamePlayConfig.IFirstPersonTurretGamePlayConfig => IFirstPersonTurretGamePlayConfigVerify.Verify(verifier, tablePos), 
			TSpecialGamePlayConfig.IFreezeOnSightGamePlayConfig => IFreezeOnSightGamePlayConfigVerify.Verify(verifier, tablePos), 
			TSpecialGamePlayConfig.IStalkingGamePlayConfig => IStalkingGamePlayConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
