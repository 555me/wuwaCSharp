using System;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Kurotato.Data;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Components;

public class KurotatoWeaponMediumItemGrid : LoopScrollMediumItemGrid<IKurotatoMediumItemGridData>
{
	public new IKurotatoMediumItemGridData? Data;

	public new int GridIndex;

	public bool IsShowItemCount = true;

	public bool IsShowLock;

	public bool IsShowNew;

	private Action<EToggleState>? OnSelectedCallback;

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
	}

	protected override void OnRefresh(IKurotatoMediumItemGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		Refresh(data, isSelected);
	}

	public void Refresh(IKurotatoMediumItemGridData data, bool? isSelected = null)
	{
		Data = data;
		if (data.Type == EKurotatoCardType.Weapon)
		{
			RefreshWeapon(data);
		}
		else if (data.Type == EKurotatoCardType.Item)
		{
			RefreshItem(data);
		}
		else
		{
			Apply(new OnlyEmptyItemGrid());
		}
		if (isSelected.HasValue)
		{
			SetSelected(isSelected.Value, bForce: true);
		}
	}

	private void RefreshWeapon(IKurotatoMediumItemGridData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int id = data.Id;
		Nullable weaponConfigByWeaponId = KurotatoConfig.Instance.GetWeaponConfigByWeaponId(id);
		if (weaponConfigByWeaponId.HasValue)
		{
			KurotatoConfig instance = KurotatoConfig.Instance;
			KurotatoWeapon value = weaponConfigByWeaponId.Value;
			if (instance.GetQualityByQuality(value.Quality).HasValue)
			{
				CSharpScript.Game.Module.Kurotato.Data.KurotatoWeaponData kurotatoWeaponData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoWeaponData(id);
				KurotatoMediumItemGrid kurotatoMediumItemGrid = new KurotatoMediumItemGrid
				{
					Id = id,
					Data = data
				};
				value = weaponConfigByWeaponId.Value;
				kurotatoMediumItemGrid.QualityId = value.Quality;
				value = weaponConfigByWeaponId.Value;
				kurotatoMediumItemGrid.BottomTextId = value.Name;
				kurotatoMediumItemGrid.CardType = EKurotatoCardType.Weapon;
				kurotatoMediumItemGrid.IsNewVisible = IsShowNew && kurotatoWeaponData.HasRedDot;
				kurotatoMediumItemGrid.IsDisable = IsShowLock && !kurotatoWeaponData.IsUnLock;
				KurotatoMediumItemGrid parameters = kurotatoMediumItemGrid;
				Apply(parameters);
			}
		}
	}

	private void RefreshItem(IKurotatoMediumItemGridData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		int id = data.Id;
		Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(id);
		if (itemConfigByItemId.HasValue)
		{
			KurotatoConfig instance = KurotatoConfig.Instance;
			KurotatoItem value = itemConfigByItemId.Value;
			if (instance.GetQualityByQuality(value.Quality).HasValue)
			{
				CSharpScript.Game.Module.Kurotato.Data.KurotatoItemData kurotatoItemData = KurotatoActivityController.Instance.GetActivityData().GetKurotatoItemData(id);
				KurotatoMediumItemGrid kurotatoMediumItemGrid = new KurotatoMediumItemGrid
				{
					Id = id,
					Data = data
				};
				value = itemConfigByItemId.Value;
				kurotatoMediumItemGrid.QualityId = value.Quality;
				value = itemConfigByItemId.Value;
				kurotatoMediumItemGrid.BottomTextId = value.Name;
				kurotatoMediumItemGrid.CardType = EKurotatoCardType.Item;
				kurotatoMediumItemGrid.IsNewVisible = IsShowNew && kurotatoItemData.HasRedDot;
				kurotatoMediumItemGrid.IsDisable = IsShowLock && !kurotatoItemData.IsUnLock;
				kurotatoMediumItemGrid.RightTopValue = (IsShowItemCount ? $"x{data.Count}" : null);
				KurotatoMediumItemGrid parameters = kurotatoMediumItemGrid;
				Apply(parameters);
			}
		}
	}

	public void BindCallback(Action<EToggleState> onSelectedCallback)
	{
		OnSelectedCallback = onSelectedCallback;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (OnSelectedCallback != null)
		{
			OnSelectedCallback(state);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
		KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
		if (Data.Type == EKurotatoCardType.Weapon)
		{
			activityData.GetKurotatoWeaponData(Data.Id).ReadRedDot();
		}
		else
		{
			activityData.GetKurotatoItemData(Data.Id).ReadRedDot();
		}
		SetNewVisible(false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	public override object GetKey(IKurotatoMediumItemGridData data, int gridIndex)
	{
		return data.Id;
	}
}
