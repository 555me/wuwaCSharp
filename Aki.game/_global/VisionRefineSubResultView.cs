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

public class VisionRefineSubResultView : UiViewBase
{
	private enum EComponent
	{
		SlotItem,
		LeftVertical,
		RightVertical,
		VerticalItem,
		LeftButtonItem,
		RightButtonItem,
		MidDownTipText,
		LeftVerticalTips,
		RightVerticalTips
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineSubResultView _003C_003E4__this;

		private VisionRefineBatchResultViewData _003Cdata_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0269: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_035f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			//IL_0381: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0231: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineSubResultView visionRefineSubResultView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UUIVerticalLayout? verticalLayout;
				Func<VisionRefineAttributeItem> gridProxyCreateFunction;
				UUIItem? item;
				AActor obj;
				switch (num)
				{
				default:
					_003Cdata_003E5__2 = visionRefineSubResultView.OpenParam as VisionRefineBatchResultViewData;
					visionRefineSubResultView.SlotItem = new VisionRefineSlotItem();
					val2 = visionRefineSubResultView.SlotItem.CreateThenShowByActorAsync(((UActorComponent)visionRefineSubResultView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00af;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00af;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ce;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_027f;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0312;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_027f:
					val.GetResult();
					visionRefineSubResultView.LeftBtn = new VisionRefineBatchResultButton();
					visionRefineSubResultView.LeftBtn.OnClickCallback = visionRefineSubResultView.OnClickCancel;
					val2 = visionRefineSubResultView.LeftBtn.CreateThenShowByActorAsync(((UActorComponent)visionRefineSubResultView.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0312;
					IL_00af:
					val.GetResult();
					visionRefineSubResultView.SlotItem.SetBtnInteractive(interActive: false);
					if (!_003Cdata_003E5__2.UniqueId.HasValue)
					{
						visionRefineSubResultView.SlotItem.SetUiActive(visibility: false);
					}
					else
					{
						visionRefineSubResultView.SlotItem.SetUiActive(visibility: true);
						PhantomDataBase phantomDataBase = PhantomBattleModel.Instance.GetPhantomDataBase(_003Cdata_003E5__2.UniqueId.Value);
						PhantomItemData phantomItemData = InventoryModel.Instance.GetPhantomItemData(_003Cdata_003E5__2.UniqueId.Value);
						visionRefineSubResultView.SlotItem.RefreshByData(phantomItemData, isConfirm: true, phantomDataBase.GetCost());
					}
					visionRefineSubResultView.LeftVert = new GenericLayout<VisionRefineAttributeItem, VisionRefineAttributeItemData>((UUILayoutBase)(object)visionRefineSubResultView.GetVerticalLayout(1), visionRefineSubResultView.InitAttrItem);
					val2 = visionRefineSubResultView.LeftVert.RefreshByDataAsync(_003Cdata_003E5__2.LeftAttrList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01ce;
					IL_01ce:
					val.GetResult();
					verticalLayout = visionRefineSubResultView.GetVerticalLayout(2);
					gridProxyCreateFunction = visionRefineSubResultView.InitAttrItem;
					item = visionRefineSubResultView.GetItem(3);
					obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					visionRefineSubResultView.RightVert = new GenericLayout<VisionRefineAttributeItem, VisionRefineAttributeItemData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
					val2 = visionRefineSubResultView.RightVert.RefreshByDataAsync(_003Cdata_003E5__2.RightAttrList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_027f;
					IL_0312:
					val.GetResult();
					visionRefineSubResultView.LeftBtn.SetText("Text_Cancel_Text");
					visionRefineSubResultView.RightBtn = new VisionRefineBatchResultButton();
					visionRefineSubResultView.RightBtn.OnClickCallback = visionRefineSubResultView.OnClickConfirm;
					val2 = visionRefineSubResultView.RightBtn.CreateThenShowByActorAsync(((UActorComponent)visionRefineSubResultView.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				visionRefineSubResultView.RightBtn.SetText("Text_Confirm_Text");
				if (!string.IsNullOrEmpty(_003Cdata_003E5__2.ConfirmTipTextId))
				{
					LguiUtil.Instance.SetLocalTextNew(visionRefineSubResultView.GetText(6), _003Cdata_003E5__2.ConfirmTipTextId);
				}
				visionRefineSubResultView.RefreshAvailableAttrTips(_003Cdata_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003COnClickCancelInternal_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineSubResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineSubResultView visionRefineSubResultView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					VisionRefineBatchResultViewData visionRefineBatchResultViewData = visionRefineSubResultView.OpenParam as VisionRefineBatchResultViewData;
					if (visionRefineBatchResultViewData.OnClickCancel == null)
					{
						goto IL_0086;
					}
					UniTask val = visionRefineBatchResultViewData.OnClickCancel();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnClickCancelInternal_003Ed__13>(ref val2, ref this);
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
				goto IL_0086;
				IL_0086:
				visionRefineSubResultView.CloseMe();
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
	private struct _003COnClickConfirmInternal_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VisionRefineSubResultView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VisionRefineSubResultView visionRefineSubResultView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				}
				VisionRefineBatchResultViewData visionRefineBatchResultViewData = visionRefineSubResultView.OpenParam as VisionRefineBatchResultViewData;
				int? uniqueId = visionRefineBatchResultViewData.UniqueId;
				if (uniqueId.HasValue)
				{
					AttributeItemData attributeItemData = InventoryModel.Instance.GetAttributeItemData(uniqueId.Value);
					if (attributeItemData != null)
					{
						if (attributeItemData.CanLock() && !attributeItemData.GetIsLock())
						{
							InventoryController.Instance.ItemLockRequest(uniqueId.Value, bLock: true);
						}
						if (visionRefineBatchResultViewData.OnClickConfirm != null)
						{
							UniTask val2 = visionRefineBatchResultViewData.OnClickConfirm();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnClickConfirmInternal_003Ed__15>(ref val, ref this);
								return;
							}
							goto IL_00fa;
						}
						goto IL_0101;
					}
					Log.Instance.Error((ELogModule)161, (ELogAuthor)76, "Proto_PhantomPolishResponse.Proto_UpdateInfo 为空", default(ReadOnlySpan<(string, object)>));
				}
				goto end_IL_000e;
				IL_0101:
				visionRefineSubResultView.CloseMe();
				goto end_IL_000e;
				IL_00fa:
				val.GetResult();
				goto IL_0101;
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

	private VisionRefineSlotItem? SlotItem;

	private GenericLayout<VisionRefineAttributeItem, VisionRefineAttributeItemData>? LeftVert;

	private GenericLayout<VisionRefineAttributeItem, VisionRefineAttributeItemData>? RightVert;

	private VisionRefineBatchResultButton? LeftBtn;

	private VisionRefineBatchResultButton? RightBtn;

	public VisionRefineSubResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private VisionRefineAttributeItem InitAttrItem()
	{
		return new VisionRefineAttributeItem();
	}

	private void RefreshAvailableAttrTips(VisionRefineBatchResultViewData data)
	{
		if (!data.HasRecommendData)
		{
			UUIText? text = GetText(7);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUIText? text2 = GetText(8);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			return;
		}
		int num = CalcRecommentCount(data.LeftAttrList);
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "Text_Refresh_HaveAvailableAttr", new _003C_003Ez__ReadOnlySingleElementList<object>(num.ToString()));
		UUIText? text3 = GetText(7);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(true);
		}
		int num2 = CalcRecommentCount(data.RightAttrList);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "Text_Refresh_HaveAvailableAttr", new _003C_003Ez__ReadOnlySingleElementList<object>(num2.ToString()));
		UUIText? text4 = GetText(8);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(true);
		}
	}

	private int CalcRecommentCount(VisionRefineAttributeItemData[] attrList)
	{
		int num = 0;
		for (int i = 0; i < attrList.Length; i++)
		{
			if (attrList[i].IsRecommend)
			{
				num++;
			}
		}
		return num;
	}

	private void OnClickCancel()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		VisionRefineBatchResultViewData visionRefineBatchResultViewData = OpenParam as VisionRefineBatchResultViewData;
		int num = CalcRecommentCount(visionRefineBatchResultViewData.LeftAttrList);
		int num2 = CalcRecommentCount(visionRefineBatchResultViewData.RightAttrList);
		if (num < num2)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.VisionRefineSubResultConfirm);
			Action value = () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(OnClickCancelInternal());
			};
			confirmBoxDataNew.FunctionMap[2] = value;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (!PhantomBattleModel.Instance.PhantomRefineRejectIgnore)
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomRefreshRejectConfirm);
			Action value2 = () =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtensions.Forget(OnClickCancelInternal());
			};
			confirmBoxDataNew2.FunctionMap[2] = value2;
			confirmBoxDataNew2.HasToggle = true;
			confirmBoxDataNew2.ToggleTextKey = "PhantomProject_CommonText";
			confirmBoxDataNew2.SetToggleFunction((bool isSelect) =>
			{
				PhantomBattleModel.Instance.PhantomRefineRejectIgnore = isSelect;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
		else
		{
			UniTaskExtensions.Forget(OnClickCancelInternal());
		}
	}

	[AsyncStateMachine(typeof(_003COnClickCancelInternal_003Ed__13))]
	private UniTask OnClickCancelInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickCancelInternal_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickCancelInternal_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickConfirm()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomBattleModel.Instance.PhantomRefineAcceptIgnore)
		{
			UniTaskExtensions.Forget(OnClickConfirmInternal());
			return;
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PhantomRefreshAcceptConfirm);
		Action value = () =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget(OnClickConfirmInternal());
		};
		confirmBoxDataNew.FunctionMap[2] = value;
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleTextKey = "PhantomProject_CommonText";
		confirmBoxDataNew.SetToggleFunction((bool isSelect) =>
		{
			PhantomBattleModel.Instance.PhantomRefineAcceptIgnore = isSelect;
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	[AsyncStateMachine(typeof(_003COnClickConfirmInternal_003Ed__15))]
	private UniTask OnClickConfirmInternal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnClickConfirmInternal_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnClickConfirmInternal_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
