using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiComponent;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using FilterDefine;
using UnrealEngine;

public class VisionEquipmentView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		MainVisionItem,
		SubVisionItem1,
		SubVisionItem2,
		SubVisionItem3,
		SubVisionItem4,
		CostTextBack,
		Scroller,
		CaptionItem,
		LoopItem,
		FilterItem,
		AttributePanelOne,
		AttributePanelTwo,
		Filter,
		Sort,
		BgBlack,
		DragPanel,
		DragItem,
		HeadListLayout,
		LongPressItem,
		LongPressBar,
		SwitchCostTab,
		SimplyToggle,
		SuitFilter,
		TabItem1,
		TabItem2,
		TabItem3,
		TabItem4,
		MonsterSkinBtn,
		ButtonRedDot,
		CompareButton,
		CostTextFront,
		MonsterSkinBtnRedDot,
		JumpVisionRecoveryButton,
		RecommendPanel,
		RecommendToggle,
		EmptyItem,
		PnlRoleVisionPrefabInfo,
		PnlCurrentElement
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDoCeaseAnimationAndResetView_003Ed__173 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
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
						goto IL_0139;
					}
					visionEquipmentView.RoleVisionItem[visionEquipmentView.CurrentAnimationTargetIndex].GetRootItem().SetAsFirstHierarchy();
					visionEquipmentView.VisionDragItem[visionEquipmentView.CurrentAnimationSourceIndex].SetToNormalParent();
					visionEquipmentView.SetIndexVisionMoveState(visionEquipmentView.CurrentAnimationSourceIndex, state: false);
					visionEquipmentView.SetIndexVisionMoveState(visionEquipmentView.CurrentAnimationTargetIndex, state: false);
					val2 = visionEquipmentView.PlayCeaseAnimation(visionEquipmentView.CurrentAnimationSourceIndex);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoCeaseAnimationAndResetView_003Ed__173>(ref val, ref this);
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
				visionEquipmentView.SetIndexVisionAnimateState(visionEquipmentView.CurrentAnimationSourceIndex, state: false);
				visionEquipmentView.SetIndexVisionAnimateState(visionEquipmentView.CurrentAnimationTargetIndex, state: false);
				val2 = visionEquipmentView.ResetVisionPosition(playBackToStartPositionAnimation: false);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoCeaseAnimationAndResetView_003Ed__173>(ref val, ref this);
					return;
				}
				goto IL_0139;
				IL_0139:
				val.GetResult();
				visionEquipmentView.RefreshOnEquip();
				visionEquipmentView.SetCurrentSelectIndex(visionEquipmentView.CurrentAnimationTargetIndex);
				visionEquipmentView.RefreshVisionBySelectIndex(meshChangeGoldEffect: true, needResetScrollerWhenUniqueIdZero: true, needScrollToItem: false);
				UiLayer.Instance.SetShowMaskLayer("OnEquipVision", show: false);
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
	private struct _003CDoFailCeaseAnimation_003Ed__155 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentView _003C_003E4__this;

		public int index;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					visionEquipmentView.CurrentAnimationTargetIndex = index;
					visionEquipmentView.SetIndexVisionMoveState(visionEquipmentView.CurrentAnimationSourceIndex, state: false);
					visionEquipmentView.SetIndexVisionMoveState(visionEquipmentView.CurrentAnimationTargetIndex, state: false);
					UniTask val = visionEquipmentView.PlayCeaseAnimation(index);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoFailCeaseAnimation_003Ed__155>(ref val2, ref this);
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
				visionEquipmentView.SetIndexVisionAnimateState(visionEquipmentView.CurrentAnimationSourceIndex, state: false);
				visionEquipmentView.SetIndexVisionAnimateState(visionEquipmentView.CurrentAnimationTargetIndex, state: false);
				visionEquipmentView.ResetVisionPosition(playBackToStartPositionAnimation: false);
				visionEquipmentView.FailAnimationPromise.SetResult(true);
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
	private struct _003CInitVisionTabItem_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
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
						goto IL_01c0;
					}
					for (int i = 0; i <= 4; i++)
					{
						RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(visionEquipmentView.RoleId);
						RoleVisionDragHeadItem item = new RoleVisionDragHeadItem(visionEquipmentView.GetItem(i), (EPhantomItemIndex)i, roleInstanceById, needRedDot: false, needShowOccupyDetail: false, visionEquipmentView.Source);
						visionEquipmentView.RoleVisionItem.Add(item);
					}
					visionEquipmentView.VisionEquipmentDragItem = new VisionEquipmentDragItem(visionEquipmentView.GetItem(16));
					val2 = visionEquipmentView.VisionEquipmentDragItem.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitVisionTabItem_003Ed__78>(ref val, ref this);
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
				visionEquipmentView.VisionEquipmentDragItem.SetActive(visibility: false);
				visionEquipmentView.ScrollVisionDragItem = new VisionCommonDragItem(visionEquipmentView.VisionEquipmentDragItem.GetRootItem(), visionEquipmentView.VisionEquipmentDragItem.GetDragComponent(), visionEquipmentView.GetItem(15), EPhantomItemIndex.Special);
				visionEquipmentView.GetItem(16).SetUIActive(false);
				List<UniTask> list = new List<UniTask>();
				List<RoleVisionCommonItem>.Enumerator enumerator = visionEquipmentView.RoleVisionItem.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						RoleVisionCommonItem current = enumerator.Current;
						list.Add(current.Init());
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitVisionTabItem_003Ed__78>(ref val, ref this);
					return;
				}
				goto IL_01c0;
				IL_01c0:
				val.GetResult();
				enumerator = visionEquipmentView.RoleVisionItem.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						RoleVisionCommonItem value = enumerator.Current;
						VisionCommonDragItem visionCommonDragItem = new VisionCommonDragItem(value.GetRootItem(), value.GetDragComponent(), visionEquipmentView.GetItem(15), (EPhantomItemIndex)value.GetCurrentIndex());
						visionEquipmentView.VisionDragItem.Add(visionCommonDragItem);
						visionCommonDragItem.SetOnDragAnimationStartFunction(value.OnDragItemDragBegin);
						visionCommonDragItem.SetOnDragAnimationEndFunction(value.OnDragItemDragEnd);
						visionCommonDragItem.SetOnOverlayCallBack(value.OnOverlay);
						visionCommonDragItem.SetOnUnOverlayCallBack(value.OnUnOverlay);
						visionCommonDragItem.SetMoveToScrollViewCallBack(value.OnScrollToScrollView);
						visionCommonDragItem.SetRemoveFromScrollViewCallBack((int _) =>
						{
							value.OnRemoveFromScrollView(0);
						});
						value.SetShowType(1);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<VisionCommonDragItem>.Enumerator enumerator2 = visionEquipmentView.VisionDragItem.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						VisionCommonDragItem current2 = enumerator2.Current;
						current2.SetOnClickCallBack(visionEquipmentView.OnClickVisionAndRefreshVisionView);
						current2.SetOnClickFailCallBack(visionEquipmentView.OnClickFailVision);
						current2.SetDragCheckItem(visionEquipmentView.VisionDragItem);
						current2.SetDragSuccessCallBack(visionEquipmentView.OnDragEndCallBack);
						current2.SetPointerDownCallBack(visionEquipmentView.OnPointerDownCallBack);
						current2.SetOnBeginDragCall(visionEquipmentView.OnBeginDrag);
						current2.SetEndDragWhenOnScrollViewCallBack(visionEquipmentView.OnMoveToScrollViewDragEndCallBack);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				visionEquipmentView.ScrollVisionDragItem.SetDragCheckItem(visionEquipmentView.VisionDragItem);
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
	private struct _003COnBeforeStartAsync_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					IVisionEquipmentViewOpenParam visionEquipmentViewOpenParam = visionEquipmentView.OpenParam as IVisionEquipmentViewOpenParam;
					visionEquipmentView.RoleId = visionEquipmentViewOpenParam.RoleId;
					visionEquipmentView.PresetSelectIndexInternal = visionEquipmentViewOpenParam.SelectIndex;
					if (visionEquipmentViewOpenParam.Source.HasValue)
					{
						visionEquipmentView.Source = visionEquipmentViewOpenParam.Source.Value;
					}
					visionEquipmentView.VisionDetailComponent = new VisionDetailComponent(visionEquipmentView.GetItem(10));
					visionEquipmentView.VisionDetailComponentCompare = new VisionDetailComponent(visionEquipmentView.GetItem(11));
					visionEquipmentView.VisionEquipmentRecommendItem = new VisionEquipmentRecommendItem();
					visionEquipmentView.VisionEquipmentRecommendItem.BindOnChangeAttrCallBack(visionEquipmentView.OnChangeSelectRecommendAttr);
					visionEquipmentView.VisionEquipmentRecommendItem.OnDeselectMainPhantomCallback = visionEquipmentView.OnDeselectMainPhantomCallback;
					visionEquipmentView.VisionEquipmentRecommendItem.OnMainPhantomFilterChanged = visionEquipmentView.OnMainPhantomFilterChanged;
					visionEquipmentView.VisionEquipmentRecommendItem.OnSelectAllCallback = visionEquipmentView.OnSelectAllCallback;
					visionEquipmentView.MultiSelectDropDown = new MultiSelectDropDown<int, int>(visionEquipmentView.GetItem(22), visionEquipmentView.CreateDropDownItem, visionEquipmentView.CreateTitleItem);
					visionEquipmentView.VisionEquipmentRecommendFetterGroupView = new VisionEquipmentRecommendFetterGroupView();
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						visionEquipmentView.VisionDetailComponent.Init(),
						visionEquipmentView.VisionDetailComponentCompare.Init(),
						visionEquipmentView.InitVisionTabItem(),
						visionEquipmentView.VisionEquipmentRecommendItem.CreateByActorAsync(((UActorComponent)visionEquipmentView.GetItem(33)).GetOwner()),
						visionEquipmentView.MultiSelectDropDown.Init(),
						visionEquipmentView.VisionEquipmentRecommendFetterGroupView.CreateThenShowByActorAsync(((UActorComponent)visionEquipmentView.GetItem(37)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__76>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCeaseAnimation_003Ed__156 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentView _003C_003E4__this;

		public int index;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013f;
				}
				visionEquipmentView.VisionDragItem[index].SetToTargetParentAndSetStretch(visionEquipmentView.RoleVisionItem[visionEquipmentView.CurrentAnimationTargetIndex].GetRootItem());
				visionEquipmentView.VisionDragItem[visionEquipmentView.CurrentAnimationTargetIndex].SetToTargetParentAndSetStretch(visionEquipmentView.RoleVisionItem[index].GetRootItem());
				visionEquipmentView.VisionDragItem[index].DoCeaseSequence();
				if (visionEquipmentView.CurrentAnimationTargetIndex != index && visionEquipmentView.VisionDragItem[visionEquipmentView.CurrentAnimationTargetIndex].GetCurrentData() != null)
				{
					visionEquipmentView.VisionDragItem[visionEquipmentView.CurrentAnimationTargetIndex].DoCeaseSequence();
				}
				if (visionEquipmentView.VisionDragItem[index].GetCeaseAnimationPromise() != null)
				{
					val = visionEquipmentView.VisionDragItem[index].GetCeaseAnimationPromise().Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayCeaseAnimation_003Ed__156>(ref val, ref this);
						return;
					}
					goto IL_013f;
				}
				goto end_IL_000e;
				IL_013f:
				val.GetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayTargetIndexEquipmentCeaseAnimation_003Ed__171 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionEquipmentView _003C_003E4__this;

		public int targetIndex;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: true);
					visionEquipmentView.VisionDragItem[targetIndex].DoCeaseSequence();
					if (visionEquipmentView.VisionDragItem[targetIndex].GetCeaseAnimationPromise() == null)
					{
						goto IL_00c3;
					}
					val = visionEquipmentView.VisionDragItem[targetIndex].GetCeaseAnimationPromise().Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayTargetIndexEquipmentCeaseAnimation_003Ed__171>(ref val, ref this);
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
				goto IL_00c3;
				IL_00c3:
				UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: false);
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
	private struct _003CResetVisionPosition_003Ed__158 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool playBackToStartPositionAnimation;

		public VisionEquipmentView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionEquipmentView visionEquipmentView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (!playBackToStartPositionAnimation || visionEquipmentView.CurrentDragIndex == 999 || visionEquipmentView.CurrentDragIndex == -1)
					{
						goto IL_014c;
					}
					visionEquipmentView.ClearFailAnimationTick();
					UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: true);
					visionEquipmentView.CurrentRunningTime = 0f;
					visionEquipmentView.FailAnimationPromise = new CustomPromise<bool>();
					Vector2D animationTargetPos = visionEquipmentView.VisionDragItem[visionEquipmentView.CurrentDragIndex].GetAnimationTargetPos();
					visionEquipmentView.VisionDragItem[visionEquipmentView.CurrentDragIndex].SetDragComponentToTargetPositionParam(animationTargetPos);
					visionEquipmentView.FailAnimationTick = TickSystem.Instance.Add((Action<float>)visionEquipmentView.OnFailAnimationTick, "OnFailAnimationTick", (ETickingGroup)0, true, 0, true).Id;
					visionEquipmentView.SetIndexVisionMoveState(visionEquipmentView.CurrentDragIndex, state: true);
					val = visionEquipmentView.FailAnimationPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetVisionPosition_003Ed__158>(ref val, ref this);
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
				UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: false);
				visionEquipmentView.CurrentDragIndex = 999;
				goto IL_014c;
				IL_014c:
				List<VisionCommonDragItem>.Enumerator enumerator = visionEquipmentView.VisionDragItem.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						VisionCommonDragItem current = enumerator.Current;
						current.ResetPosition();
						current.SetActive(state: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				List<RoleVisionCommonItem>.Enumerator enumerator2 = visionEquipmentView.RoleVisionItem.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						enumerator2.Current.ResetPosition();
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				visionEquipmentView.GetItem(15).SetRaycastTarget(false);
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

	private const int ANIMATIONTIME = 300;

	private const int INVALIDINDEX = 999;

	private readonly EFilterSortGroupId UseWayId = EFilterSortGroupId.PhantomEquip;

	private CustomPromise<bool>? FailAnimationPromise;

	private int MoveAnimationTick = -1;

	private int PhantomClickTick = -1;

	private int FailAnimationTick = -1;

	private int PhantomScrollerItemPositionTick = -1;

	private int RoleId;

	private int CurrentAnimationSourceIndex;

	private int CurrentAnimationTargetIndex;

	private float CurrentRunningTime;

	private ERoleViewSource Source;

	private readonly List<RoleVisionCommonItem> RoleVisionItem = new List<RoleVisionCommonItem>();

	private PopupCaptionItem? CaptionItem;

	protected LoopScrollView<VisionMediumItemGrid, PhantomBattleData>? LoopScrollView;

	private List<PhantomBattleData> CurrentShowingDataList = new List<PhantomBattleData>();

	private PhantomBattleData? CurrentSelectPhantomData;

	private VisionIntensifyViewPassData? VisionIntensifyPassData;

	private EPhantomItemIndex CurrentSelectIndex;

	private VisionDetailComponent? VisionDetailComponent;

	private VisionDetailComponent? VisionDetailComponentCompare;

	private int CurrentMeshId;

	private FilterEntrance<IPhantomItemData>? FilterEntrance;

	private SortEntrance<IPhantomItemData>? SortEntrance;

	private LevelSequencePlayer? RootLevelSequence;

	private int CurrentDragIndex = 999;

	private bool SuppressScrollOnRebuild;

	private float PressTime;

	private float FillPressTime;

	private bool CheckState;

	private bool AfterLongPressState;

	private float OnPressPositionX;

	private float OnPressPositionY;

	private int ScrollerTickId = -1;

	private VisionMediumItemGrid? CurrentPressItem;

	protected VisionEquipmentDragItem? VisionEquipmentDragItem;

	private readonly List<VisionCommonDragItem> VisionDragItem = new List<VisionCommonDragItem>();

	private VisionCommonDragItem? ScrollVisionDragItem;

	private float LongPressTime;

	private float BeforeLongPressTime;

	private float LongPressItemAlpha;

	private float ScrollerMoveDistance;

	private StaticTabComponent<CostTabItem>? StaticTabComponent;

	private int CurrentCost;

	private readonly List<int> CostArray = new List<int>();

	private MultiSelectDropDown<int, int>? MultiSelectDropDown;

	private readonly List<int> FetterSuitFilterArray = new List<int>();

	private readonly Dictionary<int, int> FetterSortIdMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> FetterCountMap = new Dictionary<int, int>();

	private bool DropDownDirty;

	private bool InitState;

	private bool CurrentCompareState;

	private bool CurrentAnimationState;

	private int CurrentConfirmButtonRedDotUniqueId;

	private bool CameraState = true;

	private bool IfPlayingCostBlinkAnimate;

	private int PreSelectMeshId;

	private VisionEquipmentRecommendItem? VisionEquipmentRecommendItem;

	private int PresetSelectIndexInternal;

	private TsUiBlur? UiBlur;

	private VisionEquipmentRecommendFetterGroupView? VisionEquipmentRecommendFetterGroupView;

	private SkeletalObserverHandle? VisionSkeletalHandle;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUILoopScrollViewComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(16, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(17, typeof(UUIVerticalLayout)),
			(18, typeof(UUIItem)),
			(19, typeof(UUISprite)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIExtendToggle)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIButtonComponent)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIButtonComponent)),
			(30, typeof(UUIText)),
			(31, typeof(UUIItem)),
			(32, typeof(UUIButtonComponent)),
			(33, typeof(UUIItem)),
			(34, typeof(UUIExtendToggle)),
			(35, typeof(UUIItem)),
			(37, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(21, new Action<EToggleState>(OnSimplyButtonClick)),
			(27, new Action(OnMonsterSkinBtnClick)),
			(29, new Action(OnClickCompareButton)),
			(32, new Action(OnClickJumpVisionRecoveryButton)),
			(34, new Action<EToggleState>(OnClickRecommendToggle))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.PhantomPersonalSkillActive, RefreshPhantom);
		EventSystem.Instance.Add<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Add(EEventName.PhantomEquipError, (Action)OnEquipError);
		EventSystem.Instance.Add(EEventName.PhantomEquip, (Action)OnPhantomEquip);
		EventSystem.Instance.Add<int, int, bool>(EEventName.PhantomEquipWithSourceAndTargetPos, OnEquipEquipment);
		EventSystem.Instance.Add(EEventName.VisionFilterMonster, (Action)OnVisionFilterMonster);
		EventSystem.Instance.Add<UiCameraDefine.IFinishData>(EEventName.OnPlayCameraAnimationFinish, OnCameraFinish);
		EventSystem.Instance.Add<bool>(EEventName.VisionSkinViewClose, VisionSkinViewClose);
		EventSystem.Instance.Add<IReadOnlyList<PhantomItem>, bool>(EEventName.OnAddPhantomItemList, OnAddPhantomItemList);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemovePhantomItem, OnRemovePhantomItem);
		EventSystem.Instance.Add<int, int>(EEventName.OnPhantomStackMerge, OnPhantomStackMerge);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.PhantomPersonalSkillActive, RefreshPhantom);
		EventSystem.Instance.Remove<int>(EEventName.OnItemFuncValueChange, OnItemFuncValueChange);
		EventSystem.Instance.Remove(EEventName.PhantomEquipError, (Action)OnEquipError);
		EventSystem.Instance.Remove(EEventName.PhantomEquip, (Action)OnPhantomEquip);
		EventSystem.Instance.Remove<int, int, bool>(EEventName.PhantomEquipWithSourceAndTargetPos, OnEquipEquipment);
		EventSystem.Instance.Remove(EEventName.VisionFilterMonster, (Action)OnVisionFilterMonster);
		EventSystem.Instance.Remove<UiCameraDefine.IFinishData>(EEventName.OnPlayCameraAnimationFinish, OnCameraFinish);
		EventSystem.Instance.Remove<bool>(EEventName.VisionSkinViewClose, VisionSkinViewClose);
		EventSystem.Instance.Remove(EEventName.OnAddPhantomItemList, (Delegate)new Action<IReadOnlyList<PhantomItem>, bool>(OnAddPhantomItemList));
		EventSystem.Instance.Remove(EEventName.OnRemovePhantomItem, (Delegate)new Action<IReadOnlyList<int>>(OnRemovePhantomItem));
		EventSystem.Instance.Remove(EEventName.OnPhantomStackMerge, (Delegate)new Action<int, int>(OnPhantomStackMerge));
	}

	protected override void OnStart()
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		InitUiBlur();
		CameraState = false;
		GetItem(15).SetUIActive(true);
		GetItem(15).SetRaycastTarget(false);
		GetItem(9).SetUIActive(true);
		FilterEntrance = new FilterEntrance<IPhantomItemData>(GetItem(12), OnFilterRefresh);
		FilterEntrance.OnBtnClearClickCallback = () =>
		{
			VisionEquipmentRecommendItem.ClearSelectMainPhantom();
		};
		SortEntrance = new SortEntrance<IPhantomItemData>(GetItem(13), OnFilterRefresh);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(6);
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		LoopScrollView = new LoopScrollView<VisionMediumItemGrid, PhantomBattleData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitItem);
		InitDetailItem();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(1f);
		}
		RootLevelSequence = new LevelSequencePlayer(RootItem);
		RootLevelSequence.BindSequenceCloseEvent(SequenceFinishEvent);
		GetItem(14).SetUIActive(false);
		RefreshUiBlur(state: false);
		CaptionItem = new PopupCaptionItem(GetItem(7));
		CaptionItem.SetCloseCallBack(OnClickBackBtn);
		LongPressTime = PhantomBattleConfig.Instance.GetVisionScrollerPressTime();
		ScrollerMoveDistance = PhantomBattleConfig.Instance.GetVisionScrollerMoveDistance();
		BeforeLongPressTime = PhantomBattleConfig.Instance.GetVisionBeforeScrollerLongPressTime();
		InitCurrentSelectVision();
		ShowDefaultElement();
		SetPressItemShowState(state: false);
		((ULGUIBehaviour)GetVerticalLayout(17)).SetEnable(false);
		VisionDetailComponentCompare.RefreshViewByCompareState(state: true);
		InitCostTab();
		InitDropDown();
		InitState = true;
		EToggleState val = (EToggleState)(!PhantomBattleModel.Instance.GetIfSimpleState(1));
		UUIExtendToggle? extendToggle = GetExtendToggle(21);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
		RootLevelSequence.PlaySequencePurely("ContrastSwitch", blockClick: false, playReverse: true);
		CurrentAnimationState = false;
		((ULGUIBehaviour)GetButton(32)).RootUIComp.Get().SetUIActive(FunctionModel.Instance.IsOpen(10024001));
	}

	private void InitUiBlur()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AUIBaseActor? rootActor = RootActor;
		UiBlur = ((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiBlur.StaticClass())) : null) as TsUiBlur;
		if (UiBlur != null)
		{
			UiBlur.SetEnableUiBlur(value: false);
		}
	}

	protected override void OnHandlePostLoadScene(bool isSceneLoad)
	{
		if (PreSelectMeshId <= 0)
		{
			return;
		}
		if (PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(PreSelectMeshId) != null)
		{
			if (PhantomBattleModel.Instance.GetPhantomBattleData(PreSelectMeshId) != null)
			{
				RefreshMesh(PreSelectMeshId);
				if (VisionSkeletalHandle?.Model != null)
				{
					PhantomBattleController.Instance.SetMeshTransform(VisionSkeletalHandle);
				}
			}
		}
		else
		{
			CurrentSelectPhantomData = null;
		}
	}

	private void SequenceFinishEvent(string sequenceName)
	{
		if (sequenceName == "ContrastSwitch")
		{
			GetItem(11).SetUIActive(CurrentAnimationState);
		}
	}

	private void OnDeselectMainPhantomCallback()
	{
		FilterEntrance?.TryClearData();
		MultiSelectDropDown.SetSelectedIndices(new List<int> { 0 });
		RefreshSelectAllToggleState();
	}

	private void OnMainPhantomFilterChanged(IMainPhantomFilterChangedInfo info)
	{
		if (!info.IsDeselect)
		{
			int num = CostArray.IndexOf(info.Cost);
			if (num >= 0)
			{
				StaticTabComponent?.SelectToggleByIndex(num);
			}
		}
	}

	private void OnSelectAllCallback(List<int> fetterGroupIds, bool isSelectAll)
	{
		FilterEntrance?.TryClearData();
		if (isSelectAll)
		{
			List<int> list = new List<int>();
			foreach (int fetterGroupId in fetterGroupIds)
			{
				int num = FetterSuitFilterArray.IndexOf(fetterGroupId);
				if (num > 0)
				{
					list.Add(num);
				}
			}
			MultiSelectDropDown.SetSelectedIndices((list.Count > 0) ? list : new List<int> { 0 });
		}
		else
		{
			MultiSelectDropDown.SetSelectedIndices(new List<int> { 0 });
		}
		UpdateFilterComponent();
		RefreshSelectAllToggleState();
	}

	private void RefreshSelectAllToggleState()
	{
		if (VisionEquipmentRecommendItem != null)
		{
			List<int> selectedFetterGroupIds = GetSelectedFetterGroupIds();
			VisionEquipmentRecommendItem.RefreshSelectAllToggleState(selectedFetterGroupIds);
		}
	}

	private void OnChangeSelectRecommendAttr()
	{
		if (InitState)
		{
			VisionMainSelectPhantomData currentMainPhantom = VisionRecommendModel.Instance.CurrentMainPhantom;
			if (currentMainPhantom != null)
			{
				int num = FetterSuitFilterArray.IndexOf(currentMainPhantom.FetterGroupId);
				if (num > 0)
				{
					MultiSelectDropDown.SetSelectedIndices(new List<int> { num });
				}
				else
				{
					MultiSelectDropDown.SetSelectedIndices(new List<int> { 0 });
				}
				OnClickVisionAndRefreshVisionView(0);
				FilterEntrance.SelectSingleById(currentMainPhantom.MonsterId);
			}
			UpdateFilterComponent();
		}
		VisionEquipmentRecommendFetterGroupView?.Refresh(VisionEquipmentRecommendItem.CurrentPlanInfo.BuildFetterList());
		RefreshSelectAllToggleState();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__76))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDetailItem()
	{
		VisionDetailComponent.GetDetailUnderComponent().SetRightButtonClick(OnClickLevelUpButton);
		VisionDetailComponent.GetDetailUnderComponent().SetLeftButtonClick(OnClickEquipButton);
		VisionDetailComponent.SetActive(visibility: false);
		VisionDetailComponentCompare.SetButtonPanelShowState(state: true);
		VisionDetailComponentCompare.SetActive(visibility: true);
	}

	[AsyncStateMachine(typeof(_003CInitVisionTabItem_003Ed__78))]
	private UniTask InitVisionTabItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitVisionTabItem_003Ed__78 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitVisionTabItem_003Ed__78>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDropDown()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<VisionFetterRecommendInfo> recommendInfoList = VisionRecommendModel.Instance.GetRoleFetterRecommendInfo(RoleId);
		IReadOnlyList<PhantomFetterGroup>? fetterGroupArray = PhantomBattleConfig.Instance.GetFetterGroupArray();
		FetterSortIdMap.Clear();
		foreach (PhantomFetterGroup item in fetterGroupArray)
		{
			PhantomFetterGroup current = item;
			FetterSuitFilterArray.Add(current.Id);
			FetterSortIdMap[current.Id] = current.SortId;
		}
		FetterSuitFilterArray.Sort((int a, int b) =>
		{
			VisionFetterRecommendInfo visionFetterRecommendInfo = ((recommendInfoList != null) ? recommendInfoList.Find((VisionFetterRecommendInfo item) => item.GetRecommendFetterGroupId() == a) : null);
			VisionFetterRecommendInfo visionFetterRecommendInfo2 = ((recommendInfoList != null) ? recommendInfoList.Find((VisionFetterRecommendInfo item) => item.GetRecommendFetterGroupId() == b) : null);
			if (visionFetterRecommendInfo != null && visionFetterRecommendInfo2 == null)
			{
				return -1;
			}
			if (visionFetterRecommendInfo == null && visionFetterRecommendInfo2 != null)
			{
				return 1;
			}
			if (visionFetterRecommendInfo != null && visionFetterRecommendInfo2 != null)
			{
				int usage = visionFetterRecommendInfo.GetUsage();
				return visionFetterRecommendInfo2.GetUsage() - usage;
			}
			int num = (FetterSortIdMap.ContainsKey(a) ? FetterSortIdMap[a] : 0);
			return (FetterSortIdMap.ContainsKey(b) ? FetterSortIdMap[b] : 0) - num;
		});
		FetterSuitFilterArray.Insert(0, 0);
		MultiSelectDropDown.SetOnCloseCall(OnDropDownClose);
		MultiSelectDropDown.SetOnItemToggleCall(OnSuitToggled);
		MultiSelectDropDown.SetShowType(ECommonDropDownShowType.Down);
		PhantomBattleModel.Instance.FillVisionSortUseCountMap(FetterCountMap);
		MultiSelectDropDown.InitScroll(FetterSuitFilterArray, GetDropDownTextId, new List<int> { 0 });
	}

	private void OnSuitToggled(int index, bool isSelected)
	{
		DropDownDirty = true;
		if ((index == 0) & isSelected)
		{
			foreach (int selectedIndex in MultiSelectDropDown.GetSelectedIndices())
			{
				if (selectedIndex != 0)
				{
					MultiSelectDropDown.ToggleItem(selectedIndex, isChecked: false);
				}
			}
		}
		else if (((index != 0) & isSelected) && MultiSelectDropDown.GetSelectedIndices().Contains(0))
		{
			MultiSelectDropDown.ToggleItem(0, isChecked: false);
		}
		if (MultiSelectDropDown.GetSelectedIndices().Count == 0)
		{
			MultiSelectDropDown.ToggleItem(0, isChecked: true);
		}
	}

	private void OnDropDownClose(List<int> indices)
	{
		if (InitState && DropDownDirty)
		{
			DropDownDirty = false;
			UpdateFilterComponent();
			VisionMainSelectPhantomData currentMainPhantom = VisionRecommendModel.Instance.CurrentMainPhantom;
			if (currentMainPhantom != null)
			{
				List<int> selectedFetterGroupIds = GetSelectedFetterGroupIds();
				if (selectedFetterGroupIds.Count > 0 && !selectedFetterGroupIds.Contains(currentMainPhantom.FetterGroupId))
				{
					VisionEquipmentRecommendItem.ClearSelectMainPhantom(bTriggerDeselectCallback: false);
				}
			}
		}
		RefreshSelectAllToggleState();
	}

	private int GetDropDownTextId(int data)
	{
		return data;
	}

	private VisionEquipmentDropDownItem CreateDropDownItem(UUIItem uiItem, int data)
	{
		VisionEquipmentDropDownItem visionEquipmentDropDownItem = new VisionEquipmentDropDownItem(uiItem, FetterCountMap);
		visionEquipmentDropDownItem.SetRoleId(RoleId);
		return visionEquipmentDropDownItem;
	}

	private VisionEquipmentMultiSelectDropDownTitleItem CreateTitleItem(UUIItem uiItem)
	{
		return new VisionEquipmentMultiSelectDropDownTitleItem(uiItem);
	}

	private List<int> GetSelectedFetterGroupIds()
	{
		IReadOnlySet<int> readOnlySet = MultiSelectDropDown?.GetSelectedIndices();
		if (readOnlySet == null || readOnlySet.Contains(0) || readOnlySet.Count == 0)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (int item in readOnlySet)
		{
			int num = FetterSuitFilterArray[item];
			if (num > 0)
			{
				list.Add(num);
			}
		}
		return list;
	}

	private void InitCostTab()
	{
		int num = 26;
		List<UUIItem> list = new List<UUIItem>();
		for (int i = 23; i <= num; i++)
		{
			UUIItem item = GetItem(i);
			if (item != null)
			{
				list.Add(item);
			}
		}
		UUIItem? item2 = GetItem(20);
		StaticTabComponent = new StaticTabComponent<CostTabItem>(TabItemProxyCreate, ToggleCallBack);
		StaticTabComponent.Init(list);
		int num2 = item2.GetAttachUIChildren().Num();
		for (int j = 0; j < num2; j++)
		{
			int num3 = j;
			if (j > 1)
			{
				num3++;
			}
			CostArray.Add(num3);
		}
		StaticTabComponent.SelectToggleByIndex(0, bIgnored: true);
	}

	private CostTabItem TabItemProxyCreate(UUIItem uiItem, int index)
	{
		CostTabItem costTabItem = new CostTabItem(uiItem);
		costTabItem.Init();
		return costTabItem;
	}

	private void ToggleCallBack(int index)
	{
		CurrentCost = CostArray[index];
		VisionEquipmentRecommendItem.ChangeCost(CurrentCost, RoleId);
	}

	private void OnSimplyButtonClick(EToggleState toggleState)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		PhantomBattleModel.Instance.SaveIfSimpleState(1, (int)toggleState != 1);
	}

	private void OnMonsterSkinBtnClick()
	{
		IVisionSkinViewOpenParam param = new VisionSkinViewOpenParam
		{
			UniqueId = CurrentSelectPhantomData?.GetUniqueId(),
			ShowItemIdList = null
		};
		UiManager.Instance.OpenView(EUiViewName.VisionSkinView, param);
	}

	private void OnCameraFinish(UiCameraDefine.IFinishData finishData)
	{
		if (!(finishData.ToHandleData.GetViewName() != EUiViewName.VisionEquipmentView) && IsShowOrShowing && !CameraState)
		{
			CameraState = true;
			RefreshMesh((CurrentSelectPhantomData != null) ? CurrentSelectPhantomData.GetUniqueId() : 0);
		}
	}

	private void VisionSkinViewClose(bool skinChanged)
	{
		if (skinChanged)
		{
			int currentMeshId = CurrentMeshId;
			CurrentMeshId = 0;
			RefreshMesh(currentMeshId);
		}
	}

	private void InitCurrentSelectVision()
	{
		if (PresetSelectIndexInternal >= 0)
		{
			CurrentSelectIndex = (EPhantomItemIndex)PresetSelectIndexInternal;
			PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = PresetSelectIndexInternal;
		}
		else
		{
			CurrentSelectIndex = (EPhantomItemIndex)PhantomBattleModel.Instance.CurrentEquipmentSelectIndex;
		}
		int currentSelectUniqueId = PhantomBattleModel.Instance.CurrentSelectUniqueId;
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(currentSelectUniqueId);
		if (currentSelectUniqueId > 0 && phantomBattleData != null)
		{
			SetCurrentSelectPhantomData(phantomBattleData);
		}
		else
		{
			SetCurrentSelectPhantomData(GetCurrentSelectIndexPhantomData((int)CurrentSelectIndex));
		}
	}

	private void TryUnbindConfirmButtonRedDot()
	{
		if (CurrentConfirmButtonRedDotUniqueId > 0)
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.VisionIdentifyTab, GetItem(28), CurrentConfirmButtonRedDotUniqueId);
			CurrentConfirmButtonRedDotUniqueId = 0;
		}
	}

	private void RefreshConfirmButtonRedDot()
	{
		TryUnbindConfirmButtonRedDot();
		if (CurrentSelectPhantomData != null)
		{
			CurrentConfirmButtonRedDotUniqueId = CurrentSelectPhantomData.GetUniqueId();
			RedDotController.Instance.BindRedDot(ERedDotName.VisionIdentifyTab, GetItem(28), null, CurrentConfirmButtonRedDotUniqueId);
		}
	}

	private void ShowDefaultElement()
	{
		RefreshView(CurrentSelectPhantomData);
		RefreshMesh((CurrentSelectPhantomData != null) ? CurrentSelectPhantomData.GetUniqueId() : 0);
		RefreshPhantomClickState();
	}

	private void OnClickEquipButton()
	{
		if (CurrentSelectPhantomData == null || PhantomBattleModel.Instance.GetPhantomBattleData(CurrentSelectPhantomData.GetUniqueId()) == null)
		{
			Log instance = Log.Instance;
			(string, object) reference = ("uniqueId", CurrentSelectPhantomData?.GetUniqueId() ?? 0);
			instance.Error((ELogModule)61, (ELogAuthor)96, "[声骸堆叠] 装配按钮选中记录已不存在，忽略操作", new ReadOnlySpan<(string, object)>(in reference));
			return;
		}
		RoleInstance roleInstance = RoleModel.Instance.GetRoleInstanceById(RoleId);
		Action doFunction = () =>
		{
			PhantomBattleController.Instance.SendPhantomPutOnRequest(CurrentSelectPhantomData.GetUniqueId(), roleInstance.GetRoleId(), (int)CurrentSelectIndex);
		};
		DoEquip(CurrentSelectPhantomData, (int)CurrentSelectIndex, doFunction);
	}

	private void SetPressItemAlpha(float alpha)
	{
		GetItem(18).SetAlpha(alpha);
		LongPressItemAlpha = alpha;
	}

	private void SetPressItemShowState(bool state)
	{
		GetItem(18).SetUIActive(state);
	}

	private void DoEquip(PhantomBattleData phantomData, int targetIndex, Action doFunction)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckCost(phantomData, targetIndex))
		{
			ResetVisionPosition();
		}
		else
		{
			TryEquip(phantomData, targetIndex, doFunction);
		}
	}

	private bool CheckCost(PhantomBattleData phantomData, int targetIndex)
	{
		int? equipRole = PhantomBattleController.Instance.GetEquipRole(phantomData.GetUniqueId());
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		int roleIndexPhantomId = instance.GetRoleIndexPhantomId(roleInstanceById.GetRoleId(), targetIndex);
		int num = ((instance.GetPhantomBattleData(roleIndexPhantomId) != null) ? instance.GetPhantomBattleData(roleIndexPhantomId).GetCost() : 0);
		int roleCurrentPhantomCost = instance.GetRoleCurrentPhantomCost(roleInstanceById.GetRoleId());
		if (equipRole.HasValue && equipRole.Value != roleInstanceById.GetRoleId())
		{
			int num2 = instance.GetRoleCurrentPhantomCost(equipRole.Value) - phantomData.GetCost() + num;
			int num3 = roleCurrentPhantomCost - num + phantomData.GetCost();
			if (num2 > GetCostMax() || num3 > GetCostMax())
			{
				TryShowMaxCost();
				return false;
			}
		}
		else
		{
			if (equipRole.HasValue && equipRole.Value == roleInstanceById.GetRoleId())
			{
				return true;
			}
			if (roleCurrentPhantomCost - num + phantomData.GetCost() > GetCostMax())
			{
				TryShowMaxCost();
				return false;
			}
		}
		return true;
	}

	private void TryShowMaxCost()
	{
		if (GetCostMax() < PhantomBattleConfig.Instance.GetVisionReachableCostMax())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.JumpToCalabash);
			Action value = () =>
			{
				DestroyVisionHandle();
				UiManager.Instance.OpenView(EUiViewName.CalabashRootView, null, (bool success, int _) =>
				{
					if (success)
					{
						UiManager.Instance.CloseView(EUiViewName.VisionEquipmentView);
						EventSystem.Instance.Emit(EEventName.PhantomCostInsufficient);
					}
				});
			};
			confirmBoxDataNew.FunctionMap.Add(1, value);
			confirmBoxDataNew.IsEscViewTriggerCallBack = false;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.CostMax);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
	}

	private void RefreshCostText()
	{
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		int num = PhantomBattleModel.Instance.GetRoleCurrentPhantomCost(roleInstanceById.GetRoleId());
		int roleIndexPhantomId = PhantomBattleModel.Instance.GetRoleIndexPhantomId(roleInstanceById.GetRoleId(), (int)CurrentSelectIndex);
		List<int> incrIdList = PhantomBattleModel.Instance.GetBattleDataById(roleInstanceById.GetRoleId()).GetIncrIdList();
		int num2 = ((CurrentSelectPhantomData != null) ? CurrentSelectPhantomData.GetUniqueId() : 0);
		bool flag = false;
		if (incrIdList != null)
		{
			for (int i = 0; i < incrIdList.Count; i++)
			{
				if (incrIdList[i] == num2)
				{
					flag = true;
					break;
				}
			}
		}
		if (roleIndexPhantomId > 0 && !flag)
		{
			PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(roleIndexPhantomId);
			num -= phantomDataBase.GetCost();
		}
		if (!flag)
		{
			num += ((CurrentSelectPhantomData != null) ? CurrentSelectPhantomData.GetCost() : 0);
		}
		string text;
		string text2;
		if (num > GetCostMax())
		{
			text = PhantomBattleConfig.Instance.GetVisionCostColorAlert();
			text2 = PhantomBattleConfig.Instance.GetVisionCostColorFull();
			if (!IfPlayingCostBlinkAnimate)
			{
				RootLevelSequence.PlaySequencePurely("CostBlink");
				IfPlayingCostBlinkAnimate = true;
			}
		}
		else if (num == GetCostMax())
		{
			text = PhantomBattleConfig.Instance.GetVisionCostColorFull();
			text2 = PhantomBattleConfig.Instance.GetVisionCostColorFull();
			RootLevelSequence.StopSequenceByKey("CostBlink", needEvent: false, toLastFrame: true);
			IfPlayingCostBlinkAnimate = false;
		}
		else
		{
			text = PhantomBattleConfig.Instance.GetVisionCostColorBase();
			text2 = PhantomBattleConfig.Instance.GetVisionCostColorBase();
			RootLevelSequence.StopSequenceByKey("CostBlink", needEvent: false, toLastFrame: true);
			IfPlayingCostBlinkAnimate = false;
		}
		GetText(5).SetText(StringUtils.Format("/{0}", new string[1] { GetCostMax().ToString() }), true);
		GetText(30).SetText(StringUtils.Format("{0}", new string[1] { num.ToString() }), true);
		((UUIItem)GetText(30)).SetColor(FColor.FromHex(text));
		((UUIItem)GetText(5)).SetColor(FColor.FromHex(text2));
	}

	private void OnClickLevelUpButton()
	{
		VisionIntensifyViewPassData param = (VisionIntensifyPassData = new VisionIntensifyViewPassData
		{
			UniqueId = CurrentSelectPhantomData.GetUniqueId(),
			Cost = CurrentCost,
			RoleId = RoleId
		});
		UiManager.Instance.OpenView(EUiViewName.VisionIntensifyView, param);
	}

	private void OnClickJumpVisionRecoveryButton()
	{
		PreSelectMeshId = CurrentMeshId;
		DestroyVisionHandle();
		CalabashController.Instance.JumpToCalabashRootView(EUiTabViewName.VisionRecoveryTabView);
	}

	private void OnClickRecommendToggle(EToggleState toggleState)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (CurrentCompareState)
		{
			OnCompareButtonClicked();
		}
		if ((int)GetExtendToggle(34).GetToggleState() == 1)
		{
			VisionEquipmentRecommendItem.Show();
		}
		else
		{
			VisionEquipmentRecommendItem.Hide();
		}
	}

	private void OnClickCompareButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GetExtendToggle(34).GetToggleState() == 1)
		{
			GetExtendToggle(34).SetToggleState((EToggleState)0, false, false, false);
			VisionEquipmentRecommendItem.Hide();
		}
		OnCompareButtonClicked();
	}

	private void OnCompareButtonClicked()
	{
		CurrentCompareState = !CurrentCompareState;
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		int roleIndexPhantomId = PhantomBattleModel.Instance.GetRoleIndexPhantomId(roleInstanceById.GetRoleId(), (int)CurrentSelectIndex);
		if (roleIndexPhantomId > 0)
		{
			if (CurrentCompareState)
			{
				GetItem(11).SetUIActive(true);
				RootLevelSequence.StopSequenceByKey("ContrastSwitch");
				RootLevelSequence.PlaySequencePurely("ContrastSwitch");
				CurrentAnimationState = true;
			}
			else
			{
				if (CurrentAnimationState)
				{
					RootLevelSequence.StopSequenceByKey("ContrastSwitch");
					RootLevelSequence.PlaySequencePurely("ContrastSwitch", blockClick: false, playReverse: true);
				}
				CurrentAnimationState = false;
			}
		}
		else
		{
			CurrentCompareState = false;
		}
		bool flag = CurrentCompareState && roleIndexPhantomId > 0;
		GetItem(14).SetUIActive(flag);
		RefreshUiBlur(flag);
		RefreshVisionDetailCompare();
	}

	private void RefreshVisionDetailCompare()
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(roleInstanceById.GetRoleId(), (int)CurrentSelectIndex);
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(equipByIndex);
		if (phantomBattleData != null)
		{
			VisionDetailComponentCompare.Update(phantomBattleData, RoleId, CurrentCost, ifCompare: true);
			return;
		}
		RoleInstance roleInstanceById2 = RoleModel.Instance.GetRoleInstanceById(RoleId);
		if (PhantomBattleModel.Instance.GetRoleIndexPhantomId(roleInstanceById2.GetRoleId(), (int)CurrentSelectIndex) == 0 && CurrentAnimationState)
		{
			RootLevelSequence.PlaySequencePurely("ContrastSwitch", blockClick: false, playReverse: true);
			CurrentAnimationState = false;
			CurrentCompareState = false;
		}
	}

	private void RefreshUiBlur(bool state)
	{
		if (UiBlur != null)
		{
			UiBlur.SetEnableUiBlur(state);
		}
	}

	private VisionMediumItemGrid InitItem()
	{
		VisionMediumItemGrid visionMediumItemGrid = new VisionMediumItemGrid();
		visionMediumItemGrid.Source = Source;
		visionMediumItemGrid.RoleId = RoleId;
		visionMediumItemGrid.SetUseFixedAsync(bUseFixedAsync: true);
		visionMediumItemGrid.SetClickToggleEvent(OnPhantomItemClick);
		visionMediumItemGrid.SetOnRefreshEvent(OnItemRefresh);
		visionMediumItemGrid.SetOnPointDownCallBack(OnPhantomPointerDown);
		visionMediumItemGrid.SetOnPointUpCallBack(OnPhantomPointerUp);
		return visionMediumItemGrid;
	}

	private void OnItemRefresh(VisionMediumItemGrid item)
	{
		if (item.CheckSelectedState(CurrentSelectPhantomData))
		{
			LoopScrollView.DeselectCurrentGridProxy();
			LoopScrollView.SelectGridProxy(item.GridIndex);
		}
	}

	private void SetCurrentSelectPhantomData(PhantomBattleData data)
	{
		CurrentSelectPhantomData = data;
		RefreshSwitchButtonText();
		RefreshCostText();
		RefreshConfirmButtonRedDot();
	}

	private void ClearPhantomClickTick()
	{
		if (PhantomClickTick != -1)
		{
			TickSystem.Instance.Remove(PhantomClickTick);
			PhantomClickTick = -1;
		}
	}

	private void OnPhantomPointerDown(VisionMediumItemGrid item, PhantomBattleData data)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ClearPhantomClickTick();
		PressTime = 0f;
		FillPressTime = 0f;
		CheckState = true;
		CurrentPressItem = item;
		FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
		OnPressPositionX = worldPointInPlane.X;
		OnPressPositionY = worldPointInPlane.Z;
		AfterLongPressState = false;
		VisionEquipmentDragItem.UpdateItem(data);
		ScrollVisionDragItem.Refresh(data, isTrialRole: false);
		SetPressItemShowState(state: true);
		SetPressItemAlpha(0f);
		CurrentDragIndex = -1;
		GetSprite(19).SetFillAmount(0f);
		PhantomClickTick = TickSystem.Instance.Add((Action<float>)OnPhantomPointerTick, "RoleVisionAnimation", (ETickingGroup)0, true, 0, true).Id;
	}

	private void RefreshLongPressItemPosition()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		Vector2D val = Vector2D.Create((double)pointerEventDataPosition.Value.X, (double)pointerEventDataPosition.Value.Y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		float num = PhantomBattleConfig.Instance.GetVisionScrollerOffsetX() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetXDir();
		float num2 = PhantomBattleConfig.Instance.GetVisionScrollerOffsetY() * (float)PhantomBattleConfig.Instance.GetVisionScrollerOffsetYDir();
		double num3 = val.X + (double)num;
		double num4 = val.Y + (double)num2;
		UUIItem? item = GetItem(18);
		FVector val3 = new FVector((float)num3, (float)num4, 0f);
		item.SetLGUISpaceAbsolutePosition(ref val3);
	}

	private void OnPhantomPointerUp(VisionMediumItemGrid? item, PhantomBattleData? data)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		ClearPhantomClickTick();
		((ULGUIBehaviour)GetLoopScrollViewComponent(6)).SetEnable(true);
		ScrollVisionDragItem?.ClearStayingItem();
		VisionEquipmentDragItem.SetActive(visibility: false);
		SetPressItemShowState(state: false);
		CurrentDragIndex = 999;
		if (item == null && data == null)
		{
			ResetVisionPosition();
		}
	}

	private void ClearScrollerMoveTick()
	{
		if (ScrollerTickId != -1)
		{
			TickSystem.Instance.Remove(ScrollerTickId);
			ScrollerTickId = -1;
		}
	}

	private void OnPhantomPointerTick(float _)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		PressTime += Time.Instance.DeltaTime;
		if (AfterLongPressState)
		{
			ScrollVisionDragItem.TickCheckDrag();
		}
		if (!CheckState)
		{
			return;
		}
		if (PressTime > BeforeLongPressTime && LongPressItemAlpha == 0f)
		{
			RefreshLongPressItemPosition();
			SetPressItemAlpha(1f);
			FillPressTime = 0f;
		}
		if (LongPressItemAlpha > 0f)
		{
			FillPressTime += Time.Instance.DeltaTime;
		}
		if (CurrentPressItem != null)
		{
			FVector worldPointInPlane = LguiEventSystemManager.Instance.GetPointerEventData(0).GetWorldPointInPlane();
			float value = OnPressPositionX - worldPointInPlane.X;
			float value2 = OnPressPositionY - worldPointInPlane.Z;
			if (Math.Abs(value) + Math.Abs(value2) > ScrollerMoveDistance)
			{
				SetPressItemShowState(state: false);
				CheckState = false;
			}
		}
		if (FillPressTime > LongPressTime)
		{
			((ULGUIBehaviour)GetLoopScrollViewComponent(6)).SetEnable(false);
			SetPressItemShowState(state: false);
			CheckState = false;
			AfterLongPressState = true;
			VisionEquipmentDragItem.SetActive(visibility: true);
			ScrollVisionDragItem.StartDragState();
			ScrollVisionDragItem.SetItemToPointerPosition();
			OnPointerDownCallBack(ScrollVisionDragItem.GetCurrentIndex());
			ScrollVisionDragItem.SetDragItemHierarchyMax();
			AudioSystem.Instance.PostEvent("ui_vision_item_drag");
			PhantomScrollerItemPositionTick = TickSystem.Instance.Add((Action<float>)CheckPhantomsScrollerItemMove, "RoleVisionAnimation", (ETickingGroup)0, true, 0, true).Id;
		}
		else
		{
			GetSprite(19).SetFillAmount(FillPressTime / LongPressTime);
		}
	}

	private void CheckPhantomsScrollerItemMove(float _)
	{
		bool flag = LguiEventSystemManager.Instance.IsPressComponentIsValid(0);
		bool flag2 = LguiEventSystemManager.Instance.IsNowTriggerPressed(0);
		List<VisionCommonDragItem> stayingItem = ScrollVisionDragItem.GetStayingItem();
		if (!flag && !flag2)
		{
			if (stayingItem != null && stayingItem.Count == 0)
			{
				OnPhantomPointerUp(null, null);
				AudioSystem.Instance.PostEvent("ui_vision_item_drop");
			}
			else
			{
				OnDragEndCallBack(ScrollVisionDragItem, ScrollVisionDragItem.GetStayingItem(), _: false);
				OnPhantomPointerUp(null, null);
			}
			ClearScrollerItemMoveTick();
		}
	}

	private void ClearScrollerItemMoveTick()
	{
		if (PhantomScrollerItemPositionTick != -1)
		{
			TickSystem.Instance.Remove(PhantomScrollerItemPositionTick);
			PhantomScrollerItemPositionTick = -1;
		}
	}

	private void OnPhantomItemClick(PhantomBattleData data, int index)
	{
		SetCurrentSelectPhantomData(data);
		LoopScrollView.DeselectCurrentGridProxy();
		LoopScrollView.SelectGridProxy(index);
		RefreshCurrentDetailComponent(data);
		PhantomBattleModel.Instance.CurrentSelectData = GetCurrentSelectIndexPhantomData(index);
		PhantomBattleModel.Instance.CurrentSelectUniqueId = data.GetUniqueId();
		RefreshMesh(CurrentSelectPhantomData.GetUniqueId());
		RefreshSkinButton();
	}

	protected void TryEquip(PhantomBattleData phantomData, int targetIndex, Action doFunction)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		switch ((phantomData == null) ? EEquipType.Equip : PhantomBattleController.Instance.GetEquipState(roleInstanceById.GetRoleId(), targetIndex, phantomData.GetUniqueId()))
		{
		case EEquipType.UnEquip:
			if (targetIndex != -1)
			{
				UnEquip(targetIndex);
			}
			break;
		case EEquipType.Equip:
			CheckIfCanEquip(phantomData, targetIndex, doFunction);
			break;
		case EEquipType.Replace:
			CheckIfCanEquip(phantomData, targetIndex, doFunction);
			break;
		}
	}

	private void UnEquip(int index)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		PhantomBattleController.Instance.SendPhantomPutOnRequest(0, roleInstanceById.GetRoleId(), index, index);
	}

	private void CheckIfCanEquip(PhantomBattleData phantomData, int index, Action call)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		int? equipRole = PhantomBattleController.Instance.GetEquipRole(phantomData.GetUniqueId());
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		if (equipRole.HasValue && equipRole.Value != roleInstanceById.GetRoleId())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomEquipRoleTip);
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(equipRole.Value);
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			string roleName = instance.GetRoleName(value.Name);
			confirmBoxDataNew.SetTextArgs(roleName);
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				ConfirmBoxController.Instance.CloseConfirmBoxView();
			});
			confirmBoxDataNew.FunctionMap.Add(2, call);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			call();
		}
	}

	protected void OnClickFailVision(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ResetVisionPosition();
	}

	protected void OnClickVisionAndRefreshVisionView(int index)
	{
		GetItem(15).SetRaycastTarget(false);
		SetCurrentSelectIndex(index);
		RefreshVisionBySelectIndex(meshChangeGoldEffect: false, needResetScrollerWhenUniqueIdZero: false);
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		if (PhantomBattleController.Instance.GetEquipByIndex(roleInstanceById.GetRoleId(), index) == 0)
		{
			LoopScrollView.ResetGridController();
		}
		RefreshCostText();
		if (CurrentSelectPhantomData != null)
		{
			SetCurrentSelectPhantomData(CurrentSelectPhantomData);
		}
		AudioSystem.Instance.PostEvent("ui_vision_item_click");
	}

	private void SetCurrentSelectIndex(int index)
	{
		if (CurrentSelectIndex != (EPhantomItemIndex)index)
		{
			CurrentSelectIndex = (EPhantomItemIndex)index;
			PhantomBattleModel.Instance.CurrentEquipmentSelectIndex = index;
		}
	}

	private void RefreshVisionBySelectIndex(bool meshChangeGoldEffect = false, bool needResetScrollerWhenUniqueIdZero = true, bool needScrollToItem = true)
	{
		RefreshScrollByCurrentUniqueId(needResetScrollerWhenUniqueIdZero, needScrollToItem);
		RefreshVisionBySelectPhantomData(meshChangeGoldEffect);
	}

	private void RefreshScrollByCurrentUniqueId(bool needResetScrollerWhenUniqueIdZero = true, bool needScrollToItem = true)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(roleInstanceById.GetRoleId(), (int)CurrentSelectIndex);
		if (equipByIndex != 0)
		{
			ScrollToUniqueItem(equipByIndex, needScrollToItem);
			PhantomBattleData currentSelectIndexPhantomData = GetCurrentSelectIndexPhantomData((int)CurrentSelectIndex);
			SetCurrentSelectPhantomData(currentSelectIndexPhantomData);
		}
		else if (needResetScrollerWhenUniqueIdZero)
		{
			SetCurrentSelectPhantomData(GetCurrentSelectIndexPhantomData((int)CurrentSelectIndex));
			LoopScrollView.ResetGridController();
			ScrollToUniqueItem(CurrentSelectPhantomData?.GetUniqueId() ?? 0, needScrollToItem);
		}
	}

	private void RefreshVisionBySelectPhantomData(bool meshChangeGoldEffect = false)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		RefreshCurrentDetailComponent(CurrentSelectPhantomData);
		RefreshPhantomHeadSelectState();
		RefreshVisionDetailCompare();
		RefreshMesh(CurrentSelectPhantomData?.GetUniqueId() ?? 0, meshChangeGoldEffect);
		RefreshSkinButton();
		RefreshPhantomClickState();
		ResetVisionPosition();
	}

	private void SetClickStateUnCheck()
	{
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			RoleVisionItem[i].SetToggleState((EToggleState)0, fireEvent: false, ignoreAniState: true);
		}
	}

	private void RefreshPhantomClickState()
	{
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			RoleVisionItem[i].SetToggleState((EToggleState)((CurrentSelectIndex == (EPhantomItemIndex)i) ? 1 : 0));
		}
	}

	private PhantomBattleData? GetCurrentSelectIndexPhantomData(int index)
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		int equipByIndex = PhantomBattleController.Instance.GetEquipByIndex(roleInstanceById.GetRoleId(), index);
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(equipByIndex);
		if (phantomBattleData == null)
		{
			phantomBattleData = ((CurrentShowingDataList.Count > 0) ? CurrentShowingDataList[0] : null);
		}
		return phantomBattleData;
	}

	private void RefreshCurrentDetailComponent(PhantomBattleData data, bool ifOnEquip = false)
	{
		if (data == null)
		{
			VisionDetailComponent.SetActive(visibility: false);
			return;
		}
		VisionDetailComponent.SetActive(visibility: true);
		VisionDetailComponent.Update(data, RoleId, CurrentCost);
	}

	private void RefreshCurrentSelectAfterIntensify()
	{
		int num = VisionIntensifyPassData?.UniqueId ?? 0;
		VisionIntensifyPassData = null;
		if (num > 0)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(num);
			if (phantomBattleData != null)
			{
				SetCurrentSelectPhantomData(phantomBattleData);
				ScrollToUniqueItem(num, needScrollToItem: false);
				RefreshVisionBySelectPhantomData();
			}
		}
	}

	private void ScrollToUniqueItem(int uniqueId, bool needScrollToItem = true)
	{
		LoopScrollView.DeselectCurrentGridProxy();
		bool flag = false;
		int num = 0;
		foreach (PhantomBattleData currentShowingData in CurrentShowingDataList)
		{
			if (currentShowingData.GetUniqueId() == uniqueId)
			{
				flag = true;
				break;
			}
			num++;
		}
		if (!flag)
		{
			num = 0;
		}
		if ((CurrentShowingDataList.Count > 0) & flag)
		{
			if (needScrollToItem)
			{
				LoopScrollView.ScrollToGridIndex(num, playGridAnim: false);
			}
			LoopScrollView.SelectGridProxy(num);
		}
	}

	protected override void OnBeforeShow()
	{
		PhantomBattleModel.Instance?.AddNeedCameraFocusMethodDisableViewCount();
		UiSceneUtils.SetSceneFloorReflection(isShow: true, isForce: true);
		if (CurrentMeshId > 0 && !UiSceneManager.Instance.HasVisionSkeletalHandle())
		{
			int currentMeshId = CurrentMeshId;
			CurrentMeshId = 0;
			RefreshMesh(currentMeshId);
		}
		PhantomBattleModel.Instance.ClearCurrentDragIndex();
		if (PhantomBattleModel.Instance.GetVisionLevelUpTag())
		{
			UpdateFilterComponent();
			PhantomBattleModel.Instance.ClearVisionLevelUp();
		}
		else if (PhantomBattleModel.Instance.CurrentSelectFetterGroupId > 0)
		{
			int num = FetterSuitFilterArray.IndexOf(PhantomBattleModel.Instance.CurrentSelectFetterGroupId);
			PhantomBattleModel.Instance.CurrentSelectFetterGroupId = 0;
			if (num > 0)
			{
				MultiSelectDropDown.SetSelectedIndices(new List<int> { num });
			}
			else
			{
				MultiSelectDropDown.SetSelectedIndices(new List<int> { 0 });
			}
			UpdateFilterComponent();
			RefreshSelectAllToggleState();
		}
		else
		{
			UpdateFilterComponent();
		}
		RefreshCurrentSelectAfterIntensify();
		RefreshFilterList();
		SetClickStateUnCheck();
		RefreshPhantomClickState();
		RefreshSkinButton();
		RefreshPhantomHead();
	}

	private void RefreshFilterList()
	{
		if (PhantomBattleModel.Instance.CurrentSelectedFetter.HasValue)
		{
			PhantomBattleModel.Instance.CurrentSelectedFetter = null;
		}
	}

	private void UpdateFilterComponent()
	{
		IReadOnlySet<int> readOnlySet = MultiSelectDropDown?.GetSelectedIndices();
		IPhantomItemData[] collection;
		if (readOnlySet == null || readOnlySet.Contains(0) || readOnlySet.Count == 0)
		{
			collection = PhantomBattleModel.Instance.GetVisionSortUseDataList(0, CurrentCost);
		}
		else
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int item in readOnlySet)
			{
				hashSet.Add(FetterSuitFilterArray[item]);
			}
			collection = PhantomBattleModel.Instance.GetVisionSortUseDataListByMultiGroup(hashSet, CurrentCost);
		}
		PhantomBattleModel.Instance.FillVisionSortUseCountMap(FetterCountMap);
		MultiSelectDropDown?.RefreshAllDropDownItem();
		FilterEntrance.UpdateDataWithConfig(UseWayId, EFilterSortConfigId.VisionEquipment, new List<IPhantomItemData>(collection), RoleId.ToString(), RoleId);
		int uniqueIdByGroupId = FilterEntrance.GetUniqueIdByGroupId(UseWayId);
		SortEntrance.SetFilterUniqueId(uniqueIdByGroupId);
		SortEntrance.UpdateDataWithConfig(UseWayId, EFilterSortConfigId.VisionEquipment, new List<IPhantomItemData>(collection), RoleId.ToString(), RoleId);
		int uniqueIdByGroupId2 = SortEntrance.GetUniqueIdByGroupId(UseWayId);
		FilterEntrance.SetSortUniqueId(uniqueIdByGroupId2);
	}

	protected override void OnAfterShow()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (VisionCommonDragItem item in VisionDragItem)
		{
			item.SetScrollViewItem(((ULGUIBehaviour)GetLoopScrollViewComponent(6)).RootUIComp.Get());
		}
		if (!CameraState)
		{
			CameraState = true;
			RefreshMesh(CurrentSelectPhantomData?.GetUniqueId() ?? 0);
		}
	}

	protected override void OnAfterHide()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ResetVisionPosition();
		UiLayer.Instance.SetShowMaskLayer("playBackToStartPositionAnimation", show: false);
		UiLayer.Instance.SetShowMaskLayer("OnEquipVision", show: false);
	}

	private void RefreshMesh(int uniqueId, bool needGoldEffect = false)
	{
		if (!CameraState)
		{
			return;
		}
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(uniqueId);
		if (phantomItemDataByUniqueId != null && CurrentMeshId != phantomItemDataByUniqueId.GetUniqueId())
		{
			CheckAndCreateVisionHandle();
			PhantomBattleController.Instance.SetMeshShow(phantomItemDataByUniqueId.GetConfigId(useSkin: true), () =>
			{
				PlayMeshEffect(needGoldEffect);
			}, VisionSkeletalHandle);
			CurrentMeshId = uniqueId;
		}
	}

	private void PlayMeshEffect(bool needGoldEffect = false)
	{
		if (VisionSkeletalHandle != null)
		{
			UiModelBase model = VisionSkeletalHandle.Model;
			string text = null;
			string text2 = null;
			if (needGoldEffect)
			{
				text = "VisionChangeEffect";
				text2 = "VisionChangeController";
			}
			else
			{
				text = "VisionLevelUpEffect";
				text2 = "VisionStepupController";
			}
			UiModelUtil.Instance.PlayEffectOnRoot(model, text);
			UiModelUtil.Instance.SetRenderingMaterial(model, text2);
		}
	}

	private void RefreshView(PhantomBattleData? data)
	{
		RefreshPhantomHead();
		RefreshCostText();
		RefreshSkinButton();
		ScrollToUniqueItem(data?.GetUniqueId() ?? 0);
	}

	private void RefreshSwitchButtonText()
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		EEquipType eEquipType = ((CurrentSelectPhantomData == null) ? EEquipType.Equip : PhantomBattleController.Instance.GetEquipState(roleInstanceById.GetRoleId(), (int)CurrentSelectIndex, CurrentSelectPhantomData.GetUniqueId()));
		string underLeftButtonText = "";
		switch (eEquipType)
		{
		case EEquipType.UnEquip:
			underLeftButtonText = "PhantomTakeOff";
			break;
		case EEquipType.Equip:
			underLeftButtonText = "PhantomPutOn";
			break;
		case EEquipType.Replace:
			underLeftButtonText = "PhantomReplace";
			break;
		}
		VisionDetailComponent.SetUnderLeftButtonText(underLeftButtonText);
	}

	private void RefreshPhantomNotReload()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		LoopScrollView.DeselectCurrentGridProxy();
		if (CurrentShowingDataList.Count > 0)
		{
			((ULGUIBehaviour)GetLoopScrollViewComponent(6)).RootUIComp.Get().SetUIActive(true);
			LoopScrollView.RefreshAllGridProxies();
		}
		else
		{
			((ULGUIBehaviour)GetLoopScrollViewComponent(6)).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void OnItemFuncValueChange(int _)
	{
		LoopScrollView.RefreshAllGridProxies();
	}

	private void RefreshPhantom(int uniqueId = 0)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		LoopScrollView.DeselectCurrentGridProxy();
		if (CurrentShowingDataList.Count > 0)
		{
			((ULGUIBehaviour)GetLoopScrollViewComponent(6)).RootUIComp.Get().SetUIActive(true);
			LoopScrollView.ReloadData(CurrentShowingDataList, SuppressScrollOnRebuild);
		}
		else
		{
			((ULGUIBehaviour)GetLoopScrollViewComponent(6)).RootUIComp.Get().SetUIActive(false);
		}
		RefreshEmptyItem();
	}

	private void RefreshPhantomHead()
	{
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		List<PhantomDataBase> currentViewShowPhantomList = PhantomBattleModel.Instance.GetCurrentViewShowPhantomList(roleInstanceById);
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			PhantomDataBase data = ((currentViewShowPhantomList.Count > i) ? currentViewShowPhantomList[i] : null);
			RoleVisionItem[i].UpdateItem(data, null);
			VisionDragItem[i].Refresh(data, isTrialRole: false);
		}
		RefreshPhantomHeadSelectState();
	}

	private void RefreshPhantomHeadSelectState()
	{
		int count = RoleVisionItem.Count;
		for (int i = 0; i < count; i++)
		{
			if (i == (int)CurrentSelectIndex)
			{
				RoleVisionItem[i].SetSelected();
			}
			else
			{
				RoleVisionItem[i].SetUnSelected();
			}
		}
	}

	protected void OnBeginDrag(int index)
	{
		int count = VisionDragItem.Count;
		for (int i = 0; i < count; i++)
		{
			VisionDragItem[i].StartDragState();
		}
		for (int j = 0; j < count; j++)
		{
			if (PhantomBattleModel.Instance.CheckIfCurrentDragIndex(VisionDragItem[j].GetCurrentIndex()))
			{
				VisionDragItem[j].SetDragItemHierarchyMax();
			}
		}
		VisionDragItem[index].SetItemToPointerPosition();
		CurrentDragIndex = index;
		AudioSystem.Instance.PostEvent("ui_vision_item_drag");
	}

	protected void OnPointerDownCallBack(int index)
	{
		GetItem(15).SetRaycastTarget(true);
		int count = VisionDragItem.Count;
		for (int i = 0; i < count; i++)
		{
			VisionDragItem[i].StartClickCheckTimer();
		}
	}

	private void OnFailAnimationTick(float _)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		CurrentRunningTime += Time.Instance.DeltaTime;
		float num = CurrentRunningTime / 300f;
		if (num >= 1f)
		{
			num = 1f;
		}
		VisionDragItem[CurrentDragIndex].TickDoCeaseAnimation(num);
		if (num >= 1f)
		{
			DoFailCeaseAnimation(CurrentDragIndex);
			ClearFailAnimationTick();
		}
	}

	[AsyncStateMachine(typeof(_003CDoFailCeaseAnimation_003Ed__155))]
	private UniTask DoFailCeaseAnimation(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDoFailCeaseAnimation_003Ed__155 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoFailCeaseAnimation_003Ed__155>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayCeaseAnimation_003Ed__156))]
	private UniTask PlayCeaseAnimation(int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCeaseAnimation_003Ed__156 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCeaseAnimation_003Ed__156>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearFailAnimationTick()
	{
		if (FailAnimationTick != -1)
		{
			TickSystem.Instance.Remove(FailAnimationTick);
			FailAnimationTick = -1;
		}
	}

	[AsyncStateMachine(typeof(_003CResetVisionPosition_003Ed__158))]
	private UniTask ResetVisionPosition(bool playBackToStartPositionAnimation = true)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResetVisionPosition_003Ed__158 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playBackToStartPositionAnimation = playBackToStartPositionAnimation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetVisionPosition_003Ed__158>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetIndexVisionMoveState(int index, bool state)
	{
		if (index >= 0)
		{
			VisionDragItem[index].SetMovingState(state);
		}
	}

	private void SetIndexVisionAnimateState(int index, bool state)
	{
		if (index >= 0)
		{
			RoleVisionItem[index].SetAnimationState(state);
		}
	}

	protected void OnEquipError()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		ResetVisionPosition();
	}

	private void RefreshEmptyItem()
	{
		int count = CurrentShowingDataList.Count;
		GetItem(35).SetUIActive(count == 0);
	}

	protected void OnPhantomEquip()
	{
		RefreshVisionDetailCompare();
	}

	private void OnAddPhantomItemList(IReadOnlyList<PhantomItem> phantomItemList, bool isCatch)
	{
		SuppressScrollOnRebuild = true;
		UpdateFilterComponent();
		SuppressScrollOnRebuild = false;
	}

	private void OnRemovePhantomItem(IReadOnlyList<int> uniqueIdList)
	{
		SuppressScrollOnRebuild = true;
		UpdateFilterComponent();
		SuppressScrollOnRebuild = false;
	}

	private void OnPhantomStackMerge(int mergedIncrId, int representativeIncrId)
	{
		if (CurrentSelectPhantomData != null && CurrentSelectPhantomData.GetUniqueId() == mergedIncrId)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(representativeIncrId);
			if (phantomBattleData != null)
			{
				SetCurrentSelectPhantomData(phantomBattleData);
			}
		}
	}

	protected void OnVisionFilterMonster()
	{
		RefreshFilterList();
	}

	private void OnMoveToScrollViewDragEndCallBack(int index, PhantomBattleData data)
	{
		ClearFailAnimationTick();
		CurrentRunningTime = 0f;
		CurrentDragIndex = 999;
		VisionDragItem[index].SetActive(state: false);
		VisionDragItem[index].ResetPosition();
		RoleVisionItem[index].ResetPosition();
		GetItem(15).SetRaycastTarget(false);
		RoleInstance roleInstance = RoleModel.Instance.GetRoleInstanceById(RoleId);
		Action doFunction = () =>
		{
			PhantomBattleController.Instance.SendPhantomPutOnRequest(data.GetUniqueId(), roleInstance.GetRoleId(), index);
		};
		DoEquip(data, index, doFunction);
	}

	protected void OnDragEndCallBack(VisionCommonDragItem self, List<VisionCommonDragItem> targets, bool _)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (targets.Count < 1)
		{
			ResetVisionPosition();
			AudioSystem.Instance.PostEvent("ui_vision_item_drop");
			return;
		}
		int targetIndex = VisionCommonDragItem.GetOverlapIndex(self, targets);
		if (targetIndex == -1)
		{
			ResetVisionPosition();
			return;
		}
		if (self.GetCurrentIndex() == -1)
		{
			ResetVisionPosition();
		}
		int selfIndex = self.GetCurrentIndex();
		RoleInstance currentRoleInstance = RoleModel.Instance.GetRoleInstanceById(RoleId);
		bool fromDrag = selfIndex != -1;
		Action doFunction = () =>
		{
			SetIndexVisionMoveState(selfIndex, state: true);
			SetIndexVisionMoveState(targetIndex, state: true);
			SetIndexVisionAnimateState(selfIndex, state: true);
			SetIndexVisionAnimateState(targetIndex, state: true);
			PhantomBattleController.Instance.SendPhantomPutOnRequest((self.GetCurrentData() as PhantomBattleData).GetUniqueId(), currentRoleInstance.GetRoleId(), targetIndex, selfIndex, fromDrag);
		};
		DoEquip(self.GetCurrentData() as PhantomBattleData, targetIndex, doFunction);
	}

	private void OnEquipEquipment(int selfIndex, int targetIndex, bool fromDrag)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		CurrentDragIndex = 999;
		if (selfIndex >= 0)
		{
			VisionDragItem[selfIndex].SetActive(state: true);
			RoleVisionItem[selfIndex].SetAniLightState(state: false);
		}
		if (!fromDrag || selfIndex == -1)
		{
			SetIndexVisionMoveState(selfIndex, state: false);
			SetIndexVisionMoveState(targetIndex, state: false);
			SetIndexVisionAnimateState(selfIndex, state: false);
			SetIndexVisionAnimateState(targetIndex, state: false);
			RefreshOnEquip();
			SetCurrentSelectIndex(targetIndex);
			RefreshVisionBySelectIndex(meshChangeGoldEffect: true, needResetScrollerWhenUniqueIdZero: false, needScrollToItem: false);
			if (RoleVisionItem[targetIndex].GetCurrentData() != null)
			{
				PlayTargetIndexEquipmentCeaseAnimation(targetIndex);
			}
			if (selfIndex >= 0)
			{
				AudioSystem.Instance.PostEvent("ui_vision_equip_off");
			}
			else
			{
				AudioSystem.Instance.PostEvent("ui_vision_equip_on");
			}
		}
		else
		{
			UiLayer.Instance.SetShowMaskLayer("OnEquipVision", show: true);
			ClearAnimationTick();
			CurrentRunningTime = 0f;
			Vector2D animationTargetPos = VisionDragItem[targetIndex].GetAnimationTargetPos();
			VisionDragItem[selfIndex].SetDragComponentToTargetPositionParam(animationTargetPos);
			Vector2D animationTargetPos2 = VisionDragItem[selfIndex].GetAnimationTargetPos();
			VisionDragItem[targetIndex].SetDragComponentToTargetPositionParam(animationTargetPos2);
			CurrentAnimationSourceIndex = selfIndex;
			CurrentAnimationTargetIndex = targetIndex;
			SetIndexVisionMoveState(CurrentAnimationSourceIndex, state: true);
			SetIndexVisionMoveState(CurrentAnimationTargetIndex, state: true);
			SetIndexVisionAnimateState(CurrentAnimationSourceIndex, state: true);
			SetIndexVisionAnimateState(CurrentAnimationTargetIndex, state: true);
			MoveAnimationTick = TickSystem.Instance.Add((Action<float>)OnTick, "RoleVisionAnimation", (ETickingGroup)0, true, 0, true).Id;
		}
	}

	[AsyncStateMachine(typeof(_003CPlayTargetIndexEquipmentCeaseAnimation_003Ed__171))]
	private UniTask PlayTargetIndexEquipmentCeaseAnimation(int targetIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTargetIndexEquipmentCeaseAnimation_003Ed__171 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetIndex = targetIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTargetIndexEquipmentCeaseAnimation_003Ed__171>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTick(float _)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		CurrentRunningTime += Time.Instance.DeltaTime;
		float num = CurrentRunningTime / 300f;
		if (num >= 1f)
		{
			num = 1f;
		}
		VisionDragItem[CurrentAnimationSourceIndex].TickDoCeaseAnimation(num);
		VisionDragItem[CurrentAnimationTargetIndex].TickDoCeaseAnimation(num);
		if (num >= 1f)
		{
			DoCeaseAnimationAndResetView();
			ClearAnimationTick();
			AudioSystem.Instance.PostEvent("ui_vision_equip_on");
		}
	}

	[AsyncStateMachine(typeof(_003CDoCeaseAnimationAndResetView_003Ed__173))]
	private UniTask DoCeaseAnimationAndResetView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDoCeaseAnimationAndResetView_003Ed__173 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoCeaseAnimationAndResetView_003Ed__173>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshOnEquip()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		RefreshPhantomNotReload();
		RefreshPhantomHead();
		RefreshVisionDetailCompare();
		RefreshCostText();
		RefreshSwitchButtonText();
		ResetVisionPosition();
		RefreshSelectAllToggleState();
	}

	private void ClearAnimationTick()
	{
		if (MoveAnimationTick != -1)
		{
			TickSystem.Instance.Remove(MoveAnimationTick);
			MoveAnimationTick = -1;
		}
	}

	private void OnClickBackBtn()
	{
		CloseMe();
	}

	private int GetCostMax()
	{
		return PhantomBattleModel.Instance.GetMaxCost();
	}

	private void CheckAndCreateVisionHandle()
	{
		if (!UiSceneManager.Instance.HasVisionSkeletalHandle())
		{
			UiSceneManager.Instance.InitVisionSkeletalHandle();
		}
		VisionSkeletalHandle = UiSceneManager.Instance.GetVisionSkeletalHandle();
	}

	private void DestroyVisionHandle()
	{
		UiSceneManager.Instance.DestroyVisionSkeletalHandle();
		VisionSkeletalHandle = null;
		CurrentMeshId = 0;
	}

	protected override void OnBeforeHide()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleModel.Instance?.ReduceNeedCameraFocusMethodDisableViewCount();
		VisionEquipmentRecommendItem.Hide();
		UUIExtendToggle? extendToggle = GetExtendToggle(34);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		RefreshUiBlur(state: false);
	}

	protected override void OnBeforePlayCloseSequence()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		DestroyVisionHandle();
		UUIExtendToggle? extendToggle = GetExtendToggle(34);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		DestroyVisionHandle();
		VisionSkeletalHandle = null;
		ClearScrollerMoveTick();
		TryUnbindConfirmButtonRedDot();
		LoopScrollView.ClearGridProxies();
		ClearPhantomClickTick();
		ClearAnimationTick();
		ClearFailAnimationTick();
		StaticTabComponent.Destroy();
		MultiSelectDropDown?.Destroy();
		RefreshUiBlur(state: false);
	}

	private bool NeedClearSelectMainPhantom()
	{
		Dictionary<FilterDefine.EFilterType, Dictionary<int, string>> selectRuleDataMap = FilterEntrance.GetSelectRuleDataMap();
		int? num = VisionRecommendModel.Instance?.CurrentMainPhantom?.MonsterId;
		bool result = false;
		if (num.HasValue)
		{
			if (selectRuleDataMap == null || selectRuleDataMap.Count != 1)
			{
				result = true;
			}
			else
			{
				using Dictionary<FilterDefine.EFilterType, Dictionary<int, string>>.ValueCollection.Enumerator enumerator = selectRuleDataMap.Values.GetEnumerator();
				if (enumerator.MoveNext())
				{
					Dictionary<int, string> current = enumerator.Current;
					if (current == null || current.Count > 1 || !current.ContainsKey(num.Value))
					{
						result = true;
					}
				}
			}
		}
		return result;
	}

	private void OnFilterRefresh(List<IPhantomItemData> list, bool ifOutSideChange, EFilterSortType type)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (type == EFilterSortType.Filter && !ifOutSideChange && NeedClearSelectMainPhantom())
		{
			VisionEquipmentRecommendItem.ClearSelectMainPhantom(bTriggerDeselectCallback: false);
			return;
		}
		List<PhantomBattleData> list2 = new List<PhantomBattleData>();
		foreach (IPhantomItemData item in list)
		{
			PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(item.Id);
			if (phantomBattleData != null)
			{
				list2.Add(phantomBattleData);
			}
		}
		CurrentShowingDataList = list2;
		RefreshPhantom();
		bool uIActive = list != null && list.Count > 0;
		((ULGUIBehaviour)GetLoopScrollViewComponent(6)).RootUIComp.Get().SetUIActive(uIActive);
		if (!SuppressScrollOnRebuild)
		{
			RefreshDefaultVisionOnFilter(list.ToArray(), ifOutSideChange, type);
		}
	}

	private void RefreshDefaultVisionOnFilter(IPhantomItemData[] dataList, bool ifOutSideChange, EFilterSortType type)
	{
		if (dataList == null || dataList.Length == 0)
		{
			return;
		}
		int num = 0;
		if (type == EFilterSortType.Sort && !ifOutSideChange)
		{
			num = dataList[0].Id;
		}
		else
		{
			int num2 = dataList.Length;
			for (int i = 0; i < num2; i++)
			{
				if (dataList[i].Id == CurrentSelectPhantomData?.GetUniqueId())
				{
					num = CurrentSelectPhantomData?.GetUniqueId() ?? 0;
					break;
				}
			}
			if (num == 0)
			{
				num = dataList[0].Id;
			}
		}
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(num);
		if (phantomBattleData == null && CurrentShowingDataList.Count > 0)
		{
			phantomBattleData = CurrentShowingDataList[0];
			num = phantomBattleData.GetUniqueId();
		}
		SetCurrentSelectPhantomData(phantomBattleData);
		ScrollToUniqueItem(num);
		RefreshCurrentDetailComponent(CurrentSelectPhantomData);
		RefreshVisionDetailCompare();
		RefreshMesh(num);
		RefreshSkinButton();
		RefreshPhantomClickState();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		List<PhantomBattleData> currentShowingDataList = CurrentShowingDataList;
		if (currentShowingDataList.Count == 0)
		{
			return null;
		}
		if (configParams.Length != 2)
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "声骸聚焦引导extraParam配置错误", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (configParams[0] == "txt")
		{
			UUIItem val = VisionDetailComponent?.GetTxtItemByIndex(int.Parse(configParams[1]));
			if (val != null)
			{
				return new UUIItem[2] { val, val };
			}
		}
		if (configParams[0] == "item")
		{
			int num = int.Parse(configParams[1]);
			if (num == 0)
			{
				Log.Instance.Error((ELogModule)52, (ELogAuthor)16, "声骸聚焦引导extraParam字段配置错误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
				return null;
			}
			int gridIndex = -1;
			for (int i = 0; i < currentShowingDataList.Count; i++)
			{
				if (currentShowingDataList[i].GetMonsterId(useSkin: true) == num)
				{
					gridIndex = i;
					break;
				}
			}
			LoopScrollView.ScrollToGridIndex(gridIndex);
			UUIItem grid = LoopScrollView.GetGrid(gridIndex);
			return new UUIItem[2] { grid, grid };
		}
		return null;
	}

	private void RefreshSkinButton()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		int? num = CurrentSelectPhantomData?.GetMonsterId();
		if (!num.HasValue)
		{
			((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		int[] monsterSkinListByMonsterId = PhantomBattleModel.Instance.GetMonsterSkinListByMonsterId(num.Value);
		if (monsterSkinListByMonsterId == null)
		{
			((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		bool uIActive = monsterSkinListByMonsterId.Length > 1;
		((ULGUIBehaviour)GetButton(27)).RootUIComp.Get().SetUIActive(uIActive);
		bool monsterSkinListHasNew = PhantomBattleModel.Instance.GetMonsterSkinListHasNew(CurrentSelectPhantomData.GetConfigId());
		GetItem(31).SetUIActive(monsterSkinListHasNew);
	}
}
