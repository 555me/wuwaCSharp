using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IAlertSystemOption
{
	protected Aki.TDConfigMgr.Action.Fb.IAlertSystemOption? FbInstance;

	protected IAlertSystemOption_SetValue? PocoInterface;

	public virtual EAlertSystemOption Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAlertSystemOption.EnableAlertArea;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int AreaId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AreaId;
		}
		set
		{
			GetOrCreatePoco().AreaId = value;
		}
	}

	private IAlertSystemOption_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAlertSystemOption 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAlertSystemOption_SetValue());
	}

	public static IAlertSystemOption Create(Aki.TDConfigMgr.Action.Fb.IAlertSystemOption? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAlertSystemOption
		{
			FbInstance = instance
		};
	}

	public static IAlertSystemOption CreateFromSetValue(IAlertSystemOption_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAlertSystemOption
		{
			PocoInterface = value
		};
	}

	public IAlertSystemOption_SetValue ToSetValue()
	{
		return new IAlertSystemOption_SetValue
		{
			Type = Type,
			AreaId = AreaId
		};
	}
}
