using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class ILevelAiCycleModeType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILevelAiCycleModeType_Union)typeId switch
		{
			ILevelAiCycleModeType_Union.ILevelAiCycleModeType => ILevelAiCycleModeTypeVerify.Verify(verifier, tablePos), 
			ILevelAiCycleModeType_Union.ILevelAiCycleLooply => ILevelAiCycleLooplyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
