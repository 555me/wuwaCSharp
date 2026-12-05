using System;
using Aki.Config;

public class SurvivorsRogueCardDataFactory
{
	public static SurvivorsRogueItemCard? CreateGeneralItem(int itemId)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsItem = SurvivorsRogueConfig.Instance.GetSurvivorsItem(itemId);
		if (!survivorsItem.HasValue)
		{
			Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 无法创建对应卡片数据类,无道具配置", new ReadOnlySpan<(string, object)>(("Id", (object)itemId)));
			return null;
		}
		SurvivorsRogueItemCard survivorsRogueItemCard = new SurvivorsRogueItemCard
		{
			Type = ESurvivorsRogueItemType.Normal,
			Id = itemId,
			Index = 0
		};
		SurvivorsItem value = survivorsItem.Value;
		survivorsRogueItemCard.QualityId = value.Quality;
		value = survivorsItem.Value;
		survivorsRogueItemCard.TitleId = value.Name;
		value = survivorsItem.Value;
		survivorsRogueItemCard.DescId = value.Desc ?? "";
		return survivorsRogueItemCard;
	}

	public static SurvivorsRogueCharacterCard? CreateGeneralCharacter(int roleId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(roleId);
		if (!survivorsRole.HasValue)
		{
			Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 无法创建对应卡片数据类,无角色配置", new ReadOnlySpan<(string, object)>(("Id", (object)roleId)));
			return null;
		}
		RoleModel instance = RoleModel.Instance;
		SurvivorsRole value = survivorsRole.Value;
		RoleDataBase roleDataById = instance.GetRoleDataById(value.TrialRoleId);
		if (roleDataById == null)
		{
			Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 无法创建对应卡片数据类,无试用角色数据", new ReadOnlySpan<(string, object)>(("Id", (object)roleId)));
			return null;
		}
		Nullable survivorsRoleDefaultEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsRoleDefaultEvolve(roleId);
		if (!survivorsRoleDefaultEvolve.HasValue)
		{
			Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 无法创建对应卡片数据类,查找不到角色默认进化id", new ReadOnlySpan<(string, object)>(("Id", (object)roleId)));
			return null;
		}
		SurvivorsRogueCharacterCard survivorsRogueCharacterCard = new SurvivorsRogueCharacterCard
		{
			Type = ESurvivorsRogueItemType.Character,
			Id = roleId,
			Index = 0
		};
		SurvivorsRoleEvolve value2 = survivorsRoleDefaultEvolve.Value;
		survivorsRogueCharacterCard.QualityId = value2.Quality;
		survivorsRogueCharacterCard.TitleText = roleDataById.GetName();
		value2 = survivorsRoleDefaultEvolve.Value;
		survivorsRogueCharacterCard.DescId = value2.Describe ?? "";
		return survivorsRogueCharacterCard;
	}

	public static SurvivorsRogueWeaponCard? CreateGeneralWeapon(int weaponId)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsWeapon = SurvivorsRogueConfig.Instance.GetSurvivorsWeapon(weaponId);
		if (!survivorsWeapon.HasValue)
		{
			Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 无法创建对应卡片数据类,无武器配置", new ReadOnlySpan<(string, object)>(("Id", (object)weaponId)));
			return null;
		}
		Nullable survivorsWeaponDefaultEvolve = SurvivorsRogueConfig.Instance.GetSurvivorsWeaponDefaultEvolve(weaponId);
		if (!survivorsWeaponDefaultEvolve.HasValue)
		{
			Log.Instance.Error((ELogModule)290, (ELogAuthor)38, "[SurvivorsRogue] 无法创建对应卡片数据类,查找不到武器默认进化id", new ReadOnlySpan<(string, object)>(("Id", (object)weaponId)));
			return null;
		}
		SurvivorsRogueWeaponCard survivorsRogueWeaponCard = new SurvivorsRogueWeaponCard
		{
			Type = ESurvivorsRogueItemType.Weapon,
			Id = weaponId,
			Index = 0
		};
		SurvivorsWeaponEvolve value = survivorsWeaponDefaultEvolve.Value;
		survivorsRogueWeaponCard.QualityId = value.Quality;
		SurvivorsWeapon value2 = survivorsWeapon.Value;
		survivorsRogueWeaponCard.TitleId = value2.Name;
		value = survivorsWeaponDefaultEvolve.Value;
		survivorsRogueWeaponCard.DescId = value.Describe ?? "";
		return survivorsRogueWeaponCard;
	}
}
