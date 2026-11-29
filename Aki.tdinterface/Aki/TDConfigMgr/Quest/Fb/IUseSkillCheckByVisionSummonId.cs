using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseSkillCheckByVisionSummonId : IUseSkillCheckBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckByVisionSummonId Instance;

	public override EUseSkillCheckType Type => (EUseSkillCheckType)Instance.Type;

	public virtual int VisionId => Instance.VisionId;

	public static IUseSkillCheckByVisionSummonId Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckByVisionSummonId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseSkillCheckByVisionSummonId
		{
			Instance = instance.Value
		};
	}
}
