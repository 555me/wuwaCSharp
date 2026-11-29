using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleDev;

public class RoleDevDefine : IStaticVariableResetter
{
	public static Dictionary<ERoleDevTabType, ERoleDevMainPage>? tabTypeToMainPageMap;

	public static Dictionary<EItemMaterialType, ERoleDevSubPageButton>? roleTabMaterialTypeToSubPageButtonMap;

	public static Dictionary<EItemMaterialType, ERoleDevSubPageButton>? weaponTabMaterialTypeToSubPageButtonMap;

	public static Dictionary<EItemMaterialType, ERoleDevSubPageButton>? skillTabMaterialTypeToSubPageButtonMap;

	static RoleDevDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void ResetStaticDefaultValue()
	{
		tabTypeToMainPageMap = null;
		roleTabMaterialTypeToSubPageButtonMap = null;
		weaponTabMaterialTypeToSubPageButtonMap = null;
		skillTabMaterialTypeToSubPageButtonMap = null;
	}

	public static void CreateStaticDefaultValue()
	{
		tabTypeToMainPageMap = new Dictionary<ERoleDevTabType, ERoleDevMainPage>
		{
			{
				ERoleDevTabType.Role,
				ERoleDevMainPage.Role
			},
			{
				ERoleDevTabType.Weapon,
				ERoleDevMainPage.Weapon
			},
			{
				ERoleDevTabType.Phantom,
				ERoleDevMainPage.Phantom
			},
			{
				ERoleDevTabType.Skill,
				ERoleDevMainPage.Skill
			}
		};
		roleTabMaterialTypeToSubPageButtonMap = new Dictionary<EItemMaterialType, ERoleDevSubPageButton>
		{
			{
				EItemMaterialType.RoleExp,
				ERoleDevSubPageButton.RoleExpMaterialGo
			},
			{
				EItemMaterialType.RoleBreak,
				ERoleDevSubPageButton.RoleBreakthroughMaterialGo
			},
			{
				EItemMaterialType.Map,
				ERoleDevSubPageButton.RoleMapMaterialGo
			},
			{
				EItemMaterialType.Drop,
				ERoleDevSubPageButton.RoleDropMaterialGo
			}
		};
		weaponTabMaterialTypeToSubPageButtonMap = new Dictionary<EItemMaterialType, ERoleDevSubPageButton>
		{
			{
				EItemMaterialType.WeaponExp,
				ERoleDevSubPageButton.WeaponExpMaterialGo
			},
			{
				EItemMaterialType.WeaponSkill,
				ERoleDevSubPageButton.WeaponSkillMaterialGo
			},
			{
				EItemMaterialType.Drop,
				ERoleDevSubPageButton.WeaponDropMaterialGo
			}
		};
		skillTabMaterialTypeToSubPageButtonMap = new Dictionary<EItemMaterialType, ERoleDevSubPageButton>
		{
			{
				EItemMaterialType.WeaponSkill,
				ERoleDevSubPageButton.SkillWeaponMaterialGo
			},
			{
				EItemMaterialType.Weekly,
				ERoleDevSubPageButton.SkillWeeklyMaterialGo
			},
			{
				EItemMaterialType.Drop,
				ERoleDevSubPageButton.SkillDropMaterialGo
			}
		};
	}
}
