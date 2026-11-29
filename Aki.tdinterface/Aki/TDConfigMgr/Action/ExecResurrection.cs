using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExecResurrection : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExecResurrection? FbInstance;

	protected ExecResurrection_SetValue? PocoInterface;

	public virtual int ReviveId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ReviveId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ReviveId;
		}
		set
		{
			GetOrCreatePoco().ReviveId = value;
		}
	}

	private ExecResurrection_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExecResurrection 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExecResurrection_SetValue());
	}

	public static ExecResurrection Create(Aki.TDConfigMgr.Action.Fb.ExecResurrection? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExecResurrection
		{
			FbInstance = instance
		};
	}

	public static ExecResurrection CreateFromSetValue(ExecResurrection_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExecResurrection
		{
			PocoInterface = value
		};
	}

	public ExecResurrection_SetValue ToSetValue()
	{
		return new ExecResurrection_SetValue
		{
			ReviveId = ReviveId
		};
	}
}
