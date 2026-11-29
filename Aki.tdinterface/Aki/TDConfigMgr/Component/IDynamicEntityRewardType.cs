using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDynamicEntityRewardType
{
	protected Aki.TDConfigMgr.Component.Fb.IDynamicEntityRewardType? FbInstance;

	protected IDynamicEntityRewardType_SetValue? PocoInterface;

	public virtual EDynamicEntityRewardType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDynamicEntityRewardType.Traffic;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDynamicEntityRewardType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDynamicEntityRewardType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDynamicEntityRewardType_SetValue());
	}

	public static IDynamicEntityRewardType Create(Aki.TDConfigMgr.Component.Fb.IDynamicEntityRewardType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDynamicEntityRewardType
		{
			FbInstance = instance
		};
	}

	public static IDynamicEntityRewardType CreateFromSetValue(IDynamicEntityRewardType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDynamicEntityRewardType
		{
			PocoInterface = value
		};
	}

	public IDynamicEntityRewardType_SetValue ToSetValue()
	{
		return new IDynamicEntityRewardType_SetValue
		{
			Type = Type
		};
	}
}
