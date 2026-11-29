using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDungeonEventType
{
	protected Aki.TDConfigMgr.Action.Fb.IDungeonEventType? FbInstance;

	protected IDungeonEventType_SetValue? PocoInterface;

	public virtual EDungeonEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDungeonEventType.RecordTimeStamp;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDungeonEventType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDungeonEventType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDungeonEventType_SetValue());
	}

	public static IDungeonEventType Create(Aki.TDConfigMgr.Action.Fb.IDungeonEventType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDungeonEventType
		{
			FbInstance = instance
		};
	}

	public static IDungeonEventType CreateFromSetValue(IDungeonEventType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDungeonEventType
		{
			PocoInterface = value
		};
	}

	public IDungeonEventType_SetValue ToSetValue()
	{
		return new IDungeonEventType_SetValue
		{
			Type = Type
		};
	}
}
