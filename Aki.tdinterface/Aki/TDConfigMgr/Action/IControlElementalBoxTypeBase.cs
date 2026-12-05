using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IControlElementalBoxTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IControlElementalBoxTypeBase? FbInstance;

	protected IControlElementalBoxTypeBase_SetValue? PocoInterface;

	public virtual EControlElementalBoxType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EControlElementalBoxType.Capture;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IControlElementalBoxTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlElementalBoxTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlElementalBoxTypeBase_SetValue());
	}

	public static IControlElementalBoxTypeBase Create(Aki.TDConfigMgr.Action.Fb.IControlElementalBoxTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlElementalBoxTypeBase
		{
			FbInstance = instance
		};
	}

	public static IControlElementalBoxTypeBase CreateFromSetValue(IControlElementalBoxTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlElementalBoxTypeBase
		{
			PocoInterface = value
		};
	}

	public IControlElementalBoxTypeBase_SetValue ToSetValue()
	{
		return new IControlElementalBoxTypeBase_SetValue
		{
			Type = Type
		};
	}
}
