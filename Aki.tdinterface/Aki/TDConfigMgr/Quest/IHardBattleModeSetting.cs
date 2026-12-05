using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IHardBattleModeSetting
{
	protected Aki.TDConfigMgr.Quest.Fb.IHardBattleModeSetting? FbInstance;

	protected IHardBattleModeSetting_SetValue? PocoInterface;

	public virtual bool? CanOpenHardBattleMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CanOpenHardBattleMode;
			}
			return PocoInterface?.CanOpenHardBattleMode;
		}
		set
		{
			GetOrCreatePoco().CanOpenHardBattleMode = value;
		}
	}

	private IHardBattleModeSetting_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHardBattleModeSetting 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHardBattleModeSetting_SetValue());
	}

	public static IHardBattleModeSetting Create(Aki.TDConfigMgr.Quest.Fb.IHardBattleModeSetting? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHardBattleModeSetting
		{
			FbInstance = instance
		};
	}

	public static IHardBattleModeSetting CreateFromSetValue(IHardBattleModeSetting_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHardBattleModeSetting
		{
			PocoInterface = value
		};
	}

	public IHardBattleModeSetting_SetValue ToSetValue()
	{
		return new IHardBattleModeSetting_SetValue
		{
			CanOpenHardBattleMode = CanOpenHardBattleMode
		};
	}
}
