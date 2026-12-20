using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Motorcycle.Model;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleDiyEditFrameTabView : UiTabViewBase, IMotorcycleDiyEditTabViewRegister, IMotorcycleDiyTabViewRegister
{
	private class EMotorFrameTabViewComponent
	{
		public const int LoopScrollView = 0;

		public const int SVContent = 1;

		public const int TogMotorDiyFrameItem = 2;

		public const int BtnOverview = 3;

		public const int TxtTitle = 4;

		public const int LockItem = 5;

		public const int TxtSubTitle = 6;

		public const int TitleGetItem = 7;

		public const int BtnJump = 8;

		public const int TipsItem = 9;

		public const int TxtTipsName = 10;

		public const int TxtJump = 11;

		public const int NormalPanel = 12;

		public const int EditPresetPanel = 13;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleDiyEditFrameTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleDiyEditFrameTabView motorcycleDiyEditFrameTabView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleDiyEditFrameTabView.EditPresetPanel = new MotorcycleDiyEditPresetPanel();
					MotorcycleDiyEditPresetPanel? editPresetPanel = motorcycleDiyEditFrameTabView.EditPresetPanel;
					AActor owner = ((UActorComponent)motorcycleDiyEditFrameTabView.GetItem(13)).GetOwner();
					UniTask val = editPresetPanel.CreateThenShowByActorAsync((owner is AUIBaseActor) ? owner : null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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

	private LoopScrollView<MotorcycleDiyEditFrameItem, MotorcycleDiyEditFrameItemData>? FrameScrollView;

	private List<MotorcycleDiyEditFrameItemData> CachedFrameDataList = new List<MotorcycleDiyEditFrameItemData>();

	private UUIExtendToggle? CurrentSelectToggle;

	private MotorcycleDiyEditPresetPanel? EditPresetPanel;

	public Func<SkeletalObserverHandle?>? GetModelHandle { get; set; }

	public Action<int>? OnTabCameraClick { get; set; }

	public Action<EOutlookType, int, int>? OnSelectItemClick { get; set; }

	public Func<MotorcycleDiyPresetData?>? GetLocalPresetData { get; set; }

	public Action<EOutlookType, bool>? OnEditPresetChanged { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		FrameScrollView = new LoopScrollView<MotorcycleDiyEditFrameItem, MotorcycleDiyEditFrameItemData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateFrameItem, isAsync: true);
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
		GetItem(12).SetUIActive(true);
		EditPresetPanel?.SetUiActive(visibility: false);
	}

	protected override void OnBeforeShow()
	{
		RefreshScrollViewByData(isNeedRefresh: true);
		OnTabCameraClick?.Invoke(0);
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.MotorDiyInfoUpdate, (Action)OnFrameInfoUpdate);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.MotorDiyInfoUpdate, (Action)OnFrameInfoUpdate);
	}

	private MotorcycleDiyEditFrameItem CreateFrameItem()
	{
		return new MotorcycleDiyEditFrameItem
		{
			OnClickToggleBack = OnClickFrame
		};
	}

	public void RefreshItemScrollView()
	{
		if (FrameScrollView != null)
		{
			RefreshScrollViewByData(isNeedRefresh: true);
		}
	}

	private List<MotorcycleDiyEditFrameItemData> GetFrameItemDataList()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		List<MotorcycleDiyEditFrameItemData> list = new List<MotorcycleDiyEditFrameItemData>();
		foreach (int item2 in MotorcycleDiyModel.Instance.GetCanUseFrameIdsInRegion())
		{
			Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(item2);
			if (motorFrameConfig.HasValue)
			{
				EOutLookState frameState = MotorcycleDiyModel.Instance.GetFrameState(item2);
				bool flag = MotorcycleDiyModel.Instance.HasFrame(item2);
				if ((frameState != EOutLookState.IsHide) & flag)
				{
					MotorcycleDiyEditFrameItemData motorcycleDiyEditFrameItemData = new MotorcycleDiyEditFrameItemData
					{
						ItemId = item2
					};
					MotorFrame value = motorFrameConfig.Value;
					motorcycleDiyEditFrameItemData.QualityId = value.QualityId;
					value = motorFrameConfig.Value;
					motorcycleDiyEditFrameItemData.SortIndex = value.SortIndex;
					motorcycleDiyEditFrameItemData.IsDefault = item2 == MotorcycleDiyModel.Instance.GetDefaultFrameId();
					MotorcycleDiyEditFrameItemData item = motorcycleDiyEditFrameItemData;
					list.Add(item);
				}
			}
		}
		return list;
	}

	private int SortFrameItemFunc(MotorcycleDiyEditFrameItemData dataA, MotorcycleDiyEditFrameItemData dataB)
	{
		int num = ((!dataA.IsDefault) ? 1 : 0);
		int num2 = ((!dataB.IsDefault) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		EOutLookState frameState = MotorcycleDiyModel.Instance.GetFrameState(dataA.ItemId);
		EOutLookState frameState2 = MotorcycleDiyModel.Instance.GetFrameState(dataB.ItemId);
		if (frameState != frameState2)
		{
			return frameState - frameState2;
		}
		int qualityId = dataA.QualityId;
		int qualityId2 = dataB.QualityId;
		if (qualityId != qualityId2)
		{
			return qualityId2 - qualityId;
		}
		return dataB.SortIndex - dataA.SortIndex;
	}

	private void RefreshScrollViewByData(bool isNeedRefresh)
	{
		if (isNeedRefresh)
		{
			List<MotorcycleDiyEditFrameItemData> frameDataList = GetFrameItemDataList();
			frameDataList.Sort(SortFrameItemFunc);
			FrameScrollView.RefreshByData(frameDataList, keepContentPosition: true, () =>
			{
				AutoSelectGridByDataList(frameDataList);
			});
			CachedFrameDataList = frameDataList;
		}
		else
		{
			FrameScrollView.RefreshByData(CachedFrameDataList, keepContentPosition: true);
		}
	}

	private void AutoSelectGridByDataList(List<MotorcycleDiyEditFrameItemData> frameDataList)
	{
		int gridIndex = 0;
		int selectFrameId = 0;
		int selectedFrameId = MotorcycleDiyModel.Instance.GetSelectedFrameId();
		if (selectedFrameId != 0)
		{
			selectFrameId = selectedFrameId;
		}
		int num = frameDataList.FindIndex((MotorcycleDiyEditFrameItemData frameData) => frameData.ItemId == selectFrameId);
		if (num >= 0)
		{
			gridIndex = num;
		}
		if (!FrameScrollView.IsGridDisplaying(gridIndex))
		{
			FrameScrollView.ScrollToGridIndex(gridIndex, playGridAnim: false);
		}
		FrameScrollView.DeselectCurrentGridProxy();
		FrameScrollView.SelectGridProxy(gridIndex);
	}

	private void OnFrameInfoUpdate()
	{
		RefreshScrollViewByData(isNeedRefresh: false);
	}

	private void OnClickFrame(int frameId, UUIExtendToggle toggle, UUIItem newItem)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleDiyModel instance = MotorcycleDiyModel.Instance;
		if (instance.GetFrameState(frameId) == EOutLookState.IsBan)
		{
			toggle.SetToggleState((EToggleState)0, false, false, false);
			(string, string)? banTips = instance.GetBanTips(EOutlookType.Frame, frameId);
			if (banTips.HasValue)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MotorDIYWarning01", banTips.Value.Item1, banTips.Value.Item2);
			}
			return;
		}
		if (CurrentSelectToggle != null)
		{
			CurrentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		CurrentSelectToggle.SetToggleState((EToggleState)1, false, false, false);
		List<int> selectedStickerIdList = MotorcycleDiyModel.Instance.GetSelectedStickerIdList();
		List<int> selectedDecorationIdList = MotorcycleDiyModel.Instance.GetSelectedDecorationIdList();
		MotorcycleUiModelParam param = new MotorcycleUiModelParam
		{
			FrameId = frameId,
			StickerIds = selectedStickerIdList.ToArray(),
			DecorationIds = selectedDecorationIdList.ToArray()
		};
		MotorcycleUiModelUtil.Instance.LoadMotorByParam(GetModelHandle?.Invoke(), param);
		instance.SetSelectFrame(frameId);
		MotorcycleDiyPresetData motorcycleDiyPresetData = GetLocalPresetData?.Invoke();
		OnEditPresetChanged?.Invoke(EOutlookType.Frame, motorcycleDiyPresetData != null && frameId != motorcycleDiyPresetData.FrameId);
		OnSelectItemClick?.Invoke(EOutlookType.Frame, 0, frameId);
		RefreshScrollViewByData(isNeedRefresh: false);
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(9);
		UUIItem item3 = GetItem(7);
		UUIButtonComponent? button = GetButton(8);
		UUIText text = GetText(4);
		UUIText text2 = GetText(6);
		item.SetUIActive(false);
		item2.SetUIActive(false);
		item3.SetUIActive(false);
		((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		Nullable motorFrameConfig = MotorDiyConfig.Instance.GetMotorFrameConfig(frameId);
		if (motorFrameConfig.HasValue)
		{
			LguiUtil instance2 = LguiUtil.Instance;
			MotorFrame value = motorFrameConfig.Value;
			instance2.SetLocalTextNew(text2, value.SubTitle);
			LguiUtil instance3 = LguiUtil.Instance;
			value = motorFrameConfig.Value;
			instance3.SetLocalTextNew(text, value.Title);
		}
	}
}
