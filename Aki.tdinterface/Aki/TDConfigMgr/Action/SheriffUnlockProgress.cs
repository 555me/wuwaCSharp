using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SheriffUnlockProgress : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SheriffUnlockProgress? FbInstance;

	protected SheriffUnlockProgress_SetValue? PocoInterface;

	public virtual int ProgressId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ProgressId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ProgressId;
		}
		set
		{
			GetOrCreatePoco().ProgressId = value;
		}
	}

	private SheriffUnlockProgress_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SheriffUnlockProgress 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SheriffUnlockProgress_SetValue());
	}

	public static SheriffUnlockProgress Create(Aki.TDConfigMgr.Action.Fb.SheriffUnlockProgress? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SheriffUnlockProgress
		{
			FbInstance = instance
		};
	}

	public static SheriffUnlockProgress CreateFromSetValue(SheriffUnlockProgress_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SheriffUnlockProgress
		{
			PocoInterface = value
		};
	}

	public SheriffUnlockProgress_SetValue ToSetValue()
	{
		return new SheriffUnlockProgress_SetValue
		{
			ProgressId = ProgressId
		};
	}
}
