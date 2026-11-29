using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILiveParamConfig_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILiveParamConfig_Union)typeId switch
		{
			ILiveParamConfig_Union.ILiveParamConfig => ILiveParamConfigVerify.Verify(verifier, tablePos), 
			ILiveParamConfig_Union.ILiveHeatParam => ILiveHeatParamVerify.Verify(verifier, tablePos), 
			ILiveParamConfig_Union.ILiveDanmakuIntervalParam => ILiveDanmakuIntervalParamVerify.Verify(verifier, tablePos), 
			ILiveParamConfig_Union.ILiveDanmakuTrackCountParam => ILiveDanmakuTrackCountParamVerify.Verify(verifier, tablePos), 
			ILiveParamConfig_Union.ILiveForceDanmakuParam => ILiveForceDanmakuParamVerify.Verify(verifier, tablePos), 
			ILiveParamConfig_Union.ILiveLikeParam => ILiveLikeParamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
