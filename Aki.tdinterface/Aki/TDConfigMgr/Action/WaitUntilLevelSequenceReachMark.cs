using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class WaitUntilLevelSequenceReachMark : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.WaitUntilLevelSequenceReachMark? FbInstance;

	protected WaitUntilLevelSequenceReachMark_SetValue? PocoInterface;

	public virtual int EntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.EntityId;
		}
		set
		{
			GetOrCreatePoco().EntityId = value;
		}
	}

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

	private WaitUntilLevelSequenceReachMark_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("WaitUntilLevelSequenceReachMark 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new WaitUntilLevelSequenceReachMark_SetValue());
	}

	public static WaitUntilLevelSequenceReachMark Create(Aki.TDConfigMgr.Action.Fb.WaitUntilLevelSequenceReachMark? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new WaitUntilLevelSequenceReachMark
		{
			FbInstance = instance
		};
	}

	public static WaitUntilLevelSequenceReachMark CreateFromSetValue(WaitUntilLevelSequenceReachMark_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new WaitUntilLevelSequenceReachMark
		{
			PocoInterface = value
		};
	}

	public WaitUntilLevelSequenceReachMark_SetValue ToSetValue()
	{
		return new WaitUntilLevelSequenceReachMark_SetValue
		{
			EntityId = EntityId,
			Mark = Mark
		};
	}
}
