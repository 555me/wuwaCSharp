using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITransitionPopupLeftTopTip : ITransitionPopupStyle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITransitionPopupLeftTopTip? FbInstance;

	protected new ITransitionPopupLeftTopTip_SetValue? PocoInterface;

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

	private ITransitionPopupLeftTopTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransitionPopupLeftTopTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransitionPopupLeftTopTip_SetValue());
	}

	public static ITransitionPopupLeftTopTip Create(Aki.TDConfigMgr.Action.Fb.ITransitionPopupLeftTopTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransitionPopupLeftTopTip
		{
			FbInstance = instance
		};
	}

	public static ITransitionPopupLeftTopTip CreateFromSetValue(ITransitionPopupLeftTopTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransitionPopupLeftTopTip
		{
			PocoInterface = value
		};
	}

	public new ITransitionPopupLeftTopTip_SetValue ToSetValue()
	{
		return new ITransitionPopupLeftTopTip_SetValue
		{
			Type = Type,
			TitleText = TitleText,
			ContentText = ContentText
		};
	}
}
