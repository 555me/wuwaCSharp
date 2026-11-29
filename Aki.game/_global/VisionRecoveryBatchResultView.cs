using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRecoveryBatchResultView : UiViewBase
{
	private enum EComponent
	{
		VisionItem,
		MaskBtn,
		MainRewardLayout,
		TipsItem,
		ExtraRewardLayout
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRecoveryBatchResultView _003C_003E4__this;

		private OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse> _003Cresponse_003E5__2;

		private List<PhantomItemData> _003CphantomItemList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private List<PhantomItemData> _003CextraPhantomItemList_003E5__4;

		private void MoveNext()
		{
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0337: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRecoveryBatchResultView visionRecoveryBatchResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019a;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0247;
				}
				List<AddCountItemInfo> itemInfos = new List<AddCountItemInfo>();
				object openParam = visionRecoveryBatchResultView.OpenParam;
				UniTask val2;
				if (openParam is OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>)
				{
					_003Cresponse_003E5__2 = (OneOf<PhantomBatchDirectRefiningResponse, PhantomBatchRefiningResponse>)openParam;
					if (_003Cresponse_003E5__2.HasValue)
					{
						if (_003Cresponse_003E5__2.IsT1)
						{
							itemInfos = new List<AddCountItemInfo>((IEnumerable<AddCountItemInfo>)_003Cresponse_003E5__2.AsT1.Items);
						}
						else if (_003Cresponse_003E5__2.IsT2)
						{
							itemInfos = new List<AddCountItemInfo>((IEnumerable<AddCountItemInfo>)_003Cresponse_003E5__2.AsT2.Items);
						}
						UUIGridLayout? gridLayout = visionRecoveryBatchResultView.GetGridLayout(2);
						Func<VisionRecoverySlotGridItem> gridProxyCreateFunction = visionRecoveryBatchResultView.InitVisionRecoverySlotGridItem;
						AActor owner = ((UActorComponent)visionRecoveryBatchResultView.GetItem(0)).GetOwner();
						visionRecoveryBatchResultView.MainRewardLayout = new GenericLayout<VisionRecoverySlotGridItem, PhantomItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
						UUIGridLayout? gridLayout2 = visionRecoveryBatchResultView.GetGridLayout(4);
						Func<VisionRecoverySlotGridItem> gridProxyCreateFunction2 = visionRecoveryBatchResultView.InitVisionRecoverySlotGridItem;
						AActor owner2 = ((UActorComponent)visionRecoveryBatchResultView.GetItem(0)).GetOwner();
						visionRecoveryBatchResultView.ExtraRewardLayout = new GenericLayout<VisionRecoverySlotGridItem, PhantomItemData>((UUILayoutBase)(object)gridLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
						_003CphantomItemList_003E5__3 = PhantomBattleModel.Instance.GetVisionRecoverySortPhantomItemList(itemInfos);
						val2 = visionRecoveryBatchResultView.MainRewardLayout.RefreshByDataAsync(_003CphantomItemList_003E5__3);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_019a;
					}
				}
				Log.Instance.Info((ELogModule)161, (ELogAuthor)59, "VisionRecoveryBatchResultView responseData为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0247:
				val.GetResult();
				visionRecoveryBatchResultView.GetItem(3).SetUIActive(_003CextraPhantomItemList_003E5__4.Count > 0);
				((ULGUIBehaviour)visionRecoveryBatchResultView.GetGridLayout(4)).RootUIComp.Get().SetUIActive(_003CextraPhantomItemList_003E5__4.Count > 0);
				ELGUILayoutAlignmentType align = (ELGUILayoutAlignmentType)(_003CphantomItemList_003E5__3.Count <= 7);
				visionRecoveryBatchResultView.GetGridLayout(2).SetAlign(align);
				align = (ELGUILayoutAlignmentType)(_003CextraPhantomItemList_003E5__4.Count <= 7);
				visionRecoveryBatchResultView.GetGridLayout(4).SetAlign(align);
				_003CextraPhantomItemList_003E5__4 = null;
				goto end_IL_000e;
				IL_019a:
				val.GetResult();
				if (_003Cresponse_003E5__2.IsT2)
				{
					_003CextraPhantomItemList_003E5__4 = PhantomBattleModel.Instance.GetVisionRecoverySortPhantomItemList(new List<AddCountItemInfo>((IEnumerable<AddCountItemInfo>)_003Cresponse_003E5__2.AsT2.ExtraItems));
					val2 = visionRecoveryBatchResultView.ExtraRewardLayout.RefreshByDataAsync(_003CextraPhantomItemList_003E5__4);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0247;
				}
				visionRecoveryBatchResultView.ExtraRewardLayout.GetRootUiItem().SetUIActive(false);
				visionRecoveryBatchResultView.GetItem(3).SetUIActive(false);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresponse_003E5__2 = default;
				_003CphantomItemList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresponse_003E5__2 = default;
			_003CphantomItemList_003E5__3 = null;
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

	private const int CELLS_PER_LINE = 7;

	private GenericLayout<VisionRecoverySlotGridItem, PhantomItemData>? MainRewardLayout;

	private GenericLayout<VisionRecoverySlotGridItem, PhantomItemData>? ExtraRewardLayout;

	public VisionRecoveryBatchResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIGridLayout))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickMaskBtn)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisionRecoverySlotGridItem InitVisionRecoverySlotGridItem()
	{
		return new VisionRecoverySlotGridItem(OnClickRewardCallback, showRemoveBtn: false);
	}

	private void OnClickMaskBtn()
	{
		CloseMe();
	}

	private void OnClickRewardCallback(bool isAddVision, PhantomItemData? data)
	{
		if (data != null)
		{
			ItemController.Instance.OpenItemTipsByItemUid(data.GetUniqueId(), data.GetConfigId());
		}
	}
}
