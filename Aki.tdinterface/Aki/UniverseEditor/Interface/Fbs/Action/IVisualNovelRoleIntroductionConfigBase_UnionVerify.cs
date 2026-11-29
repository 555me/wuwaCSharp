using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IVisualNovelRoleIntroductionConfigBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVisualNovelRoleIntroductionConfigBase_Union)typeId switch
		{
			IVisualNovelRoleIntroductionConfigBase_Union.IVisualNovelRoleIntroductionConfigBase => IVisualNovelRoleIntroductionConfigBaseVerify.Verify(verifier, tablePos), 
			IVisualNovelRoleIntroductionConfigBase_Union.IVisualNovelRoleIntroductionSolarSchool => IVisualNovelRoleIntroductionSolarSchoolVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
