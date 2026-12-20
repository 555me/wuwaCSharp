using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MechaDiyRecommendedPresetExpandView : UiViewBase
{
	private enum EComponents
	{
		BackBtn,
		MaskBtn,
		LoopScroll,
		MechaSkinItem,
		ContentItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnPlayingStartSequenceAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MechaDiyRecommendedPresetExpandView _003C_003E4__this;

		private void MoveNext()
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			MechaDiyRecommendedPresetExpandView mechaDiyRecommendedPresetExpandView = _003C_003E4__this;
			try
			{
				UActorComponent componentByClass = ((UActorComponent)mechaDiyRecommendedPresetExpandView.GetItem(4)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
				UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
				if (obj != null)
				{
					((UUIInturnAnimController)obj).Play("", -1, false);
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

	private MechaDiyRecommendedPresetExpandViewData? ViewData;

	private LoopScrollView<MechaDiyRecommendedPresetExpandItem, MechaPresetPlanData>? PresetScroll;

	public MechaDiyRecommendedPresetExpandView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBack));
		num++;
		span2[num] = (1, new Action(OnClickBack));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ViewData = OpenParam as MechaDiyRecommendedPresetExpandViewData;
		InitPresetList();
		ReloadPresetList();
	}

	[AsyncStateMachine(typeof(_003COnPlayingStartSequenceAsync_003Ed__6))]
	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnPlayingStartSequenceAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnPlayingStartSequenceAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		PresetScroll?.ClearGridProxies();
		PresetScroll = null;
		ViewData = null;
	}

	public void Refresh(MechaDiyRecommendedPresetExpandViewData viewData)
	{
		ViewData = viewData;
		ReloadPresetList();
	}

	private void InitPresetList()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(2);
		AActor owner = ((UActorComponent)GetItem(3)).GetOwner();
		PresetScroll = new LoopScrollView<MechaDiyRecommendedPresetExpandItem, MechaPresetPlanData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreatePresetItem);
	}

	private MechaDiyRecommendedPresetExpandItem CreatePresetItem()
	{
		MechaDiyRecommendedPresetExpandItem mechaDiyRecommendedPresetExpandItem = new MechaDiyRecommendedPresetExpandItem();
		mechaDiyRecommendedPresetExpandItem.SetClickCallback(OnPresetItemClicked);
		return mechaDiyRecommendedPresetExpandItem;
	}

	private void ReloadPresetList()
	{
		PresetScroll?.RefreshByData(ViewData?.PresetData.GetPresetPlans() ?? Array.Empty<MechaPresetPlanData>(), keepContentPosition: false, ScrollToSelectedPreset);
	}

	private void ScrollToSelectedPreset()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDestroyOrDestroying && ViewData != null && PresetScroll != null)
		{
			int curIndex = ViewData.PresetData.GetCurIndex();
			if (curIndex >= 0 && curIndex < ViewData.PresetData.GetPresetPlans().Count)
			{
				UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(2);
				bool flag = ((UUIScrollViewComponent)loopScrollViewComponent).ContentUIItem.Get().GetHeight() <= ((UUIScrollViewWithScrollbarComponent)loopScrollViewComponent).GetViewport().GetUIItem().GetHeight();
				PresetScroll.ScrollToGridIndexLate((!flag) ? curIndex : 0, playGridAnim: false);
			}
		}
	}

	private void OnPresetItemClicked(int index, int presetId)
	{
		ViewData?.SelectCallback(index, presetId);
	}

	private void OnClickBack()
	{
		CloseMe();
	}
}
