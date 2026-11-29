using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FightPhotoConditionItem : GridProxyAbstract<FightPhotoConditionData>
{
	private enum EComponents
	{
		SpriteFinish,
		TextDescription,
		TextureFinishBg
	}

	private EFightPhotoConditionType ConditionType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Add(EEventName.OnChangeFightPhotoOption, (Action)OnChangeFightPhotoOption);
	}

	public override void Refresh(FightPhotoConditionData data, bool isSelected, int gridIndex)
	{
		ConditionType = data.ConditionType;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.Text);
		RefreshConditionStatus();
	}

	public void RefreshConditionStatus()
	{
		FightPhotoModel instance = FightPhotoModel.Instance;
		TakePicturesWithTimeScaleChildQuestNode currentBtNode = PhotographController.Instance.CurrentBtNode;
		bool flag = false;
		flag = ((ConditionType != EFightPhotoConditionType.CameraCondition) ? (instance.CheckRoleInCamera(currentBtNode?.PhotographCondition) && instance.CheckPhotographCondition(currentBtNode?.PhotographCondition)) : instance.CheckCameraCondition(currentBtNode?.CameraCondition));
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		UUITexture? texture = GetTexture(2);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeFightPhotoOption, (Action)OnChangeFightPhotoOption);
	}

	private void OnChangeFightPhotoOption()
	{
		RefreshConditionStatus();
	}
}
