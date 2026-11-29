using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IDynamicLevelPlayTypeBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IDynamicLevelPlayTypeBase_Union)typeId switch
		{
			IDynamicLevelPlayTypeBase_Union.IDynamicLevelPlayTypeBase => IDynamicLevelPlayTypeBaseVerify.Verify(verifier, tablePos), 
			IDynamicLevelPlayTypeBase_Union.IDynamicLevelPlayDarkTide => IDynamicLevelPlayDarkTideVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
