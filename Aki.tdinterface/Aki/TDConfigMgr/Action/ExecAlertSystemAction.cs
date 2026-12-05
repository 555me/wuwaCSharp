using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExecAlertSystemAction : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExecAlertSystemAction? FbInstance;

	protected ExecAlertSystemAction_SetValue? PocoInterface;

	public virtual IAlertSystemOption Option
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Option;
			}
			return PocoInterface?.Option;
		}
		set
		{
			GetOrCreatePoco().Option = value;
		}
	}

	private ExecAlertSystemAction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExecAlertSystemAction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExecAlertSystemAction_SetValue());
	}

	public static ExecAlertSystemAction Create(Aki.TDConfigMgr.Action.Fb.ExecAlertSystemAction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExecAlertSystemAction
		{
			FbInstance = instance
		};
	}

	public static ExecAlertSystemAction CreateFromSetValue(ExecAlertSystemAction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExecAlertSystemAction
		{
			PocoInterface = value
		};
	}

	public ExecAlertSystemAction_SetValue ToSetValue()
	{
		return new ExecAlertSystemAction_SetValue
		{
			Option = Option
		};
	}
}
