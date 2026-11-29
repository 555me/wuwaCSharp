using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TModifySceneItemAttributeTagVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TModifySceneItemAttributeTag)typeId switch
		{
			TModifySceneItemAttributeTag.IModifySelfSceneItemAttributeTag => IModifySelfSceneItemAttributeTagVerify.Verify(verifier, tablePos), 
			TModifySceneItemAttributeTag.IModifyTargetSceneItemAttributeTag => IModifyTargetSceneItemAttributeTagVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
