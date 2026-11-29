using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IMoveSceneItemType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IMoveSceneItemType_Union)typeId switch
		{
			IMoveSceneItemType_Union.IMoveSceneItemType => IMoveSceneItemTypeVerify.Verify(verifier, tablePos), 
			IMoveSceneItemType_Union.IMoveToPoint => IMoveToPointVerify.Verify(verifier, tablePos), 
			IMoveSceneItemType_Union.ICycleMoveToPoints => ICycleMoveToPointsVerify.Verify(verifier, tablePos), 
			IMoveSceneItemType_Union.IMoveToRelativePosition => IMoveToRelativePositionVerify.Verify(verifier, tablePos), 
			IMoveSceneItemType_Union.IMoveToEntity => IMoveToEntityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
