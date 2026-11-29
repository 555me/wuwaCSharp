using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleMainTitle
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleMainTitle Instance;

	private Aki.TDConfigMgr.Quest.IQuestScheduleType _QuestScheduleTypeCache;

	private bool _QuestScheduleTypeInited;

	public virtual string TidTitle => Instance.TidTitle;

	public virtual Aki.TDConfigMgr.Quest.IQuestScheduleType QuestScheduleType
	{
		get
		{
			if (_QuestScheduleTypeInited)
			{
				return _QuestScheduleTypeCache;
			}
			_QuestScheduleTypeInited = true;
			_QuestScheduleTypeCache = QuestReadHelper.ReadIQuestScheduleMainTitle_QuestScheduleType(Instance);
			return _QuestScheduleTypeCache;
		}
	}

	public virtual int? CustomIcon
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CustomIcon;
		}
	}

	public virtual string? EdTidTitle => null;

	public static IQuestScheduleMainTitle Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleMainTitle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleMainTitle
		{
			Instance = instance.Value
		};
	}
}
