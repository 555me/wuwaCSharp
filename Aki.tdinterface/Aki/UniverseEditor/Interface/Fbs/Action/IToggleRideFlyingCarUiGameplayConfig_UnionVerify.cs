using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IToggleRideFlyingCarUiGameplayConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IToggleRideFlyingCarUiGameplayConfig_Union)typeId switch
		{
			IToggleRideFlyingCarUiGameplayConfig_Union.IToggleRideFlyingCarUiGameplayConfig => IToggleRideFlyingCarUiGameplayConfigVerify.Verify(verifier, tablePos), 
			IToggleRideFlyingCarUiGameplayConfig_Union.IEnableRideFlyingCarUiGameplay => IEnableRideFlyingCarUiGameplayVerify.Verify(verifier, tablePos), 
			IToggleRideFlyingCarUiGameplayConfig_Union.IDisableRideFlyingCarUiGameplay => IDisableRideFlyingCarUiGameplayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
