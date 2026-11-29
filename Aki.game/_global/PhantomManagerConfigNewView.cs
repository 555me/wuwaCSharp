using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomManagerConfigNewView : UiTabViewBase
{
	private enum EDefine
	{
		ToggleAutoDiscard,
		LoopScrollElement,
		ElementItem,
		BtnLeft1,
		BtnLeft2,
		BtnDelete,
		TexEchoIcon,
		TxtPlanName,
		TexTitleBg,
		PanelActivation,
		ScrollSetting,
		CostGroupItem,
		PanelBtnOverview,
		BtnEdit,
		BtnActivate,
		PanelActivationStatic
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomManagerConfigNewView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomManagerConfigNewView phantomManagerConfigNewView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					phantomManagerConfigNewView.ConfigData = PhantomBattleModel.Instance.GetPhantomConfigData();
					if (phantomManagerConfigNewView.ConfigData.CheckHasInited())
					{
						goto IL_008e;
					}
					val = PhantomBattleController.Instance.RequestPhBaPlanUsePlan().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_008e;
				IL_008e:
				phantomManagerConfigNewView.FetterUseBtn = new ButtonItem(phantomManagerConfigNewView.GetItem(14));
				phantomManagerConfigNewView.FetterUseBtn.SetFunction(phantomManagerConfigNewView.OnClickedFetterUsed);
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

	private LoopScrollView<PhantomManagerConfigNewFetterItem, IPhantomManagerFetterInfo>? ScrollConfig;

	private GenericScrollViewNew<PhantomManagerConfigNewSettingItem, IPhantomManagerConfigNewSettingInfo>? ScrollSetting;

	private readonly Dictionary<int, List<IPhantomManagerConfigNewSettingInfo>> FetterDataMap = new Dictionary<int, List<IPhantomManagerConfigNewSettingInfo>>();

	private readonly List<int> FetterGroupDataList = new List<int>();

	private readonly List<IPhantomManagerFetterInfo> FetterGroupInfoDataList = new List<IPhantomManagerFetterInfo>();

	private int CurrentSelectId = -1;

	protected PhantomManagerConfigData ConfigData = new PhantomManagerConfigData();

	protected ButtonItem? FetterUseBtn;

	protected LevelSequencePlayer? LevelSequence;

	private bool ConfirmBoxRecommendApplyPlan;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 5;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickedToggleDiscard));
		num++;
		span2[num] = (3, new Action(OnClickedApplyPlan));
		num++;
		span2[num] = (4, new Action(OnClickedRecommendAll));
		num++;
		span2[num] = (13, new Action(OnClickedEdit));
		num++;
		span2[num] = (5, new Action(OnClickedDelete));
		BtnBindInfo = list2;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnPhantomConfigManagerDataUpdate, OnEmitUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove<bool>(EEventName.OnPhantomConfigManagerDataUpdate, OnEmitUpdate);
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
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		LevelSequence = new LevelSequencePlayer(GetItem(14));
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ScrollConfig = new LoopScrollView<PhantomManagerConfigNewFetterItem, IPhantomManagerFetterInfo>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateConfigItem, isAsync: true);
		ScrollSetting = new GenericScrollViewNew<PhantomManagerConfigNewSettingItem, IPhantomManagerConfigNewSettingInfo>(GetScrollViewWithScrollbar(10), CreateSettingTitleItem);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(ConfigData.DownFiveStarSwitch ? 1 : 0), false, false, false);
		}
		InitElementList();
		RefreshNormalState(isSelectOther: true);
	}

	protected override void OnBeforeShow()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		FetterGroupInfoDataList.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (PhantomItemData phantomItemData in InventoryModel.Instance.GetPhantomItemDataList())
		{
			PhantomFetterGroup value = phantomItemData.GetFetterGroupConfig().Value;
			int id = value.Id;
			dictionary[id] = dictionary.GetValueOrDefault(id, 0) + 1;
		}
		foreach (int fetterGroupData in FetterGroupDataList)
		{
			FetterGroupInfoDataList.Add(new PhantomManagerFetterInfo
			{
				FetterId = fetterGroupData,
				Count = dictionary.GetValueOrDefault(fetterGroupData, 0)
			});
		}
		ScrollConfig.RefreshByData(FetterGroupInfoDataList, keepContentPosition: false, null, playGridAnim: true);
	}

	protected void InitElementList()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, PhantomFetterGroup> tmpMap = new Dictionary<int, PhantomFetterGroup>();
		foreach (PhantomFetterGroup phantomFetterGroup in PhantomBattleConfig.Instance.GetPhantomFetterGroupList())
		{
			PhantomFetterGroup current = phantomFetterGroup;
			FetterGroupDataList.Add(current.Id);
			tmpMap[current.Id] = current;
		}
		FetterGroupDataList.Sort((int a, int b) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			PhantomFetterGroup val = tmpMap[b];
			int sortId = val.SortId;
			val = tmpMap[a];
			return sortId - val.SortId;
		});
		if (FetterGroupDataList.Count > 0)
		{
			CurrentSelectId = FetterGroupDataList[0];
		}
	}

	protected void RefreshNormalState(bool isSelectOther = false)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectId >= 0)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			PhantomFetterGroup fetterGroupById = PhantomBattleConfig.Instance.GetFetterGroupById(CurrentSelectId);
			SetTextureByPath(fetterGroupById.FetterElementPath, GetTexture(6));
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(fetterGroupById.FetterGroupName);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "PhantomProject_PlanName", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
			ScrollSetting.RefreshByData(GetDetailDataList(), null, playGridAnim: true);
			bool fetterConfigIsOpen = ConfigData.GetFetterConfigIsOpen(CurrentSelectId);
			UUITexture? texture = GetTexture(8);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(!fetterConfigIsOpen);
			}
			SetActivatePanelState(fetterConfigIsOpen, isSelectOther);
			FetterUseBtn?.SetLocalTextNew(fetterConfigIsOpen ? "PhantomProject_ClosePlan_Title" : "PhantomProject_StartPlan_Title");
		}
	}

	protected List<IPhantomManagerConfigNewSettingInfo> GetDetailDataList(bool needRefresh = false)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (FetterDataMap.TryGetValue(CurrentSelectId, out List<IPhantomManagerConfigNewSettingInfo> value) && !needRefresh)
		{
			return value;
		}
		List<IPhantomManagerConfigNewSettingInfo> list = new List<IPhantomManagerConfigNewSettingInfo>();
		int[] fetterGroupMonsterIdArray = PhantomBattleModel.Instance.GetFetterGroupMonsterIdArray(CurrentSelectId);
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		int[] array = fetterGroupMonsterIdArray;
		foreach (int monsterId in array)
		{
			PhantomItem val = PhantomBattleConfig.Instance.GetPhantomItemByMonsterId(monsterId)[0];
			PhantomRarity value2 = PhantomBattleConfig.Instance.GetPhantomRareConfig(val.Rarity).Value;
			int cost = value2.Cost;
			hashSet.Add(cost);
			dictionary[cost] = 0;
			if (!dictionary2.ContainsKey(cost))
			{
				dictionary2[cost] = val.ItemId;
			}
		}
		foreach (PhantomItemData phantomItemData in InventoryModel.Instance.GetPhantomItemDataList())
		{
			PhantomFetterGroup value3 = phantomItemData.GetFetterGroupConfig().Value;
			if (value3.Id == CurrentSelectId)
			{
				int cost2 = PhantomBattleModel.Instance.GetPhantomBattleData(phantomItemData.GetUniqueId()).GetCost();
				dictionary[cost2] = dictionary.GetValueOrDefault(cost2, 0) + 1;
			}
		}
		List<int> list2 = new List<int>(hashSet);
		list2.Sort((int a, int b) => b.CompareTo(a));
		foreach (int item in list2)
		{
			list.Add(new PhantomManagerConfigNewSettingInfo
			{
				FetterId = CurrentSelectId,
				Cost = item,
				Count = dictionary.GetValueOrDefault(item, 0),
				ItemId = dictionary2[item],
				IsEdit = false
			});
		}
		FetterDataMap[CurrentSelectId] = list;
		return list;
	}

	private void SetActivatePanelState(bool isVisible, bool noAnim)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		if (isVisible)
		{
			if (LevelSequence.IsPlayingSequence("Off"))
			{
				LevelSequence.StopSequenceByKey("Off");
			}
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				if (noAnim)
				{
					UUIItem? item = GetItem(9);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					UUIItem? item2 = GetItem(15);
					if (item2 != null)
					{
						item2.SetUIActive(true);
					}
				}
				else
				{
					UUIItem? item3 = GetItem(15);
					if (item3 != null)
					{
						item3.SetUIActive(false);
					}
					LevelSequence.PlayOrReplaySequenceByName("Press");
				}
			}), (Stat)null, (string)null);
			return;
		}
		if (LevelSequence.IsPlayingSequence("Press"))
		{
			LevelSequence.StopSequenceByKey("Press");
		}
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (noAnim)
			{
				UUIItem? item = GetItem(9);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = GetItem(15);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
			}
			else
			{
				UUIItem? item3 = GetItem(15);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				LevelSequence.PlayOrReplaySequenceByName("Off");
			}
		}), (Stat)null, (string)null);
	}

	private void OnClickedToggleDiscard(EToggleState state)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		bool downFiveStarSwitch = ConfigData.DownFiveStarSwitch;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(downFiveStarSwitch ? 1 : 0), false, false, true);
		}
		PhantomDiscardPlanAutoDiscardFiveReport logData = new PhantomDiscardPlanAutoDiscardFiveReport();
		logData.i_type = ((!downFiveStarSwitch) ? 1 : 2);
		if (!downFiveStarSwitch)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomConfigAutoDiscardNot5Confirm);
			confirmBoxDataNew.FunctionMap[1] = () =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
				if (extendToggle2 != null)
				{
					extendToggle2.SetToggleState((EToggleState)0, false, false, false);
				}
			};
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				UpdateDiscardToggleState();
				LogReportController.Instance.LogReport(logData);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			UpdateDiscardToggleState();
			LogReportController.Instance.LogReport(logData);
		}
	}

	private void UpdateDiscardToggleState()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanSetFiveStarSwitch(), (Action<bool>)((bool value) =>
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			if (value)
			{
				UUIExtendToggle? extendToggle = GetExtendToggle(0);
				if (extendToggle != null)
				{
					extendToggle.SetToggleState((EToggleState)(ConfigData.DownFiveStarSwitch ? 1 : 0), false, false, false);
				}
			}
		})));
	}

	private PhantomManagerConfigNewFetterItem CreateConfigItem()
	{
		return new PhantomManagerConfigNewFetterItem
		{
			IsSelectOnCb = GetToggleStateSelected,
			OnToggleStateChangeFunction = OnToggleStateChange
		};
	}

	private PhantomManagerConfigNewSettingItem CreateSettingTitleItem()
	{
		return new PhantomManagerConfigNewSettingItem();
	}

	private bool GetToggleStateSelected(int awardId)
	{
		return CurrentSelectId == awardId;
	}

	private void OnToggleStateChange(int id)
	{
		CurrentSelectId = id;
		ScrollConfig.RefreshByData(FetterGroupInfoDataList);
		RefreshNormalState(isSelectOther: true);
	}

	private void OnClickedEdit()
	{
		((UUIScrollViewComponent)GetLoopScrollViewComponent(1)).StopMovement();
		ScrollConfig.ScrollToGridIndex(FetterGroupDataList.IndexOf(CurrentSelectId));
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		int count = FetterGroupInfoDataList.Find((IPhantomManagerFetterInfo o) => o.FetterId == CurrentSelectId)?.Count ?? 0;
		UiManager.Instance.OpenView(EUiViewName.PhantomManagerConfigEditPopItem, new PhantomManagerEditPopInfo
		{
			FetterId = CurrentSelectId,
			Count = count,
			DataList = GetDetailDataList(),
			CloseCb = OnClosedEdit
		});
	}

	private void OnEmitUpdate(bool needScroll)
	{
		if (needScroll)
		{
			CurrentSelectId = FetterGroupDataList[0];
			ScrollConfig.ScrollToGridIndex(0);
		}
		ScrollConfig.RefreshByData(FetterGroupInfoDataList);
		RefreshNormalState();
	}

	private void OnClickedDelete()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomManagerConfigResetPopItem, new Action(OnDeleteSuccess));
	}

	private void OnDeleteSuccess()
	{
		ScrollConfig.RefreshByData(FetterGroupInfoDataList, keepContentPosition: false, null, playGridAnim: true);
		RefreshNormalState();
	}

	private void OnClickedApplyPlan()
	{
		IPhantomManagerApplySettingDetailInfo phantomPlanMatchApplyData = ConfigData.GetPhantomPlanMatchApplyData();
		if (phantomPlanMatchApplyData.DiscardList.Count == 0 && phantomPlanMatchApplyData.LockList.Count == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_Reorganize_Des_5");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.PhantomManagerConfigRemovePopItem, phantomPlanMatchApplyData);
		}
		ConfigData.DoLogReport(new List<int> { CurrentSelectId });
	}

	private void OnClickedRecommendAll()
	{
		bool flag = false;
		foreach (int fetterGroupData in FetterGroupDataList)
		{
			flag = ConfigData.SetFetterConfigRecommend(fetterGroupData) | flag;
			flag = !ConfigData.GetFetterConfigIsOpen(fetterGroupData) | flag;
		}
		if (!flag)
		{
			ConfigData.DoCacheDataUpdate(apply: false);
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_UsePreparatoryPlan_Des_1");
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomConfigApplyPreRecommendConfirm);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = PublicUtil.Instance.GetConfigTextByKey("PhantomProject_UsePreparatoryPlan_Des_3");
		ConfirmBoxRecommendApplyPlan = false;
		confirmBoxDataNew.SetToggleFunction(OnRecommendAllToggle);
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			ConfigData.DoCacheDataUpdate(apply: false);
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanSaveUsePlan(isReset: false, new HashSet<int>(FetterGroupDataList)), (Action<bool>)((bool value) =>
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				if (!value)
				{
					ConfigData.DoCacheDataUpdate(apply: false);
				}
				else if (ConfirmBoxRecommendApplyPlan)
				{
					IPhantomManagerApplySettingDetailInfo phantomPlanMatchApplyData = ConfigData.GetPhantomPlanMatchApplyData();
					UniTaskExtensions.Forget<bool>(ConfigData.DoApplyOpera(phantomPlanMatchApplyData));
				}
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomProject_UsePreparatoryPlan_Des_4");
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanSetPlanStatus(FetterGroupDataList, isOpen: true), (Action<bool>)((bool _) =>
				{
					RefreshNormalState();
					ScrollConfig.RefreshByData(FetterGroupInfoDataList);
					ConfigData.DoLogReport(FetterGroupDataList, isRecommendAll: true);
				})));
			})));
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnRecommendAllToggle(bool toggleState)
	{
		ConfirmBoxRecommendApplyPlan = toggleState;
	}

	private void OnClosedEdit()
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(true);
		}
	}

	private void OnClickedFetterUsed(int _)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int curFetter = CurrentSelectId;
		bool fetterConfigIsOpen = ConfigData.GetFetterConfigIsOpen(curFetter);
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(PhantomBattleController.Instance.RequestPhBaPlanSetPlanStatus(new List<int> { curFetter }, !fetterConfigIsOpen), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				bool fetterConfigIsOpen2 = ConfigData.GetFetterConfigIsOpen(curFetter);
				if (curFetter == CurrentSelectId)
				{
					ScrollConfig.RefreshByData(FetterGroupInfoDataList);
					UUITexture? texture = GetTexture(8);
					if (texture != null)
					{
						((UUIItem)texture).SetUIActive(!fetterConfigIsOpen2);
					}
					SetActivatePanelState(fetterConfigIsOpen2, noAnim: false);
					FetterUseBtn?.SetLocalTextNew(fetterConfigIsOpen2 ? "PhantomProject_ClosePlan_Title" : "PhantomProject_StartPlan_Title");
					ScrollingTipsController.Instance.ShowTipsByTextId(fetterConfigIsOpen2 ? "PhantomProject_StartPlan_Des_1" : "PhantomProject_ClosePlan_Des_1");
				}
			}
		})));
	}
}
