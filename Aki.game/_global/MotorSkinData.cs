using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Skin;

public class MotorSkinData
{
	public readonly int ItemId;

	private readonly Nullable MotorSkinShow;

	public MotorSkinData(int itemId)
	{
		ItemId = itemId;
		MotorSkinShow = SkinConfig.Instance.GetMotorSkinShowConfig(ItemId);
	}

	public string GetName()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable motorSkinShow = ref MotorSkinShow;
		object obj;
		if (!motorSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MotorSkinShow valueOrDefault = motorSkinShow.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public int GetItemId()
	{
		return ItemId;
	}

	public int GetQualityA()
	{
		return 1;
	}

	public int GetQualityB()
	{
		return 1;
	}

	public Nullable GetMotorSkinShow()
	{
		return MotorSkinShow;
	}

	public string GetPreviewTextureInPayShop()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable motorSkinShow = ref MotorSkinShow;
		object obj;
		if (!motorSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MotorSkinShow valueOrDefault = motorSkinShow.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public bool GetHasNewFlag()
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.RoleSkinRedDot, GetItemId());
	}
}
