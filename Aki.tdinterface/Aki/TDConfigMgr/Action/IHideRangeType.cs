using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IHideRangeType
{
	protected Aki.TDConfigMgr.Action.Fb.IHideRangeType? FbInstance;

	protected IHideRangeType_SetValue? PocoInterface;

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

	private IHideRangeType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHideRangeType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHideRangeType_SetValue());
	}

	public static IHideRangeType Create(Aki.TDConfigMgr.Action.Fb.IHideRangeType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHideRangeType
		{
			FbInstance = instance
		};
	}

	public static IHideRangeType CreateFromSetValue(IHideRangeType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHideRangeType
		{
			PocoInterface = value
		};
	}

	public IHideRangeType_SetValue ToSetValue()
	{
		return new IHideRangeType_SetValue
		{
			Type = Type
		};
	}
}
