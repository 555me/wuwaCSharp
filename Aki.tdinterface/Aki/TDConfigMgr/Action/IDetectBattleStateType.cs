using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDetectBattleStateType
{
	protected Aki.TDConfigMgr.Action.Fb.IDetectBattleStateType? FbInstance;

	protected IDetectBattleStateType_SetValue? PocoInterface;

	public virtual EDetectBattleConditionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDetectBattleConditionType.DetectBattleTag;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDetectBattleStateType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDetectBattleStateType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDetectBattleStateType_SetValue());
	}

	public static IDetectBattleStateType Create(Aki.TDConfigMgr.Action.Fb.IDetectBattleStateType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDetectBattleStateType
		{
			FbInstance = instance
		};
	}

	public static IDetectBattleStateType CreateFromSetValue(IDetectBattleStateType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDetectBattleStateType
		{
			PocoInterface = value
		};
	}

	public IDetectBattleStateType_SetValue ToSetValue()
	{
		return new IDetectBattleStateType_SetValue
		{
			Type = Type
		};
	}
}
