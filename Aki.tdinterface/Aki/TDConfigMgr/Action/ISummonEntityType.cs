using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISummonEntityType
{
	protected Aki.TDConfigMgr.Action.Fb.ISummonEntityType? FbInstance;

	protected ISummonEntityType_SetValue? PocoInterface;

	public virtual ESummonEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESummonEntityType.Vehicle;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISummonEntityType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISummonEntityType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISummonEntityType_SetValue());
	}

	public static ISummonEntityType Create(Aki.TDConfigMgr.Action.Fb.ISummonEntityType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISummonEntityType
		{
			FbInstance = instance
		};
	}

	public static ISummonEntityType CreateFromSetValue(ISummonEntityType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISummonEntityType
		{
			PocoInterface = value
		};
	}

	public ISummonEntityType_SetValue ToSetValue()
	{
		return new ISummonEntityType_SetValue
		{
			Type = Type
		};
	}
}
