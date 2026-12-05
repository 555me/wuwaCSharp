using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAkEventMapType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAkEventMapType_Union)typeId switch
		{
			IAkEventMapType_Union.IAkEventMapType => IAkEventMapTypeVerify.Verify(verifier, tablePos), 
			IAkEventMapType_Union.IPlayMapMusic => IPlayMapMusicVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
