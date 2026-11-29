using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TSceneActorEventVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneActorEvent)typeId switch
		{
			TSceneActorEvent.ISceneActorMusicLightsEvent => ISceneActorMusicLightsEventVerify.Verify(verifier, tablePos), 
			TSceneActorEvent.ISceneActorMusicPlantsEvent => ISceneActorMusicPlantsEventVerify.Verify(verifier, tablePos), 
			TSceneActorEvent.ISceneActorProjection3dTo2dEvent => ISceneActorProjection3dTo2dEventVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
