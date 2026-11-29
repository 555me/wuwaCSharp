using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IWordArtResourceType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWordArtResourceType_Union)typeId switch
		{
			IWordArtResourceType_Union.IWordArtResourceType => IWordArtResourceTypeVerify.Verify(verifier, tablePos), 
			IWordArtResourceType_Union.IWordArtDefaultResourceType => IWordArtDefaultResourceTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
