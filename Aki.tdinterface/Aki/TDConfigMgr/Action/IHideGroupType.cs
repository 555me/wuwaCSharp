using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideGroupType
{
	protected Aki.TDConfigMgr.Action.Fb.IHideGroupType? FbInstance;

	protected IHideGroupType_SetValue? PocoInterface;

	public virtual EHideType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IHideGroupType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideGroupType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideGroupType_SetValue());
	}

	public static IHideGroupType Create(Aki.TDConfigMgr.Action.Fb.IHideGroupType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideGroupType
		{
			FbInstance = instance
		};
	}

	public static IHideGroupType CreateFromSetValue(IHideGroupType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideGroupType
		{
			PocoInterface = value
		};
	}

	public IHideGroupType_SetValue ToSetValue()
	{
		return new IHideGroupType_SetValue
		{
			Type = Type
		};
	}
}
