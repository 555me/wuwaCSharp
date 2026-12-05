using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRefineResultView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		ItemVision,
		BtnMask,
		MainRewardLayout,
		ItemTips,
		ExtraRewardLayout,
		TipItem,
		CancelBtn,
		ConfirmBtn,
		AttrRoot,
		AttrTex,
		AttrText,
		AttrTipText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineResultView _003C_003E4__this;

		private IVisionRefineResultViewParam _003Cparam_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineResultView visionRefineResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01df;
				}
				visionRefineResultView.GetItem(3).SetUIActive(false);
				UUIItem val2 = ((ULGUIBehaviour)visionRefineResultView.GetGridLayout(4)).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(false);
				}
				visionRefineResultView.GetGridLayout(2).SetAlign((ELGUILayoutAlignmentType)1);
				_003Cparam_003E5__2 = visionRefineResultView.OpenParam as IVisionRefineResultViewParam;
				visionRefineResultView.SetTipsState(_003Cparam_003E5__2.ShowTips);
				PhantomPolishResponse response = _003Cparam_003E5__2.Response;
				PhantomBatchPolishResponse responseBatch = _003Cparam_003E5__2.ResponseBatch;
				bool flag = false;
				if (response != null && response.UpdateInfo != null)
				{
					visionRefineResultView.ItemDataList.Add(InventoryModel.Instance.GetPhantomItemDataByPhantomItem(response.UpdateInfo));
					flag = true;
				}
				else if (responseBatch != null && responseBatch.UpdateInfos.Count != 0)
				{
					IEnumerator<PhantomItem> enumerator = responseBatch.UpdateInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PhantomItem current = enumerator.Current;
							visionRefineResultView.ItemDataList.Add(InventoryModel.Instance.GetPhantomItemDataByPhantomItem(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					flag = true;
				}
				if (flag)
				{
					UUIGridLayout? gridLayout = visionRefineResultView.GetGridLayout(2);
					Func<VisionRecoverySlotGridItem> gridProxyCreateFunction = visionRefineResultView.InitVisionRecoverySlotGridItem;
					AActor owner = ((UActorComponent)visionRefineResultView.GetItem(0)).GetOwner();
					visionRefineResultView.MainRewardLayout = new GenericLayout<VisionRecoverySlotGridItem, PhantomItemData>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					UniTask val3 = visionRefineResultView.MainRewardLayout.RefreshByDataAsync(visionRefineResultView.ItemDataList);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_01df;
				}
				Log.Instance.Error((ELogModule)158, (ELogAuthor)76, "Proto_UpdateInfo为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_01df:
				val.GetResult();
				if (_003Cparam_003E5__2.PropIndexId.HasValue)
				{
					UUIItem? item = visionRefineResultView.GetItem(8);
					if (item != null)
					{
						item.SetUIActive(true);
					}
					Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(_003Cparam_003E5__2.PropIndexId.Value);
					UUIText? text = visionRefineResultView.GetText(10);
					PropertyIndex value = propertyIndexInfo.Value;
					text.ShowTextNew(value.Name);
					value = propertyIndexInfo.Value;
					visionRefineResultView.SetTextureShowUntilLoaded(value.Icon, visionRefineResultView.GetTexture(9));
				}
				else
				{
					UUIItem? item2 = visionRefineResultView.GetItem(8);
					if (item2 != null)
					{
						item2.SetUIActive(false);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparam_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparam_003E5__2 = null;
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
	private struct _003CTryLockRefineVisions_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> uidList;

		public VisionRefineResultView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineResultView visionRefineResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0120;
					}
					val2 = InventoryController.Instance.PhantomFuncValueBatchRequest(uidList.ToArray(), (PhantomBatchOper)0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTryLockRefineVisions_003Ed__8>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val2.GetResult())
				{
					ScrollingTipsController.Instance.ShowTipsById("ItemLockSuccess");
				}
				else
				{
					ScrollingTipsController.Instance.ShowTipsById("EchoAbandonToLock");
				}
				UniTask val3 = visionRefineResultView.MainRewardLayout.RefreshByDataAsync(visionRefineResultView.ItemDataList);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryLockRefineVisions_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_0120;
				IL_0120:
				val.GetResult();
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

	private GenericLayout<VisionRecoverySlotGridItem, PhantomItemData>? MainRewardLayout;

	private readonly List<PhantomItemData> ItemDataList = new List<PhantomItemData>();

	public Action<bool>? OnCloseCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIGridLayout)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(7, new Action(OnGoToPhantomLevelUp)),
			(1, new Action(OnClickMask)),
			(6, new Action(OnClickMask))
		};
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

	protected override void OnAfterShow()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (PhantomItemData itemData in ItemDataList)
		{
			int uniqueId = itemData.GetUniqueId();
			AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId);
			if (attributeItemData == null)
			{
				Log.Instance.Error((ELogModule)158, (ELogAuthor)76, "Proto_PhantomPolishResponse.Proto_UpdateInfo为空", default(ReadOnlySpan<(string, object)>));
			}
			else if (attributeItemData.CanLock() && !attributeItemData.GetIsLock())
			{
				list.Add(uniqueId);
			}
		}
		if (list.Count > 0)
		{
			UniTaskExtensions.Forget(TryLockRefineVisions(list));
		}
	}

	[AsyncStateMachine(typeof(_003CTryLockRefineVisions_003Ed__8))]
	private UniTask TryLockRefineVisions(List<int> uidList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryLockRefineVisions_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uidList = uidList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryLockRefineVisions_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisionRecoverySlotGridItem InitVisionRecoverySlotGridItem()
	{
		return new VisionRecoverySlotGridItem(OnClickRewardCallback, showRemoveBtn: false);
	}

	private void OnClickMask()
	{
		CloseMe(OnCloseCallback);
	}

	private void OnGoToPhantomLevelUp()
	{
		if (ItemDataList.Count != 1)
		{
			return;
		}
		VisionIntensifyViewPassData visionIntensifyViewPassData = new VisionIntensifyViewPassData();
		visionIntensifyViewPassData.UniqueId = ItemDataList[0].GetUniqueId();
		UiManager.Instance.OpenView(EUiViewName.VisionIntensifyView, visionIntensifyViewPassData);
		CloseMe((bool success) =>
		{
			if (OnCloseCallback != null)
			{
				OnCloseCallback(success);
			}
		});
	}

	private void OnClickRewardCallback(bool isAddVision, PhantomItemData? data)
	{
		if (data != null)
		{
			ItemController.Instance.OpenItemTipsByItemUid(data.GetUniqueId(), data.GetConfigId());
		}
	}

	private void SetTipsState(bool active)
	{
		GetItem(5).SetUIActive(active);
		((UUISelectableComponent)GetButton(1)).SetSelfInteractive(!active);
	}
}
