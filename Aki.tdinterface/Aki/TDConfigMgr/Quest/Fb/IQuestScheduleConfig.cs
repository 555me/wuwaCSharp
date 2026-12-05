using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class IQuestScheduleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleConfig Instance;

	private IQuestScheduleMainTitle? _MainTitleCache;

	private bool _MainTitleInited;

	private List<IQuestScheduleSubTitle> _SubTitlesCache;

	private bool _SubTitlesInited;

	private ITrackTarget? _TrackTargetCache;

	private bool _TrackTargetInited;

	private ILevelPlayTrackRadius? _TrackRadiusCache;

	private bool _TrackRadiusInited;

	public virtual EQuestScheduleUiType UiType => (EQuestScheduleUiType)Instance.UiType;

	public virtual IQuestScheduleMainTitle MainTitle
	{
		get
		{
			if (_MainTitleInited)
			{
				return _MainTitleCache;
			}
			_MainTitleInited = true;
			_MainTitleCache = IQuestScheduleMainTitle.Create(Instance.MainTitle);
			return _MainTitleCache;
		}
	}

	public virtual List<IQuestScheduleSubTitle> SubTitles
	{
		get
		{
			if (_SubTitlesInited)
			{
				return _SubTitlesCache;
			}
			_SubTitlesInited = true;
			int subTitlesLength = Instance.SubTitlesLength;
			_SubTitlesCache = new List<IQuestScheduleSubTitle>(subTitlesLength);
			for (int i = 0; i < subTitlesLength; i++)
			{
				_SubTitlesCache.Add(IQuestScheduleSubTitle.Create(Instance.SubTitles(i)));
			}
			return _SubTitlesCache;
		}
	}

	public virtual ITrackTarget? TrackTarget
	{
		get
		{
			if (_TrackTargetInited)
			{
				return _TrackTargetCache;
			}
			_TrackTargetInited = true;
			_TrackTargetCache = ITrackTarget.Create(Instance.TrackTarget);
			return _TrackTargetCache;
		}
	}

	public virtual ILevelPlayTrackRadius? TrackRadius
	{
		get
		{
			if (_TrackRadiusInited)
			{
				return _TrackRadiusCache;
			}
			_TrackRadiusInited = true;
			_TrackRadiusCache = ILevelPlayTrackRadius.Create(Instance.TrackRadius);
			return _TrackRadiusCache;
		}
	}

	public static IQuestScheduleConfig Create(Aki.UniverseEditor.Interface.Fbs.Quest.IQuestScheduleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IQuestScheduleConfig
		{
			Instance = instance.Value
		};
	}
}
