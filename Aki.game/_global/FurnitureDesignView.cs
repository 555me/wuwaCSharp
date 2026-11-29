using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FurnitureDesignView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass62_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CSwitchArea_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass62_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass62_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.SwitchAreaAsync(obj.areaIndex, obj.slotEntityId, obj.subSlotIndex);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CSwitchArea_003Eb__0_003Ed>(ref val2, ref this);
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

		public FurnitureDesignView _003C_003E4__this;

		public int areaIndex;

		public int slotEntityId;

		public int subSlotIndex;

		[AsyncStateMachine(typeof(_003C_003CSwitchArea_003Eb__0_003Ed))]
		internal UniTask _003CSwitchArea_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CSwitchArea_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CSwitchArea_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass63_0
	{
		public int slotEntityId;

		public int subSlotIndex;

		internal bool _003CSwitchAreaAsync_003Eb__0(FurnitureSlotScrollItemData slotData)
		{
			if (slotData.SceneSlotEntityId == slotEntityId)
			{
				return slotData.SubSlotIndex == subSlotIndex;
			}
			return false;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureDesignView _003C_003E4__this;

		private BlackScreenController _003CblackScreenController_003E5__2;

		private string _003Creason_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDesignView furnitureDesignView = _003C_003E4__this;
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
						goto IL_01dc;
					}
					int selectedSlotIndex = furnitureDesignView.SelectedSlotIndex;
					furnitureDesignView.ResetSlotSelected();
					furnitureDesignView.UpdateSlotDataList();
					furnitureDesignView.SetSlotSelectedState(selectedSlotIndex);
					furnitureDesignView.UpdateFurnitureScrollItemDataList();
					furnitureDesignView.UpdateAreaPointDataList();
					furnitureDesignView.CurAreaCameraIndex = 0;
					val2 = UniTask.WhenAll(new UniTask[3]
					{
						furnitureDesignView.FurnitureSlotScrollView?.RefreshByDataAsync(furnitureDesignView.SlotDataList) ?? UniTask.CompletedTask,
						furnitureDesignView.FurnitureScrollItemScrollView?.RefreshByDataAsync(furnitureDesignView.FurnitureScrollItemDataList) ?? UniTask.CompletedTask,
						furnitureDesignView.AreaPointLayout?.RefreshByDataAsync(furnitureDesignView.AreaPointDataList) ?? UniTask.CompletedTask
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__33>(ref val, ref this);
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
				furnitureDesignView.RefreshFurnitureEmptyItem();
				furnitureDesignView.RefreshAtmosphereText();
				furnitureDesignView.RefreshAreaNameText();
				furnitureDesignView.RefreshPresetBtn();
				furnitureDesignView.RefreshSaveBtn();
				furnitureDesignView.LateScrollToFurnitureScrollItem();
				furnitureDesignView.RefreshSwitchAreaBtn();
				furnitureDesignView.RefreshAreaCameraSelectionItem();
				_003CblackScreenController_003E5__2 = BlackScreenController.Instance;
				_003Creason_003E5__3 = "OnFurnitureDesignViewBeforeShow";
				val2 = _003CblackScreenController_003E5__2.AddBlackScreenAsync("None", _003Creason_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__33>(ref val, ref this);
					return;
				}
				goto IL_01dc;
				IL_01dc:
				val.GetResult();
				furnitureDesignView.EnterCurSelectedSceneSlotCamera(needFade: false);
				furnitureDesignView.PauseTimeDilation();
				_003CblackScreenController_003E5__2.RemoveBlackScreen("Close", _003Creason_003E5__3);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CblackScreenController_003E5__2 = null;
				_003Creason_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CblackScreenController_003E5__2 = null;
			_003Creason_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureDesignView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDesignView furnitureDesignView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					furnitureDesignView.EditorAreaDataMap = FurnitureController.Instance.StartEditArea();
					IFurnitureDesignViewOpenData furnitureDesignViewOpenData = furnitureDesignView.OpenParam as IFurnitureDesignViewOpenData;
					furnitureDesignView.MapId = furnitureDesignViewOpenData.MapId;
					furnitureDesignView.AreaList = ((furnitureDesignView.EditorAreaDataMap != null) ? new List<int>(furnitureDesignView.EditorAreaDataMap.Keys) : new List<int>());
					furnitureDesignView.AreaList.Sort((int a, int b) => a - b);
					furnitureDesignView.SelectedAreaId = furnitureDesignViewOpenData.ToSelectAreaId;
					furnitureDesignView.SelectedAreaIndex = furnitureDesignView.AreaList.IndexOf(furnitureDesignView.SelectedAreaId);
					furnitureDesignView.SelectedSlotIndex = 0;
					furnitureDesignView.CaptionItem = new PopupCaptionItem();
					furnitureDesignView.CaptionItem.SetCloseCallBack(furnitureDesignView.OnClickCloseBtn);
					furnitureDesignView.AreaCameraSelectionItem = new FurnitureAreaCameraSelectionItem();
					furnitureDesignView.AreaCameraSelectionItem.PreBtnClickDelegate = furnitureDesignView.OnAreaCameraSelectionPreBtnClick;
					furnitureDesignView.AreaCameraSelectionItem.NextBtnClickDelegate = furnitureDesignView.OnAreaCameraSelectionNextBtnClick;
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = furnitureDesignView.GetScrollViewWithScrollbar(8);
					Func<FurnitureSlotScrollItem> gridProxyCreateFunction = furnitureDesignView.InitFurnitureSlotScrollItem;
					AActor owner = ((UActorComponent)furnitureDesignView.GetItem(10)).GetOwner();
					furnitureDesignView.FurnitureSlotScrollView = new GenericScrollViewNew<FurnitureSlotScrollItem, FurnitureSlotScrollItemData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
					furnitureDesignView.FurnitureScrollItemScrollView = new GenericScrollViewNew<FurnitureScrollItem, FurnitureScrollItemData>(furnitureDesignView.GetScrollViewWithScrollbar(12), furnitureDesignView.InitFurnitureItem);
					furnitureDesignView.AreaPointLayout = new GenericLayout<FurnitureAreaPointItem, bool>(furnitureDesignView.GetLayoutBase(6), furnitureDesignView.InitAreaPointItem);
					if (furnitureDesignView.EditorAreaDataMap != null && furnitureDesignView.EditorAreaDataMap.TryGetValue(furnitureDesignView.SelectedAreaId, out FurnitureAreaData value))
					{
						furnitureDesignView.CurEditAreaData = value;
					}
					FurnitureController instance = FurnitureController.Instance;
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						furnitureDesignView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)furnitureDesignView.GetItem(0)).GetOwner()),
						instance.LoadAllFurnitureSceneItemByMapIdAsync(furnitureDesignView.MapId, instance.FurnitureEntityFilter),
						furnitureDesignView.AreaCameraSelectionItem.CreateThenShowByActorAsync(((UActorComponent)furnitureDesignView.GetItem(25)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__32>(ref val2, ref this);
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
				furnitureDesignView.SequencePlayer = new LevelSequencePlayer(furnitureDesignView.RootItem);
				furnitureDesignView.SequencePlayer.BindSequenceCloseEvent(furnitureDesignView.OnSequenceClose);
				furnitureDesignView.AtmosphereTween = new LguiFloatTween();
				furnitureDesignView.AtmosphereTween.SetCurrentEase((LTweenEase)12);
				furnitureDesignView.AtmosphereTween.BindUpdateTween(furnitureDesignView.OnAtmosphereTweenUpdate);
				UUIExtendToggle? extendToggle = furnitureDesignView.GetExtendToggle(16);
				extendToggle.CanExecuteChange.Bind((Func<bool>)furnitureDesignView.CanAreaCameraToggleExecuteChange);
				extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)furnitureDesignView.OnClickAreaCameraToggle);
				UUIExtendToggle? extendToggle2 = furnitureDesignView.GetExtendToggle(22);
				extendToggle2.CanExecuteChange.Bind((Func<bool>)furnitureDesignView.CanBottomCameraToggleExecuteChange);
				extendToggle2.OnPointUpCallBack.Bind((Action<EToggleState>)furnitureDesignView.OnClickBottomCameraToggle);
				UUIExtendToggle? extendToggle3 = furnitureDesignView.GetExtendToggle(21);
				extendToggle3.CanExecuteChange.Bind((Func<bool>)furnitureDesignView.CanEyeToggleExecuteChange);
				extendToggle3.OnPointUpCallBack.Bind((Action<EToggleState>)furnitureDesignView.OnClickEyeToggle);
				((UUIItem)furnitureDesignView.GetArtText(19)).SetUIActive(false);
				FurnitureEntityVisibleManager furnitureEntityVisibleManager = FurnitureModel.Instance.FurnitureEntityVisibleManager;
				furnitureEntityVisibleManager.DisabledAllEntities();
				furnitureEntityVisibleManager.LockFurnitureEntity();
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
	private struct _003CPlaceToNewSlotAsync_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FurnitureDesignView _003C_003E4__this;

		public IFurniturePlaceToNewSlotContext placeToNewSlotContext;

		private FurnitureAreaData _003CsourceAreaData_003E5__2;

		private FurnitureAreaData _003CtargetAreaData_003E5__3;

		private int _003CfurnitureConfigId_003E5__4;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_020f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDesignView furnitureDesignView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					if (!furnitureDesignView.IsExchanging)
					{
						furnitureDesignView.IsExchanging = true;
						FurnitureController instance = FurnitureController.Instance;
						IFurnitureAreaSlotContext sourceContext = placeToNewSlotContext.SourceContext;
						_003CsourceAreaData_003E5__2 = sourceContext.AreaData;
						IFurnitureSlotContext slotContext = sourceContext.SlotContext;
						int slotEntityId = slotContext.SlotEntityId;
						IFurnitureAreaSlotContext targetContext = placeToNewSlotContext.TargetContext;
						_003CtargetAreaData_003E5__3 = targetContext.AreaData;
						int subSlotIndex = slotContext.SubSlotIndex;
						_003CfurnitureConfigId_003E5__4 = sourceContext.AreaData.GetPlacedFurnitureConfigId(slotEntityId, subSlotIndex);
						FurnitureSceneItemPlaceContext placeContext = new FurnitureSceneItemPlaceContext
						{
							AreaSlotContext = sourceContext,
							FurnitureId = -1,
							KeepSubFurniture = false
						};
						FurnitureSceneItemPlaceContext placeContext2 = new FurnitureSceneItemPlaceContext
						{
							AreaSlotContext = targetContext,
							FurnitureId = _003CfurnitureConfigId_003E5__4,
							KeepSubFurniture = true
						};
						UniTask val3 = UniTask.WhenAll(new UniTask[2]
						{
							instance.PlaceFurnitureAsync(placeContext),
							instance.PlaceFurnitureAsync(placeContext2)
						});
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaceToNewSlotAsync_003Ed__112>(ref val2, ref this);
							return;
						}
						goto IL_0152;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0152;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01be;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0152:
					val2.GetResult();
					val = FurnitureController.Instance.FurnitureSaveRequestAsync(_003CsourceAreaData_003E5__2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaceToNewSlotAsync_003Ed__112>(ref val, ref this);
						return;
					}
					goto IL_01be;
					IL_01be:
					val.GetResult();
					val = FurnitureController.Instance.FurnitureSaveRequestAsync(_003CtargetAreaData_003E5__3).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaceToNewSlotAsync_003Ed__112>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				furnitureDesignView.SelectedFurnitureConfigId = _003CfurnitureConfigId_003E5__4;
				furnitureDesignView.UpdateSlotDataList();
				furnitureDesignView.UpdateFurnitureScrollItemDataList();
				furnitureDesignView.FurnitureSlotScrollView?.RefreshByData(furnitureDesignView.SlotDataList);
				furnitureDesignView.RefreshFurnitureScrollItemLayout();
				furnitureDesignView.RefreshAtmosphereText(bPlayTween: true);
				furnitureDesignView.RefreshSaveBtn();
				UiManager.Instance.CloseView(EUiViewName.FurnitureGetWayView);
				furnitureDesignView.IsExchanging = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsourceAreaData_003E5__2 = null;
				_003CtargetAreaData_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsourceAreaData_003E5__2 = null;
			_003CtargetAreaData_003E5__3 = null;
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
	private struct _003CResetToBattleViewAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					CustomPromise<bool> resultPromise = new CustomPromise<bool>();
					UiManager.Instance.ResetToBattleView((bool success) =>
					{
						resultPromise.SetResult(success);
					});
					val = resultPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResetToBattleViewAsync_003Ed__84>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSaveInternalAsync_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FurnitureDesignView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDesignView furnitureDesignView = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0086;
				}
				if (furnitureDesignView.CurEditAreaData != null)
				{
					furnitureDesignView.SaveReport(bSave: true);
					val = FurnitureController.Instance.FurnitureSaveRequestAsync(furnitureDesignView.CurEditAreaData).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSaveInternalAsync_003Ed__82>(ref val, ref this);
						return;
					}
					goto IL_0086;
				}
				result = false;
				goto end_IL_000e;
				IL_0086:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CSwitchAreaAsync_003Ed__63 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int slotEntityId;

		public int subSlotIndex;

		public int areaIndex;

		public FurnitureDesignView _003C_003E4__this;

		private _003C_003Ec__DisplayClass63_0 _003C_003E8__1;

		private BlackScreenController _003CblackScreenController_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDesignView furnitureDesignView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass63_0();
				_003C_003E8__1.slotEntityId = slotEntityId;
				_003C_003E8__1.subSlotIndex = subSlotIndex;
				if (areaIndex >= 0 && areaIndex < furnitureDesignView.AreaList.Count)
				{
					_003CblackScreenController_003E5__2 = BlackScreenController.Instance;
					UniTask val2 = _003CblackScreenController_003E5__2.AddBlackScreenAsync("None", "SwitchArea");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSwitchAreaAsync_003Ed__63>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				goto end_IL_000e;
				IL_00e1:
				val.GetResult();
				furnitureDesignView.SelectedAreaIndex = areaIndex;
				furnitureDesignView.SelectedAreaId = furnitureDesignView.AreaList[areaIndex];
				furnitureDesignView.SelectedAreaIndex = areaIndex;
				if (furnitureDesignView.EditorAreaDataMap != null && furnitureDesignView.EditorAreaDataMap.TryGetValue(furnitureDesignView.SelectedAreaId, out FurnitureAreaData value))
				{
					furnitureDesignView.CurEditAreaData = value;
				}
				else
				{
					furnitureDesignView.CurEditAreaData = null;
				}
				furnitureDesignView.ResetSlotSelected();
				furnitureDesignView.UpdateSlotDataList();
				int slotSelectedState = 0;
				if (_003C_003E8__1.slotEntityId > 0)
				{
					slotSelectedState = furnitureDesignView.SlotDataList.FindIndex((FurnitureSlotScrollItemData slotData) => slotData.SceneSlotEntityId == _003C_003E8__1.slotEntityId && slotData.SubSlotIndex == _003C_003E8__1.subSlotIndex);
				}
				furnitureDesignView.SetSlotSelectedState(slotSelectedState);
				furnitureDesignView.UpdateFurnitureScrollItemDataList();
				furnitureDesignView.UpdateAreaPointDataList();
				furnitureDesignView.CurAreaCameraIndex = 0;
				furnitureDesignView.FurnitureSlotScrollView?.RefreshByData(furnitureDesignView.SlotDataList);
				furnitureDesignView.RefreshFurnitureScrollItemLayout(bPlayAnimation: true);
				furnitureDesignView.AreaPointLayout?.RefreshByData(furnitureDesignView.AreaPointDataList);
				furnitureDesignView.RefreshAtmosphereText();
				furnitureDesignView.RefreshAreaNameText();
				furnitureDesignView.RefreshSaveBtn();
				furnitureDesignView.RefreshAreaCameraSelectionItem();
				furnitureDesignView.EnterCurSelectedSceneSlotCamera(needFade: false);
				_003CblackScreenController_003E5__2.RemoveBlackScreen("Close", "SwitchArea");
				furnitureDesignView.SequencePlayer?.PlayOrReplaySequenceByName("Switch");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CblackScreenController_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CblackScreenController_003E5__2 = null;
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
	private struct _003CTeleportInternalAsync_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool bSave;

		public FurnitureDesignView _003C_003E4__this;

		public bool recover;

		private BlackScreenController _003CblackScreenController_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FurnitureDesignView furnitureDesignView = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val2;
				Awaiter<bool> val;
				FurnitureAreaData areaData;
				switch (num)
				{
				default:
				{
					_003CblackScreenController_003E5__2 = BlackScreenController.Instance;
					string tag = "SaveAndTeleport";
					val3 = _003CblackScreenController_003E5__2.AddBlackScreenAsync("None", tag);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportInternalAsync_003Ed__83>(ref val2, ref this);
						return;
					}
					goto IL_00a9;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a5;
				case 3:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0211;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0211:
					val2.GetResult();
					val = furnitureDesignView.ResetToBattleViewAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportInternalAsync_003Ed__83>(ref val, ref this);
						return;
					}
					break;
					IL_00a9:
					val2.GetResult();
					if (bSave)
					{
						val = furnitureDesignView.SaveInternalAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportInternalAsync_003Ed__83>(ref val, ref this);
							return;
						}
						goto IL_0113;
					}
					goto IL_011b;
					IL_01a5:
					val2.GetResult();
					goto IL_01ac;
					IL_01ac:
					val3 = FurnitureController.Instance.TeleportToAreaAsync(furnitureDesignView.SelectedAreaId);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportInternalAsync_003Ed__83>(ref val2, ref this);
						return;
					}
					goto IL_0211;
					IL_0113:
					val.GetResult();
					goto IL_011b;
					IL_011b:
					areaData = FurnitureModel.Instance.GetAreaData(furnitureDesignView.SelectedAreaId);
					if (recover && furnitureDesignView.CurEditAreaData != null && areaData != null)
					{
						val3 = FurnitureController.Instance.ChangeAreaFurnitureSceneItemsAsync(furnitureDesignView.CurEditAreaData, areaData);
						val2 = val3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportInternalAsync_003Ed__83>(ref val2, ref this);
							return;
						}
						goto IL_01a5;
					}
					goto IL_01ac;
				}
				val.GetResult();
				_003CblackScreenController_003E5__2.RemoveBlackScreen("Close", "SaveAndTeleport");
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CblackScreenController_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CblackScreenController_003E5__2 = null;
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

	private int MapId;

	private List<int> AreaList = new List<int>();

	private int SelectedAreaIndex = -1;

	private int SelectedAreaId;

	private int SelectedSlotIndex = -1;

	private int SelectedSceneSlotEntityId;

	private int SelectedSubSlotIndex = -1;

	private EFurnitureSlotType SelectedSlotType;

	private int SelectedFurnitureIndex = -1;

	private int SelectedFurnitureConfigId;

	private int OriginalPlacedFurnitureId;

	private int CurAreaCameraIndex;

	private FurnitureAreaData? CurEditAreaData;

	private Dictionary<int, FurnitureAreaData>? EditorAreaDataMap;

	private readonly List<FurnitureSlotScrollItemData> SlotDataList = new List<FurnitureSlotScrollItemData>();

	private readonly List<FurnitureScrollItemData> FurnitureScrollItemDataList = new List<FurnitureScrollItemData>();

	private readonly List<bool> AreaPointDataList = new List<bool>();

	private readonly Dictionary<int, int> TagCounterMap = new Dictionary<int, int>();

	private bool IsExchanging;

	private int OldAtmosphere;

	private bool IsInAreaCamera;

	private bool IsInPreview;

	private PopupCaptionItem? CaptionItem;

	private FurnitureAreaCameraSelectionItem? AreaCameraSelectionItem;

	private GenericScrollViewNew<FurnitureSlotScrollItem, FurnitureSlotScrollItemData>? FurnitureSlotScrollView;

	private GenericScrollViewNew<FurnitureScrollItem, FurnitureScrollItemData>? FurnitureScrollItemScrollView;

	private GenericLayout<FurnitureAreaPointItem, bool>? AreaPointLayout;

	private LevelSequencePlayer? SequencePlayer;

	protected LguiFloatTween AtmosphereTween;

	private readonly FurnitureCameraComponent FurnitureCameraComponent = new FurnitureCameraComponent();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUILayoutBase)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIScrollViewWithScrollbarComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIScrollViewWithScrollbarComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIExtendToggle)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIArtText)),
			(19, typeof(UUIArtText)),
			(20, typeof(UUIButtonComponent)),
			(21, typeof(UUIExtendToggle)),
			(22, typeof(UUIExtendToggle)),
			(23, typeof(UUIButtonComponent)),
			(24, typeof(UUIButtonComponent)),
			(25, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickRightBtn)),
			(3, new Action(OnClickLeftBtn)),
			(11, new Action(OnClickSaveBtn)),
			(20, new Action(OnClickPresetBtn)),
			(23, new Action(OnClickMaskButton)),
			(24, new Action(OnClickSaveAndTeleportBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__32))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__33))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeHide()
	{
		ResumeTimeDilation();
	}

	protected override void OnBeforeDestroy()
	{
		FurnitureEntityVisibleManager furnitureEntityVisibleManager = FurnitureModel.Instance.FurnitureEntityVisibleManager;
		furnitureEntityVisibleManager.UnlockFurnitureEntity();
		furnitureEntityVisibleManager.EnabledAllEntities();
		FurnitureController instance = FurnitureController.Instance;
		instance.DoUnloadNeedUnloadedSceneItem();
		instance.UnloadAllServerFurnitureSceneItem();
		instance.EndEditArea();
		CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitFixSceneSubCamera();
		AtmosphereTween.Destroy();
	}

	protected virtual void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("FurnitureDesignView");
	}

	protected virtual void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("FurnitureDesignView");
	}

	private bool SetSlotSelectedState(int index)
	{
		if (index < 0 || index >= SlotDataList.Count)
		{
			return false;
		}
		if (SelectedSlotIndex == index)
		{
			return false;
		}
		if (SelectedSlotIndex != -1)
		{
			FurnitureSlotScrollItemData furnitureSlotScrollItemData = SlotDataList[SelectedSlotIndex];
			if (furnitureSlotScrollItemData != null)
			{
				furnitureSlotScrollItemData.IsSelected = false;
			}
		}
		SelectedSlotIndex = index;
		FurnitureSlotScrollItemData furnitureSlotScrollItemData2 = SlotDataList[index];
		if (furnitureSlotScrollItemData2 != null)
		{
			furnitureSlotScrollItemData2.IsSelected = true;
			SelectedSceneSlotEntityId = furnitureSlotScrollItemData2.SceneSlotEntityId;
			SelectedSubSlotIndex = furnitureSlotScrollItemData2.SubSlotIndex;
			SelectedSlotType = furnitureSlotScrollItemData2.SlotType;
			SelectedFurnitureConfigId = furnitureSlotScrollItemData2.PlacedFurnitureId;
		}
		return true;
	}

	private bool SetFurnitureSelectedState(int index)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (index >= FurnitureScrollItemDataList.Count)
		{
			return false;
		}
		if (SelectedFurnitureIndex == index)
		{
			return false;
		}
		if (SelectedFurnitureIndex != -1)
		{
			FurnitureScrollItemData furnitureScrollItemData = FurnitureScrollItemDataList[SelectedFurnitureIndex];
			if (furnitureScrollItemData != null)
			{
				furnitureScrollItemData.IsSelected = false;
			}
		}
		SelectedFurnitureIndex = index;
		if (index == -1)
		{
			SelectedFurnitureConfigId = 0;
			return true;
		}
		FurnitureScrollItemData furnitureScrollItemData2 = FurnitureScrollItemDataList[index];
		if (furnitureScrollItemData2 != null)
		{
			furnitureScrollItemData2.IsSelected = true;
			Furniture furnitureConfig = furnitureScrollItemData2.FurnitureConfig;
			SelectedFurnitureConfigId = furnitureConfig.Id;
		}
		return true;
	}

	private void UpdateSlotDataList()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		SlotDataList.Clear();
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(SelectedAreaId);
		if (!furnitureAreaConfig.HasValue)
		{
			return;
		}
		FurnitureAreaData curEditAreaData = CurEditAreaData;
		if (curEditAreaData == null)
		{
			return;
		}
		SpringFestivalArea value = furnitureAreaConfig.Value;
		foreach (int item in value.SlotEntityIdsIter())
		{
			AddSceneSlotData(item, curEditAreaData);
			AddSubSlotData(item, curEditAreaData);
		}
		SortSlotDataList();
		UpdateSlotTagIndex();
		UpdateSlotSelectedState();
		UpdateSlotLineState();
	}

	private void UpdateFurnitureScrollItemDataList()
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (CurEditAreaData == null)
		{
			return;
		}
		FurnitureScrollItemDataList.Clear();
		FurnitureSlotScrollItemData furnitureSlotScrollItemData = ((SlotDataList.Count > SelectedSlotIndex && SelectedSlotIndex >= 0) ? SlotDataList[SelectedSlotIndex] : null);
		if (furnitureSlotScrollItemData == null)
		{
			return;
		}
		UpdateOriginalPlacedFurnitureId();
		foreach (Furniture item in FurnitureModel.Instance.GetFurnitureConfigListBySlotInfo(CurEditAreaData, furnitureSlotScrollItemData.SceneSlotEntityId, furnitureSlotScrollItemData.SubSlotIndex) ?? new List<Furniture>())
		{
			FurnitureScrollItemDataList.Add(CreateFurnitureScrollItemData(item));
		}
		SortFurnitureScrollItemDataList();
		SelectedFurnitureIndex = FurnitureScrollItemDataList.FindIndex((FurnitureScrollItemData item) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Furniture furnitureConfig = item.FurnitureConfig;
			return furnitureConfig.Id == SelectedFurnitureConfigId;
		});
	}

	private void UpdateAreaPointDataList()
	{
		AreaPointDataList.Clear();
		foreach (int area in AreaList)
		{
			AreaPointDataList.Add(area == SelectedAreaId);
		}
	}

	private void SortFurnitureScrollItemDataList()
	{
		FurnitureScrollItemDataList.Sort((FurnitureScrollItemData a, FurnitureScrollItemData b) =>
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			if (a.IsSelected != b.IsSelected)
			{
				if (!a.IsSelected)
				{
					return 1;
				}
				return -1;
			}
			if (a.IsLock != b.IsLock)
			{
				if (!a.IsLock)
				{
					return -1;
				}
				return 1;
			}
			Furniture furnitureConfig = a.FurnitureConfig;
			bool flag = furnitureConfig.LimitCount > 0;
			furnitureConfig = b.FurnitureConfig;
			bool flag2 = furnitureConfig.LimitCount > 0;
			if (flag != flag2)
			{
				if (flag && a.LeftCount == 0)
				{
					return 1;
				}
				if (flag2 && b.LeftCount == 0)
				{
					return -1;
				}
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (flag && a.LeftCount != b.LeftCount)
			{
				return b.LeftCount - a.LeftCount;
			}
			furnitureConfig = b.FurnitureConfig;
			int qualityId = furnitureConfig.QualityId;
			furnitureConfig = a.FurnitureConfig;
			int num = qualityId - furnitureConfig.QualityId;
			if (num != 0)
			{
				return num;
			}
			furnitureConfig = b.FurnitureConfig;
			int id = furnitureConfig.Id;
			furnitureConfig = a.FurnitureConfig;
			return id - furnitureConfig.Id;
		});
	}

	private FurnitureScrollItemData CreateFurnitureScrollItemData(Furniture furnitureConfig)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		FurnitureModel instance = FurnitureModel.Instance;
		int id = furnitureConfig.Id;
		FurnitureScrollItemData furnitureScrollItemData = new FurnitureScrollItemData
		{
			FurnitureConfig = furnitureConfig,
			RedDotShowState = FurnitureModel.Instance.CheckFurnitureDesignItemRedDotByConfig(furnitureConfig),
			IsSelected = (id == SelectedFurnitureConfigId),
			LeftCount = 0,
			IsLock = !instance.GetIsFurnitureUnlockById(id),
			IsCheck = (id == OriginalPlacedFurnitureId)
		};
		UpdateFurnitureScrollItemDataLeftCount(furnitureScrollItemData);
		return furnitureScrollItemData;
	}

	private void UpdateFurnitureScrollItemDataLeftCount(FurnitureScrollItemData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Furniture furnitureConfig = data.FurnitureConfig;
		int limitCount = furnitureConfig.LimitCount;
		furnitureConfig = data.FurnitureConfig;
		int id = furnitureConfig.Id;
		int leftCount = 0;
		if (limitCount > 0)
		{
			int num = 0;
			foreach (FurnitureAreaData value in EditorAreaDataMap.Values)
			{
				num += value.GetFurnitureUseCount(id);
			}
			leftCount = limitCount - num;
		}
		data.LeftCount = leftCount;
	}

	private void UpdateOriginalPlacedFurnitureId()
	{
		FurnitureAreaData areaData = FurnitureModel.Instance.GetAreaData(SelectedAreaId);
		if (areaData != null)
		{
			FurnitureSlotDataBase slotData = areaData.GetSlotData(SelectedSceneSlotEntityId, SelectedSubSlotIndex);
			if (slotData != null)
			{
				OriginalPlacedFurnitureId = slotData.GetPlacedFurnitureConfigId();
			}
		}
	}

	private void UpdateSlotTagIndex()
	{
		TagCounterMap.Clear();
		foreach (FurnitureSlotScrollItemData slotData in SlotDataList)
		{
			int num = (slotData.TagIndex = GetAndIncrementTagIndex(slotData.TagId));
			slotData.ShowTagIndex = num > 1;
		}
	}

	private void UpdateSlotSelectedState()
	{
		SelectedSlotIndex = SlotDataList.FindIndex(IsSlotMatched);
		for (int i = 0; i < SlotDataList.Count; i++)
		{
			SlotDataList[i].IsSelected = i == SelectedSlotIndex;
		}
	}

	private void UpdateSlotLineState()
	{
		int count = SlotDataList.Count;
		for (int i = 0; i < count; i++)
		{
			SlotDataList[i].LineShowState = i != count - 1;
		}
	}

	private void AddSceneSlotData(int slotEntityId, FurnitureAreaData areaData)
	{
		IFurnitureSlot sceneSlotEntitySlotInfo = FurnitureModel.Instance.GetSceneSlotEntitySlotInfo(MapId, slotEntityId);
		if (sceneSlotEntitySlotInfo != null)
		{
			FurnitureSceneSlotData? sceneSlotData = areaData.GetSceneSlotData(slotEntityId);
			int furnitureTag = sceneSlotEntitySlotInfo.FurnitureTag;
			int placedFurnitureId = sceneSlotData?.GetPlacedFurnitureConfigId() ?? 0;
			FurnitureSlotScrollItemData item = new FurnitureSlotScrollItemData
			{
				SceneSlotEntityId = slotEntityId,
				PlacedFurnitureId = placedFurnitureId,
				SubSlotIndex = -1,
				SlotType = EFurnitureSlotType.SceneSlot,
				TagId = furnitureTag,
				TagIndex = 0,
				ShowTagIndex = false,
				IsSelected = false,
				LineShowState = false,
				RedDotShowState = FurnitureModel.Instance.CheckFurnitureSlotRedDot(areaData, slotEntityId, -1)
			};
			SlotDataList.Add(item);
		}
	}

	private void AddSubSlotData(int slotEntityId, FurnitureAreaData areaData)
	{
		FurnitureSceneSlotData sceneSlotData = areaData.GetSceneSlotData(slotEntityId);
		if (sceneSlotData == null || sceneSlotData.GetPlacedFurnitureConfigId() == 0)
		{
			return;
		}
		int subSlotDataListLength = sceneSlotData.GetSubSlotDataListLength();
		if (subSlotDataListLength <= 0)
		{
			return;
		}
		for (int i = 0; i < subSlotDataListLength; i++)
		{
			FurnitureSubSlotData subSlotData = sceneSlotData.GetSubSlotData(i);
			if (subSlotData != null)
			{
				int slotTagId = subSlotData.GetSlotTagId();
				int andIncrementTagIndex = GetAndIncrementTagIndex(slotTagId);
				int placedFurnitureConfigId = subSlotData.GetPlacedFurnitureConfigId();
				FurnitureSlotScrollItemData item = new FurnitureSlotScrollItemData
				{
					SceneSlotEntityId = slotEntityId,
					PlacedFurnitureId = placedFurnitureConfigId,
					SubSlotIndex = i,
					SlotType = EFurnitureSlotType.SubSlot,
					TagId = slotTagId,
					TagIndex = andIncrementTagIndex,
					ShowTagIndex = false,
					IsSelected = false,
					LineShowState = false,
					RedDotShowState = FurnitureModel.Instance.CheckFurnitureSlotRedDot(areaData, slotEntityId, i)
				};
				SlotDataList.Add(item);
			}
		}
	}

	private void SortSlotDataList()
	{
		SlotDataList.Sort((FurnitureSlotScrollItemData a, FurnitureSlotScrollItemData b) => (a.SceneSlotEntityId != b.SceneSlotEntityId) ? (a.SceneSlotEntityId - b.SceneSlotEntityId) : (a.SubSlotIndex - b.SubSlotIndex));
	}

	private int GetAndIncrementTagIndex(int tagId)
	{
		TagCounterMap.TryGetValue(tagId, out var value);
		int num = value + 1;
		if (TagCounterMap.ContainsKey(tagId))
		{
			TagCounterMap[tagId] = num;
		}
		else
		{
			TagCounterMap.Add(tagId, num);
		}
		return num;
	}

	private bool IsSlotMatched(FurnitureSlotScrollItemData slotData)
	{
		if (slotData.SlotType == SelectedSlotType && slotData.SceneSlotEntityId == SelectedSceneSlotEntityId)
		{
			return slotData.SubSlotIndex == SelectedSubSlotIndex;
		}
		return false;
	}

	public void SelectSlot(int index)
	{
		int selectedSlotIndex = SelectedSlotIndex;
		if (SetSlotSelectedState(index))
		{
			int selectedSlotIndex2 = SelectedSlotIndex;
			GenericLayout<FurnitureSlotScrollItem, FurnitureSlotScrollItemData> genericLayout = FurnitureSlotScrollView?.GetGenericLayout();
			if (genericLayout != null)
			{
				genericLayout.GetLayoutItemByIndex(selectedSlotIndex)?.RefreshItemToggle();
				genericLayout.GetLayoutItemByIndex(selectedSlotIndex2)?.RefreshItemToggle();
			}
			UpdateFurnitureScrollItemDataList();
			RefreshFurnitureScrollItemLayout(bPlayAnimation: true);
			EnterCurSelectedSceneSlotCamera();
		}
	}

	public void SelectFurniture(int index)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		int selectedFurnitureIndex = SelectedFurnitureIndex;
		FurnitureScrollItemData furnitureScrollItemData = ((FurnitureScrollItemDataList.Count > SelectedFurnitureIndex && SelectedFurnitureIndex >= 0) ? FurnitureScrollItemDataList[SelectedFurnitureIndex] : null);
		if (!SetFurnitureSelectedState(index))
		{
			return;
		}
		int selectedFurnitureIndex2 = SelectedFurnitureIndex;
		FurnitureScrollItemData furnitureScrollItemData2 = ((FurnitureScrollItemDataList.Count > SelectedFurnitureIndex && SelectedFurnitureIndex >= 0) ? FurnitureScrollItemDataList[SelectedFurnitureIndex] : null);
		FurnitureAreaData curEditAreaData = CurEditAreaData;
		if (curEditAreaData == null)
		{
			return;
		}
		FurnitureController instance = FurnitureController.Instance;
		FurnitureSlotContext slotContext = new FurnitureSlotContext
		{
			SlotEntityId = SelectedSceneSlotEntityId,
			SubSlotIndex = SelectedSubSlotIndex
		};
		FurnitureAreaSlotContext areaSlotContext = new FurnitureAreaSlotContext
		{
			AreaData = curEditAreaData,
			SlotContext = slotContext
		};
		FurnitureSceneItemPlaceContext placeContext = new FurnitureSceneItemPlaceContext
		{
			AreaSlotContext = areaSlotContext,
			FurnitureId = SelectedFurnitureConfigId,
			KeepSubFurniture = true
		};
		instance.PlaceFurnitureAsync(placeContext);
		if (SelectedSlotType == EFurnitureSlotType.SceneSlot)
		{
			UpdateSlotDataList();
			FurnitureSlotScrollView?.RefreshByData(SlotDataList);
		}
		else
		{
			FurnitureSlotScrollItemData furnitureSlotScrollItemData = ((SlotDataList.Count > SelectedSlotIndex && SelectedSlotIndex >= 0) ? SlotDataList[SelectedSlotIndex] : null);
			if (furnitureSlotScrollItemData != null)
			{
				furnitureSlotScrollItemData.PlacedFurnitureId = SelectedFurnitureConfigId;
				FurnitureSlotScrollView?.GetScrollItemByIndex(SelectedSlotIndex)?.RefreshIcon();
			}
		}
		GenericLayout<FurnitureScrollItem, FurnitureScrollItemData> genericLayout = FurnitureScrollItemScrollView?.GetGenericLayout();
		if (genericLayout != null)
		{
			RefreshFurnitureScrollItemAfterSelect(selectedFurnitureIndex, genericLayout);
			RefreshFurnitureScrollItemAfterSelect(selectedFurnitureIndex2, genericLayout);
		}
		RefreshAtmosphereText(bPlayTween: true);
		RefreshSaveBtn();
		EFurnitureDesignReportOperationType operationType = ((!CurEditAreaData.UsePreset) ? EFurnitureDesignReportOperationType.OnlyChange : EFurnitureDesignReportOperationType.ChangeAfterPreset);
		int num;
		Furniture furnitureConfig;
		if (furnitureScrollItemData == null)
		{
			num = 0;
		}
		else
		{
			furnitureConfig = furnitureScrollItemData.FurnitureConfig;
			num = furnitureConfig.Id;
		}
		int value = num;
		int num2;
		if (furnitureScrollItemData2 == null)
		{
			num2 = 0;
		}
		else
		{
			furnitureConfig = furnitureScrollItemData2.FurnitureConfig;
			num2 = furnitureConfig.Id;
		}
		int value2 = num2;
		FurnitureDesignReportContext context = new FurnitureDesignReportContext
		{
			AreaId = CurEditAreaData.GetAreaId(),
			OperationType = operationType,
			SlotContext = slotContext,
			OldFurnitureId = value,
			NewFurnitureId = value2
		};
		FurnitureController.Instance.FurnitureDesignReport(context);
	}

	private void RefreshFurnitureScrollItemAfterSelect(int index, GenericLayout<FurnitureScrollItem, FurnitureScrollItemData> layout)
	{
		if (index == -1)
		{
			return;
		}
		FurnitureScrollItemData furnitureScrollItemData = ((FurnitureScrollItemDataList.Count > index) ? FurnitureScrollItemDataList[index] : null);
		if (furnitureScrollItemData != null)
		{
			UpdateFurnitureScrollItemDataLeftCount(furnitureScrollItemData);
			FurnitureScrollItem layoutItemByIndex = layout.GetLayoutItemByIndex(index);
			if (layoutItemByIndex != null)
			{
				layoutItemByIndex.RefreshCount();
				layoutItemByIndex.RefreshItemToggle();
			}
		}
	}

	public void RefreshSwitchAreaBtn()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = AreaList.Count > 1;
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(uIActive);
	}

	public void ResetSlotSelected()
	{
		SelectedSlotIndex = -1;
		SelectedSceneSlotEntityId = 0;
		SelectedSubSlotIndex = -1;
		SelectedSlotType = EFurnitureSlotType.SceneSlot;
		SelectedFurnitureIndex = -1;
		SelectedFurnitureConfigId = 0;
		FurnitureScrollItemDataList.Clear();
	}

	private void ShowConfirm(EConfirmBoxConfigId confirmBoxConfigId, Action? leftFunc = null, Action? rightFunc = null)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(confirmBoxConfigId);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(1, leftFunc);
		confirmBoxDataNew.FunctionMap.Add(2, rightFunc);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void TrySwitchArea(int areaIndex, int slotEntityId = 0, int subSlotIndex = -1, Action? afterSwitch = null)
	{
		FurnitureAreaData curEditAreaData = CurEditAreaData;
		if (curEditAreaData == null)
		{
			return;
		}
		FurnitureAreaData originalAreaData = FurnitureModel.Instance.GetAreaData(SelectedAreaId);
		if (originalAreaData == null)
		{
			return;
		}
		FurnitureAreaData furnitureAreaData = originalAreaData;
		if (furnitureAreaData != null && furnitureAreaData.Compare(curEditAreaData))
		{
			SwitchArea(areaIndex, slotEntityId, subSlotIndex);
			afterSwitch?.Invoke();
			return;
		}
		ShowConfirm(EConfirmBoxConfigId.FurnitureSwitchAreaConfirm, () =>
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			SaveReport(bSave: false);
			FurnitureController.Instance.ChangeAreaFurnitureSceneItemsAsync(curEditAreaData, originalAreaData);
			FurnitureAreaData furnitureAreaData2 = new FurnitureAreaData();
			furnitureAreaData2.DeepCopy(originalAreaData);
			if (EditorAreaDataMap != null)
			{
				if (EditorAreaDataMap.ContainsKey(originalAreaData.GetAreaId()))
				{
					EditorAreaDataMap[originalAreaData.GetAreaId()] = furnitureAreaData2;
				}
				else
				{
					EditorAreaDataMap.Add(originalAreaData.GetAreaId(), furnitureAreaData2);
				}
			}
			SwitchArea(areaIndex, slotEntityId, subSlotIndex);
			afterSwitch?.Invoke();
		}, () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			SaveInternalAsync();
			SwitchArea(areaIndex, slotEntityId, subSlotIndex);
			afterSwitch?.Invoke();
		});
	}

	public void SwitchArea(int areaIndex, int slotEntityId = 0, int subSlotIndex = -1)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass62_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass62_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.areaIndex = areaIndex;
		CS_0024_003C_003E8__locals5.slotEntityId = slotEntityId;
		CS_0024_003C_003E8__locals5.subSlotIndex = subSlotIndex;
		UiAsyncTask task = new UiAsyncTask("SwitchArea", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass62_0._003C_003CSwitchArea_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass62_0._003C_003CSwitchArea_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass62_0._003C_003CSwitchArea_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	[AsyncStateMachine(typeof(_003CSwitchAreaAsync_003Ed__63))]
	public UniTask SwitchAreaAsync(int areaIndex, int slotEntityId = 0, int subSlotIndex = -1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchAreaAsync_003Ed__63 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.areaIndex = areaIndex;
		obj.slotEntityId = slotEntityId;
		obj.subSlotIndex = subSlotIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchAreaAsync_003Ed__63>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SelectAreaCameraToggle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		IsInAreaCamera = true;
		UUIExtendToggle? extendToggle = GetExtendToggle(21);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(16);
		if (extendToggle2 != null)
		{
			((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetUIActive(false);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(22);
		if (extendToggle3 != null)
		{
			((ULGUIBehaviour)extendToggle3).RootUIComp.Get().SetUIActive(true);
		}
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(SelectedAreaId);
		FurnitureCameraComponent furnitureCameraComponent = FurnitureCameraComponent;
		SpringFestivalArea value = furnitureAreaConfig.Value;
		furnitureCameraComponent.EnterAreaCamera(value.CameraList(CurAreaCameraIndex));
		ScrollingTipsController.Instance.ShowTipsByTextId("DIY_CamEnterSuccess_Tip");
		SequencePlayer?.PlayOrReplaySequenceByName("Hide", blockClick: true);
		RefreshAreaCameraSelectionItem();
	}

	public void CancelAreaCameraToggle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		IsInAreaCamera = false;
		UUIExtendToggle? extendToggle = GetExtendToggle(21);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(16);
		if (extendToggle2 != null)
		{
			((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetUIActive(true);
		}
		UUIExtendToggle? extendToggle3 = GetExtendToggle(22);
		if (extendToggle3 != null)
		{
			((ULGUIBehaviour)extendToggle3).RootUIComp.Get().SetUIActive(false);
		}
		EnterCurSelectedSceneSlotCamera();
		GetItem(17).SetUIActive(true);
		ScrollingTipsController.Instance.ShowTipsByTextId("DIY_CamBackSuccess_Tip");
		SequencePlayer?.PlayOrReplaySequenceByName("Show");
		RefreshAreaCameraSelectionItem();
	}

	public void EnterCurSelectedSceneSlotCamera(bool needFade = true)
	{
		if (SelectedSceneSlotEntityId != 0)
		{
			IFurnitureCameraFadeInContext fadeInContext = null;
			if (!needFade)
			{
				fadeInContext = new FurnitureCameraFadeInContext
				{
					FadeInTime = 0f,
					FadeInExp = 0f
				};
			}
			FurnitureSlotContext slotContext = new FurnitureSlotContext
			{
				SlotEntityId = SelectedSceneSlotEntityId,
				SubSlotIndex = SelectedSubSlotIndex
			};
			FurnitureCameraComponent.EnterSlotCamera(slotContext, fadeInContext);
		}
	}

	public void RefreshFurnitureScrollItemLayout(bool bPlayAnimation = false)
	{
		FurnitureScrollItemScrollView?.RefreshByData(FurnitureScrollItemDataList, LateScrollToFurnitureScrollItem, bPlayAnimation);
		RefreshFurnitureEmptyItem();
	}

	private void LateScrollToFurnitureScrollItem()
	{
		UUIItem val = FurnitureScrollItemScrollView?.GetItemByIndex(0);
		if (val != null)
		{
			FurnitureScrollItemScrollView?.LateScrollTo(val);
		}
	}

	public void RefreshAtmosphereText(bool bPlayTween = false)
	{
		if (CurEditAreaData != null)
		{
			int atmosphere = CurEditAreaData.GetAtmosphere();
			if (bPlayTween && OldAtmosphere != atmosphere)
			{
				GetArtText(18).SetText($"{OldAtmosphere}");
				AtmosphereTween.PlayTween(OldAtmosphere, atmosphere, 0.35f);
			}
			else
			{
				AtmosphereTween.KillTween();
				GetArtText(18).SetText($"{atmosphere}");
			}
			OldAtmosphere = atmosphere;
		}
	}

	public void RefreshAreaNameText()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(SelectedAreaId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(5);
		SpringFestivalArea value = furnitureAreaConfig.Value;
		instance.SetLocalTextNew(text, value.AreaName);
	}

	public void RefreshFurnitureEmptyItem()
	{
		GetItem(15).SetUIActive(FurnitureScrollItemDataList.Count == 0);
	}

	public void RefreshSaveBtn()
	{
		if (CurEditAreaData != null)
		{
			FurnitureAreaData areaData = FurnitureModel.Instance.GetAreaData(SelectedAreaId);
			if (areaData != null)
			{
				bool selfInteractive = !areaData.Compare(CurEditAreaData);
				((UUISelectableComponent)GetButton(11)).SetSelfInteractive(selfInteractive);
			}
		}
	}

	public void RefreshAreaCameraSelectionItem()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		bool flag = IsInAreaCamera && !IsInPreview;
		AreaCameraSelectionItem?.SetUiActive(flag);
		if (flag)
		{
			SpringFestivalArea value = FurnitureConfig.Instance.GetFurnitureAreaConfig(SelectedAreaId).Value;
			int id = value.CameraList(CurAreaCameraIndex);
			Nullable areaCameraConfig = FurnitureConfig.Instance.GetAreaCameraConfig(id);
			FurnitureAreaCameraSelectionItem? areaCameraSelectionItem = AreaCameraSelectionItem;
			if (areaCameraSelectionItem != null)
			{
				SpringFestivalAreaCamera value2 = areaCameraConfig.Value;
				areaCameraSelectionItem.Refresh(value2.CameraName);
			}
		}
	}

	public void RefreshPresetBtn()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		bool furniturePresetFunctionIsUnlocked = FurnitureModel.Instance.GetFurniturePresetFunctionIsUnlocked();
		((ULGUIBehaviour)GetButton(20)).RootUIComp.Get().SetUIActive(furniturePresetFunctionIsUnlocked);
	}

	public void RefreshAllSlotRedDot()
	{
		if (CurEditAreaData == null)
		{
			return;
		}
		foreach (FurnitureSlotScrollItemData slotData in SlotDataList)
		{
			slotData.RedDotShowState = FurnitureModel.Instance.CheckFurnitureSlotRedDot(CurEditAreaData, slotData.SceneSlotEntityId, slotData.SubSlotIndex);
		}
		List<FurnitureSlotScrollItem> list = FurnitureSlotScrollView?.GetScrollItemList();
		if (list == null)
		{
			return;
		}
		foreach (FurnitureSlotScrollItem item in list)
		{
			item.RefreshRedDot();
		}
	}

	private void OnClickCloseBtn()
	{
		if (EditorAreaDataMap == null || EditorAreaDataMap.Count == 0)
		{
			CloseMe();
			return;
		}
		List<FurnitureAreaData> diffOriginalAreaDataList = new List<FurnitureAreaData>();
		List<FurnitureAreaData> diffEditorAreaDataList = new List<FurnitureAreaData>();
		foreach (KeyValuePair<int, FurnitureAreaData> item in EditorAreaDataMap)
		{
			int key = item.Key;
			FurnitureAreaData value = item.Value;
			FurnitureAreaData areaData = FurnitureModel.Instance.GetAreaData(key);
			if (areaData != null && !areaData.Compare(value))
			{
				diffOriginalAreaDataList.Add(areaData);
				diffEditorAreaDataList.Add(value);
			}
		}
		if (diffOriginalAreaDataList.Count == 0)
		{
			CloseMe();
			return;
		}
		ShowConfirm(EConfirmBoxConfigId.FurnitureExitConfirm, () =>
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			SaveReport(bSave: false);
			for (int i = 0; i < diffOriginalAreaDataList.Count; i++)
			{
				FurnitureController.Instance.ChangeAreaFurnitureSceneItemsAsync(diffEditorAreaDataList[i], diffOriginalAreaDataList[i]);
			}
			CloseMe();
		}, () =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.ContinueWith<bool>(SaveInternalAsync(), (Action<bool>)((bool _) =>
			{
				CloseMe();
			}));
		});
	}

	private void OnAreaCameraSelectionPreBtnClick()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(SelectedAreaId);
		SpringFestivalArea value = furnitureAreaConfig.Value;
		int[] array = value.CameraList();
		if (CurAreaCameraIndex == 0)
		{
			CurAreaCameraIndex = array.Length - 1;
		}
		else
		{
			CurAreaCameraIndex--;
		}
		FurnitureCameraComponent furnitureCameraComponent = FurnitureCameraComponent;
		value = furnitureAreaConfig.Value;
		furnitureCameraComponent.EnterAreaCamera(value.CameraList(CurAreaCameraIndex));
		RefreshAreaCameraSelectionItem();
	}

	private void OnAreaCameraSelectionNextBtnClick()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(SelectedAreaId);
		SpringFestivalArea value = furnitureAreaConfig.Value;
		int[] array = value.CameraList();
		if (CurAreaCameraIndex == array.Length - 1)
		{
			CurAreaCameraIndex = 0;
		}
		else
		{
			CurAreaCameraIndex++;
		}
		FurnitureCameraComponent furnitureCameraComponent = FurnitureCameraComponent;
		value = furnitureAreaConfig.Value;
		furnitureCameraComponent.EnterAreaCamera(value.CameraList(CurAreaCameraIndex));
		RefreshAreaCameraSelectionItem();
	}

	private void OnClickRightBtn()
	{
		int num = SelectedAreaIndex + 1;
		if (num >= AreaList.Count)
		{
			num = 0;
		}
		TrySwitchArea(num);
	}

	private void OnClickLeftBtn()
	{
		int num = SelectedAreaIndex - 1;
		if (num < 0)
		{
			num = AreaList.Count - 1;
		}
		TrySwitchArea(num);
	}

	private void OnClickSaveBtn()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(SaveInternalAsync(), (Action<bool>)((bool result) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			RefreshSaveBtn();
			UpdateOriginalPlacedFurnitureId();
			foreach (FurnitureScrollItemData furnitureScrollItemData in FurnitureScrollItemDataList)
			{
				Furniture furnitureConfig = furnitureScrollItemData.FurnitureConfig;
				furnitureScrollItemData.IsCheck = furnitureConfig.Id == OriginalPlacedFurnitureId;
			}
			List<FurnitureScrollItem> list = FurnitureScrollItemScrollView?.GetScrollItemList();
			if (list != null)
			{
				foreach (FurnitureScrollItem item in list)
				{
					item.RefreshCheckItem();
				}
			}
		}));
	}

	[AsyncStateMachine(typeof(_003CSaveInternalAsync_003Ed__82))]
	private UniTask<bool> SaveInternalAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSaveInternalAsync_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSaveInternalAsync_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTeleportInternalAsync_003Ed__83))]
	private UniTask TeleportInternalAsync(bool bSave, bool recover)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportInternalAsync_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.bSave = bSave;
		obj.recover = recover;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportInternalAsync_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResetToBattleViewAsync_003Ed__84))]
	private UniTask<bool> ResetToBattleViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CResetToBattleViewAsync_003Ed__84 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResetToBattleViewAsync_003Ed__84>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickAreaCameraToggle(EToggleState _)
	{
		SelectAreaCameraToggle();
	}

	private void OnClickPresetBtn()
	{
		if (CurEditAreaData != null)
		{
			FurniturePresetViewOpenData param = new FurniturePresetViewOpenData
			{
				AreaData = CurEditAreaData,
				OnApplyDelegate = OnApplyFurniturePreset
			};
			UiManager.Instance.OpenView(EUiViewName.FurniturePresetView, param);
		}
	}

	private bool CanAreaCameraToggleExecuteChange()
	{
		return false;
	}

	private bool CanBottomCameraToggleExecuteChange()
	{
		return false;
	}

	private bool CanEyeToggleExecuteChange()
	{
		return false;
	}

	private void OnClickEyeToggle(EToggleState _)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IsInPreview = true;
		((ULGUIBehaviour)GetButton(23)).RootUIComp.Get().SetUIActive(true);
		UUIExtendToggle? extendToggle = GetExtendToggle(22);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(21);
		if (extendToggle2 != null)
		{
			((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetUIActive(false);
		}
		RefreshAreaCameraSelectionItem();
	}

	private void OnClickMaskButton()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IsInPreview = false;
		((ULGUIBehaviour)GetButton(23)).RootUIComp.Get().SetUIActive(false);
		UUIExtendToggle? extendToggle = GetExtendToggle(22);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(true);
		}
		UUIExtendToggle? extendToggle2 = GetExtendToggle(21);
		if (extendToggle2 != null)
		{
			((ULGUIBehaviour)extendToggle2).RootUIComp.Get().SetUIActive(true);
		}
		RefreshAreaCameraSelectionItem();
	}

	private void OnClickBottomCameraToggle(EToggleState _)
	{
		CancelAreaCameraToggle();
	}

	private void OnClickSaveAndTeleportBtn()
	{
		if (CurEditAreaData == null)
		{
			return;
		}
		FurnitureAreaData areaData = FurnitureModel.Instance.GetAreaData(SelectedAreaId);
		if (areaData == null)
		{
			return;
		}
		if (!areaData.Compare(CurEditAreaData))
		{
			Action leftFunc = () =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				TeleportInternalAsync(bSave: false, recover: true);
			};
			Action rightFunc = () =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				TeleportInternalAsync(bSave: true, recover: false);
			};
			ShowConfirm(EConfirmBoxConfigId.FurnitureDesignSaveAndTeleportConfirm, leftFunc, rightFunc);
		}
		else
		{
			Action rightFunc2 = () =>
			{
				//IL_0003: Unknown result type (might be due to invalid IL or missing references)
				TeleportInternalAsync(bSave: false, recover: false);
			};
			ShowConfirm(EConfirmBoxConfigId.FurnitureTeleportConfirm, null, rightFunc2);
		}
	}

	private void OnApplyFurniturePreset(FurnitureAreaData areaData)
	{
		UpdateSlotDataList();
		UpdateFurnitureScrollItemDataList();
		FurnitureSlotScrollView?.RefreshByData(SlotDataList);
		RefreshFurnitureScrollItemLayout();
		RefreshAtmosphereText(bPlayTween: true);
		RefreshSaveBtn();
		if (CurEditAreaData != null)
		{
			CurEditAreaData.UsePreset = true;
		}
		EFurnitureDesignReportOperationType operationType = EFurnitureDesignReportOperationType.Preset;
		FurnitureDesignReportContext context = new FurnitureDesignReportContext
		{
			AreaId = CurEditAreaData.GetAreaId(),
			OperationType = operationType
		};
		FurnitureController.Instance.FurnitureDesignReport(context);
	}

	private void OnClickFurnitureSlotScrollItem(int index)
	{
		SelectSlot(index);
	}

	private void OnFurnitureItemSelected(int index)
	{
		SelectFurniture(index);
	}

	private void OnFurnitureItemUnSelected(int index)
	{
		SelectFurniture(-1);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Hide")
		{
			GetItem(17).SetUIActive(false);
		}
	}

	private EFurnitureCanNotClickReason CheckFurnitureCanClick(int index)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		FurnitureScrollItemData furnitureScrollItemData = ((FurnitureScrollItemDataList.Count > index) ? FurnitureScrollItemDataList[index] : null);
		if (furnitureScrollItemData == null)
		{
			return EFurnitureCanNotClickReason.ConfigNotFound;
		}
		if (furnitureScrollItemData.IsLock)
		{
			return EFurnitureCanNotClickReason.Lock;
		}
		Furniture furnitureConfig = furnitureScrollItemData.FurnitureConfig;
		int limitCount = furnitureConfig.LimitCount;
		if (!furnitureScrollItemData.IsSelected && limitCount > 0 && furnitureScrollItemData.LeftCount <= 0)
		{
			return EFurnitureCanNotClickReason.CountLimit;
		}
		furnitureConfig = furnitureScrollItemData.FurnitureConfig;
		int tagId = furnitureConfig.TagId;
		if (tagId <= 0)
		{
			return EFurnitureCanNotClickReason.ConfigNotFound;
		}
		Nullable furnitureTagConfig = FurnitureConfig.Instance.GetFurnitureTagConfig(tagId);
		if (!furnitureTagConfig.HasValue)
		{
			return EFurnitureCanNotClickReason.ConfigNotFound;
		}
		FurnitureDiyTag value = furnitureTagConfig.Value;
		if (value.CanUnPlace || !furnitureScrollItemData.IsSelected)
		{
			return EFurnitureCanNotClickReason.None;
		}
		return EFurnitureCanNotClickReason.CanNotUnPlace;
	}

	private bool OnFurnitureItemCanToggleChanged(int index)
	{
		return CheckFurnitureCanClick(index) == EFurnitureCanNotClickReason.None;
	}

	private void OnFurnitureItemPointUpCallBack(int index)
	{
		switch (CheckFurnitureCanClick(index))
		{
		case EFurnitureCanNotClickReason.Lock:
			HandleLockedFurniture(index);
			break;
		case EFurnitureCanNotClickReason.CountLimit:
			HandleCountLimitedFurniture(index);
			break;
		case EFurnitureCanNotClickReason.CanNotUnPlace:
			ScrollingTipsController.Instance.ShowTipsByTextId("DIY_RemoveBannedTips");
			break;
		}
	}

	private void HandleLockedFurniture(int index)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((FurnitureScrollItemDataList.Count <= index) ? ((Nullable)null) : FurnitureScrollItemDataList[index]?.FurnitureConfig);
		if (!val.HasValue)
		{
			return;
		}
		Furniture value = val.Value;
		if (value.SourceType == 1)
		{
			HandleShopSourceFurniture(val.Value);
			return;
		}
		value = val.Value;
		if (value.SourceType == 2)
		{
			HandleGiftSourceFurniture(val.Value);
			return;
		}
		value = val.Value;
		if (value.SourceType == 3)
		{
			HandleAtmosphereSourceFurniture(val.Value);
		}
	}

	private void HandleShopSourceFurniture(Furniture furnitureConfig)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		int goodsId = furnitureConfig.GetWayId;
		if (goodsId <= 0)
		{
			return;
		}
		PayShopGoods payShopGoods = PayShopModel.Instance.GetPayShopGoods(goodsId);
		if (payShopGoods == null)
		{
			return;
		}
		bool furnitureShopFunctionIsUnlocked = FurnitureModel.Instance.GetFurnitureShopFunctionIsUnlocked();
		string text = "";
		Action jumpFunction = null;
		if (!furnitureShopFunctionIsUnlocked)
		{
			text = "DIY_Furniture_Obtain_AtmoLockedState";
		}
		else
		{
			text = (payShopGoods.IfCanBuy() ? "" : payShopGoods.GetConditionTextId());
			jumpFunction = () =>
			{
				JumpToFurnitureShop(goodsId);
			};
		}
		FurnitureGetWayViewData param = new FurnitureGetWayViewData
		{
			FurnitureConfig = furnitureConfig,
			LockReason = EFurnitureLockReason.Shop,
			LockReasonTextId = text,
			JumpFunction = jumpFunction
		};
		UiManager.Instance.OpenView(EUiViewName.FurnitureGetWayView, param);
	}

	private void HandleGiftSourceFurniture(Furniture furnitureConfig)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		FurnitureGetWayViewData param = new FurnitureGetWayViewData
		{
			FurnitureConfig = furnitureConfig,
			LockReason = EFurnitureLockReason.Gift,
			LockReasonTextId = "",
			JumpFunction = () =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				JumpToFurnitureGift(furnitureConfig);
			}
		};
		UiManager.Instance.OpenView(EUiViewName.FurnitureGetWayView, param);
	}

	private void HandleAtmosphereSourceFurniture(Furniture furnitureConfig)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		FurnitureGetWayViewData furnitureGetWayViewData = new FurnitureGetWayViewData();
		furnitureGetWayViewData.FurnitureConfig = furnitureConfig;
		furnitureGetWayViewData.LockReason = EFurnitureLockReason.Atmosphere;
		furnitureGetWayViewData.LockReasonTextId = "DIY_Furniture_Gain_AtmoLockedState";
		furnitureGetWayViewData.LockReasonTextParams = new string[1] { furnitureConfig.GetWayId.ToString() };
		FurnitureGetWayViewData param = furnitureGetWayViewData;
		UiManager.Instance.OpenView(EUiViewName.FurnitureGetWayView, param);
	}

	private void HandleCountLimitedFurniture(int index)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		if (EditorAreaDataMap == null || CurEditAreaData == null)
		{
			return;
		}
		Nullable val = ((FurnitureScrollItemDataList.Count <= index) ? ((Nullable)null) : FurnitureScrollItemDataList[index]?.FurnitureConfig);
		if (!val.HasValue)
		{
			return;
		}
		Furniture value = val.Value;
		int id = value.Id;
		IFurnitureAreaSlotContext oldAreaSlotContext = FurnitureModel.Instance.FindFurniturePlacedSlot(id, EditorAreaDataMap);
		if (oldAreaSlotContext != null)
		{
			FurnitureSlotContext slotContext = new FurnitureSlotContext
			{
				SlotEntityId = SelectedSceneSlotEntityId,
				SubSlotIndex = SelectedSubSlotIndex
			};
			FurnitureAreaSlotContext targetContext = new FurnitureAreaSlotContext
			{
				AreaData = CurEditAreaData,
				SlotContext = slotContext
			};
			FurniturePlaceToNewSlotContext placeToNewSlotContext = new FurniturePlaceToNewSlotContext
			{
				SourceContext = oldAreaSlotContext,
				TargetContext = targetContext
			};
			Nullable furnitureAreaConfig = FurnitureConfig.Instance.GetFurnitureAreaConfig(oldAreaSlotContext.AreaData.GetAreaId());
			FurnitureGetWayViewData furnitureGetWayViewData = new FurnitureGetWayViewData();
			furnitureGetWayViewData.FurnitureConfig = val.Value;
			furnitureGetWayViewData.LockReason = EFurnitureLockReason.Occupied;
			furnitureGetWayViewData.LockReasonTextId = "DIY_OccupiedWindow_OccState_1";
			string[] array = new string[1];
			SpringFestivalArea value2 = furnitureAreaConfig.Value;
			array[0] = ConfigMultiTextLang.GetLocalTextNew(value2.AreaName, (string)null);
			furnitureGetWayViewData.LockReasonTextParams = array;
			furnitureGetWayViewData.JumpFunction = () =>
			{
				JumpToSlot(oldAreaSlotContext);
			};
			furnitureGetWayViewData.ConfirmFunction = () =>
			{
				ShowFurniturePlaceToNewSlotConfirm(placeToNewSlotContext);
			};
			FurnitureGetWayViewData param = furnitureGetWayViewData;
			UiManager.Instance.OpenView(EUiViewName.FurnitureGetWayView, param);
		}
	}

	private void OnFurnitureItemPointerEnter(int index)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		FurnitureScrollItemData furnitureScrollItemData = ((FurnitureScrollItemDataList.Count > index) ? FurnitureScrollItemDataList[index] : null);
		if (furnitureScrollItemData != null && furnitureScrollItemData.RedDotShowState)
		{
			FurnitureController instance = FurnitureController.Instance;
			Furniture furnitureConfig = furnitureScrollItemData.FurnitureConfig;
			instance.SetFurnitureDesignItemRedDotAsRead(furnitureConfig.Id);
			furnitureScrollItemData.RedDotShowState = false;
			(FurnitureScrollItemScrollView?.GetScrollItemByIndex(index))?.RefreshRedDot();
			RefreshAllSlotRedDot();
		}
	}

	private void JumpToFurnitureShop(int goodsId)
	{
		UiManager.Instance.CloseView(EUiViewName.FurnitureGetWayView, (bool result) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (result)
			{
				FurnitureController.Instance.OpenFurnitureShopViewAsync(goodsId);
			}
		});
	}

	private void JumpToFurnitureGift(Furniture furnitureConfig)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UiManager.Instance.CloseView(EUiViewName.FurnitureGetWayView, (bool result) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FurnitureController.Instance.TryJumpToFurnitureGift(furnitureConfig);
		});
	}

	private void JumpToSlot(IFurnitureAreaSlotContext areaSlotContext)
	{
		Action afterSwitch = () =>
		{
			UiManager.Instance.CloseView(EUiViewName.FurnitureGetWayView);
		};
		int areaId = areaSlotContext.AreaData.GetAreaId();
		int num = AreaList.IndexOf(areaId);
		if (num != -1)
		{
			IFurnitureSlotContext slotContext = areaSlotContext.SlotContext;
			int slotEntityId = slotContext.SlotEntityId;
			int subSlotIndex = slotContext.SubSlotIndex;
			TrySwitchArea(num, slotEntityId, subSlotIndex, afterSwitch);
		}
	}

	private void ShowFurniturePlaceToNewSlotConfirm(IFurniturePlaceToNewSlotContext placeToNewSlotContext)
	{
		Action rightFunc = () =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			PlaceToNewSlotAsync(placeToNewSlotContext);
		};
		ShowConfirm(EConfirmBoxConfigId.FurniturePlaceToNewSlotConfirm, null, rightFunc);
	}

	[AsyncStateMachine(typeof(_003CPlaceToNewSlotAsync_003Ed__112))]
	private UniTask PlaceToNewSlotAsync(IFurniturePlaceToNewSlotContext placeToNewSlotContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaceToNewSlotAsync_003Ed__112 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.placeToNewSlotContext = placeToNewSlotContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaceToNewSlotAsync_003Ed__112>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private FurnitureSlotScrollItem InitFurnitureSlotScrollItem()
	{
		return new FurnitureSlotScrollItem
		{
			OnItemSelected = OnClickFurnitureSlotScrollItem
		};
	}

	private FurnitureScrollItem InitFurnitureItem()
	{
		return new FurnitureScrollItem
		{
			OnItemSelectedDelegate = OnFurnitureItemSelected,
			OnItemUnSelectedDelegate = OnFurnitureItemUnSelected,
			CanToggleChangedDelegate = OnFurnitureItemCanToggleChanged,
			OnPointUpCallBackDelegate = OnFurnitureItemPointUpCallBack,
			OnPointerEnterDelegate = OnFurnitureItemPointerEnter
		};
	}

	private FurnitureAreaPointItem InitAreaPointItem()
	{
		return new FurnitureAreaPointItem();
	}

	private void OnAtmosphereTweenUpdate(float value)
	{
		int value2 = (int)value;
		GetArtText(18).SetText($"{value2}");
	}

	private void SaveReport(bool bSave)
	{
		FurnitureAreaData areaData = FurnitureModel.Instance.GetAreaData(SelectedAreaId);
		FurnitureAreaData curEditAreaData = CurEditAreaData;
		if (areaData != null && curEditAreaData != null)
		{
			FurnitureSaveReportContext context = new FurnitureSaveReportContext
			{
				AreaId = SelectedAreaId,
				OldAreaData = areaData,
				NewAreaData = curEditAreaData,
				IsSave = bSave
			};
			FurnitureController.Instance.FurnitureSaveReport(context);
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		string text = configParams[0];
		if (text == "Furniture")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = (FurnitureScrollItemScrollView?.GetScrollItemByIndex(index))?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		if (text == "FurnitureSlot")
		{
			int index2 = int.Parse(configParams[1]);
			UUIItem val2 = (FurnitureSlotScrollView?.GetScrollItemByIndex(index2))?.GetRootItem();
			if (val2 == null)
			{
				return null;
			}
			return new UUIItem[2] { val2, val2 };
		}
		return null;
	}
}
