using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class BossPilingRandomBuff : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.BossPilingRandomBuff? FbInstance;

	protected BossPilingRandomBuff_SetValue? PocoInterface;

	public virtual int BuffPoolId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BuffPoolId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.BuffPoolId;
		}
		set
		{
			GetOrCreatePoco().BuffPoolId = value;
		}
	}

	private BossPilingRandomBuff_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("BossPilingRandomBuff 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new BossPilingRandomBuff_SetValue());
	}

	public static BossPilingRandomBuff Create(Aki.TDConfigMgr.Action.Fb.BossPilingRandomBuff? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BossPilingRandomBuff
		{
			FbInstance = instance
		};
	}

	public static BossPilingRandomBuff CreateFromSetValue(BossPilingRandomBuff_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new BossPilingRandomBuff
		{
			PocoInterface = value
		};
	}

	public BossPilingRandomBuff_SetValue ToSetValue()
	{
		return new BossPilingRandomBuff_SetValue
		{
			BuffPoolId = BuffPoolId
		};
	}
}
