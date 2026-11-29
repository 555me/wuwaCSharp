using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ICycleModeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ICycleModeType_Union)typeId switch
		{
			ICycleModeType_Union.ICycleModeType => ICycleModeTypeVerify.Verify(verifier, tablePos), 
			ICycleModeType_Union.IPatrolCycleLooply => IPatrolCycleLooplyVerify.Verify(verifier, tablePos), 
			ICycleModeType_Union.IPatrolCycleOncely => IPatrolCycleOncelyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
