using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneActorEvent_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneActorEvent_Union)typeId switch
		{
			ISceneActorEvent_Union.ISceneActorEvent => ISceneActorEventVerify.Verify(verifier, tablePos), 
			ISceneActorEvent_Union.ISceneActorMusicPlantsEvent => ISceneActorMusicPlantsEventVerify.Verify(verifier, tablePos), 
			ISceneActorEvent_Union.ISceneActorMusicLightsEvent => ISceneActorMusicLightsEventVerify.Verify(verifier, tablePos), 
			ISceneActorEvent_Union.ISceneActorProjection3dTo2dEvent => ISceneActorProjection3dTo2dEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
