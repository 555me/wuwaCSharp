using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerGuideView : UiViewBase
{
	private enum EChildType
	{
		SpriteIcon,
		TxtTitle,
		BtnBack,
		ItemMid,
		ItemBottom,
		LayoutPages,
		UiItemPagesDot,
		BtnArrowL,
		BtnArrowR,
		ItemTutorialsTips,
		UiItemLayerBg,
		UiItemLayerUi,
		PageParent,
		BtnBg,
		DescItem
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	public TowerGuideView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickedCloseButton));
		BtnBindInfo = list2;
	}

	private void OnClickedCloseButton()
	{
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		GetItem(14).SetUIActive(false);
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		new TowerGuidePanel().CreateThenShowByActorAsync(((UActorComponent)GetItem(3)).GetOwner());
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "TowerGuideTitle");
		LevelSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		LevelSequencePlayer?.PlayLevelSequenceByName("StartAtOnce");
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnAfterDestroy()
	{
		EventSystem.Instance.Emit(EEventName.OnTowerGuideClose);
	}
}
