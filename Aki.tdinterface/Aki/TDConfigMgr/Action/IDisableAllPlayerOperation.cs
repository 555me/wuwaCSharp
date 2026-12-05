using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IDisableAllPlayerOperationConverter))]
public class IDisableAllPlayerOperation : SetPlayerOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IDisableAllPlayerOperation? FbInstance;

	protected new IDisableAllPlayerOperation_SetValue? PocoInterface;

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

	public virtual bool? IsUiFadeEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsUiFadeEffect;
			}
			return PocoInterface?.IsUiFadeEffect;
		}
		set
		{
			GetOrCreatePoco().IsUiFadeEffect = value;
		}
	}

	private IDisableAllPlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDisableAllPlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDisableAllPlayerOperation_SetValue());
	}

	public static IDisableAllPlayerOperation Create(Aki.TDConfigMgr.Action.Fb.IDisableAllPlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDisableAllPlayerOperation
		{
			FbInstance = instance
		};
	}

	public static IDisableAllPlayerOperation CreateFromSetValue(IDisableAllPlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDisableAllPlayerOperation
		{
			PocoInterface = value
		};
	}

	public new IDisableAllPlayerOperation_SetValue ToSetValue()
	{
		return new IDisableAllPlayerOperation_SetValue
		{
			Type = Type,
			DisplayMode = DisplayMode,
			IsUiFadeEffect = IsUiFadeEffect
		};
	}
}
