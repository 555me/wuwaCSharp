using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPostAkEventType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPostAkEventType_Union)typeId switch
		{
			IPostAkEventType_Union.IPostAkEventType => IPostAkEventTypeVerify.Verify(verifier, tablePos), 
			IPostAkEventType_Union.IPostAkEventTargeted => IPostAkEventTargetedVerify.Verify(verifier, tablePos), 
			IPostAkEventType_Union.IPostAkEventGlobal => IPostAkEventGlobalVerify.Verify(verifier, tablePos), 
			IPostAkEventType_Union.IPostAkEventMap => IPostAkEventMapVerify.Verify(verifier, tablePos), 
			IPostAkEventType_Union.IPostAkEventMusicSubtitle => IPostAkEventMusicSubtitleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
