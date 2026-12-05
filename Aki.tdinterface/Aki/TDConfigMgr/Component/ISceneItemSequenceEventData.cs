using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemSequenceEventData
{
	protected Aki.TDConfigMgr.Component.Fb.ISceneItemSequenceEventData? FbInstance;

	protected ISceneItemSequenceEventData_SetValue? PocoInterface;

	public virtual string SeqGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SeqGuid;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SeqGuid;
		}
		set
		{
			GetOrCreatePoco().SeqGuid = value;
		}
	}

	public virtual string SeqPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SeqPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.SeqPath;
		}
		set
		{
			GetOrCreatePoco().SeqPath = value;
		}
	}

	public virtual List<ISceneItemSeqEventCbType> EventCallbacks
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EventCallbacks;
			}
			return PocoInterface?.EventCallbacks;
		}
		set
		{
			GetOrCreatePoco().EventCallbacks = value;
		}
	}

	private ISceneItemSequenceEventData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneItemSequenceEventData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneItemSequenceEventData_SetValue());
	}

	public static ISceneItemSequenceEventData Create(Aki.TDConfigMgr.Component.Fb.ISceneItemSequenceEventData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneItemSequenceEventData
		{
			FbInstance = instance
		};
	}

	public static ISceneItemSequenceEventData CreateFromSetValue(ISceneItemSequenceEventData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneItemSequenceEventData
		{
			PocoInterface = value
		};
	}

	public ISceneItemSequenceEventData_SetValue ToSetValue()
	{
		return new ISceneItemSequenceEventData_SetValue
		{
			SeqGuid = SeqGuid,
			SeqPath = SeqPath,
			EventCallbacks = EventCallbacks
		};
	}
}
