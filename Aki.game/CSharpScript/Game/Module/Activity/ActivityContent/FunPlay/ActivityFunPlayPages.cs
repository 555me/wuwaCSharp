using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

internal class ActivityFunPlayPages : UiPanelBase
{
	private class EPageComponent
	{
		public const int Draggable = 0;

		public const int TextureContent = 1;

		public const int TextureItem = 2;

		public const int BtnLeft = 3;

		public const int BtnRight = 4;

		public const int RoleNone = 5;

		public const int Role = 6;

		public const int RoleHeadIcon = 7;

		public const int RoleName = 8;

		public const int RoleComment = 9;

		public const int TimeTxt = 10;

		public const int PageDotRoot = 11;

		public const int PhotoTexture = 12;

		public const int QuestionMark = 13;

		public const int PnlRed = 14;

		public const int PnlGreen = 15;
	}

	private GenericLayout<ActivityFunPlayPage, FunPlaySharpComment> PageDotLayout;

	private int CurrentCommentIndex;

	private int CurrentCommentId;

	private UiBehaviorLevelSequence ParentUiViewSequence;

	protected override void OnRegisterComponent()
	{
		int num = 16;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(MoveToLeft));
		num++;
		span2[num] = (4, new Action(MoveToRight));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitPageDot();
	}

	private void InitPageDot()
	{
		PageDotLayout = new GenericLayout<ActivityFunPlayPage, FunPlaySharpComment>((UUILayoutBase)(object)GetHorizontalLayout(11), CreatePageDot);
	}

	private ActivityFunPlayPage CreatePageDot()
	{
		return new ActivityFunPlayPage();
	}

	private void MoveToLeft()
	{
		if (CurrentCommentIndex - 1 >= 0)
		{
			CurrentCommentIndex--;
			PlaySwitchAnimation();
			OnSelectedComment(CurrentCommentIndex);
			PageDotLayout?.SelectGridProxy(CurrentCommentIndex, fireEvent: true);
		}
	}

	private void MoveToRight()
	{
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData != null)
		{
			List<FunPlaySharpComment> sharpComments = currentChallengeData.GetSharpComments();
			if (CurrentCommentIndex + 1 <= sharpComments.Count - 1)
			{
				CurrentCommentIndex++;
				PlaySwitchAnimation();
				OnSelectedComment(CurrentCommentIndex);
				PageDotLayout?.SelectGridProxy(CurrentCommentIndex, fireEvent: true);
			}
		}
	}

	public void Refresh(bool reset)
	{
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData == null)
		{
			return;
		}
		bool flag = currentChallengeData.GetSharpComments().Count <= 0;
		GetItem(1).SetUIActive(!flag);
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		((UUIItem)GetText(10)).SetUIActive(!flag);
		GetItem(13).SetUIActive(flag);
		RefreshVarStatePanel(null);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(9), EFunPlayTextKey.NoComment.ToString());
			return;
		}
		List<FunPlaySharpComment> sharpComments = currentChallengeData.GetSharpComments();
		CurrentCommentIndex = ((!reset) ? sharpComments.FindIndex((FunPlaySharpComment item) => item.CommentId == CurrentCommentId) : 0);
		if (CurrentCommentIndex == -1)
		{
			CurrentCommentIndex = 0;
		}
		OnSelectedComment(CurrentCommentIndex);
		RefreshPageDotLayout(sharpComments);
	}

	public void RefreshPageDotLayout(List<FunPlaySharpComment> list)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetHorizontalLayout(11)).RootUIComp.Get().SetUIActive(list.Count > 1);
		if (list.Count > 1)
		{
			PageDotLayout?.RefreshByData(list, () =>
			{
				PageDotLayout?.SelectGridProxy(CurrentCommentIndex, fireEvent: true);
			});
		}
	}

	private void OnSelectedComment(int index)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData != null)
		{
			List<FunPlaySharpComment> sharpComments = currentChallengeData.GetSharpComments();
			RefreshArrowBtn(index, sharpComments.Count);
			FunPlaySharpComment value = sharpComments[index];
			CurrentCommentId = value.CommentId;
			SetTextureByPath(value.RoleHeadPath, GetTexture(7));
			LguiUtil.Instance.SetLocalTextNew(GetText(8), value.RoleName);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), value.Comment);
			var (num, num2) = currentChallengeData.GetFinishMonthAndDay();
			LguiUtil.Instance.SetLocalTextNew(GetText(10), value.TimeTxt, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
			SetTextureByPath(value.PhotoPath, GetTexture(12));
			RefreshVarStatePanel(value);
		}
	}

	private void RefreshVarStatePanel(Nullable data)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int? num;
		if (!data.HasValue)
		{
			num = null;
		}
		else
		{
			FunPlaySharpComment valueOrDefault = data.GetValueOrDefault();
			num = valueOrDefault.VarState;
		}
		int? num2 = num;
		bool uIActive = num2 == 1;
		bool uIActive2 = num2.HasValue && num2 >= 2;
		GetItem(14).SetUIActive(uIActive2);
		GetItem(15).SetUIActive(uIActive);
	}

	private void RefreshArrowBtn(int index, int length)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(index > 0);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(index < length - 1);
	}

	public void SetParentSequence(UiBehaviorLevelSequence sequence)
	{
		ParentUiViewSequence = sequence;
	}

	private void PlaySwitchAnimation()
	{
		if (ParentUiViewSequence != null && ParentUiViewSequence.HasSequenceNameInPlaying("Switch1"))
		{
			ParentUiViewSequence.StopSequenceByKey("Switch1", needEvent: false, toLastFrame: true);
		}
		ParentUiViewSequence?.PlaySequence("Switch1");
	}
}
