using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelRoleIntroductionSolarSchool : IVisualNovelRoleIntroductionConfigBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelRoleIntroductionSolarSchool Instance;

	public override EVisualNovelSubType Type => (EVisualNovelSubType)Instance.Type;

	public virtual int IntroductionId => Instance.IntroductionId;

	public virtual float? Duration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public static IVisualNovelRoleIntroductionSolarSchool Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelRoleIntroductionSolarSchool? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelRoleIntroductionSolarSchool
		{
			Instance = instance.Value
		};
	}
}
