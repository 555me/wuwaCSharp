using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IElementalBoxTargetPosTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IElementalBoxTargetPosTypeBase_Union)typeId switch
		{
			IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetPosTypeBase => IElementalBoxTargetPosTypeBaseVerify.Verify(verifier, tablePos), 
			IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetPrefabPos => IElementalBoxTargetPrefabPosVerify.Verify(verifier, tablePos), 
			IElementalBoxTargetPosTypeBase_Union.IElementalBoxTargetRelativePos => IElementalBoxTargetRelativePosVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
