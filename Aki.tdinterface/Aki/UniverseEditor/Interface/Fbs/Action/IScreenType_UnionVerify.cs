using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IScreenType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IScreenType_Union)typeId switch
		{
			IScreenType_Union.IScreenType => IScreenTypeVerify.Verify(verifier, tablePos), 
			IScreenType_Union.IMainScreen => IMainScreenVerify.Verify(verifier, tablePos), 
			IScreenType_Union.ISubScreen => ISubScreenVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
