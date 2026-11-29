using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateAreaItemAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem uiItem;

		public int index;

		public FlagChallengeMainView _003C_003E4__this;

		private FlagChallengeLevelAreaItem _003CareaItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeMainView flagChallengeMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CareaItem_003E5__2 = new FlagChallengeLevelAreaItem();
					UniTask val = _003CareaItem_003E5__2.CreateByActorAsync(((UActorComponent)uiItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAreaItemAsync_003Ed__19>(ref val2, ref this);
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
				_003CareaItem_003E5__2.SetResIndex(index);
				_003CareaItem_003E5__2.SetButtonClickCallback(flagChallengeMainView.OnLevelAreaItemClick);
				flagChallengeMainView.AreaItemList.Add(_003CareaItem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CareaItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CareaItem_003E5__2 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlagChallengeMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlagChallengeMainView flagChallengeMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					flagChallengeMainView.InitViewData();
					flagChallengeMainView.SequencePlayer = new UiSequencePlayer(flagChallengeMainView.RootItem);
					List<UniTask> list = new List<UniTask>();
					flagChallengeMainView.CaptionItem = new PopupCaptionItem();
					list.Add(flagChallengeMainView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeMainView.GetItem(0)).GetOwner()));
					flagChallengeMainView.LevelInfoItem = new FlagChallengeLevelInfoItem(flagChallengeMainView.ActivityId);
					list.Add(flagChallengeMainView.LevelInfoItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeMainView.GetItem(12)).GetOwner()));
					flagChallengeMainView.CompleteItem = new FlagChallengeCompleteItem();
					list.Add(flagChallengeMainView.CompleteItem.CreateThenShowByActorAsync(((UActorComponent)flagChallengeMainView.GetItem(39)).GetOwner()));
					List<int> list2 = new List<int> { 7, 8, 9, 10, 11 };
					for (int i = 0; i < list2.Count; i++)
					{
						int name = list2[i];
						UUIItem item = flagChallengeMainView.GetItem(name);
						list.Add(flagChallengeMainView.CreateAreaItemAsync(item, i + 1));
					}
					List<FlagChallengeLevelData> levelDataList = FlagChallengeModel.Instance.GetFlagChallengeData(flagChallengeMainView.ActivityId).GetLevelDataList(checkHiddenLevel: true);
					flagChallengeMainView.LevelScrollView = new GenericScrollViewNew<FlagChallengeLevelTabItem, FlagChallengeLevelData>(flagChallengeMainView.GetScrollViewWithScrollbar(35), flagChallengeMainView.CreateLevelItem);
					list.Add(flagChallengeMainView.LevelScrollView.RefreshByDataAsync(levelDataList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				if (FlagChallengeConfig.Instance.GetMainViewHelpId() != 0)
				{
					flagChallengeMainView.CaptionItem.SetHelpBtnActive(state: true);
					flagChallengeMainView.CaptionItem.SetHelpCallBack(flagChallengeMainView.OnHelpClick);
				}
				else
				{
					flagChallengeMainView.CaptionItem.SetHelpBtnActive(state: false);
				}
				flagChallengeMainView.CaptionItem.SetCloseCallBack(flagChallengeMainView.OnCloseButtonClick);
				flagChallengeMainView.CompleteItem.SetText("Morale_32_Region_Completed");
				bool flag = UiManager.Instance.GetViewByName(EUiViewName.FlagChallengeSettleView) != null;
				if (FlagChallengeBattleModel.Instance.IsInFlagChallengeDungeon & flag)
				{
					flagChallengeMainView.UiBehaviourHomeBtn?.AddExtraCallback(() =>
					{
						FlagChallengeBattleController.Instance.OpenSettleView();
					});
				}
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

	private int ActivityId;

	private FlagChallengeData Data;

	private GenericScrollViewNew<FlagChallengeLevelTabItem, FlagChallengeLevelData>? LevelScrollView;

	private PopupCaptionItem? CaptionItem;

	private FlagChallengeLevelInfoItem LevelInfoItem;

	private FlagChallengeCompleteItem CompleteItem;

	private readonly List<FlagChallengeLevelAreaItem> AreaItemList = new List<FlagChallengeLevelAreaItem>();

	private readonly Dictionary<int, FlagChallengeLevelAreaItem> AreaItemMap = new Dictionary<int, FlagChallengeLevelAreaItem>();

	private int SelectedLevelId;

	private int? SelectedAreaId;

	private int EnterStrongholdId;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUITexture)),
			(5, typeof(UUITexture)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIVerticalLayout)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIButtonComponent)),
			(18, typeof(UUIText)),
			(19, typeof(UUITexture)),
			(20, typeof(UUIArtText)),
			(21, typeof(UUIText)),
			(22, typeof(UUISprite)),
			(23, typeof(UUIArtText)),
			(24, typeof(UUISprite)),
			(25, typeof(UUIArtText)),
			(26, typeof(UUIText)),
			(27, typeof(UUIButtonComponent)),
			(28, typeof(UUIButtonComponent)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIText)),
			(31, typeof(UUIItem)),
			(32, typeof(UUIItem)),
			(33, typeof(UUIItem)),
			(34, typeof(UUIItem)),
			(35, typeof(UUIScrollViewWithScrollbarComponent)),
			(36, typeof(UUIItem)),
			(37, typeof(UUIText)),
			(38, typeof(UUISprite)),
			(39, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(13, new Action(OnBuffButtonClick)),
			(17, new Action(OnTaskButtonClick)),
			(27, new Action(OnDetailButtonClick)),
			(28, new Action(OnChallengeButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityReward, GetItem(36), null, ActivityId);
		UUIItem item = GetItem(14);
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked, item, null, ActivityId);
		item.SetUIActive(Data.HasBuffNewlyUnlocked());
		LevelScrollView.GetGenericLayout().SelectGridProxyByKey(SelectedLevelId, fireEvent: true);
		UUIItem itemByKey = LevelScrollView.GetItemByKey(SelectedLevelId);
		if (itemByKey != null)
		{
			LevelScrollView.LateScrollTo(itemByKey);
		}
		LevelInfoItem.RefreshView();
		RefreshTaskView();
		EventSystem.Instance.Add(EEventName.OnFlagChallengeTaskUpdate, (Delegate)new Action<int>(OnTaskUpdate));
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityReward, GetItem(36), ActivityId);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked, GetItem(14), ActivityId);
		EventSystem.Instance.Remove(EEventName.OnFlagChallengeTaskUpdate, (Delegate)new Action<int>(OnTaskUpdate));
	}

	private void InitViewData()
	{
		ActivityFlagChallengeData activityFlagChallengeData = (ActivityFlagChallengeData)OpenParam;
		ActivityId = activityFlagChallengeData.Id;
		Data = FlagChallengeModel.Instance.GetFlagChallengeData(ActivityId);
		SelectedLevelId = Data.GetMainViewSelectLevelId() ?? FlagChallengeModel.Instance.GetRecommendLevel(ActivityId).Value;
		Data.SetMainViewSelectLevelId(null);
		UpdateViewData();
	}

	private void UpdateViewData()
	{
		int levelRecommendStrongholdId = FlagChallengeModel.Instance.GetLevelRecommendStrongholdId(ActivityId, SelectedLevelId);
		EnterStrongholdId = levelRecommendStrongholdId;
	}

	[AsyncStateMachine(typeof(_003CCreateAreaItemAsync_003Ed__19))]
	private UniTask CreateAreaItemAsync(UUIItem uiItem, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAreaItemAsync_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiItem = uiItem;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAreaItemAsync_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTaskView()
	{
		GetText(18).SetText(Data.GetTaskProgressText(), true);
	}

	private void RefreshLevelView()
	{
		EFlagChallengeUiStyleType uiStyle = Data.GetLevelData(SelectedLevelId).GetUiStyle();
		if (FlagChallengeDefine.Instance.flagChallengeStyleRes.TryGetValue(uiStyle, out Dictionary<string, string> value))
		{
			UiResourceConfig instance = UiResourceConfig.Instance;
			SetTextureByPath(instance.GetResourcePath(value["LevelMapBg"]), GetTexture(1));
			SetTextureByPath(instance.GetResourcePath(value["LevelMapTopBg"]), GetTexture(2));
			SetTextureByPath(instance.GetResourcePath(value["LevelListLight"]), GetTexture(3));
			SetTextureByPath(instance.GetResourcePath(value["LevelFrame"]), GetTexture(5));
			SetTextureByPath(instance.GetResourcePath(value["LevelSetOffLight"]), GetTexture(6));
			SetTextureByPath(instance.GetResourcePath(value["LevelTitleBg"]), GetTexture(19));
			SetTextureByPath(instance.GetResourcePath(value["MaskBg"]), GetTexture(4));
			GetItem(32).SetUIActive(uiStyle == EFlagChallengeUiStyleType.Green);
			GetItem(33).SetUIActive(uiStyle == EFlagChallengeUiStyleType.Yellow);
			GetItem(34).SetUIActive(uiStyle == EFlagChallengeUiStyleType.Red || uiStyle == EFlagChallengeUiStyleType.Hidden);
		}
	}

	private void RefreshLevelDetailView()
	{
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeLevelData levelData = Data.GetLevelData(SelectedLevelId);
		GetArtText(20).SetText(levelData.Index.ToString().PadLeft(2, '0'));
		GetText(21).ShowTextNew(levelData.LevelConfig.Name);
		GetText(26).ShowTextNew(levelData.LevelConfig.Desc);
		int[] recommendLevel = levelData.GetRecommendLevel();
		GetArtText(23).SetText(recommendLevel[0].ToString());
		GetArtText(25).SetText(recommendLevel[1].ToString());
		UiResourceConfig instance = UiResourceConfig.Instance;
		SetSpriteByPath(instance.GetResourcePath(GetLevelDiffBgRes(recommendLevel[0])), GetSprite(22), setSize: false);
		SetSpriteByPath(instance.GetResourcePath(GetLevelDiffBgRes(recommendLevel[1])), GetSprite(24), setSize: false);
		int totalLevel = FlagChallengeModel.Instance.GetTotalLevel(ActivityId);
		FlagChallengeStrongholdData strongholdData = Data.GetStrongholdData(EnterStrongholdId);
		GetItem(31).SetUIActive(!strongholdData.IsPass && totalLevel < strongholdData.StrongholdConfig.RecommendLevel);
		GetText(37).ShowTextNew($"Morale_32_Region_NickName_{strongholdData.GetIndex()}");
		FlagChallengeAreaData areaData = Data.GetAreaData(strongholdData.StrongholdConfig.AreaId);
		SetSpriteByPath(UiResourceConfig.Instance.GetResourcePath($"SP_MoraleRome{areaData.Config.UiPos}"), GetSprite(38), setSize: false);
		bool flag = levelData.IsCompleted();
		GetItem(29).SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(!flag);
		((ULGUIBehaviour)GetButton(28)).RootUIComp.Get().SetUIActive(!flag);
		GetItem(39).SetUIActive(flag);
	}

	private string GetLevelDiffBgRes(int targetLevel)
	{
		return FlagChallengeModel.Instance.GetLevelDiffType(ActivityId, targetLevel) switch
		{
			EFlagChallengeLevelDiffType.Easy => "SP_MoralePowerGreen", 
			EFlagChallengeLevelDiffType.Normal => "SP_MoralePowerYellow", 
			EFlagChallengeLevelDiffType.Hard => "SP_MoralePowerRed", 
			_ => "SP_MoralePowerGreen", 
		};
	}

	private void RefreshAreaView(bool isClear = true)
	{
		if (isClear)
		{
			AreaItemMap.Clear();
			List<FlagChallengeAreaData> levelAreaDataList = Data.GetLevelAreaDataList(SelectedLevelId);
			foreach (FlagChallengeLevelAreaItem areaItem in AreaItemList)
			{
				areaItem.SetUiActive(visibility: false);
			}
			for (int i = 0; i < levelAreaDataList.Count; i++)
			{
				FlagChallengeAreaData flagChallengeAreaData = levelAreaDataList[i];
				int areaItemPos = flagChallengeAreaData.GetAreaItemPos();
				if (areaItemPos - 1 < AreaItemList.Count)
				{
					FlagChallengeLevelAreaItem flagChallengeLevelAreaItem = AreaItemList[areaItemPos - 1];
					if (flagChallengeLevelAreaItem != null)
					{
						flagChallengeLevelAreaItem.Refresh(flagChallengeAreaData, i + 1);
						flagChallengeLevelAreaItem.SetUiActive(visibility: true);
						AreaItemMap.Add(flagChallengeAreaData.Id, flagChallengeLevelAreaItem);
					}
				}
			}
			return;
		}
		foreach (KeyValuePair<int, FlagChallengeLevelAreaItem> item in AreaItemMap)
		{
			item.Value.RefreshView();
		}
	}

	private void OnBuffButtonClick()
	{
		FlagChallengeController.Instance.OpenFlagChallengeBuffView(ActivityId);
	}

	private void OnTaskButtonClick()
	{
		FlagChallengeController.Instance.OpenFlagChallengeTaskView(ActivityId);
	}

	private void OnDetailButtonClick()
	{
		int levelRecommendStrongholdId = FlagChallengeModel.Instance.GetLevelRecommendStrongholdId(ActivityId, SelectedLevelId);
		FlagChallengeStrongholdData strongholdData = Data.GetStrongholdData(levelRecommendStrongholdId);
		FlagChallengeController.Instance.OpenFlagChallengeAreaDetailView(ActivityId, SelectedLevelId, strongholdData.StrongholdConfig.AreaId, strongholdData.Id);
	}

	private void OnHelpClick()
	{
		int mainViewHelpId = FlagChallengeConfig.Instance.GetMainViewHelpId();
		HelpController.Instance.OpenHelpById(mainViewHelpId);
	}

	private void OnChallengeButtonClick()
	{
		FlagChallengeController.Instance.OpenFlagChallengeSelectRoleView(ActivityId, SelectedLevelId, EnterStrongholdId);
	}

	private FlagChallengeLevelTabItem CreateLevelItem()
	{
		FlagChallengeLevelTabItem flagChallengeLevelTabItem = new FlagChallengeLevelTabItem();
		flagChallengeLevelTabItem.SetToggleCallback(OnLevelTabItemSelect);
		return flagChallengeLevelTabItem;
	}

	private void OnCloseButtonClick()
	{
		CloseMe();
	}

	private void OnTaskUpdate(int activityId)
	{
		if (activityId == ActivityId)
		{
			RefreshTaskView();
		}
	}

	private void OnLevelTabItemSelect(int levelId)
	{
		GenericLayout<FlagChallengeLevelTabItem, FlagChallengeLevelData>? genericLayout = LevelScrollView.GetGenericLayout();
		genericLayout.DeselectCurrentGridProxy();
		SelectedLevelId = levelId;
		genericLayout.SelectGridProxyByKey(levelId);
		UpdateViewData();
		RefreshAreaView();
		RefreshLevelView();
		RefreshLevelDetailView();
		SequencePlayer.StopCurrentSequenceByName("Switch", needEvent: false, toLastFrame: true);
		SequencePlayer.PlayOrReplaySequenceByName("Switch", blockClick: true);
	}

	private void OnLevelAreaItemClick(int areaId)
	{
		SelectedAreaId = areaId;
		int areaRecommendStrongholdId = FlagChallengeModel.Instance.GetAreaRecommendStrongholdId(ActivityId, areaId);
		FlagChallengeController.Instance.OpenFlagChallengeAreaDetailView(ActivityId, SelectedLevelId, SelectedAreaId.Value, areaRecommendStrongholdId);
	}
}
