using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TGoalActDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TGoalActData)typeId switch
		{
			TGoalActData.IDiscardForEnergyToDeployType => IDiscardForEnergyToDeployTypeVerify.Verify(verifier, tablePos), 
			TGoalActData.IDiscardForEnergyToEvolutionType => IDiscardForEnergyToEvolutionTypeVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
