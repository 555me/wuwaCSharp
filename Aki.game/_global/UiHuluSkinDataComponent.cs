using System;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Utils;

public class UiHuluSkinDataComponent : UiModelComponentBase
{
	private int ModelIdInternal;

	private int SkinIdInternal;

	public int ModelId => ModelIdInternal;

	public int TransformId
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (SkinIdInternal != 0)
			{
				CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(SkinIdInternal);
				return calabashSkinConfig.TransformId;
			}
			return ModelIdInternal;
		}
	}

	public string EffectPath
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			if (SkinIdInternal != 0)
			{
				CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(SkinIdInternal);
				return calabashSkinConfig.SwitchEffect;
			}
			return EffectUtil.GetEffectPath("CalabashSwitchEffect");
		}
	}

	public void RefreshCurrentSkinData(int roleId)
	{
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			SetSkinId(roleId, CalabashSkinModel.Instance.GetCurrentEquipSkinId());
		}
		else
		{
			SetSkinId(roleId, 0);
		}
	}

	public void SetSkinId(int roleId, int skinId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SkinIdInternal = skinId;
		if (SkinIdInternal != 0)
		{
			CalabashSkin calabashSkinConfig = SkinConfig.Instance.GetCalabashSkinConfig(SkinIdInternal);
			ModelIdInternal = calabashSkinConfig.ModelId;
		}
		else
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			RoleInfo value = roleConfig.Value;
			ModelIdInternal = CharacterUtils.GetHuluModelId(value.PartyId);
		}
	}
}
