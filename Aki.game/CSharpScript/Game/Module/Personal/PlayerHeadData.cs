using Aki.Config;

namespace CSharpScript.Game.Module.Personal;

public class PlayerHeadData
{
	public readonly int Id;

	public readonly PlayerHeadRe Config;

	private bool LockInternal = true;

	private readonly RoleSkinData? RoleSkinData;

	public bool Lock
	{
		get
		{
			return LockInternal;
		}
		set
		{
			LockInternal = value;
		}
	}

	public PlayerHeadData(PlayerHeadRe config)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Id = config.Id;
		Config = config;
		if (config.RoleSkinId > 0)
		{
			RoleSkinData = RoleSkinModel.Instance.GetRoleSkinData(config.RoleSkinId);
		}
	}

	public string GetName()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (RoleSkinData != null)
		{
			RoleSkin roleSkinConfig = RoleSkinData.GetRoleSkinConfig();
			return roleSkinConfig.Name;
		}
		PlayerHeadRe config = Config;
		return config.Name;
	}

	public string GetRoleHeadIconLarge()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (RoleSkinData != null)
		{
			RoleSkin roleSkinConfig = RoleSkinData.GetRoleSkinConfig();
			return roleSkinConfig.RoleHeadIconLarge;
		}
		PlayerHeadRe config = Config;
		return config.RoleHeadIconLarge;
	}

	public string GetRoleHeadIcon()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (RoleSkinData != null)
		{
			RoleSkin roleSkinConfig = RoleSkinData.GetRoleSkinConfig();
			return roleSkinConfig.RoleHeadIcon;
		}
		PlayerHeadRe config = Config;
		return config.RoleHeadIcon;
	}

	public string GetRoleCardHeadIcon()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (RoleSkinData != null)
		{
			RoleSkin roleSkinConfig = RoleSkinData.GetRoleSkinConfig();
			return roleSkinConfig.Card;
		}
		PlayerHeadRe config = Config;
		return config.Card;
	}

	public string GetRoleHeadIconCircle()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (RoleSkinData != null)
		{
			RoleSkin roleSkinConfig = RoleSkinData.GetRoleSkinConfig();
			return roleSkinConfig.RoleHeadIconCircle;
		}
		PlayerHeadRe config = Config;
		return config.RoleHeadIconCircle;
	}
}
