using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class AvgFocusRole : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.AvgFocusRole? FbInstance;

	protected AvgFocusRole_SetValue? PocoInterface;

	public virtual bool IsFocus
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsFocus;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsFocus;
		}
		set
		{
			GetOrCreatePoco().IsFocus = value;
		}
	}

	private AvgFocusRole_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AvgFocusRole 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AvgFocusRole_SetValue());
	}

	public static AvgFocusRole Create(Aki.TDConfigMgr.Action.Fb.AvgFocusRole? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AvgFocusRole
		{
			FbInstance = instance
		};
	}

	public static AvgFocusRole CreateFromSetValue(AvgFocusRole_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AvgFocusRole
		{
			PocoInterface = value
		};
	}

	public AvgFocusRole_SetValue ToSetValue()
	{
		return new AvgFocusRole_SetValue
		{
			IsFocus = IsFocus
		};
	}
}
