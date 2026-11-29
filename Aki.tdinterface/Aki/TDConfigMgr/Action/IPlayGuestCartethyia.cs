using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayGuestCartethyia : IPlayGuestUiAnimationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IPlayGuestCartethyia? FbInstance;

	protected new IPlayGuestCartethyia_SetValue? PocoInterface;

	public override EGuestUiAnimationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGuestUiAnimationType.GuestCartethyia;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPlayGuestCartethyia_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayGuestCartethyia 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayGuestCartethyia_SetValue());
	}

	public static IPlayGuestCartethyia Create(Aki.TDConfigMgr.Action.Fb.IPlayGuestCartethyia? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayGuestCartethyia
		{
			FbInstance = instance
		};
	}

	public static IPlayGuestCartethyia CreateFromSetValue(IPlayGuestCartethyia_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayGuestCartethyia
		{
			PocoInterface = value
		};
	}

	public new IPlayGuestCartethyia_SetValue ToSetValue()
	{
		return new IPlayGuestCartethyia_SetValue
		{
			Type = Type
		};
	}
}
