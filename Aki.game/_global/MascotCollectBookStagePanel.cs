using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MascotCollectBookStagePanel : UiPanelBase
{
	private enum EMascotCollectBookStagePanelComponent
	{
		InfoLayout,
		InfoItem,
		NameText,
		ScrollBar,
		DetailText,
		UnfinishPanel,
		RewardScrollView,
		RewardItem,
		ConfirmBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitInfoLayout_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MascotCollectBookStagePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MascotCollectBookStagePanel mascotCollectBookStagePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mascotCollectBookStagePanel.InfoLayout.RefreshByDataAsync(mascotCollectBookStagePanel.AreaDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitInfoLayout_003Ed__20>(ref val2, ref this);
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
				if (mascotCollectBookStagePanel.InfoToggleList.Count > 0)
				{
					mascotCollectBookStagePanel.CurSelectAreaToggle = mascotCollectBookStagePanel.InfoToggleList[0];
					mascotCollectBookStagePanel.CurSelectAreaData = mascotCollectBookStagePanel.CurSelectAreaToggle.Data;
					mascotCollectBookStagePanel.CurSelectAreaToggle.OnSelected(fireEvent: true);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPanel_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MascotCollectBookStagePanel _003C_003E4__this;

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
			MascotCollectBookStagePanel mascotCollectBookStagePanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (mascotCollectBookStagePanel.ActivityData == null)
					{
						mascotCollectBookStagePanel.ActivityData = HonamiStoryModel.Instance.GetActivityData();
					}
					if (mascotCollectBookStagePanel.AreaDataList.Count == 0)
					{
						mascotCollectBookStagePanel.InitAreaDataList();
					}
					if (mascotCollectBookStagePanel.CurSelectAreaToggle != null)
					{
						mascotCollectBookStagePanel.CurSelectAreaToggle.OnDeselected(fireEvent: true);
					}
					mascotCollectBookStagePanel.CurSelectAreaToggle = null;
					UniTask val = mascotCollectBookStagePanel.InitInfoLayout();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPanel_003Ed__18>(ref val2, ref this);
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
				mascotCollectBookStagePanel.RefreshDetailPanel();
				mascotCollectBookStagePanel.LevelPlaySequence.PlaySequence("Start");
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

	private HonamiStoryAreaData? CurSelectAreaData;

	private MascotCollectBookStageToggle? CurSelectAreaToggle;

	private List<HonamiStoryAreaData> AreaDataList = new List<HonamiStoryAreaData>();

	private GenericLayout<MascotCollectBookStageToggle, HonamiStoryAreaData> InfoLayout;

	private readonly List<MascotCollectBookStageToggle> InfoToggleList = new List<MascotCollectBookStageToggle>();

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private ButtonItem ConfirmButtonItem;

	private UiBehaviorLevelSequence? LevelPlaySequence;

	private Action? SwitchCallback;

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		LevelPlaySequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(LevelPlaySequence);
	}

	protected override void OnStart()
	{
		InfoLayout = new GenericLayout<MascotCollectBookStageToggle, HonamiStoryAreaData>((UUILayoutBase)(object)GetVerticalLayout(0), CreateInfoItem);
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(6), CreatePropItem);
		ConfirmButtonItem = new ButtonItem(GetItem(8));
		ConfirmButtonItem.SetFunction(OnClickConfirm);
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Stadtage_Switch_2")
		{
			RefreshDetailPanel();
		}
	}

	private MascotCollectBookStageToggle CreateInfoItem()
	{
		MascotCollectBookStageToggle mascotCollectBookStageToggle = new MascotCollectBookStageToggle();
		mascotCollectBookStageToggle.BindStageToggleClick(OnStageToggleClick);
		InfoToggleList.Add(mascotCollectBookStageToggle);
		return mascotCollectBookStageToggle;
	}

	private ActivitySmallItemGrid CreatePropItem()
	{
		return new ActivitySmallItemGrid();
	}

	[AsyncStateMachine(typeof(_003CInitPanel_003Ed__18))]
	public UniTask InitPanel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPanel_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPanel_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitAreaDataList()
	{
		AreaDataList = ActivityData.GetHonamiStoryMascotAreaDataList();
	}

	[AsyncStateMachine(typeof(_003CInitInfoLayout_003Ed__20))]
	private UniTask InitInfoLayout()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitInfoLayout_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitInfoLayout_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshDetailPanel()
	{
		if (CurSelectAreaData == null)
		{
			return;
		}
		GetText(2).ShowTextNew(CurSelectAreaData.Name);
		EHonamiStoryCollectState collectMascotState = CurSelectAreaData.CollectMascotState;
		GetItem(5).SetUIActive(collectMascotState == EHonamiStoryCollectState.Unfinished);
		((UUIItem)GetText(4)).SetUIActive(collectMascotState != EHonamiStoryCollectState.Unfinished);
		GetText(4).ShowTextNew(CurSelectAreaData.Desc);
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(CurSelectAreaData.DropId);
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem item2 in dropPackagePreviewItemList)
		{
			ItemGridData item = new ItemGridData
			{
				Item = item2,
				HasClaimed = (collectMascotState == EHonamiStoryCollectState.GotReward)
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
		ConfirmButtonItem.SetUiActive(collectMascotState != EHonamiStoryCollectState.GotReward);
		ConfirmButtonItem.SetEnableClick(collectMascotState == EHonamiStoryCollectState.Finished);
		ConfirmButtonItem.SetRedDotVisible(collectMascotState == EHonamiStoryCollectState.Finished);
		if (HonamiStoryDefine.Instance.honamiCollectStateMap.TryGetValue(collectMascotState, out string value))
		{
			ConfirmButtonItem.SetShowText(value);
		}
	}

	public void BindSwitchCallback(Action callback)
	{
		SwitchCallback = callback;
	}

	public void CloseWithSequence()
	{
		LevelPlaySequence.PlaySequence("Close");
	}

	private void OnStageToggleClick(MascotCollectBookStageToggle areaSecretItem)
	{
		if (CurSelectAreaToggle != areaSecretItem)
		{
			CurSelectAreaToggle?.OnDeselected(fireEvent: true);
			CurSelectAreaToggle = areaSecretItem;
			CurSelectAreaData = areaSecretItem.Data;
			SwitchCallback?.Invoke();
			LevelPlaySequence.PlaySequence("Switch_2");
		}
	}

	private void OnClickConfirm(int _)
	{
		if (CurSelectAreaData != null)
		{
			HonamiStoryController.Instance.SendHonamiStoryAreaSecretRewardRequest(CurSelectAreaData.Id, () =>
			{
				CurSelectAreaToggle.Refresh(CurSelectAreaToggle.Data, isSelected: true, 0);
				RefreshDetailPanel();
			});
		}
	}
}
