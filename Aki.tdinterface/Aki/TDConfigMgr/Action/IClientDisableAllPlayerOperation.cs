using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IClientDisableAllPlayerOperation : ClientSetPlayerOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IClientDisableAllPlayerOperation? FbInstance;

	protected new IClientDisableAllPlayerOperation_SetValue? PocoInterface;

	public override EPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerOperationType.EnableAll;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EDisplayModeInPlayerOp? DisplayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisplayMode;
			}
			return PocoInterface?.DisplayMode;
		}
		set
		{
			GetOrCreatePoco().DisplayMode = value;
		}
	}

	private IClientDisableAllPlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IClientDisableAllPlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IClientDisableAllPlayerOperation_SetValue());
	}

	public static IClientDisableAllPlayerOperation Create(Aki.TDConfigMgr.Action.Fb.IClientDisableAllPlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IClientDisableAllPlayerOperation
		{
			FbInstance = instance
		};
	}

	public static IClientDisableAllPlayerOperation CreateFromSetValue(IClientDisableAllPlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IClientDisableAllPlayerOperation
		{
			PocoInterface = value
		};
	}

	public new IClientDisableAllPlayerOperation_SetValue ToSetValue()
	{
		return new IClientDisableAllPlayerOperation_SetValue
		{
			Type = Type,
			DisplayMode = DisplayMode
		};
	}
}
