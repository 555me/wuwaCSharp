using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDelayRemoveAfterSkillFinish : IDelayRemoveType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDelayRemoveAfterSkillFinish? FbInstance;

	protected new IDelayRemoveAfterSkillFinish_SetValue? PocoInterface;

	public override EDelayRemoveType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDelayRemoveType.DelayRemoveAfterSkillFinish;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDelayRemoveAfterSkillFinish_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDelayRemoveAfterSkillFinish 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDelayRemoveAfterSkillFinish_SetValue());
	}

	public static IDelayRemoveAfterSkillFinish Create(Aki.TDConfigMgr.Action.Fb.IDelayRemoveAfterSkillFinish? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDelayRemoveAfterSkillFinish
		{
			FbInstance = instance
		};
	}

	public static IDelayRemoveAfterSkillFinish CreateFromSetValue(IDelayRemoveAfterSkillFinish_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDelayRemoveAfterSkillFinish
		{
			PocoInterface = value
		};
	}

	public new IDelayRemoveAfterSkillFinish_SetValue ToSetValue()
	{
		return new IDelayRemoveAfterSkillFinish_SetValue
		{
			Type = Type
		};
	}
}
