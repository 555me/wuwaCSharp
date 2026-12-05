using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITransitionPopupStyle
{
	protected Aki.TDConfigMgr.Action.Fb.ITransitionPopupStyle? FbInstance;

	protected ITransitionPopupStyle_SetValue? PocoInterface;

	public virtual ETransitionPopupStyleType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETransitionPopupStyleType.LeftTopTip;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITransitionPopupStyle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransitionPopupStyle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransitionPopupStyle_SetValue());
	}

	public static ITransitionPopupStyle Create(Aki.TDConfigMgr.Action.Fb.ITransitionPopupStyle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransitionPopupStyle
		{
			FbInstance = instance
		};
	}

	public static ITransitionPopupStyle CreateFromSetValue(ITransitionPopupStyle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransitionPopupStyle
		{
			PocoInterface = value
		};
	}

	public ITransitionPopupStyle_SetValue ToSetValue()
	{
		return new ITransitionPopupStyle_SetValue
		{
			Type = Type
		};
	}
}
