using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITransitionPopupArtTextTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.ITransitionPopupArtTextTypeBase? FbInstance;

	protected ITransitionPopupArtTextTypeBase_SetValue? PocoInterface;

	public virtual ETransitionPopupArtTextType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETransitionPopupArtTextType.YuanCheng;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITransitionPopupArtTextTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITransitionPopupArtTextTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITransitionPopupArtTextTypeBase_SetValue());
	}

	public static ITransitionPopupArtTextTypeBase Create(Aki.TDConfigMgr.Action.Fb.ITransitionPopupArtTextTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITransitionPopupArtTextTypeBase
		{
			FbInstance = instance
		};
	}

	public static ITransitionPopupArtTextTypeBase CreateFromSetValue(ITransitionPopupArtTextTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITransitionPopupArtTextTypeBase
		{
			PocoInterface = value
		};
	}

	public ITransitionPopupArtTextTypeBase_SetValue ToSetValue()
	{
		return new ITransitionPopupArtTextTypeBase_SetValue
		{
			Type = Type
		};
	}
}
