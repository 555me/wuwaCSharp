using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractEntityPartPrefabOptionPoint
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractEntityPartPrefabOptionPoint? FbInstance;

	protected IInteractEntityPartPrefabOptionPoint_SetValue? PocoInterface;

	public virtual string UiStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UiStyle;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.UiStyle;
		}
		set
		{
			GetOrCreatePoco().UiStyle = value;
		}
	}

	public virtual string BindName
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BindName;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BindName;
		}
		set
		{
			GetOrCreatePoco().BindName = value;
		}
	}

	private IInteractEntityPartPrefabOptionPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractEntityPartPrefabOptionPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractEntityPartPrefabOptionPoint_SetValue());
	}

	public static IInteractEntityPartPrefabOptionPoint Create(Aki.TDConfigMgr.Component.Fb.IInteractEntityPartPrefabOptionPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractEntityPartPrefabOptionPoint
		{
			FbInstance = instance
		};
	}

	public static IInteractEntityPartPrefabOptionPoint CreateFromSetValue(IInteractEntityPartPrefabOptionPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractEntityPartPrefabOptionPoint
		{
			PocoInterface = value
		};
	}

	public IInteractEntityPartPrefabOptionPoint_SetValue ToSetValue()
	{
		return new IInteractEntityPartPrefabOptionPoint_SetValue
		{
			UiStyle = UiStyle,
			BindName = BindName
		};
	}
}
