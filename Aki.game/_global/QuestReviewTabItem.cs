using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class QuestReviewTabItem : GridProxyAbstract<QuestReviewTabData>
{
	private class ETabComponentDefine
	{
		public const int ToggleSelf = 0;

		public const int TextDesc = 1;

		public const int Spine = 2;

		public const int SpriteLine = 3;

		public const int ItemRedDot = 4;
	}

	private QuestReviewTabData? Data;

	private LevelSequencePlayer? SeqPlayer;

	private bool HasStartSeqPlayed;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(USpineSkeletonAnimationComponent));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTabClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
		SeqPlayer.BindSequenceCloseEvent(OnSeqEnd);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Add<int>(EEventName.OnOpenQuestReviewDetail, RefreshRedDot);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.OnOpenQuestReviewDetail, (Delegate)new _003C_003Ef__AnonymousDelegate2<int>(RefreshRedDot));
	}

	public override void Refresh(QuestReviewTabData data, bool isSelected, int gridIndex)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Clear();
		Data = data;
		RefreshRedDot();
		if (Data.IsFirstTimeShow)
		{
			SeqPlayer.PlayLevelSequenceByName("Unlock");
			Data.IsFirstTimeShow = false;
			HasStartSeqPlayed = true;
		}
		else if (!HasStartSeqPlayed)
		{
			SeqPlayer.PlayLevelSequenceByName(data.IsSelected ? "Start" : "UnStart");
			HasStartSeqPlayed = true;
			GetExtendToggle(0).SetToggleState((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
		else
		{
			GetExtendToggle(0).SetToggleState((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameId);
		((UUIItem)GetSprite(3)).SetUIActive(gridIndex < 2);
	}

	public override void Clear()
	{
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		extendToggle.SetToggleStateForce((EToggleState)0, false, false, false);
		FToggleAnimationPlayInfo val = extendToggle.StateSwitchAnimations.Get((EToggleStateSwitch)1);
		if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
		{
			FSoftObjectPath levelSequence = val.Animation.LevelSequence;
			AActor owner = ((UActorComponent)extendToggle).GetOwner();
			((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).SequenceJumpToEnd(ref levelSequence);
		}
	}

	private void OnTabClick(EToggleState toggleState)
	{
		QuestReviewController.Instance.TriggerViewRefresh(Data.Id);
	}

	private void OnSeqEnd(string name)
	{
		if (name == "Unlock")
		{
			QuestReviewTabData? data = Data;
			if (data != null && data.IsSelected)
			{
				GetExtendToggle(0).SetToggleStateForce((EToggleState)1, false, true, false);
			}
		}
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "idle")
		{
			USpineSkeletonAnimationComponent? spine = GetSpine(2);
			if (spine != null)
			{
				spine.SetAnimation(0, param, true);
			}
		}
	}

	private void RefreshRedDot(int i = 0)
	{
		bool uIActive = QuestReviewModel.Instance.TabHasRedDot(Data?.Id ?? 0);
		GetItem(4).SetUIActive(uIActive);
	}
}
