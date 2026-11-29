using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IEnableAllPlayerOperationConverter))]
public class IEnableAllPlayerOperation : SetPlayerOperationRestriction
{
	protected new Aki.TDConfigMgr.Action.Fb.IEnableAllPlayerOperation? FbInstance;

	protected new IEnableAllPlayerOperation_SetValue? PocoInterface;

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

	private IEnableAllPlayerOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEnableAllPlayerOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEnableAllPlayerOperation_SetValue());
	}

	public static IEnableAllPlayerOperation Create(Aki.TDConfigMgr.Action.Fb.IEnableAllPlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEnableAllPlayerOperation
		{
			FbInstance = instance
		};
	}

	public static IEnableAllPlayerOperation CreateFromSetValue(IEnableAllPlayerOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEnableAllPlayerOperation
		{
			PocoInterface = value
		};
	}

	public new IEnableAllPlayerOperation_SetValue ToSetValue()
	{
		return new IEnableAllPlayerOperation_SetValue
		{
			Type = Type,
			IsUiFadeEffect = IsUiFadeEffect
		};
	}
}
