using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelActivityActionConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelActivityActionConfigBase_Union)typeId switch
		{
			IVisualNovelActivityActionConfigBase_Union.IVisualNovelActivityActionConfigBase => IVisualNovelActivityActionConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelActivityActionConfigBase_Union.IVisualNovelActivityActionSolarSchool => IVisualNovelActivityActionSolarSchoolVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
