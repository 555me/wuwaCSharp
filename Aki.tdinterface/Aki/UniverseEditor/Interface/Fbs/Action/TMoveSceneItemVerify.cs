using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TMoveSceneItemVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TMoveSceneItem)typeId switch
		{
			TMoveSceneItem.ICycleMoveToPoints => ICycleMoveToPointsVerify.Verify(verifier, tablePos), 
			TMoveSceneItem.IMoveToEntity => IMoveToEntityVerify.Verify(verifier, tablePos), 
			TMoveSceneItem.IMoveToPoint => IMoveToPointVerify.Verify(verifier, tablePos), 
			TMoveSceneItem.IMoveToRelativePosition => IMoveToRelativePositionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
