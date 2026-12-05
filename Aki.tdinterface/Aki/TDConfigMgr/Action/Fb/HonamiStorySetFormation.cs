using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HonamiStorySetFormation : ActionParams
{
	private IHonamiStorySetFormation Instance;

	private List<IHonamiStoryRoleSetting>? _RoleSettingCache;

	private bool _RoleSettingInited;

	private List<IHonamiStoryWeaponEquipSetting>? _WeaponSettingCache;

	private bool _WeaponSettingInited;

	private List<IHonamiStoryPluginEquipSetting>? _PluginSettingCache;

	private bool _PluginSettingInited;

	public virtual int ActivityId => Instance.ActivityId;

	public virtual List<IHonamiStoryRoleSetting>? RoleSetting
	{
		get
		{
			if (_RoleSettingInited)
			{
				return _RoleSettingCache;
			}
			_RoleSettingInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int roleSettingLength = Instance.RoleSettingLength;
			_RoleSettingCache = new List<IHonamiStoryRoleSetting>(roleSettingLength);
			for (int i = 0; i < roleSettingLength; i++)
			{
				_RoleSettingCache.Add(IHonamiStoryRoleSetting.Create(Instance.RoleSetting(i)));
			}
			return _RoleSettingCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int weaponSettingLength = Instance.WeaponSettingLength;
			_WeaponSettingCache = new List<IHonamiStoryWeaponEquipSetting>(weaponSettingLength);
			for (int i = 0; i < weaponSettingLength; i++)
			{
				_WeaponSettingCache.Add(IHonamiStoryWeaponEquipSetting.Create(Instance.WeaponSetting(i)));
			}
			return _WeaponSettingCache;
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
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int pluginSettingLength = Instance.PluginSettingLength;
			_PluginSettingCache = new List<IHonamiStoryPluginEquipSetting>(pluginSettingLength);
			for (int i = 0; i < pluginSettingLength; i++)
			{
				_PluginSettingCache.Add(IHonamiStoryPluginEquipSetting.Create(Instance.PluginSetting(i)));
			}
			return _PluginSettingCache;
		}
	}

	public static HonamiStorySetFormation Create(IHonamiStorySetFormation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HonamiStorySetFormation
		{
			Instance = instance.Value
		};
	}
}
