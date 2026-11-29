using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.Components;

public class KurotatoWeaponSmallItemGrid : LoopScrollSmallItemGrid<IKurotatoSmallItemGridData>
{
	private enum EKurotatoGridChildComp
	{
		ComposeNiagara = 11
	}

	protected new IKurotatoSmallItemGridData? Data;

	private Action<IKurotatoSmallItemGridData, EToggleState, int>? OnSelectedCallback;

	private readonly bool NeedComposeFx;

	public KurotatoWeaponSmallItemGrid(bool needComposeFx = false)
	{
		NeedComposeFx = needComposeFx;
	}

	protected override void OnRegisterComponent()
	{
		base.OnRegisterComponent();
		if (NeedComposeFx)
		{
			int num = ComponentRegisterInfos.FindIndex(((int, Type) info) => info.Item1 == 11);
			if (num >= 0)
			{
				ComponentRegisterInfos[num] = (11, typeof(UUINiagara));
			}
			else
			{
				ComponentRegisterInfos.Add((11, typeof(UUINiagara)));
			}
		}
	}

	protected override void OnStart()
	{
		GetItemGridExtendToggle().bLockStateOnSelect = true;
	}

	protected override void OnRefresh(IKurotatoSmallItemGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GridIndex = gridIndex;
		Refresh(data);
	}

	public void Refresh(IKurotatoSmallItemGridData data)
	{
		Data = data;
		UUINiagara? uiNiagara = GetUiNiagara(11);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
		if (data.Id == 0)
		{
			PropSmallItemGrid parameters = new PropSmallItemGrid
			{
				Data = data,
				IsQualityHidden = true
			};
			Apply(parameters);
			return;
		}
		if (data.Type == EKurotatoCardType.Weapon)
		{
			RefreshWeapon(data);
		}
		else
		{
			RefreshItem(data);
		}
		if (data.PlayComposeFx == true)
		{
			PlayComposeFx();
		}
	}

	private void RefreshWeapon(IKurotatoSmallItemGridData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int id = data.Id;
		Nullable weaponConfigByWeaponId = KurotatoConfig.Instance.GetWeaponConfigByWeaponId(id);
		if (weaponConfigByWeaponId.HasValue)
		{
			KurotatoConfig instance = KurotatoConfig.Instance;
			KurotatoWeapon value = weaponConfigByWeaponId.Value;
			if (instance.GetQualityByQuality(value.Quality).HasValue)
			{
				KurotatoSmallItemGrid kurotatoSmallItemGrid = new KurotatoSmallItemGrid
				{
					Id = id,
					Data = data
				};
				value = weaponConfigByWeaponId.Value;
				kurotatoSmallItemGrid.QualityId = value.Quality;
				value = weaponConfigByWeaponId.Value;
				kurotatoSmallItemGrid.BottomTextId = value.Name;
				kurotatoSmallItemGrid.CardType = EKurotatoCardType.Weapon;
				kurotatoSmallItemGrid.IsReceivedVisible = data.IsReceived;
				KurotatoSmallItemGrid parameters = kurotatoSmallItemGrid;
				Apply(parameters);
				SetBottomTextVisible(bVisible: false);
				SetArrowVisible(data.ShowArrow == true);
			}
		}
	}

	private void RefreshItem(IKurotatoSmallItemGridData data)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int id = data.Id;
		Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(id);
		if (itemConfigByItemId.HasValue)
		{
			KurotatoConfig instance = KurotatoConfig.Instance;
			KurotatoItem value = itemConfigByItemId.Value;
			if (instance.GetQualityByQuality(value.Quality).HasValue)
			{
				KurotatoSmallItemGrid kurotatoSmallItemGrid = new KurotatoSmallItemGrid
				{
					Id = id,
					Data = data
				};
				value = itemConfigByItemId.Value;
				kurotatoSmallItemGrid.QualityId = value.Quality;
				value = itemConfigByItemId.Value;
				kurotatoSmallItemGrid.BottomTextId = value.Name;
				kurotatoSmallItemGrid.CardType = EKurotatoCardType.Item;
				kurotatoSmallItemGrid.IsReceivedVisible = data.IsReceived;
				kurotatoSmallItemGrid.RightTopValue = ((data.IsShowCount == true) ? ("x" + data.Count) : null);
				KurotatoSmallItemGrid parameters = kurotatoSmallItemGrid;
				Apply(parameters);
				SetBottomTextVisible(bVisible: false);
			}
		}
	}

	public void BindCallback(Action<IKurotatoSmallItemGridData, EToggleState, int> onSelectedCallback)
	{
		OnSelectedCallback = onSelectedCallback;
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (OnSelectedCallback != null)
		{
			OnSelectedCallback(Data, state, GridIndex);
		}
	}

	private void PlayComposeFx()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null || Data.Type != EKurotatoCardType.Weapon)
		{
			return;
		}
		Nullable weaponConfigByWeaponId = KurotatoConfig.Instance.GetWeaponConfigByWeaponId(Data.Id);
		if (!weaponConfigByWeaponId.HasValue)
		{
			return;
		}
		KurotatoConfig instance = KurotatoConfig.Instance;
		KurotatoWeapon value = weaponConfigByWeaponId.Value;
		Nullable qualityByQuality = instance.GetQualityByQuality(value.Quality);
		if (qualityByQuality.HasValue)
		{
			UUINiagara uiNiagara = GetUiNiagara(11);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(false);
				KurotatoQuality value2 = qualityByQuality.Value;
				FColor color = FColor.FromHex(value2.ItemGridNiagaraColor);
				((UUIItem)uiNiagara).SetColor(color);
				((UUIItem)uiNiagara).SetUIActive(true);
			}
		}
	}
}
