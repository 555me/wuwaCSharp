using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IStopGuestCartethyia : IStopGuestUiAnimationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IStopGuestCartethyia? FbInstance;

	protected new IStopGuestCartethyia_SetValue? PocoInterface;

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

	private IStopGuestCartethyia_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IStopGuestCartethyia 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IStopGuestCartethyia_SetValue());
	}

	public static IStopGuestCartethyia Create(Aki.TDConfigMgr.Action.Fb.IStopGuestCartethyia? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IStopGuestCartethyia
		{
			FbInstance = instance
		};
	}

	public static IStopGuestCartethyia CreateFromSetValue(IStopGuestCartethyia_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IStopGuestCartethyia
		{
			PocoInterface = value
		};
	}

	public new IStopGuestCartethyia_SetValue ToSetValue()
	{
		return new IStopGuestCartethyia_SetValue
		{
			Type = Type
		};
	}
}
