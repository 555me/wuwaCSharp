using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IQuestScheduleConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IQuestScheduleConfig? FbInstance;

	protected IQuestScheduleConfig_SetValue? PocoInterface;

	private IQuestScheduleMainTitle _MainTitleCache;

	private bool _MainTitleInited;

	private List<IQuestScheduleSubTitle> _SubTitlesCache;

	private bool _SubTitlesInited;

	private ITrackTarget _TrackTargetCache;

	private bool _TrackTargetInited;

	private ILevelPlayTrackRadius _TrackRadiusCache;

	private bool _TrackRadiusInited;

	public virtual EQuestScheduleUiType UiType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiType;
			}
			if (PocoInterface == null)
			{
				return EQuestScheduleUiType.Task;
			}
			return PocoInterface.UiType;
		}
		set
		{
			GetOrCreatePoco().UiType = value;
		}
	}

	public virtual IQuestScheduleMainTitle MainTitle
	{
		get
		{
			if (_MainTitleInited)
			{
				return _MainTitleCache;
			}
			_MainTitleInited = true;
			if (FbInstance != null)
			{
				_MainTitleCache = IQuestScheduleMainTitle.Create(FbInstance.MainTitle);
			}
			else
			{
				_MainTitleCache = PocoInterface?.MainTitle;
			}
			return _MainTitleCache;
		}
		set
		{
			GetOrCreatePoco().MainTitle = value;
			_MainTitleInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IQuestScheduleSubTitle> subTitles = FbInstance.SubTitles;
				if (subTitles != null)
				{
					_SubTitlesCache = new List<IQuestScheduleSubTitle>(subTitles.Count);
					for (int i = 0; i < subTitles.Count; i++)
					{
						_SubTitlesCache.Add(IQuestScheduleSubTitle.Create(subTitles[i]));
					}
				}
			}
			else
			{
				_SubTitlesCache = PocoInterface?.SubTitles;
			}
			return _SubTitlesCache;
		}
		set
		{
			GetOrCreatePoco().SubTitles = value;
			_SubTitlesInited = false;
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
			if (FbInstance != null)
			{
				_TrackTargetCache = ITrackTarget.Create(FbInstance.TrackTarget);
			}
			else
			{
				_TrackTargetCache = PocoInterface?.TrackTarget;
			}
			return _TrackTargetCache;
		}
		set
		{
			GetOrCreatePoco().TrackTarget = value;
			_TrackTargetInited = false;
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
			if (FbInstance != null)
			{
				_TrackRadiusCache = ILevelPlayTrackRadius.Create(FbInstance.TrackRadius);
			}
			else
			{
				_TrackRadiusCache = PocoInterface?.TrackRadius;
			}
			return _TrackRadiusCache;
		}
		set
		{
			GetOrCreatePoco().TrackRadius = value;
			_TrackRadiusInited = false;
		}
	}

	private IQuestScheduleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuestScheduleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuestScheduleConfig_SetValue());
	}

	public static IQuestScheduleConfig Create(Aki.TDConfigMgr.Quest.Fb.IQuestScheduleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuestScheduleConfig
		{
			FbInstance = instance
		};
	}

	public static IQuestScheduleConfig CreateFromSetValue(IQuestScheduleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuestScheduleConfig
		{
			PocoInterface = value
		};
	}

	public IQuestScheduleConfig_SetValue ToSetValue()
	{
		return new IQuestScheduleConfig_SetValue
		{
			UiType = UiType,
			MainTitle = MainTitle,
			SubTitles = SubTitles,
			TrackTarget = TrackTarget,
			TrackRadius = TrackRadius
		};
	}
}
