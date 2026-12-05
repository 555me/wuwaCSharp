using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IUseSkillCheckByVisionShowId : IUseSkillCheckBase
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckByVisionShowId Instance;

	public override EUseSkillCheckType Type => (EUseSkillCheckType)Instance.Type;

	public virtual int VisionId => Instance.VisionId;

	public static IUseSkillCheckByVisionShowId Create(Aki.UniverseEditor.Interface.Fbs.Quest.IUseSkillCheckByVisionShowId? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IUseSkillCheckByVisionShowId
		{
			Instance = instance.Value
		};
	}
}
