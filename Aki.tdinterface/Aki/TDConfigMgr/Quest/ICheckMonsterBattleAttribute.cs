using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckMonsterBattleAttribute : ITargetBattleAttribute
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckMonsterBattleAttribute? FbInstance;

	protected new ICheckMonsterBattleAttribute_SetValue? PocoInterface;

	private IHealthAttributeToTarget _OptionCache;

	private bool _OptionInited;

	public override ETargetBattleAttribute Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetBattleAttribute.Player;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IHealthAttributeToTarget Option
	{
		get
		{
			if (_OptionInited)
			{
				return _OptionCache;
			}
			_OptionInited = true;
			if (FbInstance != null)
			{
				_OptionCache = IHealthAttributeToTarget.Create(FbInstance.Option);
			}
			else
			{
				_OptionCache = PocoInterface?.Option;
			}
			return _OptionCache;
		}
		set
		{
			GetOrCreatePoco().Option = value;
			_OptionInited = false;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private ICheckMonsterBattleAttribute_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckMonsterBattleAttribute 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckMonsterBattleAttribute_SetValue());
	}

	public static ICheckMonsterBattleAttribute Create(Aki.TDConfigMgr.Quest.Fb.ICheckMonsterBattleAttribute? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckMonsterBattleAttribute
		{
			FbInstance = instance
		};
	}

	public static ICheckMonsterBattleAttribute CreateFromSetValue(ICheckMonsterBattleAttribute_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckMonsterBattleAttribute
		{
			PocoInterface = value
		};
	}

	public new ICheckMonsterBattleAttribute_SetValue ToSetValue()
	{
		return new ICheckMonsterBattleAttribute_SetValue
		{
			Type = Type,
			Option = Option,
			EntityIds = EntityIds
		};
	}
}
