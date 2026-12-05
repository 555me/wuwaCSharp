using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SheriffUnlockClue : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SheriffUnlockClue? FbInstance;

	protected SheriffUnlockClue_SetValue? PocoInterface;

	public virtual int ClueId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ClueId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ClueId;
		}
		set
		{
			GetOrCreatePoco().ClueId = value;
		}
	}

	private SheriffUnlockClue_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SheriffUnlockClue 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SheriffUnlockClue_SetValue());
	}

	public static SheriffUnlockClue Create(Aki.TDConfigMgr.Action.Fb.SheriffUnlockClue? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SheriffUnlockClue
		{
			FbInstance = instance
		};
	}

	public static SheriffUnlockClue CreateFromSetValue(SheriffUnlockClue_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SheriffUnlockClue
		{
			PocoInterface = value
		};
	}

	public SheriffUnlockClue_SetValue ToSetValue()
	{
		return new SheriffUnlockClue_SetValue
		{
			ClueId = ClueId
		};
	}
}
