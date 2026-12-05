using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class SilentAreaView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SilentAreaView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SilentAreaView silentAreaView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					silentAreaView.BoPianViewerItem = new CommonCurrencyItem();
					UniTask val = silentAreaView.BoPianViewerItem.CreateThenShowByActorAsync(((UActorComponent)silentAreaView.GetItem(19)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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

	private const int SILENT_HELP = 18;

	private GenericScrollView<CommonItemSmallItemGrid>? RewardLayout;

	private CommonCurrencyItem? BoPianViewerItem;

	private int CurShowingSilentAreaId;

	private UUIInteractionGroup? InteractionComp;

	private UUIExtendToggle? CurrentResultToggle;

	private LoopScrollView<SilentAreaItem, ISilentAreaDetectionDynamicData>? DetectLoopScroll;

	private List<ISilentAreaDetectionDynamicData>? DetectItemList;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnDetectClickFunction));
		num++;
		span2[num] = (18, new Action(OnBoPianMapLinkClick));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, 18);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(10);
		AActor owner = ((UActorComponent)GetItem(20)).GetOwner();
		DetectLoopScroll = new LoopScrollView<SilentAreaItem, ISilentAreaDetectionDynamicData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () =>
		{
			SilentAreaItem silentAreaItem = new SilentAreaItem();
			silentAreaItem.BindCallback(RefreshByDetectingId);
			return silentAreaItem;
		});
		RewardLayout = new GenericScrollView<CommonItemSmallItemGrid>(GetScrollViewWithScrollbar(11), OnRewardLayoutUpdater);
		if (InteractionComp == null)
		{
			UActorComponent componentByClass = ((UActorComponent)GetButton(0)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
			InteractionComp = (UUIInteractionGroup?)(object)((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		}
		BoPianViewerItem.RefreshTemp(ConfigCommonParamById.GetIntConfig("BoPianId").Value);
		BoPianViewerItem.SetButtonActive(bActive: false);
		AdventureGuideViewOpenData adventureGuideViewOpenData = ExtraParams as AdventureGuideViewOpenData;
		int? num = ((adventureGuideViewOpenData.OpenTabViewName == EUiTabViewName.DisposableChallengeView) ? adventureGuideViewOpenData.OpenParam : ((int?)null));
		if (!AdventureGuideModel.Instance.GetSilentAreaConfVaild(num.GetValueOrDefault()))
		{
			num = null;
		}
		List<ISilentAreaDetectionDynamicData> list = null;
		if (num.HasValue)
		{
			AdventureGuideModel.Instance.SetCurDetectingSilentAreaConfId(num.Value);
			list = new List<ISilentAreaDetectionDynamicData>(AdventureGuideController.Instance.GetShowSilentAreasList(null, num.Value));
		}
		else
		{
			list = new List<ISilentAreaDetectionDynamicData>(AdventureGuideController.Instance.GetShowSilentAreasList(0));
		}
		list.Sort((ISilentAreaDetectionDynamicData a, ISilentAreaDetectionDynamicData b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			SilentAreaDetection conf2 = a.SilentAreaDetectionData.Conf;
			int id = conf2.Id;
			conf2 = b.SilentAreaDetectionData.Conf;
			return id - conf2.Id;
		});
		AdventureGuideModel instance = AdventureGuideModel.Instance;
		int? num2 = num;
		int currentSilentId;
		if (!num2.HasValue)
		{
			SilentAreaDetection conf = list[0].SilentAreaDetectionData.Conf;
			currentSilentId = conf.Id;
		}
		else
		{
			currentSilentId = num2.GetValueOrDefault();
		}
		instance.CurrentSilentId = currentSilentId;
		DetectItemList = list;
		DetectLoopScroll.ReloadData(list);
		JumpToTarget(AdventureGuideModel.Instance.CurrentSilentId);
	}

	private ILayoutItem<CommonItemSmallItemGrid> OnRewardLayoutUpdater(object tempData, UUIItem uiItem, int index)
	{
		RewardTuple rewardTuple = (RewardTuple)tempData;
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		commonItemSmallItemGrid.RefreshByConfigId(rewardTuple.Id, rewardTuple.Num, rewardTuple);
		commonItemSmallItemGrid.SetReceivedVisible(rewardTuple.Received);
		return new LayoutItem<CommonItemSmallItemGrid>
		{
			Key = index,
			Value = commonItemSmallItemGrid
		};
	}

	protected override void OnBeforeDestroy()
	{
		if (RewardLayout != null)
		{
			RewardLayout.ClearChildren();
			RewardLayout = null;
		}
		if (DetectLoopScroll != null)
		{
			DetectLoopScroll.ClearGridProxies();
			DetectLoopScroll = null;
		}
		if (BoPianViewerItem != null)
		{
			BoPianViewerItem.Destroy();
			BoPianViewerItem = null;
		}
	}

	private void RefreshByDetectingId(int id, UUIExtendToggle toggle)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentResultToggle != null && CurrentResultToggle != toggle)
		{
			CurrentResultToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentResultToggle = toggle;
		AdventureGuideModel.Instance.CurrentSilentId = id;
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(id);
		CurShowingSilentAreaId = id;
		UUIText text = GetText(2);
		UUIText text2 = GetText(1);
		SilentAreaDetection conf = silentAreaDetectData.Conf;
		string name = conf.Name;
		UUIText text3 = GetText(17);
		((UUIItem)text3).SetUIActive(silentAreaDetectData.IsLock);
		((ULGUIBehaviour)GetButton(0)).RootUIComp.Get().SetUIActive(!silentAreaDetectData.IsLock);
		if (silentAreaDetectData.IsLock)
		{
			LguiUtil.Instance.SetLocalText(text2, "Unknown");
			conf = silentAreaDetectData.Conf;
			int lockCon = conf.LockCon;
			if (lockCon != 0)
			{
				Nullable config = ConfigConditionGroupById.GetConfig(lockCon, true);
				LguiUtil instance = LguiUtil.Instance;
				ConditionGroup value = config.Value;
				instance.SetLocalTextNew(text3, value.HintText);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text2, name);
			int num = 0;
			conf = silentAreaDetectData.Conf;
			Span<int> levelPlayListBytes = conf.GetLevelPlayListBytes();
			for (int i = 0; i < levelPlayListBytes.Length; i++)
			{
				int id2 = levelPlayListBytes[i];
				int levelOfLevelPlay = AdventureGuideModel.Instance.GetLevelOfLevelPlay(id2);
				if (levelOfLevelPlay > num)
				{
					num = levelOfLevelPlay;
				}
			}
		}
		AdventureGuideController instance2 = AdventureGuideController.Instance;
		conf = silentAreaDetectData.Conf;
		string markAreaText = instance2.GetMarkAreaText(conf.MarkId);
		if (markAreaText == "")
		{
			((UUIItem)text).SetUIActive(false);
		}
		else
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(markAreaText, true);
		}
		UUIItem item = GetItem(7);
		LguiUtil.Instance.SetLocalTextNew(GetText(14), AdventureGuideConfig.Instance.GetSecondaryGuideDataTextById(3));
		UUIItem item2 = GetItem(6);
		LguiUtil.Instance.SetLocalTextNew(GetText(15), AdventureGuideConfig.Instance.GetSecondaryGuideDataTextById(2));
		UUIItem item3 = GetItem(5);
		LguiUtil.Instance.SetLocalTextNew(GetText(16), AdventureGuideConfig.Instance.GetSecondaryGuideDataTextById(1));
		conf = silentAreaDetectData.Conf;
		switch (conf.DangerType)
		{
		case 1:
			item.SetUIActive(true);
			item2.SetUIActive(false);
			item3.SetUIActive(false);
			break;
		case 2:
			item.SetUIActive(false);
			item2.SetUIActive(true);
			item3.SetUIActive(false);
			break;
		case 3:
			item.SetUIActive(false);
			item2.SetUIActive(false);
			item3.SetUIActive(true);
			break;
		}
		UUITexture texture = GetTexture(4);
		UUIItem item4 = GetItem(12);
		UUIText text4 = GetText(13);
		string text5 = "0";
		if (silentAreaDetectData.IsLock)
		{
			conf = silentAreaDetectData.Conf;
			text5 = conf.AttributesDescriptionLock;
			((UUIItem)texture).SetUIActive(false);
			item4.SetUIActive(true);
			InteractionComp.SetInteractable(false);
			LguiUtil.Instance.SetLocalText(text4, "UnDiscovered");
		}
		else
		{
			conf = silentAreaDetectData.Conf;
			text5 = conf.AttributesDescriptionUnlock;
			item4.SetUIActive(false);
			((UUIItem)texture).SetUIActive(true);
			InteractionComp.SetInteractable(true);
			LguiUtil.Instance.SetLocalText(text4, "Detect");
			conf = silentAreaDetectData.Conf;
			SetTextureByPath(conf.TemporaryIconUnLock, texture);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), text5);
		UUIText text6 = GetText(8);
		((UUIItem)text6).SetUIActive(!silentAreaDetectData.IsLock);
		if (!silentAreaDetectData.IsLock)
		{
			AdventureGuideModel instance3 = AdventureGuideModel.Instance;
			conf = silentAreaDetectData.Conf;
			text6.SetText(instance3.GetCostOfLevelPlay(conf.LevelPlayList(0)).ToString(), true);
		}
		UUIText text7 = GetText(9);
		((UUIItem)text7).SetUIActive(false);
		LguiUtil.Instance.SetLocalText(text7, "ReceivedCount", new _003C_003Ez__ReadOnlySingleElementList<object>(""));
		conf = silentAreaDetectData.Conf;
		BuildRewardList(conf.ShowReward);
	}

	public void BuildRewardList(int dropId)
	{
		Dictionary<int, int> dropShowInfo = AdventureGuideConfig.Instance.GetDropShowInfo(dropId);
		List<RewardTuple> list = new List<RewardTuple>();
		foreach (int key in dropShowInfo.Keys)
		{
			RewardTuple item = new RewardTuple
			{
				Id = key,
				Num = dropShowInfo[key],
				Received = false
			};
			list.Add(item);
		}
		RewardLayout.RefreshByData(list);
	}

	private void OnBoPianMapLinkClick()
	{
		UiManager.Instance.ResetToBattleView((bool _) =>
		{
			WorldMapViewOpenParams data = new WorldMapViewOpenParams
			{
				MarkId = ConfigCommonParamById.GetIntConfig("BoPianExchangeMarkId").Value,
				MarkType = EMarkType.NPC,
				OpenFogId = 0
			};
			WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		});
	}

	private void OnDetectClickFunction()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)160, (ELogAuthor)5, "点击无音区探测按钮 SilentAreaView", default(ReadOnlySpan<(string, object)>));
		if (GameModeController.Instance.IsInInstance())
		{
			GenericPromptController.Instance.ShowPromptByCode("DungeonDetection");
			return;
		}
		SilentAreaDetectionRecord silentAreaDetectData = AdventureGuideModel.Instance.GetSilentAreaDetectData(CurShowingSilentAreaId);
		AdventureGuideModel.Instance.SetFromManualDetect(fromManual: true);
		AdventureGuideController instance = AdventureGuideController.Instance;
		SilentAreaDetection conf = silentAreaDetectData.Conf;
		instance.RequestForDetection((DetectionType)2, conf.LevelPlayList(), CurShowingSilentAreaId);
	}

	public void JumpToTarget(int target)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (ISilentAreaDetectionDynamicData detectItem in DetectItemList)
		{
			SilentAreaDetection conf = detectItem.SilentAreaDetectionData.Conf;
			if (target == conf.Id)
			{
				DetectLoopScroll.DeselectCurrentGridProxy();
				DetectLoopScroll.ScrollToGridIndex(num);
				DetectLoopScroll.SelectGridProxy(num);
				break;
			}
			num++;
		}
	}
}
