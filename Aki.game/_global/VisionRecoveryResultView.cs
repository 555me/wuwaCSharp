using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class VisionRecoveryResultView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		RecoverySlotPanel,
		RecoveryMainReward,
		RecoverySubRewardRoot,
		RecoverySubRewardItemRoot,
		RecoverySubRewardItem,
		MaskBtn
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRecoveryResultView _003C_003E4__this;

		private List<PhantomItem> _003CcostPhantoms_003E5__2;

		private List<AddCountItemInfo> _003Citems_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0267: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0274: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRecoveryResultView visionRecoveryResultView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				object? openParam;
				switch (num)
				{
				default:
					_003CcostPhantoms_003E5__2 = new List<PhantomItem>();
					_003Citems_003E5__3 = new List<AddCountItemInfo>();
					if (visionRecoveryResultView.OpenParam is OneOf<PhantomBatchDirectRefiningResponse, PhantomRefiningResponse> val2 && val2.HasValue)
					{
						if (val2.IsT1)
						{
							PhantomBatchDirectRefiningResponse asT = val2.AsT1;
							_003CcostPhantoms_003E5__2 = new List<PhantomItem>((IEnumerable<PhantomItem>)asT.CostPhantoms);
							_003Citems_003E5__3 = new List<AddCountItemInfo>((IEnumerable<AddCountItemInfo>)asT.Items);
						}
						else
						{
							PhantomRefiningResponse asT2 = val2.AsT2;
							_003CcostPhantoms_003E5__2 = new List<PhantomItem>((IEnumerable<PhantomItem>)asT2.CostPhantoms);
							_003Citems_003E5__3 = new List<AddCountItemInfo>((IEnumerable<AddCountItemInfo>)asT2.Items);
						}
						visionRecoveryResultView.RecoverySlotPanel = new VisionRecoverySlotPanel(null, showRemoveBtn: false);
						val3 = visionRecoveryResultView.RecoverySlotPanel.CreateThenShowByActorAsync(((UActorComponent)visionRecoveryResultView.GetItem(0)).GetOwner());
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_015c;
					}
					Log.Instance.Info((ELogModule)161, (ELogAuthor)59, "VisionRecoveryResultView responseData为空", default(ReadOnlySpan<(string, object)>));
					break;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e9;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0283;
					}
					IL_015c:
					val.GetResult();
					visionRecoveryResultView.MainRewardVision = new VisionRecoverySlotItem(visionRecoveryResultView.OnClickRewardCallback, showRemoveBtn: false);
					val3 = visionRecoveryResultView.MainRewardVision.CreateThenShowByActorAsync(((UActorComponent)visionRecoveryResultView.GetItem(1)).GetOwner());
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_01e9;
					IL_0283:
					val.GetResult();
					openParam = visionRecoveryResultView.OpenParam;
					visionRecoveryResultView.BindStartAnimationCallBack((IReadOnlyList<AddCountItemInfo>)((PhantomRefiningResponse)((openParam is PhantomRefiningResponse) ? openParam : null)).ExtraItems);
					break;
					IL_01e9:
					val.GetResult();
					visionRecoveryResultView.RefreshRecoverySlotPanel(_003CcostPhantoms_003E5__2);
					visionRecoveryResultView.RefreshMainReward(_003Citems_003E5__3);
					if (visionRecoveryResultView.OpenParam is PhantomRefiningResponse)
					{
						object? openParam2 = visionRecoveryResultView.OpenParam;
						val3 = visionRecoveryResultView.RefreshSubReward((IReadOnlyList<AddCountItemInfo>)((PhantomRefiningResponse)((openParam2 is PhantomRefiningResponse) ? openParam2 : null)).ExtraItems);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0283;
					}
					visionRecoveryResultView.GetItem(2).SetUIActive(false);
					break;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcostPhantoms_003E5__2 = null;
				_003Citems_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcostPhantoms_003E5__2 = null;
			_003Citems_003E5__3 = null;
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
	private struct _003CRefreshSubReward_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRecoveryResultView _003C_003E4__this;

		public IReadOnlyList<AddCountItemInfo> items;

		private List<PhantomItemData> _003CphantomItemList_003E5__2;

		private UUIItem _003CrewardOriginalItem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRecoveryResultView visionRecoveryResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0184;
				}
				UUIItem item = visionRecoveryResultView.GetItem(2);
				if (items.Count <= 0)
				{
					item.SetUIActive(false);
				}
				else
				{
					_003CphantomItemList_003E5__2 = InventoryModel.Instance.GetPhantomItemDataListByAddCountItemInfo(items);
					if (_003CphantomItemList_003E5__2.Count > 0)
					{
						item.SetUIActive(true);
						UUIItem item2 = visionRecoveryResultView.GetItem(3);
						_003CrewardOriginalItem_003E5__3 = visionRecoveryResultView.GetItem(4);
						List<UniTask> list = new List<UniTask>();
						List<PhantomItemData>.Enumerator enumerator = _003CphantomItemList_003E5__2.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								_ = enumerator.Current;
								VisionRecoverySlotItem visionRecoverySlotItem = new VisionRecoverySlotItem(visionRecoveryResultView.OnClickRewardCallback, showRemoveBtn: false);
								UUIItem val2 = LguiUtil.Instance.CopyItem(_003CrewardOriginalItem_003E5__3, (USceneComponent?)(object)item2);
								list.Add(visionRecoverySlotItem.CreateThenShowByActorAsync(((UActorComponent)val2).GetOwner()));
								visionRecoveryResultView.SubRewardVisionList.Add(visionRecoverySlotItem);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSubReward_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_0184;
					}
					Log.Instance.Info((ELogModule)161, (ELogAuthor)59, "VisionRecoveryResultView 次奖励转换失败，返回空", default(ReadOnlySpan<(string, object)>));
					item.SetUIActive(false);
				}
				goto end_IL_000e;
				IL_0184:
				val.GetResult();
				for (int i = 0; i < visionRecoveryResultView.SubRewardVisionList.Count; i++)
				{
					visionRecoveryResultView.SubRewardVisionList[i].RefreshUi(_003CphantomItemList_003E5__2[i]);
				}
				_003CrewardOriginalItem_003E5__3.SetUIActive(false);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CphantomItemList_003E5__2 = null;
				_003CrewardOriginalItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CphantomItemList_003E5__2 = null;
			_003CrewardOriginalItem_003E5__3 = null;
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

	private VisionRecoverySlotPanel? RecoverySlotPanel;

	private VisionRecoverySlotItem? MainRewardVision;

	private readonly List<VisionRecoverySlotItem> SubRewardVisionList = new List<VisionRecoverySlotItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (5, new Action(OnClickCloseBtn)) };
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

	private void RefreshRecoverySlotPanel(IReadOnlyList<PhantomItem> costPhantoms)
	{
		InventoryModel instance = InventoryModel.Instance;
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItem costPhantom in costPhantoms)
		{
			if (list.Count >= 5)
			{
				break;
			}
			PhantomItemData phantomItemDataByPhantomItem = instance.GetPhantomItemDataByPhantomItem(costPhantom);
			int stackUnitCount = PhantomStackUtil.GetStackUnitCount(costPhantom.StackCount);
			for (int i = 0; i < stackUnitCount; i++)
			{
				if (list.Count >= 5)
				{
					break;
				}
				list.Add(phantomItemDataByPhantomItem);
			}
		}
		RecoverySlotPanel.RefreshUi(list);
	}

	private void RefreshMainReward(IReadOnlyList<AddCountItemInfo> items)
	{
		List<PhantomItemData> phantomItemDataListByAddCountItemInfo = InventoryModel.Instance.GetPhantomItemDataListByAddCountItemInfo(items);
		if (phantomItemDataListByAddCountItemInfo.Count <= 0)
		{
			Log.Instance.Info((ELogModule)161, (ELogAuthor)59, "VisionRecoveryResultView 主奖励为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			MainRewardVision.RefreshUi(phantomItemDataListByAddCountItemInfo[0]);
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshSubReward_003Ed__9))]
	private UniTask RefreshSubReward(IReadOnlyList<AddCountItemInfo> items)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSubReward_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.items = items;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSubReward_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void BindStartAnimationCallBack(IReadOnlyList<AddCountItemInfo> items)
	{
		if (items.Count <= 0)
		{
			return;
		}
		UiViewSequence.AddSequenceFinishEvent("Start", (string _) =>
		{
			UiNavigationNewController.Instance.RepeatCursorMove();
			switch (items.Count)
			{
			case 1:
				UiViewSequence.PlaySequence("RewardA");
				break;
			case 2:
				UiViewSequence.PlaySequence("RewardB");
				break;
			case 3:
				UiViewSequence.PlaySequence("RewardC");
				break;
			case 4:
				UiViewSequence.PlaySequence("RewardD");
				break;
			default:
				UiViewSequence.PlaySequence("RewardD");
				break;
			}
		});
	}

	private void OnClickCloseBtn()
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
