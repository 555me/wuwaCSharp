using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelPerformanceRoleIntroduction : IVisualNovelPerformanceBase
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceRoleIntroduction Instance;

	private IVisualNovelRoleIntroductionSolarSchool? _RoleIntroductionConfigCache;

	private bool _RoleIntroductionConfigInited;

	public override EVisualNovelPerformanceType Type => (EVisualNovelPerformanceType)Instance.Type;

	public override float? StartTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.StartTime;
		}
	}

	public virtual IVisualNovelRoleIntroductionSolarSchool RoleIntroductionConfig
	{
		get
		{
			if (_RoleIntroductionConfigInited)
			{
				return _RoleIntroductionConfigCache;
			}
			_RoleIntroductionConfigInited = true;
			_RoleIntroductionConfigCache = IVisualNovelRoleIntroductionSolarSchool.Create(Instance.RoleIntroductionConfig);
			return _RoleIntroductionConfigCache;
		}
	}

	public static IVisualNovelPerformanceRoleIntroduction Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelPerformanceRoleIntroduction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelPerformanceRoleIntroduction
		{
			Instance = instance.Value
		};
	}
}
