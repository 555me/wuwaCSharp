using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PersonalRoleSmallItemGrid : GridProxyAbstract<PlayerHeadData>
{
	private PlayerHeadData PlayerHeadData;

	private Action<PlayerHeadData>? ToggleClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIExtendToggle)),
			(2, typeof(UUIInteractionGroup)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action<EToggleState>(OnSelectToggleClick)) };
	}

	public override void Refresh(PlayerHeadData playerHeadData, bool isSelected, int gridIndex)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		PlayerHeadData = playerHeadData;
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		UUITexture roleTexture = GetTexture(0);
		((UUIItem)roleTexture).SetUIActive(false);
		SetTextureShowUntilLoaded(playerHeadData.GetRoleCardHeadIcon(), roleTexture, (bool _) =>
		{
			((UUIItem)roleTexture).SetUIActive(true);
		});
		((UUIBatchGeometryRenderable)GetTexture(0)).SetIsGray(playerHeadData.Lock);
		GetItem(3).SetUIActive(playerHeadData.Id == numberPropById);
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
	}

	public void RefreshEquipHeadIconItem()
	{
		int? numberPropById = PlayerInfoModel.Instance.GetNumberPropById(EPlayerInfoNumber.HeadPhoto);
		GetItem(3).SetUIActive(PlayerHeadData.Id == numberPropById);
	}

	private void OnSelectToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && ToggleClickCallBack != null)
		{
			ToggleClickCallBack(PlayerHeadData);
		}
	}

	public void BindToggleClickCallBack(Action<PlayerHeadData> toggleClickClickBack)
	{
		ToggleClickCallBack = toggleClickClickBack;
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(1).SetToggleState((EToggleState)0, false, false, false);
	}
}
