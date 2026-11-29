using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class ICheckDangoCultivationProgressType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICheckDangoCultivationProgressType_Union)typeId switch
		{
			ICheckDangoCultivationProgressType_Union.ICheckDangoCultivationProgressType => ICheckDangoCultivationProgressTypeVerify.Verify(verifier, tablePos), 
			ICheckDangoCultivationProgressType_Union.ICountDangoOverTargetLevel => ICountDangoOverTargetLevelVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
