using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Giant.View;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant;

public class GiantSystemMainView(UiViewInfo info) : UiViewBase(info)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiantSystemMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Expected I4, but got Unknown
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Expected I4, but got Unknown
			int num = _003C_003E1__state;
			GiantSystemMainView giantSystemMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01f0;
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < EntryEcoList.Length; i++)
					{
						GiantSystemMainView giantSystemMainView2 = giantSystemMainView;
						GiantEcoNetType eco = EntryEcoList[i];
						GiantMindsetEntryItem giantMindsetEntryItem = new GiantMindsetEntryItem();
						giantMindsetEntryItem.SetClickCallback(() =>
						{
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							giantSystemMainView2.OnClickMindsetEntry(eco);
						});
						giantSystemMainView.MindsetEntries.Add(giantMindsetEntryItem);
						list.Add(giantMindsetEntryItem.Init(giantSystemMainView.GetItem(17 + i)));
					}
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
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
				for (int num2 = 0; num2 < EntryEcoList.Length; num2++)
				{
					GiantEcoNetType val3 = EntryEcoList[num2];
					GiantMindsetEntryItem giantMindsetEntryItem2 = ((num2 < giantSystemMainView.MindsetEntries.Count) ? giantSystemMainView.MindsetEntries[num2] : null);
					if (giantMindsetEntryItem2 != null)
					{
						RedDotController.Instance.BindRedDot(ERedDotName.GiantMindsetEntry, giantMindsetEntryItem2.GetRedDotItem(), null, (int)val3);
						RedDotController.Instance.BindRedDot(ERedDotName.GiantAccessNew, giantMindsetEntryItem2.GetTagNewItem(), null, (int)val3);
					}
				}
				GiantAttitudeRowItem giantAttitudeRowItem = new GiantAttitudeRowItem();
				giantAttitudeRowItem.SetClickCallback(giantSystemMainView.OnClickAttitudeRow);
				giantSystemMainView.AttitudeRow = giantAttitudeRowItem;
				val2 = giantAttitudeRowItem.Init(giantSystemMainView.GetItem(32));
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
					return;
				}
				goto IL_01f0;
				IL_01f0:
				val.GetResult();
				UUIItem? item = giantSystemMainView.GetItem(24);
				object obj;
				if (item == null)
				{
					obj = null;
				}
				else
				{
					AActor owner = ((UActorComponent)item).GetOwner();
					obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass())) : null);
				}
				UUILayoutBase val4 = (UUILayoutBase)((obj is UUILayoutBase) ? obj : null);
				UUIItem? item2 = giantSystemMainView.GetItem(25);
				AActor obj2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
				AUIBaseActor val5 = (AUIBaseActor)(object)((obj2 is AUIBaseActor) ? obj2 : null);
				if (val4 != null && val5 != null)
				{
					giantSystemMainView.NodeScaleLayout = new GenericLayout<GiantNodeScaleItem, IGiantNodeScaleData>(val4, () => new GiantNodeScaleItem(), val5);
				}
				giantSystemMainView.RewardPopup = new CommonRewardPopup(giantSystemMainView.RootItem);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchGiantPicAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GiantSystemMainView _003C_003E4__this;

		private GiantEcoNetType _003Cnext_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GiantSystemMainView giantSystemMainView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				_003Cnext_003E5__2 = giantSystemMainView.PickWeightedPicEco();
				if (_003Cnext_003E5__2 != giantSystemMainView.CurrentPicEco)
				{
					UniTask val2 = giantSystemMainView.PlaySequenceAsync("Dissolve");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchGiantPicAsync_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
				val.GetResult();
				giantSystemMainView.CurrentPicEco = _003Cnext_003E5__2;
				giantSystemMainView.RefreshGiantPic();
				giantSystemMainView.PlayOrReplaySequence("Switch");
				end_IL_000e:;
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

	[StaticVariableRuleIgnore]
	private static readonly GiantEcoNetType[] EntryEcoList = new GiantEcoNetType[3]
	{
		(GiantEcoNetType)2,
		default,
		(GiantEcoNetType)1
	};

	[StaticVariableRuleIgnore]
	private static readonly GiantEcoNetType[] PicEcoList = new GiantEcoNetType[3]
	{
		default,
		(GiantEcoNetType)2,
		(GiantEcoNetType)1
	};

	private int ActivityId;

	private GiantEcoNetType CurrentPicEco;

	private int SelectedNodeIndex = -1;

	private bool HasUserSelectedNode;

	private PopupCaptionItem? Caption;

	private readonly List<GiantMindsetEntryItem> MindsetEntries = new List<GiantMindsetEntryItem>();

	private GiantAttitudeRowItem? AttitudeRow;

	private GenericLayout<GiantNodeScaleItem, IGiantNodeScaleData>? NodeScaleLayout;

	private TimerHandle? PicSwitchTimer;

	private CommonRewardPopup? RewardPopup;

	protected override void OnRegisterComponent()
	{
		int num = 33;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (23, typeof(UUISliderComponent));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIText));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (20, new Action(OnClickBtnGotoInteract));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeCreate()
	{
		IGiantSystemMainOpenParam giantSystemMainOpenParam = OpenParam as IGiantSystemMainOpenParam;
		ActivityId = giantSystemMainOpenParam.ActivityId;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Caption = new PopupCaptionItem(GetItem(0));
		Caption.SetCloseCallBack(() =>
		{
			CloseMe();
		});
		Caption.SetHelpBtnActive(state: true);
		Caption.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(GiantConfig.GetHelpGroupId());
		});
		RedDotController.Instance.BindRedDot(ERedDotName.GiantInteract, GetItem(21));
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected I4, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected I4, but got Unknown
		TimerHandle? picSwitchTimer = PicSwitchTimer;
		if (picSwitchTimer != null)
		{
			picSwitchTimer.Remove();
		}
		PicSwitchTimer = null;
		RewardPopup = null;
		for (int i = 0; i < EntryEcoList.Length; i++)
		{
			GiantEcoNetType val = EntryEcoList[i];
			GiantMindsetEntryItem giantMindsetEntryItem = ((i < MindsetEntries.Count) ? MindsetEntries[i] : null);
			RedDotController.Instance.UnBindGivenUi(ERedDotName.GiantMindsetEntry, giantMindsetEntryItem?.GetRedDotItem(), (int)val);
			RedDotController.Instance.UnBindGivenUi(ERedDotName.GiantAccessNew, giantMindsetEntryItem?.GetTagNewItem(), (int)val);
		}
		RedDotController.Instance.UnBindGivenUi(ERedDotName.GiantInteract, GetItem(21));
	}

	protected override void OnAfterShow()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.AddWithTarget(this, EEventName.OnGiantStableValueChange, (Nullable _, double _, double _) =>
		{
			OnGiantDataChange();
		});
		EventSystem.Instance.AddWithTarget(this, EEventName.OnGiantStageCross, (Nullable _, EGiantStage _, EGiantStage _) =>
		{
			OnGiantDataChange();
		});
		EventSystem.Instance.AddWithTarget(this, EEventName.OnGiantEcoStatusChange, (GiantEcoNetType _, GiantEcoNetStatus _, GiantEcoNetStatus _) =>
		{
			OnGiantDataChange();
		});
		EventSystem.Instance.AddWithTarget(this, EEventName.OnGiantAccessProgressChange, (int _, int _, int _) =>
		{
			OnGiantDataChange();
		});
		CurrentPicEco = GiantModel.Instance.TakePendingPicEco() ?? PickWeightedPicEco();
		RefreshGiantPic();
		StartPicSwitchTimer();
		RefreshSelectedNode();
	}

	protected override void OnAfterHide()
	{
		EventSystem.Instance.RemoveTargetEvents(this);
		TimerHandle? picSwitchTimer = PicSwitchTimer;
		if (picSwitchTimer != null)
		{
			picSwitchTimer.Remove();
		}
		PicSwitchTimer = null;
		RewardPopup?.SetActive(visibility: false);
	}

	private void OnGiantDataChange()
	{
		Refresh();
	}

	private void Refresh()
	{
		RefreshMindsetEntries();
		RefreshTotalProgress();
		RefreshSelectedNode();
		RefreshGiantPic();
		RefreshRedDots();
		_ = ActivityId;
	}

	private void RefreshMindsetEntries()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		GiantModel instance = GiantModel.Instance;
		for (int i = 0; i < EntryEcoList.Length; i++)
		{
			GiantEcoNetType val = EntryEcoList[i];
			GiantMindsetEntryItem giantMindsetEntryItem = ((i < MindsetEntries.Count) ? MindsetEntries[i] : null);
			if (giantMindsetEntryItem != null)
			{
				int ecoLevelByValue = GiantConfig.GetEcoLevelByValue(val, (int)instance.GetStableValue(val));
				bool isGot = (int)instance.GetEcoStatus(val) == 3;
				giantMindsetEntryItem.Refresh(ecoLevelByValue, isGot);
			}
		}
	}

	private void RefreshTotalProgress()
	{
		GiantModel instance = GiantModel.Instance;
		double totalStableValue = instance.GetTotalStableValue();
		GiantTotalProgress[] totalNodes = GiantConfig.GetTotalNodes();
		int[] array;
		if (totalNodes.Length != 0)
		{
			array = new int[totalNodes.Length];
			for (int i = 0; i < totalNodes.Length; i++)
			{
				array[i] = totalNodes[i].Goal;
			}
		}
		else
		{
			array = GiantConfig.GetTotalNodeGoals();
		}
		UUISliderComponent? slider = GetSlider(23);
		if (slider != null)
		{
			slider.SetValue((float)GetProgressFillByNode(totalStableValue, array), true);
		}
		UUIText? text = GetText(22);
		if (text != null)
		{
			text.SetText(totalStableValue.ToString(), true);
		}
		int reachedNodeIndex = GetReachedNodeIndex();
		int activatedNodeIndex = GetActivatedNodeIndex();
		List<IGiantNodeScaleData> list = new List<IGiantNodeScaleData>();
		for (int j = 0; j < array.Length; j++)
		{
			int num = array[j];
			EGiantNodeScaleState state = ((j == reachedNodeIndex) ? EGiantNodeScaleState.Current : ((j < reachedNodeIndex) ? EGiantNodeScaleState.Expired : EGiantNodeScaleState.Lock));
			int num2 = ((j < totalNodes.Length) ? totalNodes[j].DropId : 0);
			int num3 = ((j < totalNodes.Length) ? totalNodes[j].Id : 0);
			bool flag = num2 > 0 && instance.GetRewardGot(num3);
			bool canClaim = num2 > 0 && !flag && totalStableValue >= (double)num && instance.IsNodeInteracted(num3);
			list.Add(new GiantNodeScaleData
			{
				NodeIndex = j,
				Value = num,
				State = state,
				IsGot = flag,
				CanClaim = canClaim,
				ShowCurrentMark = (j == activatedNodeIndex),
				OnClick = OnClickNode
			});
		}
		NodeScaleLayout?.RefreshByData(list, () =>
		{
			NodeScaleLayout?.SelectGridProxy(SelectedNodeIndex);
		});
	}

	private double GetProgressFillByNode(double total, int[] goals)
	{
		int num = goals.Length;
		if (num <= 0)
		{
			return 0.0;
		}
		double num2 = 1.0 / (double)num;
		for (int i = 0; i < num; i++)
		{
			int num3 = goals[i];
			if (total < (double)num3)
			{
				int num4 = ((i > 0) ? goals[i - 1] : 0);
				int num5 = num3 - num4;
				double num6 = ((num5 > 0) ? ((total - (double)num4) / (double)num5) : 0.0);
				return num2 * ((double)i + num6);
			}
		}
		return 1.0;
	}

	private void OnClaimNodeReward()
	{
		GiantController.Instance.SendGiantStableValueActivityRequest((GiantStableValueActivityResponse? _) =>
		{
			RefreshTotalProgress();
		});
	}

	private void OnClickNode(int nodeIndex, bool canClaim, UUIItem mountItem)
	{
		if (canClaim)
		{
			HasUserSelectedNode = true;
			SelectedNodeIndex = nodeIndex;
			NodeScaleLayout?.SelectGridProxy(nodeIndex);
			RefreshSelectedNode();
			OnClaimNodeReward();
			return;
		}
		if (HasUserSelectedNode)
		{
			GenericLayout<GiantNodeScaleItem, IGiantNodeScaleData>? nodeScaleLayout = NodeScaleLayout;
			if (nodeScaleLayout != null && nodeScaleLayout.GetSelectedGridIndex() == nodeIndex)
			{
				CommonRewardPopup? rewardPopup = RewardPopup;
				if (rewardPopup != null && rewardPopup.GetActive())
				{
					RewardPopup?.SetActive(visibility: false);
				}
				else
				{
					OnPreviewNodeReward(nodeIndex, mountItem);
				}
				return;
			}
		}
		HasUserSelectedNode = true;
		SelectedNodeIndex = nodeIndex;
		NodeScaleLayout?.SelectGridProxy(nodeIndex);
		RefreshSelectedNode();
		OnPreviewNodeReward(nodeIndex, mountItem);
	}

	private void OnPreviewNodeReward(int nodeIndex, UUIItem mountItem)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		GiantTotalProgress[] totalNodes = GiantConfig.GetTotalNodes();
		int num = ((nodeIndex < totalNodes.Length) ? totalNodes[nodeIndex].DropId : 0);
		if (num <= 0)
		{
			return;
		}
		bool rewardGot = GiantModel.Instance.GetRewardGot((nodeIndex < totalNodes.Length) ? totalNodes[nodeIndex].Id : 0);
		List<TItem> dropPackagePreviewItemListByIdList = RewardConfig.Instance.GetDropPackagePreviewItemListByIdList(new List<int> { num });
		List<DailyActivityDefine.RewardTuple> list = new List<DailyActivityDefine.RewardTuple>();
		foreach (TItem item in dropPackagePreviewItemListByIdList)
		{
			list.Add(new DailyActivityDefine.RewardTuple
			{
				Id = item.ItemData.ItemId,
				Num = item.Count,
				Received = rewardGot
			});
		}
		if (list.Count != 0)
		{
			RewardPopupData data = new RewardPopupData
			{
				RewardLists = list,
				MountItem = mountItem,
				PosBias = new FVector(0f, (float)GiantDefine.NodeRewardPopupOffsetY, 0f)
			};
			RewardPopup?.Refresh(data);
		}
	}

	private void RefreshSelectedNode()
	{
		int num = ((SelectedNodeIndex >= 0) ? SelectedNodeIndex : 0);
		int activatedNodeIndex = GetActivatedNodeIndex();
		if (HasUserSelectedNode && (IsNodeLocked(num) || IsNodePendingActivate(num)))
		{
			bool locked = IsNodeLocked(num);
			bool active = IsNodePendingActivate(num);
			AttitudeRow?.Refresh(new GiantAttitudeRowData
			{
				Text = GiantConfig.GetNodeAttitudeText(num),
				IconPath = GetMindsetIconPath(num + 1)
			}, new GiantAttitudeRowData
			{
				Text = GiantConfig.GetNodeAssistText(num)
			}, locked, active);
		}
		else if (activatedNodeIndex >= 0)
		{
			AttitudeRow?.Refresh(new GiantAttitudeRowData
			{
				Text = GiantConfig.GetNodeAttitudeText(activatedNodeIndex),
				IconPath = GetMindsetIconPath(activatedNodeIndex + 1)
			}, new GiantAttitudeRowData
			{
				Text = GiantConfig.GetNodeAssistText(activatedNodeIndex)
			}, locked: false, active: false);
		}
		else
		{
			AttitudeRow?.Refresh(new GiantAttitudeRowData
			{
				Text = GiantConfig.GetNodeInitAttitudeText(),
				IconPath = GetMindsetIconPath(0)
			}, new GiantAttitudeRowData
			{
				Text = GiantConfig.GetNodeInitAssistText()
			}, locked: false, active: false);
		}
	}

	private string? GetMindsetIconPath(int level)
	{
		string[] mindsetAttitudeIconsByLevel = GiantDefine.MindsetAttitudeIconsByLevel;
		int num = ((level >= 0) ? ((level >= mindsetAttitudeIconsByLevel.Length) ? (mindsetAttitudeIconsByLevel.Length - 1) : level) : 0);
		return UiResourceConfig.Instance?.GetResourcePath(mindsetAttitudeIconsByLevel[num]);
	}

	private void RefreshSilhouetteNarrative()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int level = (int)(GiantModel.Instance.GetStage(CurrentPicEco) + 1);
		UUIText? text = GetText(14);
		if (text != null)
		{
			text.SetText(GiantConfig.GetSilhouetteNarrative(CurrentPicEco, level), true);
		}
	}

	private void RefreshGiantPic()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int> { 26, 27, 28 };
		for (int i = 0; i < list.Count; i++)
		{
			GiantEcoNetType val = PicEcoList[i];
			UUIItem? item = GetItem(list[i]);
			if (item != null)
			{
				item.SetUIActive(val == CurrentPicEco);
			}
		}
		RefreshSilhouetteNarrative();
	}

	private void RefreshRedDots()
	{
		bool flag = GiantConfig.HasReachedUninteractedNode();
		UUIText? text = GetText(30);
		if (text != null)
		{
			text.SetText(GiantConfig.ResolveLocalTextOrKey(flag ? GiantConfig.GetTextKeyGoBtnActive() : GiantConfig.GetTextKeyGoBtnNormal()), true);
		}
	}

	private void StartPicSwitchTimer()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		TimerHandle? picSwitchTimer = PicSwitchTimer;
		if (picSwitchTimer != null)
		{
			picSwitchTimer.Remove();
		}
		PicSwitchTimer = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(SwitchGiantPicAsync());
		}), (float)GiantConfig.GetMainViewPicSwitchIntervalMs(), 1f, (Stat)null, (string)null, true);
	}

	[AsyncStateMachine(typeof(_003CSwitchGiantPicAsync_003Ed__34))]
	private UniTask SwitchGiantPicAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchGiantPicAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchGiantPicAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private GiantEcoNetType PickWeightedPicEco()
	{
		GiantModel instance = GiantModel.Instance;
		int[] array = new int[PicEcoList.Length];
		for (int i = 0; i < PicEcoList.Length; i++)
		{
			array[i] = GiantConfig.GetPicWeight(PicEcoList[i], (int)(instance.GetStage(PicEcoList[i]) + 1));
		}
		int num = 0;
		int[] array2 = array;
		foreach (int num2 in array2)
		{
			num += num2;
		}
		if (num > 0)
		{
			double num3 = MathUtils.Instance.GetRandomRange(0.0, 1.0) * (double)num;
			for (int k = 0; k < PicEcoList.Length; k++)
			{
				num3 -= (double)array[k];
				if (num3 < 0.0)
				{
					return PicEcoList[k];
				}
			}
			return PicEcoList[PicEcoList.Length - 1];
		}
		return PicEcoList[0];
	}

	private bool IsNodePendingActivate(int nodeIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		GiantModel instance = GiantModel.Instance;
		GiantTotalProgress[] totalNodes = GiantConfig.GetTotalNodes();
		if (nodeIndex < 0 || nodeIndex >= totalNodes.Length)
		{
			return false;
		}
		GiantTotalProgress val = totalNodes[nodeIndex];
		if (instance.GetTotalStableValue() >= (double)val.Goal)
		{
			return !instance.IsNodeInteracted(val.Id);
		}
		return false;
	}

	private int GetActivatedNodeIndex()
	{
		GiantModel instance = GiantModel.Instance;
		double totalStableValue = instance.GetTotalStableValue();
		GiantTotalProgress[] totalNodes = GiantConfig.GetTotalNodes();
		int result = -1;
		for (int i = 0; i < totalNodes.Length; i++)
		{
			if (totalStableValue >= (double)totalNodes[i].Goal && instance.IsNodeInteracted(totalNodes[i].Id))
			{
				result = i;
			}
		}
		return result;
	}

	private int GetReachedNodeIndex()
	{
		double totalStableValue = GiantModel.Instance.GetTotalStableValue();
		int[] totalNodeGoals = GiantConfig.GetTotalNodeGoals();
		int result = -1;
		for (int i = 0; i < totalNodeGoals.Length; i++)
		{
			if (totalStableValue >= (double)totalNodeGoals[i])
			{
				result = i;
			}
		}
		return result;
	}

	private bool IsNodeLocked(int nodeIndex)
	{
		return nodeIndex > GetReachedNodeIndex();
	}

	private void OnClickMindsetEntry(GiantEcoNetType eco)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		GiantSystemQuestOpenParam param = new GiantSystemQuestOpenParam
		{
			EcoType = eco
		};
		UiManager.Instance.OpenView(EUiViewName.GiantSystemQuestView, param);
	}

	private void OnClickBtnGotoInteract()
	{
		GiantModel.Instance.MarkActivatedNodesInteractRead();
		int interactMarkId = GiantConfig.GetInteractMarkId();
		WorldMapViewOpenParams data = new WorldMapViewOpenParams
		{
			MarkId = interactMarkId,
			MarkType = GiantConfig.GetMarkTypeByMarkId(interactMarkId)
		};
		WorldMapController.Instance.OpenView(EOpenMapType.Other, isBattleViewOpen: false, data);
		CloseMe();
	}

	private void OnClickAttitudeRow()
	{
		int selectedNodeIndex = SelectedNodeIndex;
		if (HasUserSelectedNode && IsNodeLocked(selectedNodeIndex))
		{
			ScrollingTipsController.Instance.ShowTipsByText(GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTipsKeyNodeLockedInteract()));
			return;
		}
		if (HasUserSelectedNode && IsNodePendingActivate(selectedNodeIndex))
		{
			ScrollingTipsController.Instance.ShowTipsByText(GiantConfig.ResolveLocalTextOrKey(GiantConfig.GetTipsKeyNodePendingActivate()));
			return;
		}
		int activatedNodeIndex = GetActivatedNodeIndex();
		string nodeAttitudeTipsTextByStage = GiantConfig.GetNodeAttitudeTipsTextByStage((activatedNodeIndex >= 0) ? (activatedNodeIndex + 1) : 0);
		if (nodeAttitudeTipsTextByStage.Length > 0)
		{
			ScrollingTipsController.Instance.ShowTipsByText(nodeAttitudeTipsTextByStage);
		}
	}
}
