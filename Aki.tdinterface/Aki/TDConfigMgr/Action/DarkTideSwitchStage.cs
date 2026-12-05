using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideSwitchStage : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideSwitchStage? FbInstance;

	protected DarkTideSwitchStage_SetValue? PocoInterface;

	public virtual int StageId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StageId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.StageId;
		}
		set
		{
			GetOrCreatePoco().StageId = value;
		}
	}

	private DarkTideSwitchStage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideSwitchStage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideSwitchStage_SetValue());
	}

	public static DarkTideSwitchStage Create(Aki.TDConfigMgr.Action.Fb.DarkTideSwitchStage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideSwitchStage
		{
			FbInstance = instance
		};
	}

	public static DarkTideSwitchStage CreateFromSetValue(DarkTideSwitchStage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideSwitchStage
		{
			PocoInterface = value
		};
	}

	public DarkTideSwitchStage_SetValue ToSetValue()
	{
		return new DarkTideSwitchStage_SetValue
		{
			StageId = StageId
		};
	}
}
