using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HandBookModifySystemProgress : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HandBookModifySystemProgress? FbInstance;

	protected HandBookModifySystemProgress_SetValue? PocoInterface;

	public virtual IHandBookProgressOption Operation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Operation;
			}
			return PocoInterface?.Operation;
		}
		set
		{
			GetOrCreatePoco().Operation = value;
		}
	}

	private HandBookModifySystemProgress_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HandBookModifySystemProgress 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HandBookModifySystemProgress_SetValue());
	}

	public static HandBookModifySystemProgress Create(Aki.TDConfigMgr.Action.Fb.HandBookModifySystemProgress? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HandBookModifySystemProgress
		{
			FbInstance = instance
		};
	}

	public static HandBookModifySystemProgress CreateFromSetValue(HandBookModifySystemProgress_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HandBookModifySystemProgress
		{
			PocoInterface = value
		};
	}

	public HandBookModifySystemProgress_SetValue ToSetValue()
	{
		return new HandBookModifySystemProgress_SetValue
		{
			Operation = Operation
		};
	}
}
