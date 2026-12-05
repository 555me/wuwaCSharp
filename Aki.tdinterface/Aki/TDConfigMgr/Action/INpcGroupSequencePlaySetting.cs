using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class INpcGroupSequencePlaySetting
{
	protected Aki.TDConfigMgr.Action.Fb.INpcGroupSequencePlaySetting? FbInstance;

	protected INpcGroupSequencePlaySetting_SetValue? PocoInterface;

	public virtual string Mark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mark;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Mark;
		}
		set
		{
			GetOrCreatePoco().Mark = value;
		}
	}

	public virtual bool IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	public virtual bool IsWaitCurrentSequenceFinish
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsWaitCurrentSequenceFinish;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsWaitCurrentSequenceFinish;
		}
		set
		{
			GetOrCreatePoco().IsWaitCurrentSequenceFinish = value;
		}
	}

	private INpcGroupSequencePlaySetting_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("INpcGroupSequencePlaySetting 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new INpcGroupSequencePlaySetting_SetValue());
	}

	public static INpcGroupSequencePlaySetting Create(Aki.TDConfigMgr.Action.Fb.INpcGroupSequencePlaySetting? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new INpcGroupSequencePlaySetting
		{
			FbInstance = instance
		};
	}

	public static INpcGroupSequencePlaySetting CreateFromSetValue(INpcGroupSequencePlaySetting_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new INpcGroupSequencePlaySetting
		{
			PocoInterface = value
		};
	}

	public INpcGroupSequencePlaySetting_SetValue ToSetValue()
	{
		return new INpcGroupSequencePlaySetting_SetValue
		{
			Mark = Mark,
			IsLoop = IsLoop,
			IsWaitCurrentSequenceFinish = IsWaitCurrentSequenceFinish
		};
	}
}
