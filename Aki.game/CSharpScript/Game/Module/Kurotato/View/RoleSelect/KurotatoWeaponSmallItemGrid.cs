using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.RoleSelect;

public class KurotatoWeaponSmallItemGrid : LoopScrollSmallItemGrid<int>
{
	private int ItemId;

	private Action<int>? ToggleClickCallback;

	protected override void OnRefresh(int id, bool isSelected, int gridIndex)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if (id == 0)
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = id,
				IsQualityHidden = true
			};
			SetUseFixedAsync(bUseFixedAsync: true);
			Apply(parameters);
			return;
		}
		ItemId = id;
		Nullable weaponConfigByWeaponId = KurotatoConfig.Instance.GetWeaponConfigByWeaponId(ItemId);
		if (weaponConfigByWeaponId.HasValue)
		{
			KurotatoConfig instance = KurotatoConfig.Instance;
			KurotatoWeapon value = weaponConfigByWeaponId.Value;
			if (instance.GetQualityByQuality(value.Quality).HasValue)
			{
				KurotatoSmallItemGrid kurotatoSmallItemGrid = new KurotatoSmallItemGrid
				{
					Id = ItemId,
					Data = id
				};
				value = weaponConfigByWeaponId.Value;
				kurotatoSmallItemGrid.QualityId = value.Quality;
				kurotatoSmallItemGrid.CardType = EKurotatoCardType.Weapon;
				KurotatoSmallItemGrid parameters2 = kurotatoSmallItemGrid;
				SetUseFixedAsync(bUseFixedAsync: true);
				Apply(parameters2);
			}
		}
	}

	public void SetToggleClickCallback(Action<int> callback)
	{
		ToggleClickCallback = callback;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		SetSelected(bSelected: false);
		if (ItemId != 0 && (int)state == 1)
		{
			ToggleClickCallback?.Invoke(ItemId);
		}
	}
}
