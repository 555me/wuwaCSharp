using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITelePortAfterTimeOut : ITeammateTeleportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ITelePortAfterTimeOut? FbInstance;

	protected new ITelePortAfterTimeOut_SetValue? PocoInterface;

	public override ETeammateTeleportType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETeammateTeleportType.TelePortAfterTimeOut;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int TimeOut
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TimeOut;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.TimeOut;
		}
		set
		{
			GetOrCreatePoco().TimeOut = value;
		}
	}

	private ITelePortAfterTimeOut_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITelePortAfterTimeOut 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITelePortAfterTimeOut_SetValue());
	}

	public static ITelePortAfterTimeOut Create(Aki.TDConfigMgr.Action.Fb.ITelePortAfterTimeOut? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITelePortAfterTimeOut
		{
			FbInstance = instance
		};
	}

	public static ITelePortAfterTimeOut CreateFromSetValue(ITelePortAfterTimeOut_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITelePortAfterTimeOut
		{
			PocoInterface = value
		};
	}

	public new ITelePortAfterTimeOut_SetValue ToSetValue()
	{
		return new ITelePortAfterTimeOut_SetValue
		{
			Type = Type,
			TimeOut = TimeOut
		};
	}
}
