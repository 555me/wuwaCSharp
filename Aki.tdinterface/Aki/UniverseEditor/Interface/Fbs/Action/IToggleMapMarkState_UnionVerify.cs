using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IToggleMapMarkState_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IToggleMapMarkState_Union)typeId switch
		{
			IToggleMapMarkState_Union.IToggleMapMarkState => IToggleMapMarkStateVerify.Verify(verifier, tablePos), 
			IToggleMapMarkState_Union.IShowMapMark => IShowMapMarkVerify.Verify(verifier, tablePos), 
			IToggleMapMarkState_Union.IHideMapMark => IHideMapMarkVerify.Verify(verifier, tablePos), 
			IToggleMapMarkState_Union.IDisableMapMark => IDisableMapMarkVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
