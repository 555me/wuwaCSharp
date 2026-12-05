using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInfrActivityBuildStageOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInfrActivityBuildStageOption_Union)typeId switch
		{
			IInfrActivityBuildStageOption_Union.IInfrActivityBuildStageOption => IInfrActivityBuildStageOptionVerify.Verify(verifier, tablePos), 
			IInfrActivityBuildStageOption_Union.IInfrActivityInfrastructureStage => IInfrActivityInfrastructureStageVerify.Verify(verifier, tablePos), 
			IInfrActivityBuildStageOption_Union.IInfrActivityRoadProcess => IInfrActivityRoadProcessVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
