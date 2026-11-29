using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TAiGearStrategyVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAiGearStrategy)typeId switch
		{
			TAiGearStrategy.IRaceStrategy => IRaceStrategyVerify.Verify(verifier, tablePos), 
			TAiGearStrategy.IRenjuStrategy => IRenjuStrategyVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
