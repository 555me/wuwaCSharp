using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IAiGearStrategy_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAiGearStrategy_Union)typeId switch
		{
			IAiGearStrategy_Union.IAiGearStrategy => IAiGearStrategyVerify.Verify(verifier, tablePos), 
			IAiGearStrategy_Union.IRenjuStrategy => IRenjuStrategyVerify.Verify(verifier, tablePos), 
			IAiGearStrategy_Union.IRaceStrategy => IRaceStrategyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
