using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITransitionPopupLeftBottomTransition : ITransitionPopupStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITransitionPopupLeftBottomTransition? FbInstance;

	protected new ITransitionPopupLeftBottomTransition_SetValue? PocoInterface;

	public override ETransitionPopupStyleType Type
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

	public virtual string? TitleText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TitleText;
			}
			return PocoInterface?.TitleText;
		}
		set
		{
			GetOrCreatePoco().TitleText = value;
		}
	}

	public virtual string? ContentText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ContentText;
			}
			return PocoInterface?.ContentText;
		}
		set
		{
			GetOrCreatePoco().ContentText = value;
		}
	}

	private ITransitionPopupLeftBottomTransition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransitionPopupLeftBottomTransition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransitionPopupLeftBottomTransition_SetValue());
	}

	public static ITransitionPopupLeftBottomTransition Create(Aki.TDConfigMgr.Action.Fb.ITransitionPopupLeftBottomTransition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransitionPopupLeftBottomTransition
		{
			FbInstance = instance
		};
	}

	public static ITransitionPopupLeftBottomTransition CreateFromSetValue(ITransitionPopupLeftBottomTransition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransitionPopupLeftBottomTransition
		{
			PocoInterface = value
		};
	}

	public new ITransitionPopupLeftBottomTransition_SetValue ToSetValue()
	{
		return new ITransitionPopupLeftBottomTransition_SetValue
		{
			Type = Type,
			TitleText = TitleText,
			ContentText = ContentText
		};
	}
}
