using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class ISpecialGamePlayConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISpecialGamePlayConfig_Union)typeId switch
		{
			ISpecialGamePlayConfig_Union.ISpecialGamePlayConfig => ISpecialGamePlayConfigVerify.Verify(verifier, tablePos), 
			ISpecialGamePlayConfig_Union.IStalkingGamePlayConfig => IStalkingGamePlayConfigVerify.Verify(verifier, tablePos), 
			ISpecialGamePlayConfig_Union.IFreezeOnSightGamePlayConfig => IFreezeOnSightGamePlayConfigVerify.Verify(verifier, tablePos), 
			ISpecialGamePlayConfig_Union.IFirstPersonTurretGamePlayConfig => IFirstPersonTurretGamePlayConfigVerify.Verify(verifier, tablePos), 
			ISpecialGamePlayConfig_Union.IEavesdropGamePlayConfig => IEavesdropGamePlayConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
