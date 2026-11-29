using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITransitionPopupConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ITransitionPopupConfig? FbInstance;

	protected ITransitionPopupConfig_SetValue? PocoInterface;

	public virtual float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual ITransitionPopupStyle PopupStyle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PopupStyle;
			}
			return PocoInterface?.PopupStyle;
		}
		set
		{
			GetOrCreatePoco().PopupStyle = value;
		}
	}

	private ITransitionPopupConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransitionPopupConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransitionPopupConfig_SetValue());
	}

	public static ITransitionPopupConfig Create(Aki.TDConfigMgr.Action.Fb.ITransitionPopupConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransitionPopupConfig
		{
			FbInstance = instance
		};
	}

	public static ITransitionPopupConfig CreateFromSetValue(ITransitionPopupConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransitionPopupConfig
		{
			PocoInterface = value
		};
	}

	public ITransitionPopupConfig_SetValue ToSetValue()
	{
		return new ITransitionPopupConfig_SetValue
		{
			Duration = Duration,
			PopupStyle = PopupStyle
		};
	}
}
