using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInteractEntityPartModelOptionPoint
{
	protected Aki.TDConfigMgr.Component.Fb.IInteractEntityPartModelOptionPoint? FbInstance;

	protected IInteractEntityPartModelOptionPoint_SetValue? PocoInterface;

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

	private IInteractEntityPartModelOptionPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInteractEntityPartModelOptionPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInteractEntityPartModelOptionPoint_SetValue());
	}

	public static IInteractEntityPartModelOptionPoint Create(Aki.TDConfigMgr.Component.Fb.IInteractEntityPartModelOptionPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInteractEntityPartModelOptionPoint
		{
			FbInstance = instance
		};
	}

	public static IInteractEntityPartModelOptionPoint CreateFromSetValue(IInteractEntityPartModelOptionPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInteractEntityPartModelOptionPoint
		{
			PocoInterface = value
		};
	}

	public IInteractEntityPartModelOptionPoint_SetValue ToSetValue()
	{
		return new IInteractEntityPartModelOptionPoint_SetValue
		{
			UiStyle = UiStyle,
			BindName = BindName
		};
	}
}
