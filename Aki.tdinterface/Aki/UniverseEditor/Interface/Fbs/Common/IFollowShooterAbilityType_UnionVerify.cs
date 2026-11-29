using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IFollowShooterAbilityType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFollowShooterAbilityType_Union)typeId switch
		{
			IFollowShooterAbilityType_Union.IFollowShooterAbilityType => IFollowShooterAbilityTypeVerify.Verify(verifier, tablePos), 
			IFollowShooterAbilityType_Union.IFollowShooterJellyFishAbility => IFollowShooterJellyFishAbilityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
