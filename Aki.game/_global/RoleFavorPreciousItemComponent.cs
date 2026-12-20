using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class RoleFavorPreciousItemComponent : RoleFavorViewComponentBase
{
	private Nullable FavorGoods;

	private UUITexture? Icon;

	private UUIItem? LockItem;

	private UUIItem? InActiveBgItem;

	private UUIItem? ActiveBgItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUINiagara)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnBeforeDestroy()
	{
		FavorGoods = null;
		Icon = null;
		LockItem = null;
		InActiveBgItem = null;
		ActiveBgItem = null;
	}

	protected override void OnSetData(RoleFavorContentDataBase contentData)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (contentData.FavorContentType != EFavorContentType.PreciousItem)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)79, "不支持的好感度类型", new ReadOnlySpan<(string, object)>(("favorTabType", (object)contentData.FavorContentType)));
		}
		else
		{
			FavorGoods = ((RoleFavorPreciousItemContentData)contentData).ConfigData;
		}
	}

	protected override void OnRefreshView()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (FavorGoods.HasValue)
		{
			Icon = GetTexture(0);
			LockItem = GetItem(2);
			InActiveBgItem = GetItem(3);
			ActiveBgItem = GetItem(4);
			FavorGoods value = FavorGoods.Value;
			SetTextureByPath(value.Pic, Icon);
		}
	}

	public void SetLockState(bool isLock)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (Icon != null)
		{
			if (isLock)
			{
				((UUIItem)Icon).SetColor(FColor.FromHex("8F8F8FFF"));
			}
			else
			{
				((UUIItem)Icon).SetColor(FColor.FromHex("FFFFFFFF"));
			}
			((UUIItem)Icon).SetUIActive(!isLock);
			UUIItem? lockItem = LockItem;
			if (lockItem != null)
			{
				lockItem.SetUIActive(false);
			}
			UUIItem? inActiveBgItem = InActiveBgItem;
			if (inActiveBgItem != null)
			{
				inActiveBgItem.SetUIActive(false);
			}
			UUIItem? activeBgItem = ActiveBgItem;
			if (activeBgItem != null)
			{
				activeBgItem.SetUIActive(false);
			}
		}
	}
}
