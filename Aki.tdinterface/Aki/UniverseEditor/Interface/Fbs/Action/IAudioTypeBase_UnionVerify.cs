using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAudioTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAudioTypeBase_Union)typeId switch
		{
			IAudioTypeBase_Union.IAudioTypeBase => IAudioTypeBaseVerify.Verify(verifier, tablePos), 
			IAudioTypeBase_Union.IRoleSceneVoice => IRoleSceneVoiceVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
