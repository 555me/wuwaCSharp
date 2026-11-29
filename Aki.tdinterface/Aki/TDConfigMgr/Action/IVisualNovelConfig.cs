using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVisualNovelConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IVisualNovelConfig? FbInstance;

	protected IVisualNovelConfig_SetValue? PocoInterface;

	private ISolarSchoolTime _InitialTimeCache;

	private bool _InitialTimeInited;

	public virtual EVisualNovelSubType? VisualNovelSubType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisualNovelSubType;
			}
			return PocoInterface?.VisualNovelSubType;
		}
		set
		{
			GetOrCreatePoco().VisualNovelSubType = value;
		}
	}

	public virtual bool? EnableReadRecord
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableReadRecord;
			}
			return PocoInterface?.EnableReadRecord;
		}
		set
		{
			GetOrCreatePoco().EnableReadRecord = value;
		}
	}

	public virtual bool? EnableFastForward
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableFastForward;
			}
			return PocoInterface?.EnableFastForward;
		}
		set
		{
			GetOrCreatePoco().EnableFastForward = value;
		}
	}

	public virtual bool? HideControlUi
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HideControlUi;
			}
			return PocoInterface?.HideControlUi;
		}
		set
		{
			GetOrCreatePoco().HideControlUi = value;
		}
	}

	public virtual int? InitialBackgroundId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialBackgroundId;
			}
			return PocoInterface?.InitialBackgroundId;
		}
		set
		{
			GetOrCreatePoco().InitialBackgroundId = value;
		}
	}

	public virtual List<string>? InitialAudioEvents
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitialAudioEvents;
			}
			return PocoInterface?.InitialAudioEvents;
		}
		set
		{
			GetOrCreatePoco().InitialAudioEvents = value;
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
			if (FbInstance != null)
			{
				_InitialTimeCache = ISolarSchoolTime.Create(FbInstance.InitialTime);
			}
			else
			{
				_InitialTimeCache = PocoInterface?.InitialTime;
			}
			return _InitialTimeCache;
		}
		set
		{
			GetOrCreatePoco().InitialTime = value;
			_InitialTimeInited = false;
		}
	}

	public virtual float? EndFadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndFadeOutTime;
			}
			return PocoInterface?.EndFadeOutTime;
		}
		set
		{
			GetOrCreatePoco().EndFadeOutTime = value;
		}
	}

	private IVisualNovelConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVisualNovelConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVisualNovelConfig_SetValue());
	}

	public static IVisualNovelConfig Create(Aki.TDConfigMgr.Action.Fb.IVisualNovelConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVisualNovelConfig
		{
			FbInstance = instance
		};
	}

	public static IVisualNovelConfig CreateFromSetValue(IVisualNovelConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVisualNovelConfig
		{
			PocoInterface = value
		};
	}

	public IVisualNovelConfig_SetValue ToSetValue()
	{
		return new IVisualNovelConfig_SetValue
		{
			VisualNovelSubType = VisualNovelSubType,
			EnableReadRecord = EnableReadRecord,
			EnableFastForward = EnableFastForward,
			HideControlUi = HideControlUi,
			InitialBackgroundId = InitialBackgroundId,
			InitialAudioEvents = InitialAudioEvents,
			InitialTime = InitialTime,
			EndFadeOutTime = EndFadeOutTime
		};
	}
}
