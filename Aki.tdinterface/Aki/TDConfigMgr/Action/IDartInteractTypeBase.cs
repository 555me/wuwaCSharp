using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDartInteractTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IDartInteractTypeBase? FbInstance;

	protected IDartInteractTypeBase_SetValue? PocoInterface;

	public virtual EDartInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDartInteractType.Machine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDartInteractTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDartInteractTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDartInteractTypeBase_SetValue());
	}

	public static IDartInteractTypeBase Create(Aki.TDConfigMgr.Action.Fb.IDartInteractTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDartInteractTypeBase
		{
			FbInstance = instance
		};
	}

	public static IDartInteractTypeBase CreateFromSetValue(IDartInteractTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDartInteractTypeBase
		{
			PocoInterface = value
		};
	}

	public IDartInteractTypeBase_SetValue ToSetValue()
	{
		return new IDartInteractTypeBase_SetValue
		{
			Type = Type
		};
	}
}
