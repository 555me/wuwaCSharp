using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleIconItem : UiPanelBase
{
	private enum ERoleIconDefine
	{
		RoleIcon,
		SpriteSelect,
		SpriteHover,
		SpriteNormal
	}

	private int QualityId;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
	}

	public void Refresh(RoleDataBase roleInstance)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = roleInstance.GetRoleConfig();
		QualityId = roleConfig.QualityId;
		roleConfig = roleInstance.GetRoleConfig();
		SetRoleIconByRoleIdOrSkinId(roleConfig.RoleHeadIconBig, GetTexture(0), roleInstance.GetRoleId(), roleInstance.GetRoleSkinId(), null, EUiViewName.RoleRootView);
		RefreshQualitySprite(QualityId);
		PlaySequenceByQualityId(QualityId);
	}

	private void PlaySequenceByQualityId(int qualityId)
	{
		switch (qualityId)
		{
		case 4:
			SequencePlayer.PlaySequencePurely("Purple".ToString());
			break;
		case 5:
			SequencePlayer.PlaySequencePurely("Yellow".ToString());
			break;
		}
	}

	public void PlaySelectSequence()
	{
		switch (QualityId)
		{
		case 4:
			SequencePlayer.PlaySequencePurely("PurpleSelect".ToString());
			break;
		case 5:
			SequencePlayer.PlaySequencePurely("YellowSelect".ToString());
			break;
		}
	}

	public void StopSelectSequence()
	{
		SequencePlayer.StopSequenceByKey("PurpleSelect".ToString(), needEvent: false, toLastFrame: true);
		SequencePlayer.StopSequenceByKey("YellowSelect".ToString(), needEvent: false, toLastFrame: true);
	}

	private void RefreshQualitySprite(int qualityId)
	{
		UUISprite sprite = GetSprite(1);
		UUISprite sprite2 = GetSprite(2);
		UUISprite sprite3 = GetSprite(3);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_RoleIconBgUnCheckedUnHoverNew{qualityId}");
		SetSpriteByPath(resourcePath, sprite3, setSize: false);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath($"SP_RoleIconBgUnCheckedHoverNew{qualityId}");
		SetSpriteByPath(resourcePath2, sprite2, setSize: false);
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath($"SP_RoleIconBgCheckedNew{qualityId}");
		SetSpriteByPath(resourcePath3, sprite, setSize: false);
	}
}
