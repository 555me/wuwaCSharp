using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TSceneItemAiPatrolTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TSceneItemAiPatrolType)typeId switch
		{
			TSceneItemAiPatrolType.ISceneItemAiPatrolByGameTime => ISceneItemAiPatrolByGameTimeVerify.Verify(verifier, tablePos), 
			TSceneItemAiPatrolType.ISceneItemAiPatrolBySpline => ISceneItemAiPatrolBySplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
