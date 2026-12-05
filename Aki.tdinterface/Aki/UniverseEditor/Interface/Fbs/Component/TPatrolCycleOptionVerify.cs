using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TPatrolCycleOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPatrolCycleOption)typeId switch
		{
			TPatrolCycleOption.IPatrolCycleLooply => IPatrolCycleLooplyVerify.Verify(verifier, tablePos), 
			TPatrolCycleOption.IPatrolCycleOncely => IPatrolCycleOncelyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
