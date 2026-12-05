using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IItemGetUiConfigBase
{
	protected Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigBase? FbInstance;

	protected IItemGetUiConfigBase_SetValue? PocoInterface;

	public virtual EItemGetUiType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EItemGetUiType)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IItemGetUiConfigBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IItemGetUiConfigBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IItemGetUiConfigBase_SetValue());
	}

	public static IItemGetUiConfigBase Create(Aki.TDConfigMgr.Action.Fb.IItemGetUiConfigBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemGetUiConfigBase
		{
			FbInstance = instance
		};
	}

	public static IItemGetUiConfigBase CreateFromSetValue(IItemGetUiConfigBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IItemGetUiConfigBase
		{
			PocoInterface = value
		};
	}

	public IItemGetUiConfigBase_SetValue ToSetValue()
	{
		return new IItemGetUiConfigBase_SetValue
		{
			Type = Type
		};
	}
}
