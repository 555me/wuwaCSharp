using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TInfrActivityBuildStageTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInfrActivityBuildStageType)typeId switch
		{
			TInfrActivityBuildStageType.IInfrActivityInfrastructureStage => IInfrActivityInfrastructureStageVerify.Verify(verifier, tablePos), 
			TInfrActivityBuildStageType.IInfrActivityRoadProcess => IInfrActivityRoadProcessVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
