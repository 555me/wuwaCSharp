using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ISplineMoveMontageType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ISplineMoveMontageType_Union)typeId switch
		{
			ISplineMoveMontageType_Union.ISplineMoveMontageType => ISplineMoveMontageTypeVerify.Verify(verifier, tablePos), 
			ISplineMoveMontageType_Union.IThreeStageSplineMoveMontage => IThreeStageSplineMoveMontageVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
