using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRedNameMonsterTip : ICommonTipType
{
	protected new Aki.TDConfigMgr.Action.Fb.IRedNameMonsterTip? FbInstance;

	protected new IRedNameMonsterTip_SetValue? PocoInterface;

	public override ECommonTipType Type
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

	public virtual int MonsterId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MonsterId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MonsterId;
		}
		set
		{
			GetOrCreatePoco().MonsterId = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	private IRedNameMonsterTip_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRedNameMonsterTip 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRedNameMonsterTip_SetValue());
	}

	public static IRedNameMonsterTip Create(Aki.TDConfigMgr.Action.Fb.IRedNameMonsterTip? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRedNameMonsterTip
		{
			FbInstance = instance
		};
	}

	public static IRedNameMonsterTip CreateFromSetValue(IRedNameMonsterTip_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRedNameMonsterTip
		{
			PocoInterface = value
		};
	}

	public new IRedNameMonsterTip_SetValue ToSetValue()
	{
		return new IRedNameMonsterTip_SetValue
		{
			Type = Type,
			MonsterId = MonsterId,
			Duration = Duration
		};
	}
}
