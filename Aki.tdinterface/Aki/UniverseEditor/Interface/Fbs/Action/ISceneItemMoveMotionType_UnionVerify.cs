using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISceneItemMoveMotionType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISceneItemMoveMotionType_Union)typeId switch
		{
			ISceneItemMoveMotionType_Union.ISceneItemMoveMotionType => ISceneItemMoveMotionTypeVerify.Verify(verifier, tablePos), 
			ISceneItemMoveMotionType_Union.IUniformMotion => IUniformMotionVerify.Verify(verifier, tablePos), 
			ISceneItemMoveMotionType_Union.IVariableMotion => IVariableMotionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
