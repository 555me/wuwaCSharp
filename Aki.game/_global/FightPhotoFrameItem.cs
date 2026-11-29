using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoFrameItem : GridProxyAbstract<FightPhotoFrameStyle>
{
	private enum EFrameItemComponents
	{
		TogRoot,
		TexPreview,
		TextName,
		SpriteRecommend
	}

	private FightPhotoFrameStyle Data;

	public Action<FightPhotoFrameStyle> OnToggleClick = (FightPhotoFrameStyle data) =>
	{
	};

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(FightPhotoFrameStyle data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetTextureByPath(data.Picture, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.Name);
		ICameraConditionRecommend cameraConditionRecommend = FightPhotoModel.Instance.GetCameraConditionRecommend();
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(cameraConditionRecommend.FrameIds.Contains(data.Id));
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)1, false, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		}
	}

	public override object GetKey(FightPhotoFrameStyle data, int displayIndex)
	{
		return data.Id;
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClick(Data);
	}
}
