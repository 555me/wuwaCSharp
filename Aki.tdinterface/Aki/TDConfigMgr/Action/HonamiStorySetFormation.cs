using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HonamiStorySetFormation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HonamiStorySetFormation? FbInstance;

	protected HonamiStorySetFormation_SetValue? PocoInterface;

	private List<IHonamiStoryRoleSetting>? _RoleSettingCache;

	private bool _RoleSettingInited;

	private List<IHonamiStoryWeaponEquipSetting>? _WeaponSettingCache;

	private bool _WeaponSettingInited;

	private List<IHonamiStoryPluginEquipSetting>? _PluginSettingCache;

	private bool _PluginSettingInited;

	public virtual int ActivityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActivityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ActivityId;
		}
		set
		{
			GetOrCreatePoco().ActivityId = value;
		}
	}

	public virtual List<IHonamiStoryRoleSetting>? RoleSetting
	{
		get
		{
			if (_RoleSettingInited)
			{
				return _RoleSettingCache;
			}
			_RoleSettingInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IHonamiStoryRoleSetting> roleSetting = FbInstance.RoleSetting;
				if (roleSetting != null)
				{
					_RoleSettingCache = new List<IHonamiStoryRoleSetting>(roleSetting.Count);
					for (int i = 0; i < roleSetting.Count; i++)
					{
						_RoleSettingCache.Add(IHonamiStoryRoleSetting.Create(roleSetting[i]));
					}
				}
			}
			else
			{
				_RoleSettingCache = PocoInterface?.RoleSetting;
			}
			return _RoleSettingCache;
		}
		set
		{
			GetOrCreatePoco().RoleSetting = value;
			_RoleSettingInited = false;
		}
	}

	public virtual List<IHonamiStoryWeaponEquipSetting>? WeaponSetting
	{
		get
		{
			if (_WeaponSettingInited)
			{
				return _WeaponSettingCache;
			}
			_WeaponSettingInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IHonamiStoryWeaponEquipSetting> weaponSetting = FbInstance.WeaponSetting;
				if (weaponSetting != null)
				{
					_WeaponSettingCache = new List<IHonamiStoryWeaponEquipSetting>(weaponSetting.Count);
					for (int i = 0; i < weaponSetting.Count; i++)
					{
						_WeaponSettingCache.Add(IHonamiStoryWeaponEquipSetting.Create(weaponSetting[i]));
					}
				}
			}
			else
			{
				_WeaponSettingCache = PocoInterface?.WeaponSetting;
			}
			return _WeaponSettingCache;
		}
		set
		{
			GetOrCreatePoco().WeaponSetting = value;
			_WeaponSettingInited = false;
		}
	}

	public virtual List<IHonamiStoryPluginEquipSetting>? PluginSetting
	{
		get
		{
			if (_PluginSettingInited)
			{
				return _PluginSettingCache;
			}
			_PluginSettingInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IHonamiStoryPluginEquipSetting> pluginSetting = FbInstance.PluginSetting;
				if (pluginSetting != null)
				{
					_PluginSettingCache = new List<IHonamiStoryPluginEquipSetting>(pluginSetting.Count);
					for (int i = 0; i < pluginSetting.Count; i++)
					{
						_PluginSettingCache.Add(IHonamiStoryPluginEquipSetting.Create(pluginSetting[i]));
					}
				}
			}
			else
			{
				_PluginSettingCache = PocoInterface?.PluginSetting;
			}
			return _PluginSettingCache;
		}
		set
		{
			GetOrCreatePoco().PluginSetting = value;
			_PluginSettingInited = false;
		}
	}

	private HonamiStorySetFormation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HonamiStorySetFormation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HonamiStorySetFormation_SetValue());
	}

	public static HonamiStorySetFormation Create(Aki.TDConfigMgr.Action.Fb.HonamiStorySetFormation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HonamiStorySetFormation
		{
			FbInstance = instance
		};
	}

	public static HonamiStorySetFormation CreateFromSetValue(HonamiStorySetFormation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HonamiStorySetFormation
		{
			PocoInterface = value
		};
	}

	public HonamiStorySetFormation_SetValue ToSetValue()
	{
		return new HonamiStorySetFormation_SetValue
		{
			ActivityId = ActivityId,
			RoleSetting = RoleSetting,
			WeaponSetting = WeaponSetting,
			PluginSetting = PluginSetting
		};
	}
}
