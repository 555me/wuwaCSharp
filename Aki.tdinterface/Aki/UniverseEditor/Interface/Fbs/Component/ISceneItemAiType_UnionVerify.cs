using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ISceneItemAiType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneItemAiType_Union)typeId switch
		{
			ISceneItemAiType_Union.ISceneItemAiType => ISceneItemAiTypeVerify.Verify(verifier, tablePos), 
			ISceneItemAiType_Union.ISceneItemPatrol => ISceneItemPatrolVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
