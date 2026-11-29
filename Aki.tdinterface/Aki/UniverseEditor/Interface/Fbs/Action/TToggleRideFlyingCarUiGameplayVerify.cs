using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TToggleRideFlyingCarUiGameplayVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TToggleRideFlyingCarUiGameplay)typeId switch
		{
			TToggleRideFlyingCarUiGameplay.IDisableRideFlyingCarUiGameplay => IDisableRideFlyingCarUiGameplayVerify.Verify(verifier, tablePos), 
			TToggleRideFlyingCarUiGameplay.IEnableRideFlyingCarUiGameplay => IEnableRideFlyingCarUiGameplayVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
