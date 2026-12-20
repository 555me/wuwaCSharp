using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Skin;

public class MechaSkinData
{
	public readonly int ItemId;

	private readonly Nullable MechaSkinShow;

	public MechaSkinData(int itemId)
	{
		ItemId = itemId;
		MechaSkinShow = SkinConfig.Instance.GetMechaSkinShowConfig(ItemId);
	}

	public string GetTitleName()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable mechaSkinShow = ref MechaSkinShow;
		object obj;
		if (!mechaSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaSkinShow valueOrDefault = mechaSkinShow.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetSubTitle()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable mechaSkinShow = ref MechaSkinShow;
		object obj;
		if (!mechaSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaSkinShow valueOrDefault = mechaSkinShow.GetValueOrDefault();
			obj = valueOrDefault.TypeDescription;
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

	public Nullable GetMechaSkinShow()
	{
		return MechaSkinShow;
	}

	public string GetPreviewTextureIcon()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable mechaSkinShow = ref MechaSkinShow;
		object obj;
		if (!mechaSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaSkinShow valueOrDefault = mechaSkinShow.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetPreviewTextureTab()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable mechaSkinShow = ref MechaSkinShow;
		object obj;
		if (!mechaSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaSkinShow valueOrDefault = mechaSkinShow.GetValueOrDefault();
			obj = valueOrDefault.MechaIcon;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetPreviewTextureDetail()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable mechaSkinShow = ref MechaSkinShow;
		object obj;
		if (!mechaSkinShow.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaSkinShow valueOrDefault = mechaSkinShow.GetValueOrDefault();
			obj = valueOrDefault.MechaDetailIcon;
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

	public int GetGiftType()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ref readonly Nullable mechaSkinShow = ref MechaSkinShow;
		if (!mechaSkinShow.HasValue)
		{
			return 1;
		}
		MechaSkinShow valueOrDefault = mechaSkinShow.GetValueOrDefault();
		return valueOrDefault.QualityId;
	}
}
