using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IBvbRecycleBoardCardData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IBvbRecycleBoardCardData_Union)typeId switch
		{
			IBvbRecycleBoardCardData_Union.IBvbRecycleBoardCardData => IBvbRecycleBoardCardDataVerify.Verify(verifier, tablePos), 
			IBvbRecycleBoardCardData_Union.IDiscardForEnergyToDeployType => IDiscardForEnergyToDeployTypeVerify.Verify(verifier, tablePos), 
			IBvbRecycleBoardCardData_Union.IDiscardForEnergyToEvolutionType => IDiscardForEnergyToEvolutionTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
