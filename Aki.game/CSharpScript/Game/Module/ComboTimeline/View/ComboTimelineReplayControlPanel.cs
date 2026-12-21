using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public abstract class ComboTimelineReplayControlPanel : UiPanelBase
{
	protected enum EComponentDefine
	{
		FastForwardTips,
		ShortcutLayout,
		ShortcutTemplate,
		TitlePanel,
		TitleIcon,
		TitleText,
		TipsText,
		TipsIcon
	}

	private LevelSequencePlayer? PanelSequence;

	private UUIInturnAnimController? ListAnimation;

	private bool ReplayVisible;

	private bool? IsFastForward;

	protected static string GetActionName(int index)
	{
		return ComboTimelineDefine.playbackActionNames[index];
	}

	protected static string GetActionTextId(string actionName)
	{
		return actionName switch
		{
			"开启和停止倍速" => "TeachAutoShow_Button_FastForward", 
			"重新播放" => "TeachAutoShow_Button_Replay", 
			"演示播放和暂停" => "TeachAutoShow_Button_3", 
			"演示跳过" => "TeachAutoShow_Button_4", 
			_ => string.Empty, 
		};
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		PanelSequence = new LevelSequencePlayer(GetRootItem());
		UActorComponent componentByClass = ((UActorComponent)GetItem(1)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		ListAnimation = (UUIInturnAnimController?)(object)((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		((UActorComponent)ListAnimation).SetTickableWhenPaused(true);
		SetFastForward(isFastForward: false);
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.BattleHud, RefreshVisibility);
		RefreshVisibility();
	}

	public virtual void SetFastForward(bool isFastForward)
	{
		if (IsFastForward != isFastForward)
		{
			IsFastForward = isFastForward;
			PanelSequence.StopCurrentSequence(needEvent: false, toLastFrame: true);
			LevelSequencePlayer? panelSequence = PanelSequence;
			string sequenceName = (isFastForward ? "Speed" : "Normal");
			bool bJumpToLastFrame = !ReplayVisible;
			panelSequence.PlayLevelSequenceByName(sequenceName, blockClick: false, null, bJumpToLastFrame);
		}
	}

	private void RefreshVisibility()
	{
		SetUiActive(ReplayVisible && ComboTimelineReplayController.IsBattleHudVisible);
	}

	public void SetReplayVisible(bool visible)
	{
		if (ReplayVisible == visible)
		{
			RefreshVisibility();
			return;
		}
		ReplayVisible = visible;
		PanelSequence.StopCurrentSequence(needEvent: false, toLastFrame: true);
		ListAnimation.Stop();
		RefreshVisibility();
		if (visible)
		{
			PanelSequence.PlayLevelSequenceByName("Start");
			ListAnimation.Play("", -1, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		BattleUiModel.Instance.ChildViewData?.RemoveCallback(EBattleUiChild.BattleHud, RefreshVisibility);
		UUIInturnAnimController? listAnimation = ListAnimation;
		if (listAnimation != null)
		{
			listAnimation.Stop();
		}
		ListAnimation = null;
		PanelSequence?.Clear();
		PanelSequence = null;
	}
}
