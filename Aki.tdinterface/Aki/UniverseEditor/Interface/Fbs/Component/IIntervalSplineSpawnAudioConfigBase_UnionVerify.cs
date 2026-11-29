using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IIntervalSplineSpawnAudioConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IIntervalSplineSpawnAudioConfigBase_Union)typeId switch
		{
			IIntervalSplineSpawnAudioConfigBase_Union.IIntervalSplineSpawnAudioConfigBase => IIntervalSplineSpawnAudioConfigBaseVerify.Verify(verifier, tablePos), 
			IIntervalSplineSpawnAudioConfigBase_Union.IIntervalSplineSpawnAllActorAudio => IIntervalSplineSpawnAllActorAudioVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
