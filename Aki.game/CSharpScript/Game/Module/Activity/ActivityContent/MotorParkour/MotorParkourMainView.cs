using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourMainView : UiTickViewBase
{
	private class EComponents
	{
		public const int TextureBg = 0;

		public const int ItemCaption = 1;

		public const int ScrollLayoutLevel = 2;

		public const int ItemLevel = 3;

		public const int BtnReward = 4;

		public const int TextRewardProgress = 5;

		public const int TextRewardTime = 6;

		public const int TextRaceTrackTitle = 7;

		public const int TextureRaceTrack = 8;

		public const int TextRankTitle = 9;

		public const int LayoutRank = 10;

		public const int ItemRank = 11;

		public const int TextBestRecordTime = 12;

		public const int BtnGoto = 13;

		public const int ItemBestRecordPanel = 14;

		public const int ItemRewardRedDot = 15;

		public const int TextureCharacterBg = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorParkourMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorParkourMainView motorParkourMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					MotorParkourController.Instance.IsNeedShowMotorParkourMainView = false;
					motorParkourMainView.ActivityData = motorParkourMainView.OpenParam as MotorParkourActivityData;
					motorParkourMainView.LevelScrollLayout = new GenericScrollViewNew<MotorParkourLevelItem, MotorParkourLevelData>(motorParkourMainView.GetScrollViewWithScrollbar(2), motorParkourMainView.CreateLevelItem, null, isRefreshAsync: true);
					motorParkourMainView.RankLayout = new GenericLayout<MotorParkourRankItem, MotorParkourRankData>((UUILayoutBase)(object)motorParkourMainView.GetVerticalLayout(10), motorParkourMainView.CreateRankItem);
					List<UniTask> list = new List<UniTask>();
					UUIItem item = motorParkourMainView.GetItem(1);
					motorParkourMainView.CaptionItem = new PopupCaptionItem();
					motorParkourMainView.CaptionItem.SetCloseCallBack(motorParkourMainView.OnCloseBtnClick);
					list.Add(motorParkourMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					List<MotorParkourLevelData> levelDataList = motorParkourMainView.ActivityData.GetLevelDataList();
					list.Add(motorParkourMainView.LevelScrollLayout.RefreshByDataAsync(levelDataList, playGridAnim: true));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				motorParkourMainView.CurLevelData = motorParkourMainView.ActivityData.GetSelectedLevelData();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private MotorParkourActivityData? ActivityData;

	private MotorParkourLevelData CurLevelData;

	private GenericScrollViewNew<MotorParkourLevelItem, MotorParkourLevelData> LevelScrollLayout;

	private GenericLayout<MotorParkourRankItem, MotorParkourRankData> RankLayout;

	private PopupCaptionItem? CaptionItem;

	public MotorParkourMainView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnRewardBtnClick));
		num++;
		span2[num] = (13, new Action(OnGotoBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		LevelScrollLayout.RefreshByData(ActivityData.GetLevelDataList(), () =>
		{
			RefreshView(CurLevelData);
			LevelScrollLayout.LateScrollTo(LevelScrollLayout.GetItemByKey(CurLevelData.Id));
		}, playGridAnim: true);
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female;
		string resourceId = (flag ? "T_LevelSelectBgFemale" : "T_LevelSelectBgMale");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(0));
		string resourceId2 = (flag ? "T_RoleFemale" : "T_RoleMale");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath(resourceId2);
		SetTextureByPath(resourcePath2, GetTexture(16));
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "MotorParkour_RewardProgress_1", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			ActivityData.GetFinishedTaskNum(),
			ActivityData.GetAllTaskNum()
		}));
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(ActivityData.RewardHasRedDot());
		}
	}

	private void RefreshView(MotorParkourLevelData levelData)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		CurLevelData = levelData;
		int? num = LevelScrollLayout.GetScrollItemByKey(levelData.Id)?.GridIndex;
		if (num.HasValue)
		{
			LevelScrollLayout.SelectGridProxy(num.Value);
		}
		else
		{
			LevelScrollLayout.SelectGridProxy();
		}
		UUITexture texture = GetTexture(8);
		SetTextureByPath(levelData.RaceTrackTexture, texture);
		if (texture != null)
		{
			FRotator val = new FRotator(0f, (float)levelData.RouteTextureRotation, 0f);
			((UUIItem)texture).SetUIRelativeRotation(ref val);
		}
		RankLayout.RefreshByData(levelData.HistoryRankList, null, playGridAnim: true);
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(levelData.BestRecordTime != 0);
		}
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5((double)levelData.BestRecordTime * TimeUtil.Instance.Millisecond);
		UUIText? text = GetText(12);
		if (text != null)
		{
			text.SetText(remainTimeDataFormat, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), levelData.RouteName);
	}

	protected override void OnTick(float delta)
	{
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		string remainTimeText = ActivityModel.Instance.GetRemainTimeText(ActivityData.EndShowTime, localTextNew);
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(remainTimeText, true);
		}
	}

	private void OnToggleCallback(MotorParkourLevelData levelData)
	{
		if (!levelData.IsUnLock)
		{
			if (!levelData.IsReachUnlockTime())
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("GuideTips_96101_Content", (string)null);
				string remainTimeText = ActivityModel.Instance.GetRemainTimeText(levelData.UnlockTime, localTextNew);
				ScrollingTipsController.Instance.ShowTipsByText(remainTimeText);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorParkour_GuideText_1");
			}
		}
		else
		{
			RefreshView(levelData);
			PlaySequence("Switch");
		}
	}

	private MotorParkourLevelItem CreateLevelItem()
	{
		return new MotorParkourLevelItem
		{
			OnToggleCallback = OnToggleCallback
		};
	}

	private MotorParkourRankItem CreateRankItem()
	{
		return new MotorParkourRankItem();
	}

	private void OnRewardBtnClick()
	{
		MotorParkourLevelData selectedLevelDataInRewardView = ActivityData.GetSelectedLevelDataInRewardView();
		MotorParkourRewardView.IMotorParkourRewardViewData param = new MotorParkourRewardView.MotorParkourRewardViewData
		{
			ActivityData = ActivityData,
			SelectLevelData = selectedLevelDataInRewardView
		};
		UiManager.Instance.OpenView(EUiViewName.MotorParkourRewardView, param);
	}

	private void OnGotoBtnClick()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("ErrorCode_600064_Text");
		}
		else
		{
			MotorParkourController.Instance.EnterMotorParkourDungeonDirectly(CurLevelData.Id);
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
