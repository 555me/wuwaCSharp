using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TPostAkEventVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPostAkEvent)typeId switch
		{
			TPostAkEvent.IPostAkEventGlobal => IPostAkEventGlobalVerify.Verify(verifier, tablePos), 
			TPostAkEvent.IPostAkEventMap => IPostAkEventMapVerify.Verify(verifier, tablePos), 
			TPostAkEvent.IPostAkEventMusicSubtitle => IPostAkEventMusicSubtitleVerify.Verify(verifier, tablePos), 
			TPostAkEvent.IPostAkEventTargeted => IPostAkEventTargetedVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
