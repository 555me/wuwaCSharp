using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAudioControlTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAudioControlType)typeId switch
		{
			TAudioControlType.IGramophoneAudioControl => IGramophoneAudioControlVerify.Verify(verifier, tablePos), 
			TAudioControlType.ITrafficAudioControl => ITrafficAudioControlVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
