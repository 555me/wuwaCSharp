using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICustomScreenLoadingTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICustomScreenLoadingTypeBase_Union)typeId switch
		{
			ICustomScreenLoadingTypeBase_Union.ICustomScreenLoadingTypeBase => ICustomScreenLoadingTypeBaseVerify.Verify(verifier, tablePos), 
			ICustomScreenLoadingTypeBase_Union.ICustomScreenLoadingCyberpunk => ICustomScreenLoadingCyberpunkVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
