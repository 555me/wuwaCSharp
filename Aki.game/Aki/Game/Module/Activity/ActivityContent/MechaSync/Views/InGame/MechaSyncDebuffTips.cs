using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views.InGame;

public class MechaSyncDebuffTips : UiPanelBase
{
	private enum EChildType
	{
		TextContent
	}

	[StaticVariableRuleIgnore]
	private static readonly int DebuffCheckTag = GameplayTagDefine.EGameplayTagId["系统.活动.机甲战斗活动.不可获取同步率"];

	private PlayerTagComponent? TagComp;

	private ITagTask? DebuffTagTask;

	private int CurrentLevel = -1;

	protected MechaSyncInGameData? Data;

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "MechaSync_DebuffTips3");
		int playerId = CreatureModel.Instance.GetPlayerId();
		WorldEntity playerEntity = FormationDataController.Instance.GetPlayerEntity(playerId);
		TagComp = ((playerEntity != null) ? ((Entity)playerEntity).CheckGetComponent<PlayerTagComponent>() : null);
		DebuffTagTask = TagComp?.ListenForTagAddOrRemove(DebuffCheckTag, OnDebuffTagChanged);
		OnDebuffTagChanged(DebuffCheckTag, TagComp?.HasTag(DebuffCheckTag) ?? false);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	private void OnDebuffTagChanged(int tagId, bool tagExist)
	{
		SetIsInDebuff(tagExist);
	}

	private void Clear()
	{
		DebuffTagTask?.EndTask();
		DebuffTagTask = null;
		TagComp = null;
	}

	protected override void OnBeforeDestroy()
	{
		Clear();
	}

	public void SetData(MechaSyncInGameData data)
	{
		Data = data;
	}

	public void SetIsInDebuff(bool isInDebuff)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected I4, but got Unknown
		if (isInDebuff)
		{
			EInputControllerMainType inputControllerMainType = Info.Instance.InputControllerMainType;
			switch (inputControllerMainType - 1)
			{
			case 0:
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "MechaSync_DebuffTips");
				break;
			case 1:
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "MechaSync_DebuffTips2");
				break;
			case 2:
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "MechaSync_DebuffTips3");
				break;
			}
		}
		SetActive(isInDebuff && CurrentLevel != 4);
	}

	public void SetSyncLevel(int level)
	{
		CurrentLevel = level;
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}
}
