using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayFlow : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayFlow? FbInstance;

	protected PlayFlow_SetValue? PocoInterface;

	public virtual string FlowListName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlowListName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FlowListName;
		}
		set
		{
			GetOrCreatePoco().FlowListName = value;
		}
	}

	public virtual int FlowId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlowId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FlowId;
		}
		set
		{
			GetOrCreatePoco().FlowId = value;
		}
	}

	public virtual int StateId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StateId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StateId;
		}
		set
		{
			GetOrCreatePoco().StateId = value;
		}
	}

	public virtual string? FlowGuid
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FlowGuid;
			}
			return PocoInterface?.FlowGuid;
		}
		set
		{
			GetOrCreatePoco().FlowGuid = value;
		}
	}

	private PlayFlow_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayFlow 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayFlow_SetValue());
	}

	public static PlayFlow Create(Aki.TDConfigMgr.Action.Fb.PlayFlow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayFlow
		{
			FbInstance = instance
		};
	}

	public static PlayFlow CreateFromSetValue(PlayFlow_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayFlow
		{
			PocoInterface = value
		};
	}

	public PlayFlow_SetValue ToSetValue()
	{
		return new PlayFlow_SetValue
		{
			FlowListName = FlowListName,
			FlowId = FlowId,
			StateId = StateId,
			FlowGuid = FlowGuid
		};
	}
}
