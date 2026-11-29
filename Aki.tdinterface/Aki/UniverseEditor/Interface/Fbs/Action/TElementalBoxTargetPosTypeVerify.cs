using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TElementalBoxTargetPosTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TElementalBoxTargetPosType)typeId switch
		{
			TElementalBoxTargetPosType.IElementalBoxTargetPrefabPos => IElementalBoxTargetPrefabPosVerify.Verify(verifier, tablePos), 
			TElementalBoxTargetPosType.IElementalBoxTargetRelativePos => IElementalBoxTargetRelativePosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
