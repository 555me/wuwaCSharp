using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballLevelInfoPanel : UiPanelBase
{
	private enum EComponent
	{
		TxtTitle,
		TxtDesc,
		TxtSpecialExplan,
		BgScoreProgress,
		TxtScore,
		SprBar1,
		SprBar2,
		ScoreRewardItem1,
		ScoreRewardItem2,
		ScoreRewardItem3,
		FirstRewardScorll,
		FirstRewardItem,
		BtnEnemyDetail,
		BtnConfirm,
		StarLayout,
		StarItem,
		BgFirstReward,
		BgLockTips,
		TxtRewardClearTitleName,
		TxtRewardClearDoing,
		TexRewardClearFinish,
		ItemScrollView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballLevelInfoPanel _003C_003E4__this;

		private PinballLevelInfoScoreItem _003CfirstScoreRewardItem_003E5__2;

		private PinballLevelInfoScoreItem _003CsecondScoreRewardItem_003E5__3;

		private PinballLevelInfoScoreItem _003CthirdScoreRewardItem_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballLevelInfoPanel CS_0024_003C_003E8__locals15 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CfirstScoreRewardItem_003E5__2 = new PinballLevelInfoScoreItem();
					_003CsecondScoreRewardItem_003E5__3 = new PinballLevelInfoScoreItem();
					_003CthirdScoreRewardItem_003E5__4 = new PinballLevelInfoScoreItem();
					CS_0024_003C_003E8__locals15.ConfirmBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals15.LockTipsItem = new FunctionalPanelConditionActivate();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						_003CfirstScoreRewardItem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(7)).GetOwner()),
						_003CsecondScoreRewardItem_003E5__3.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(8)).GetOwner()),
						_003CthirdScoreRewardItem_003E5__4.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(9)).GetOwner()),
						CS_0024_003C_003E8__locals15.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetButton(13)).GetOwner()),
						CS_0024_003C_003E8__locals15.LockTipsItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals15.GetItem(17)).GetOwner())
					});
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
				CS_0024_003C_003E8__locals15.ScoreRewardItems.Add(_003CfirstScoreRewardItem_003E5__2);
				CS_0024_003C_003E8__locals15.ScoreRewardItems.Add(_003CsecondScoreRewardItem_003E5__3);
				CS_0024_003C_003E8__locals15.ScoreRewardItems.Add(_003CthirdScoreRewardItem_003E5__4);
				CS_0024_003C_003E8__locals15.ConfirmBtnItem.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals15.OnBtnConfirmClick();
				});
				CS_0024_003C_003E8__locals15.ConfirmBtnItem.SetRedDotVisible(bVisible: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfirstScoreRewardItem_003E5__2 = null;
				_003CsecondScoreRewardItem_003E5__3 = null;
				_003CthirdScoreRewardItem_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfirstScoreRewardItem_003E5__2 = null;
			_003CsecondScoreRewardItem_003E5__3 = null;
			_003CthirdScoreRewardItem_003E5__4 = null;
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

	private IPinballLevelInfoData? Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? FirstRewardScroll;

	private GenericLayout<PinballLevelInfoStarItem, IPinballLevelStarData>? StarLayout;

	private readonly List<PinballLevelInfoScoreItem> ScoreRewardItems = new List<PinballLevelInfoScoreItem>();

	private ButtonItem? ConfirmBtnItem;

	private FunctionalPanelConditionActivate? LockTipsItem;

	protected override void OnRegisterComponent()
	{
		int num = 22;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnBtnEnemyDetailClick));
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

	protected override void OnStart()
	{
		FirstRewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(10), InitGridItem);
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(14);
		Func<PinballLevelInfoStarItem> gridProxyCreateFunction = InitStarItem;
		AActor owner = ((UActorComponent)GetItem(15)).GetOwner();
		StarLayout = new GenericLayout<PinballLevelInfoStarItem, IPinballLevelStarData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	private PinballLevelInfoStarItem InitStarItem()
	{
		return new PinballLevelInfoStarItem();
	}

	private CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnShowRewardReceivedCallBack
		};
	}

	private void RefreshScoreInfo(int curScore, int scoreLevelRewardLength, Func<int, int> getScoreLevel, Func<int, int> getScoreLevelDropId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "Pinball_Level_Score", new _003C_003Ez__ReadOnlySingleElementList<object>(curScore));
		UUISprite[] array = new UUISprite[2]
		{
			GetSprite(5),
			GetSprite(6)
		};
		for (int i = 0; i < scoreLevelRewardLength; i++)
		{
			int num = getScoreLevel(i);
			int configDropId = getScoreLevelDropId(i);
			PinballLevelScoreData data = new PinballLevelScoreData
			{
				CurScore = curScore,
				ConfigScore = num,
				ConfigDropId = configDropId
			};
			ScoreRewardItems[i].Refresh(data);
			if (i != 0)
			{
				int num2 = getScoreLevel(i - 1);
				int num3 = num - num2;
				float fillAmount = Math.Min(1f, Math.Max(0f, (float)(curScore - num2) / (float)num3));
				array[i - 1].SetFillAmount(fillAmount);
			}
		}
	}

	private void RefreshStarInfo(int[] passedConditionIds, int starCondLength, Func<int, int> getStarCond)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		List<IPinballLevelStarData> list = new List<IPinballLevelStarData>();
		for (int i = 0; i < starCondLength; i++)
		{
			int num = getStarCond(i);
			Nullable pinballLevelTargetConfigById = PinballConfig.Instance.GetPinballLevelTargetConfigById(num);
			PinballLevelStarData pinballLevelStarData = new PinballLevelStarData
			{
				ConditionId = num,
				Passed = (Array.IndexOf(passedConditionIds, num) >= 0)
			};
			PinballLevelTarget value = pinballLevelTargetConfigById.Value;
			pinballLevelStarData.ConfigConditionDesc = value.CondDesc;
			value = pinballLevelTargetConfigById.Value;
			pinballLevelStarData.ConfigTargetValue = value.NeedNum;
			PinballLevelStarData item = pinballLevelStarData;
			list.Add(item);
		}
		StarLayout.RefreshByData(list);
	}

	private void RefreshFirstRewardInfo(int rewardDropId)
	{
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(rewardDropId);
		FirstRewardScroll.RefreshByData(dropPackagePreviewItemList);
	}

	public void Refresh(IPinballLevelInfoData data)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable levelConfig = PinballConfig.Instance.GetPinballLevelConfigById(data.LevelId);
		if (!levelConfig.HasValue)
		{
			return;
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		PinballLevelConfig value = levelConfig.Value;
		instance.SetLocalTextNew(text, value.Name);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(1);
		value = levelConfig.Value;
		instance2.SetLocalTextNew(text2, value.Desc);
		UUIText text3 = GetText(2);
		TWeakObjectPtr<UUIItem> rootUIComp = ((ULGUIBehaviour)GetVerticalLayout(14)).RootUIComp;
		UUIItem? item = GetItem(16);
		UUIItem item2 = GetItem(3);
		UUIButtonComponent button = GetButton(13);
		UUIText text4 = GetText(18);
		UUIText text5 = GetText(19);
		UUITexture texture = GetTexture(20);
		((UUIItem)text3).SetUIActive(data.ShowDesc == true);
		if (data.ShowDesc == true)
		{
			value = levelConfig.Value;
			if (!StringUtils.IsBlank(value.ScoreDesc))
			{
				LguiUtil instance3 = LguiUtil.Instance;
				value = levelConfig.Value;
				instance3.SetLocalTextNew(text3, value.ScoreDesc);
			}
		}
		rootUIComp.Get().SetUIActive(data.ShowStar == true);
		if (data.ShowStar == true && data.LevelStarConditionIds != null)
		{
			int[]? levelStarConditionIds = data.LevelStarConditionIds;
			value = levelConfig.Value;
			RefreshStarInfo(levelStarConditionIds, value.StarCondLength, (int i) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				PinballLevelConfig value2 = levelConfig.Value;
				return value2.StarCond(i);
			});
		}
		item.SetUIActive(data.ShowReward == true);
		if (data.ShowReward == true)
		{
			int? rewardDropId = data.RewardDropId;
			int num;
			if (!rewardDropId.HasValue)
			{
				value = levelConfig.Value;
				num = value.FirstClearDropId;
			}
			else
			{
				num = rewardDropId.GetValueOrDefault();
			}
			int rewardDropId2 = num;
			RefreshFirstRewardInfo(rewardDropId2);
		}
		item2.SetUIActive(data.ShowScore == true);
		if (data.ShowScore == true)
		{
			int valueOrDefault = Data.LevelScore.GetValueOrDefault();
			value = levelConfig.Value;
			RefreshScoreInfo(valueOrDefault, value.ScoreLevelRewardLength, (int i) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				PinballLevelConfig value2 = levelConfig.Value;
				DicIntInt value3 = value2.ScoreLevelReward(i).Value;
				return value3.Key;
			}, (int i) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				PinballLevelConfig value2 = levelConfig.Value;
				DicIntInt value3 = value2.ScoreLevelReward(i).Value;
				return value3.Value;
			});
		}
		if (data.RewardClearTitle != null)
		{
			LguiUtil.Instance.SetLocalTextNew(text4, data.RewardClearTitle);
		}
		((UUIItem)text5).SetUIActive(false);
		((UUIItem)texture).SetUIActive(false);
		bool valueOrDefault2 = data.LevelLock == true;
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!valueOrDefault2);
		LockTipsItem.SetUiActive(valueOrDefault2);
		LockTipsItem.SetTextByText(data.LevelLockTexts ?? "");
	}

	private bool OnShowRewardReceivedCallBack(TItem data)
	{
		if (Data == null)
		{
			return false;
		}
		return Data.RewardReceived == true;
	}

	private void OnBtnEnemyDetailClick()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(PinballController.Instance.OpenMonsterDetailView(Data.RealLevelId));
	}

	private void OnBtnConfirmClick()
	{
		PinballFormationViewData param = new PinballFormationViewData
		{
			LevelId = Data.LevelId
		};
		UiManager.Instance.OpenView(EUiViewName.PinballFormationView, param);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		string text = configParams[0];
		UUIItem val = null;
		switch (text)
		{
		case "BtnGo":
			val = ((ULGUIBehaviour)GetButton(13)).RootUIComp.Get();
			break;
		case "BtnDetail":
			val = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
			break;
		case "Reward":
			val = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetScrollViewWithScrollbar(10)).RootUIComp);
			break;
		case "Scroll":
			val = GetItem(21);
			break;
		case "RewardProgress":
			val = GetItem(3);
			break;
		}
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
