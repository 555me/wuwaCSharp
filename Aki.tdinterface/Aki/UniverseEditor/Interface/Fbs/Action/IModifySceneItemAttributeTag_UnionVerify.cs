using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IModifySceneItemAttributeTag_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IModifySceneItemAttributeTag_Union)typeId switch
		{
			IModifySceneItemAttributeTag_Union.IModifySceneItemAttributeTag => IModifySceneItemAttributeTagVerify.Verify(verifier, tablePos), 
			IModifySceneItemAttributeTag_Union.IModifySelfSceneItemAttributeTag => IModifySelfSceneItemAttributeTagVerify.Verify(verifier, tablePos), 
			IModifySceneItemAttributeTag_Union.IModifyTargetSceneItemAttributeTag => IModifyTargetSceneItemAttributeTagVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
