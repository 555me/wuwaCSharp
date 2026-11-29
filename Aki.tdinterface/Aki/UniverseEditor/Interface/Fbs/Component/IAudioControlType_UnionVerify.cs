using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAudioControlType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAudioControlType_Union)typeId switch
		{
			IAudioControlType_Union.IAudioControlType => IAudioControlTypeVerify.Verify(verifier, tablePos), 
			IAudioControlType_Union.IGramophoneAudioControl => IGramophoneAudioControlVerify.Verify(verifier, tablePos), 
			IAudioControlType_Union.ITrafficAudioControl => ITrafficAudioControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
