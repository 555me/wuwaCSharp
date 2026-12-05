using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ICustomScreenTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICustomScreenTypeBase_Union)typeId switch
		{
			ICustomScreenTypeBase_Union.ICustomScreenTypeBase => ICustomScreenTypeBaseVerify.Verify(verifier, tablePos), 
			ICustomScreenTypeBase_Union.ICustomScreenSpine => ICustomScreenSpineVerify.Verify(verifier, tablePos), 
			ICustomScreenTypeBase_Union.ICustomScreenBackgroundImage => ICustomScreenBackgroundImageVerify.Verify(verifier, tablePos), 
			ICustomScreenTypeBase_Union.ICustomScreenLoading => ICustomScreenLoadingVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
