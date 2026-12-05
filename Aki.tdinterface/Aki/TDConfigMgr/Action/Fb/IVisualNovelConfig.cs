using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVisualNovelConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelConfig Instance;

	private List<string>? _InitialAudioEventsCache;

	private bool _InitialAudioEventsInited;

	private ISolarSchoolTime? _InitialTimeCache;

	private bool _InitialTimeInited;

	public virtual EVisualNovelSubType? VisualNovelSubType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (EVisualNovelSubType)Instance.VisualNovelSubType;
		}
	}

	public virtual bool? EnableReadRecord
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.EnableReadRecord;
		}
	}

	public virtual bool? EnableFastForward
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.EnableFastForward;
		}
	}

	public virtual bool? HideControlUi
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.HideControlUi;
		}
	}

	public virtual int? InitialBackgroundId
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.InitialBackgroundId;
		}
	}

	public virtual List<string>? InitialAudioEvents
	{
		get
		{
			if (_InitialAudioEventsInited)
			{
				return _InitialAudioEventsCache;
			}
			_InitialAudioEventsInited = true;
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			int initialAudioEventsLength = Instance.InitialAudioEventsLength;
			_InitialAudioEventsCache = new List<string>(initialAudioEventsLength);
			for (int i = 0; i < initialAudioEventsLength; i++)
			{
				_InitialAudioEventsCache.Add(Instance.InitialAudioEvents(i));
			}
			return _InitialAudioEventsCache;
		}
	}

	public virtual ISolarSchoolTime? InitialTime
	{
		get
		{
			if (_InitialTimeInited)
			{
				return _InitialTimeCache;
			}
			_InitialTimeInited = true;
			_InitialTimeCache = ISolarSchoolTime.Create(Instance.InitialTime);
			return _InitialTimeCache;
		}
	}

	public virtual float? EndFadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.EndFadeOutTime;
		}
	}

	public static IVisualNovelConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IVisualNovelConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVisualNovelConfig
		{
			Instance = instance.Value
		};
	}
}
