using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ExitDungeon : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ExitDungeon? FbInstance;

	protected ExitDungeon_SetValue? PocoInterface;

	public virtual bool? IsNeedSecondaryConfirmation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNeedSecondaryConfirmation;
			}
			return PocoInterface?.IsNeedSecondaryConfirmation;
		}
		set
		{
			GetOrCreatePoco().IsNeedSecondaryConfirmation = value;
		}
	}

	private ExitDungeon_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ExitDungeon 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ExitDungeon_SetValue());
	}

	public static ExitDungeon Create(Aki.TDConfigMgr.Action.Fb.ExitDungeon? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ExitDungeon
		{
			FbInstance = instance
		};
	}

	public static ExitDungeon CreateFromSetValue(ExitDungeon_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ExitDungeon
		{
			PocoInterface = value
		};
	}

	public ExitDungeon_SetValue ToSetValue()
	{
		return new ExitDungeon_SetValue
		{
			IsNeedSecondaryConfirmation = IsNeedSecondaryConfirmation
		};
	}
}
