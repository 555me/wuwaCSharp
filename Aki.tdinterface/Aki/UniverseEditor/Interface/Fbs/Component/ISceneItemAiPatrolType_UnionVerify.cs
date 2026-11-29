using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISceneItemAiPatrolType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneItemAiPatrolType_Union)typeId switch
		{
			ISceneItemAiPatrolType_Union.ISceneItemAiPatrolType => ISceneItemAiPatrolTypeVerify.Verify(verifier, tablePos), 
			ISceneItemAiPatrolType_Union.ISceneItemAiPatrolByGameTime => ISceneItemAiPatrolByGameTimeVerify.Verify(verifier, tablePos), 
			ISceneItemAiPatrolType_Union.ISceneItemAiPatrolBySpline => ISceneItemAiPatrolBySplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
