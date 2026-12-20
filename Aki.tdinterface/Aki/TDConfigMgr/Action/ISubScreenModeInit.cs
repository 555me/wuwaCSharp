using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISubScreenModeInit : ISubScreenModeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ISubScreenModeInit? FbInstance;

	protected new ISubScreenModeInit_SetValue? PocoInterface;

	public override ESubScreenOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESubScreenOperationType.Init;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ISubScreenInitData> InitConfigs
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.InitConfigs;
			}
			return PocoInterface?.InitConfigs;
		}
		set
		{
			GetOrCreatePoco().InitConfigs = value;
		}
	}

	public virtual bool? EnableExtraStreamingSource
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableExtraStreamingSource;
			}
			return PocoInterface?.EnableExtraStreamingSource;
		}
		set
		{
			GetOrCreatePoco().EnableExtraStreamingSource = value;
		}
	}

	public virtual int? StreamingSourcePosEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StreamingSourcePosEntityId;
			}
			return PocoInterface?.StreamingSourcePosEntityId;
		}
		set
		{
			GetOrCreatePoco().StreamingSourcePosEntityId = value;
		}
	}

	private ISubScreenModeInit_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ISubScreenModeInit_SetValue());
	}

	public static ISubScreenModeInit Create(Aki.TDConfigMgr.Action.Fb.ISubScreenModeInit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISubScreenModeInit
		{
			FbInstance = instance
		};
	}

	public static ISubScreenModeInit CreateFromSetValue(ISubScreenModeInit_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISubScreenModeInit
		{
			PocoInterface = value
		};
	}

	public new ISubScreenModeInit_SetValue ToSetValue()
	{
		return new ISubScreenModeInit_SetValue
		{
			Type = Type,
			InitConfigs = InitConfigs,
			EnableExtraStreamingSource = EnableExtraStreamingSource,
			StreamingSourcePosEntityId = StreamingSourcePosEntityId
		};
	}
}
