using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class InteractiveComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.InteractiveComponent? FbInstance;

	protected new InteractiveComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual string Content
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Content;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Content;
		}
		set
		{
			GetOrCreatePoco().Content = value;
		}
	}

	public virtual string Icon
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Icon;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Icon;
		}
		set
		{
			GetOrCreatePoco().Icon = value;
		}
	}

	private InteractiveComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("InteractiveComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new InteractiveComponent_SetValue());
	}

	public static InteractiveComponent Create(Aki.TDConfigMgr.Component.Fb.InteractiveComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new InteractiveComponent
		{
			FbInstance = instance
		};
	}

	public static InteractiveComponent CreateFromSetValue(InteractiveComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new InteractiveComponent
		{
			PocoInterface = value
		};
	}

	public new InteractiveComponent_SetValue ToSetValue()
	{
		return new InteractiveComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Content = Content,
			Icon = Icon
		};
	}
}
