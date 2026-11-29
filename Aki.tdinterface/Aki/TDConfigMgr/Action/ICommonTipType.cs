using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonTipType
{
	protected Aki.TDConfigMgr.Action.Fb.ICommonTipType? FbInstance;

	protected ICommonTipType_SetValue? PocoInterface;

	public virtual ECommonTipType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECommonTipType.ChallengeCondition;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICommonTipType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICommonTipType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICommonTipType_SetValue());
	}

	public static ICommonTipType Create(Aki.TDConfigMgr.Action.Fb.ICommonTipType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonTipType
		{
			FbInstance = instance
		};
	}

	public static ICommonTipType CreateFromSetValue(ICommonTipType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonTipType
		{
			PocoInterface = value
		};
	}

	public ICommonTipType_SetValue ToSetValue()
	{
		return new ICommonTipType_SetValue
		{
			Type = Type
		};
	}
}
