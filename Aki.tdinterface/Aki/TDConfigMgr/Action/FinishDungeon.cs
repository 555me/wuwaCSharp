using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FinishDungeon : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FinishDungeon? FbInstance;

	protected FinishDungeon_SetValue? PocoInterface;

	public virtual bool IsSuccess
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsSuccess;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsSuccess;
		}
		set
		{
			GetOrCreatePoco().IsSuccess = value;
		}
	}

	private FinishDungeon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FinishDungeon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FinishDungeon_SetValue());
	}

	public static FinishDungeon Create(Aki.TDConfigMgr.Action.Fb.FinishDungeon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FinishDungeon
		{
			FbInstance = instance
		};
	}

	public static FinishDungeon CreateFromSetValue(FinishDungeon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FinishDungeon
		{
			PocoInterface = value
		};
	}

	public FinishDungeon_SetValue ToSetValue()
	{
		return new FinishDungeon_SetValue
		{
			IsSuccess = IsSuccess
		};
	}
}
