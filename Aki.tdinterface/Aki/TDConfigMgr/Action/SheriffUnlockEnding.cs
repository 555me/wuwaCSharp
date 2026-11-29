using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SheriffUnlockEnding : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SheriffUnlockEnding? FbInstance;

	protected SheriffUnlockEnding_SetValue? PocoInterface;

	public virtual int EndingId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EndingId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EndingId;
		}
		set
		{
			GetOrCreatePoco().EndingId = value;
		}
	}

	private SheriffUnlockEnding_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SheriffUnlockEnding 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SheriffUnlockEnding_SetValue());
	}

	public static SheriffUnlockEnding Create(Aki.TDConfigMgr.Action.Fb.SheriffUnlockEnding? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SheriffUnlockEnding
		{
			FbInstance = instance
		};
	}

	public static SheriffUnlockEnding CreateFromSetValue(SheriffUnlockEnding_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SheriffUnlockEnding
		{
			PocoInterface = value
		};
	}

	public SheriffUnlockEnding_SetValue ToSetValue()
	{
		return new SheriffUnlockEnding_SetValue
		{
			EndingId = EndingId
		};
	}
}
