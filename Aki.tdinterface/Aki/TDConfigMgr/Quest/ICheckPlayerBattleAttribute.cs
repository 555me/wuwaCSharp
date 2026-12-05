using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ICheckPlayerBattleAttribute : ITargetBattleAttribute
{
	protected new Aki.TDConfigMgr.Quest.Fb.ICheckPlayerBattleAttribute? FbInstance;

	protected new ICheckPlayerBattleAttribute_SetValue? PocoInterface;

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

	private ICheckPlayerBattleAttribute_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckPlayerBattleAttribute 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckPlayerBattleAttribute_SetValue());
	}

	public static ICheckPlayerBattleAttribute Create(Aki.TDConfigMgr.Quest.Fb.ICheckPlayerBattleAttribute? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckPlayerBattleAttribute
		{
			FbInstance = instance
		};
	}

	public static ICheckPlayerBattleAttribute CreateFromSetValue(ICheckPlayerBattleAttribute_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckPlayerBattleAttribute
		{
			PocoInterface = value
		};
	}

	public new ICheckPlayerBattleAttribute_SetValue ToSetValue()
	{
		return new ICheckPlayerBattleAttribute_SetValue
		{
			Type = Type,
			Option = Option
		};
	}
}
