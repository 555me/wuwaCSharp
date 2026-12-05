using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLiveParamConfigVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLiveParamConfig)typeId switch
		{
			TLiveParamConfig.ILiveDanmakuIntervalParam => ILiveDanmakuIntervalParamVerify.Verify(verifier, tablePos), 
			TLiveParamConfig.ILiveDanmakuTrackCountParam => ILiveDanmakuTrackCountParamVerify.Verify(verifier, tablePos), 
			TLiveParamConfig.ILiveForceDanmakuParam => ILiveForceDanmakuParamVerify.Verify(verifier, tablePos), 
			TLiveParamConfig.ILiveHeatParam => ILiveHeatParamVerify.Verify(verifier, tablePos), 
			TLiveParamConfig.ILiveLikeParam => ILiveLikeParamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
