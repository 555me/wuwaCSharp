using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDetectBattleTag : IDetectBattleStateType
{
	protected new Aki.TDConfigMgr.Action.Fb.IDetectBattleTag? FbInstance;

	protected new IDetectBattleTag_SetValue? PocoInterface;

	private IDetectBattleMonsterOnGround _TagOptionCache;

	private bool _TagOptionInited;

	public override EDetectBattleConditionType Type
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

	public virtual IDetectBattleMonsterOnGround TagOption
	{
		get
		{
			if (_TagOptionInited)
			{
				return _TagOptionCache;
			}
			_TagOptionInited = true;
			if (FbInstance != null)
			{
				_TagOptionCache = IDetectBattleMonsterOnGround.Create(FbInstance.TagOption);
			}
			else
			{
				_TagOptionCache = PocoInterface?.TagOption;
			}
			return _TagOptionCache;
		}
		set
		{
			GetOrCreatePoco().TagOption = value;
			_TagOptionInited = false;
		}
	}

	public virtual float MaxWaitTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxWaitTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxWaitTime;
		}
		set
		{
			GetOrCreatePoco().MaxWaitTime = value;
		}
	}

	private IDetectBattleTag_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDetectBattleTag 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDetectBattleTag_SetValue());
	}

	public static IDetectBattleTag Create(Aki.TDConfigMgr.Action.Fb.IDetectBattleTag? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDetectBattleTag
		{
			FbInstance = instance
		};
	}

	public static IDetectBattleTag CreateFromSetValue(IDetectBattleTag_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDetectBattleTag
		{
			PocoInterface = value
		};
	}

	public new IDetectBattleTag_SetValue ToSetValue()
	{
		return new IDetectBattleTag_SetValue
		{
			Type = Type,
			EntityId = EntityId,
			TagOption = TagOption,
			MaxWaitTime = MaxWaitTime
		};
	}
}
