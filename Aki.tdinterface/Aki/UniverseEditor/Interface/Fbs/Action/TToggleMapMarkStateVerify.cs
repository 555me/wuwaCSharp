using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TToggleMapMarkStateVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TToggleMapMarkState)typeId switch
		{
			TToggleMapMarkState.IDisableMapMark => IDisableMapMarkVerify.Verify(verifier, tablePos), 
			TToggleMapMarkState.IHideMapMark => IHideMapMarkVerify.Verify(verifier, tablePos), 
			TToggleMapMarkState.IShowMapMark => IShowMapMarkVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
