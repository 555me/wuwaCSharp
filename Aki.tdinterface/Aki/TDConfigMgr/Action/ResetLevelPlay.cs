using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ResetLevelPlay : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ResetLevelPlay? FbInstance;

	protected ResetLevelPlay_SetValue? PocoInterface;

	public virtual List<int> ResetLevelPlayList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetLevelPlayList;
			}
			return PocoInterface?.ResetLevelPlayList;
		}
		set
		{
			GetOrCreatePoco().ResetLevelPlayList = value;
		}
	}

	private ResetLevelPlay_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ResetLevelPlay 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ResetLevelPlay_SetValue());
	}

	public static ResetLevelPlay Create(Aki.TDConfigMgr.Action.Fb.ResetLevelPlay? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ResetLevelPlay
		{
			FbInstance = instance
		};
	}

	public static ResetLevelPlay CreateFromSetValue(ResetLevelPlay_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ResetLevelPlay
		{
			PocoInterface = value
		};
	}

	public ResetLevelPlay_SetValue ToSetValue()
	{
		return new ResetLevelPlay_SetValue
		{
			ResetLevelPlayList = ResetLevelPlayList
		};
	}
}
