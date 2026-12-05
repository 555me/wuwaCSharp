using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MascotCollectBookMascotPanel : UiPanelBase
{
	private enum EMascotCollectBookMascotPanel
	{
		InfoLayout,
		InfoItem,
		NumberText,
		NameText,
		LocationText,
		FeatureText,
		ClueText,
		RewardScrollView,
		RewardItem,
		ConfirmBtn,
		GotTagItem,
		PictureTexture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitInfoLayout_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MascotCollectBookMascotPanel _003C_003E4__this;

		private List<IMascotCollectInfoData> _003CinfoDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MascotCollectBookMascotPanel mascotCollectBookMascotPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CinfoDataList_003E5__2 = new List<IMascotCollectInfoData>();
					Dictionary<int, List<HonamiStoryMascotData>>.Enumerator enumerator = mascotCollectBookMascotPanel.MascotDataMapByAreaId.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							var (id, mascotDataList) = enumerator.Current;
							HonamiStoryAreaData honamiStoryAreaData = mascotCollectBookMascotPanel.ActivityData.GetHonamiStoryAreaData(id);
							MascotCollectInfoData item = new MascotCollectInfoData
							{
								AreaData = honamiStoryAreaData,
								MascotDataList = mascotDataList
							};
							_003CinfoDataList_003E5__2.Add(item);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = mascotCollectBookMascotPanel.MascotToggleLayout.RefreshByDataAsync(_003CinfoDataList_003E5__2);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitInfoLayout_003Ed__22>(ref val2, ref this);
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
				if (_003CinfoDataList_003E5__2.Count > 0 && _003CinfoDataList_003E5__2[0].MascotDataList.Count > 0)
				{
					mascotCollectBookMascotPanel.CurSelectMascotData = _003CinfoDataList_003E5__2[0].MascotDataList[0];
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinfoDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinfoDataList_003E5__2 = null;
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
	private struct _003CInitPanel_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MascotCollectBookMascotPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MascotCollectBookMascotPanel mascotCollectBookMascotPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (mascotCollectBookMascotPanel.ActivityData == null)
					{
						mascotCollectBookMascotPanel.ActivityData = HonamiStoryModel.Instance.GetActivityData();
					}
					if (mascotCollectBookMascotPanel.MascotDataMapByAreaId.Count == 0)
					{
						mascotCollectBookMascotPanel.InitMapData();
					}
					if (mascotCollectBookMascotPanel.CurSelectMascotItem != null)
					{
						mascotCollectBookMascotPanel.CurSelectMascotItem.OnDeselected(fireEvent: true);
					}
					mascotCollectBookMascotPanel.CurSelectMascotItem = null;
					UniTask val = mascotCollectBookMascotPanel.InitInfoLayout();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPanel_003Ed__20>(ref val2, ref this);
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
				mascotCollectBookMascotPanel.InitMascotToggleList();
				mascotCollectBookMascotPanel.RefreshDetailPanel();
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

	private HonamiStoryActivityData ActivityData;

	private HonamiStoryMascotData? CurSelectMascotData;

	private MascotCollectBookMascotToggle? CurSelectMascotItem;

	private readonly Dictionary<int, List<HonamiStoryMascotData>> MascotDataMapByAreaId = new Dictionary<int, List<HonamiStoryMascotData>>();

	private GenericLayout<MascotCollectBookInfoItem, IMascotCollectInfoData> MascotToggleLayout;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private ButtonItem ConfirmButtonItem;

	private readonly List<MascotCollectBookMascotToggle> MascotToggleList = new List<MascotCollectBookMascotToggle>();

	private Action? SwitchCallback;

	private bool WaitRewardViewClose;

	private UiBehaviorLevelSequence? LevelPlaySequence;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		LevelPlaySequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(LevelPlaySequence);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Add(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
		MascotToggleLayout = new GenericLayout<MascotCollectBookInfoItem, IMascotCollectInfoData>((UUILayoutBase)(object)GetVerticalLayout(0), CreateMascotInfoItem);
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(7), CreatePropItem);
		ConfirmButtonItem = new ButtonItem(GetItem(9));
		ConfirmButtonItem.SetFunction(OnClickConfirm);
	}

	protected override void OnBeforeShow()
	{
		LevelPlaySequence.PlaySequence("Start");
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
		EventSystem.Instance.Remove(EEventName.OnCloseRewardView, (Action)OnCloseRewardView);
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (param == "Info_Switch_2")
		{
			RefreshDetailPanel();
		}
		if (param == "PnlHead_Refresh" && CurSelectMascotData != null)
		{
			HonamiStoryMascot value = CurSelectMascotData.Config.Value;
			SetTextureShowUntilLoaded(value.Picture, GetTexture(11));
		}
	}

	private MascotCollectBookInfoItem CreateMascotInfoItem()
	{
		MascotCollectBookInfoItem mascotCollectBookInfoItem = new MascotCollectBookInfoItem();
		mascotCollectBookInfoItem.BindMascotToggleClick(OnMascotToggleClick);
		return mascotCollectBookInfoItem;
	}

	private ActivitySmallItemGrid CreatePropItem()
	{
		return new ActivitySmallItemGrid();
	}

	[AsyncStateMachine(typeof(_003CInitPanel_003Ed__20))]
	public UniTask InitPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPanel_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPanel_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitMapData()
	{
		MascotDataMapByAreaId.Clear();
		foreach (HonamiStoryAreaData honamiStoryMascotAreaData in ActivityData.GetHonamiStoryMascotAreaDataList())
		{
			List<HonamiStoryMascotData> honamiStoryMascotDataListByAreaId = ActivityData.GetHonamiStoryMascotDataListByAreaId(honamiStoryMascotAreaData.Id);
			if (honamiStoryMascotDataListByAreaId.Count != 0)
			{
				MascotDataMapByAreaId[honamiStoryMascotAreaData.Id] = honamiStoryMascotDataListByAreaId;
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitInfoLayout_003Ed__22))]
	private UniTask InitInfoLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitInfoLayout_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitInfoLayout_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitMascotToggleList()
	{
		List<MascotCollectBookInfoItem> layoutItemList = MascotToggleLayout.GetLayoutItemList();
		MascotToggleList.Clear();
		foreach (MascotCollectBookInfoItem item in layoutItemList)
		{
			foreach (MascotCollectBookMascotToggle mascotToggle in item.GetMascotToggleList())
			{
				MascotToggleList.Add(mascotToggle);
			}
		}
		if (MascotToggleList.Count > 0)
		{
			CurSelectMascotItem = MascotToggleList[0];
			CurSelectMascotItem.OnSelected(fireEvent: true);
		}
	}

	private void RefreshDetailPanel()
	{
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectMascotData == null)
		{
			return;
		}
		HonamiStoryMascotData curSelectMascotData = CurSelectMascotData;
		HonamiStoryAreaData honamiStoryAreaData = ActivityData.GetHonamiStoryAreaData(curSelectMascotData.AreaId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "HonamiStory_Mascot_Number_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(curSelectMascotData.Id));
		GetText(3).ShowTextNew(curSelectMascotData.Name);
		GetText(4).ShowTextNew(honamiStoryAreaData.Name);
		GetText(5).ShowTextNew(curSelectMascotData.FeatureDesc);
		GetText(6).ShowTextNew(curSelectMascotData.ClueDesc);
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(curSelectMascotData.DropId))
		{
			ItemGridData item = new ItemGridData
			{
				Item = dropPackagePreviewItem,
				HasClaimed = (curSelectMascotData.State == EHonamiStoryCollectState.GotReward)
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
		EHonamiStoryCollectState state = curSelectMascotData.State;
		ConfirmButtonItem.SetUiActive(state != EHonamiStoryCollectState.GotReward);
		ConfirmButtonItem.SetEnableClick(state == EHonamiStoryCollectState.Finished);
		ConfirmButtonItem.SetRedDotVisible(state == EHonamiStoryCollectState.Finished);
		if (HonamiStoryDefine.Instance.honamiCollectStateMap.TryGetValue(state, out string value))
		{
			ConfirmButtonItem.SetShowText(value);
		}
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryMascotUnlockSet) ?? new HashSet<int>();
		if (hashSet.Contains(curSelectMascotData.Id))
		{
			LevelPlaySequence?.PlaySequence("PnlHead_Refresh");
			hashSet.Remove(curSelectMascotData.Id);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStoryMascotUnlockSet, hashSet);
		}
		else if (state == EHonamiStoryCollectState.Finished || state == EHonamiStoryCollectState.GotReward)
		{
			HonamiStoryMascot value2 = curSelectMascotData.Config.Value;
			SetTextureShowUntilLoaded(value2.Picture, GetTexture(11));
		}
		else
		{
			SetTextureShowUntilLoaded("/Game/Aki/UI/UIResources/UiActivity/Image/Activity28/HonamiStory/HonamiStoryHead/T_HonamiStoryHeadAEmpty.T_HonamiStoryHeadAEmpty", GetTexture(11));
		}
		GetItem(10).SetUIActive(state == EHonamiStoryCollectState.GotReward);
	}

	public void BindSwitchCallback(Action callback)
	{
		SwitchCallback = callback;
	}

	public void CloseWithSequence()
	{
		LevelPlaySequence.PlaySequence("Close");
	}

	private void OnMascotToggleClick(MascotCollectBookMascotToggle selectedMascotItem)
	{
		if (CurSelectMascotItem != selectedMascotItem)
		{
			CurSelectMascotItem?.OnDeselected(fireEvent: true);
			CurSelectMascotItem = selectedMascotItem;
			CurSelectMascotData = selectedMascotItem.Data;
			SwitchCallback?.Invoke();
			LevelPlaySequence.PlaySequence("Switch_2");
		}
	}

	private void OnClickConfirm(int _)
	{
		if (CurSelectMascotData == null)
		{
			return;
		}
		HonamiStoryMascotData curSelectMascotData = CurSelectMascotData;
		if (curSelectMascotData.State == EHonamiStoryCollectState.Finished)
		{
			HonamiStoryController.Instance.SendHonamiStoryMascotRewardRequest(curSelectMascotData.Id, () =>
			{
				WaitRewardViewClose = true;
			});
		}
	}

	private void PlayStampSequence()
	{
		WaitRewardViewClose = false;
		CurSelectMascotItem.Refresh(CurSelectMascotItem.Data, isSelected: true, 0);
		RefreshDetailPanel();
		LevelPlaySequence.PlaySequence("Stamp");
	}

	private void OnCloseRewardView()
	{
		if (WaitRewardViewClose)
		{
			PlayStampSequence();
		}
	}
}
