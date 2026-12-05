using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RecordDungeonEvent : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RecordDungeonEvent? FbInstance;

	protected RecordDungeonEvent_SetValue? PocoInterface;

	private IRecordTimeStampType _EventConfigCache;

	private bool _EventConfigInited;

	public virtual IRecordTimeStampType EventConfig
	{
		get
		{
			if (_EventConfigInited)
			{
				return _EventConfigCache;
			}
			_EventConfigInited = true;
			if (FbInstance != null)
			{
				_EventConfigCache = IRecordTimeStampType.Create(FbInstance.EventConfig);
			}
			else
			{
				_EventConfigCache = PocoInterface?.EventConfig;
			}
			return _EventConfigCache;
		}
		set
		{
			GetOrCreatePoco().EventConfig = value;
			_EventConfigInited = false;
		}
	}

	private RecordDungeonEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("RecordDungeonEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new RecordDungeonEvent_SetValue());
	}

	public static RecordDungeonEvent Create(Aki.TDConfigMgr.Action.Fb.RecordDungeonEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RecordDungeonEvent
		{
			FbInstance = instance
		};
	}

	public static RecordDungeonEvent CreateFromSetValue(RecordDungeonEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new RecordDungeonEvent
		{
			PocoInterface = value
		};
	}

	public RecordDungeonEvent_SetValue ToSetValue()
	{
		return new RecordDungeonEvent_SetValue
		{
			EventConfig = EventConfig
		};
	}
}
