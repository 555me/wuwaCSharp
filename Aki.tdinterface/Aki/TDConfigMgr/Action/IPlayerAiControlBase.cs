using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IPlayerAiControlBaseConverter))]
public class IPlayerAiControlBase
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayerAiControlBase? FbInstance;

	protected IPlayerAiControlBase_SetValue? PocoInterface;

	public virtual EPlayerAiControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPlayerAiControlType.Enable;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayerAiControlBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayerAiControlBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayerAiControlBase_SetValue());
	}

	public static IPlayerAiControlBase Create(Aki.TDConfigMgr.Action.Fb.IPlayerAiControlBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayerAiControlBase
		{
			FbInstance = instance
		};
	}

	public static IPlayerAiControlBase CreateFromSetValue(IPlayerAiControlBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayerAiControlBase
		{
			PocoInterface = value
		};
	}

	public IPlayerAiControlBase_SetValue ToSetValue()
	{
		return new IPlayerAiControlBase_SetValue
		{
			Type = Type
		};
	}
}
