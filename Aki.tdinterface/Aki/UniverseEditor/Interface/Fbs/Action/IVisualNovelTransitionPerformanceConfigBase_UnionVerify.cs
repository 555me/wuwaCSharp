using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelTransitionPerformanceConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelTransitionPerformanceConfigBase_Union)typeId switch
		{
			IVisualNovelTransitionPerformanceConfigBase_Union.IVisualNovelTransitionPerformanceConfigBase => IVisualNovelTransitionPerformanceConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelTransitionPerformanceConfigBase_Union.IVisualNovelTransitionPerformanceSolarSchool => IVisualNovelTransitionPerformanceSolarSchoolVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
