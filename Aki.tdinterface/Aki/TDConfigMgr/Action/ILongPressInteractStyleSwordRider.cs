using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILongPressInteractStyleSwordRider : ILongPressInteractStyleConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleSwordRider? FbInstance;

	protected new ILongPressInteractStyleSwordRider_SetValue? PocoInterface;

	public override ELongPressInteractStyle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELongPressInteractStyle.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILongPressInteractStyleSwordRider_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ILongPressInteractStyleSwordRider_SetValue());
	}

	public static ILongPressInteractStyleSwordRider Create(Aki.TDConfigMgr.Action.Fb.ILongPressInteractStyleSwordRider? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILongPressInteractStyleSwordRider
		{
			FbInstance = instance
		};
	}

	public static ILongPressInteractStyleSwordRider CreateFromSetValue(ILongPressInteractStyleSwordRider_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILongPressInteractStyleSwordRider
		{
			PocoInterface = value
		};
	}

	public new ILongPressInteractStyleSwordRider_SetValue ToSetValue()
	{
		return new ILongPressInteractStyleSwordRider_SetValue
		{
			Type = Type
		};
	}
}
