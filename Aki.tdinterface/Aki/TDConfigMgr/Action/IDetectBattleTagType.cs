using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDetectBattleTagType
{
	protected Aki.TDConfigMgr.Action.Fb.IDetectBattleTagType? FbInstance;

	protected IDetectBattleTagType_SetValue? PocoInterface;

	public virtual EDetectBattleTagType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDetectBattleTagType.MonsterOnTheGround;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDetectBattleTagType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDetectBattleTagType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDetectBattleTagType_SetValue());
	}

	public static IDetectBattleTagType Create(Aki.TDConfigMgr.Action.Fb.IDetectBattleTagType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDetectBattleTagType
		{
			FbInstance = instance
		};
	}

	public static IDetectBattleTagType CreateFromSetValue(IDetectBattleTagType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDetectBattleTagType
		{
			PocoInterface = value
		};
	}

	public IDetectBattleTagType_SetValue ToSetValue()
	{
		return new IDetectBattleTagType_SetValue
		{
			Type = Type
		};
	}
}
