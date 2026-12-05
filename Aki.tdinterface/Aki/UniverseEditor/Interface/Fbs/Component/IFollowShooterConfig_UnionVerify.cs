using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IFollowShooterConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IFollowShooterConfig_Union)typeId switch
		{
			IFollowShooterConfig_Union.IFollowShooterConfig => IFollowShooterConfigVerify.Verify(verifier, tablePos), 
			IFollowShooterConfig_Union.IFollowShooterJellyFishConfig => IFollowShooterJellyFishConfigVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
