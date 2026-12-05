using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class HotKeyItemFactory : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateHotKeyComponent_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HotKeyComponent> _003C_003Et__builder;

		public int hotKeyMapId;

		public AActor actor;

		public HotKeyTypeBase hotKeyType;

		private HotKeyComponent _003Ccomponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyComponent result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0177;
				}
				Nullable hotKeyMapConfig = UiNavigationConfig.Instance.GetHotKeyMapConfig(hotKeyMapId);
				if (!hotKeyMapConfig.HasValue)
				{
					Log.Instance.Warn((ELogModule)149, (ELogAuthor)10, "导航组中单个配置找不到", new ReadOnlySpan<(string, object)>(("hotKeyMapId", (object)hotKeyMapId)));
					result = null;
				}
				else
				{
					Dictionary<string, Type> hotKeyComponentTypeMap = HotKeyComponentTypeMap;
					HotKeyMap value = hotKeyMapConfig.Value;
					if (!hotKeyComponentTypeMap.TryGetValue(value.Type, out Type value2))
					{
						Log instance = Log.Instance;
						value = hotKeyMapConfig.Value;
						instance.Error((ELogModule)149, (ELogAuthor)10, "热键组件类型不存在!代码未进行注册", new ReadOnlySpan<(string, object)>(("type", (object)value.Type)));
						result = null;
					}
					else
					{
						_003Ccomponent_003E5__2 = (HotKeyComponent)Activator.CreateInstance(value2, hotKeyMapId);
						if (_003Ccomponent_003E5__2 != null)
						{
							HotKeyComponent hotKeyComponent = _003Ccomponent_003E5__2;
							value = hotKeyMapConfig.Value;
							hotKeyComponent.SetHotKeyFunctionType(value.Type);
							UniTask val2 = _003Ccomponent_003E5__2.CreateThenShowByActorAsync(actor);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateHotKeyComponent_003Ed__6>(ref val, ref this);
								return;
							}
							goto IL_0177;
						}
						result = null;
					}
				}
				goto end_IL_0007;
				IL_0177:
				val.GetResult();
				_003Ccomponent_003E5__2.SetHotKeyType(hotKeyType);
				_003Ccomponent_003E5__2.InitHotKeyLogicMode();
				result = _003Ccomponent_003E5__2;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ccomponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ccomponent_003E5__2 = null;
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
	private struct _003CCreateHotKeyItem_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HotKeyItem> _003C_003Et__builder;

		public string mode;

		public AActor actor;

		public int index;

		private Awaiter<SingleHotKeyItem> _003C_003Eu__1;

		private Awaiter<MultipleHotKeyItem> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotKeyItem result;
			try
			{
				Awaiter<SingleHotKeyItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009d;
				}
				Awaiter<MultipleHotKeyItem> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0110;
				}
				string text = mode;
				if (text == "SingleHotKey")
				{
					val = CreateItem<SingleHotKeyItem>(actor, index).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<SingleHotKeyItem>, _003CCreateHotKeyItem_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_009d;
				}
				if (text == "MultipleHotKey")
				{
					val2 = CreateItem<MultipleHotKeyItem>(actor, index).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<MultipleHotKeyItem>, _003CCreateHotKeyItem_003Ed__4>(ref val2, ref this);
						return;
					}
					goto IL_0110;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Mode", mode);
				buffer[1] = ("index", index);
				instance.Error((ELogModule)149, (ELogAuthor)10, "导航快捷键的参数配置错误!", (ReadOnlySpan<(string, object)>)buffer);
				result = null;
				goto end_IL_0007;
				IL_0110:
				result = val2.GetResult();
				goto end_IL_0007;
				IL_009d:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CCreateItem_003Ed__5<T> : IAsyncStateMachine where T : notnull, HotKeyItem, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public AActor actor;

		public int index;

		private T _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			T result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new T();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(actor, index);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateItem_003Ed__5<T>>(ref val2, ref this);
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
				result = _003Citem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private static Dictionary<string, Type>? _hotKeyComponentTypeMap;

	private static Dictionary<string, Type> HotKeyComponentTypeMap => _hotKeyComponentTypeMap;

	static HotKeyItemFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[AsyncStateMachine(typeof(_003CCreateHotKeyItem_003Ed__4))]
	public static UniTask<HotKeyItem?> CreateHotKeyItem(AActor actor, string mode, int index)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHotKeyItem_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HotKeyItem>.Create();
		obj.actor = actor;
		obj.mode = mode;
		obj.index = index;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHotKeyItem_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateItem_003Ed__5<>))]
	private unsafe static UniTask<T> CreateItem<T>(AActor actor, int index) where T : HotKeyItem, new()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateItem_003Ed__5<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<T>.Create();
		obj.actor = actor;
		obj.index = index;
		obj._003C_003E1__state = -1;
		((AsyncUniTaskMethodBuilder<_003CCreateItem_003Ed__5<T>>*)(&obj._003C_003Et__builder))->Start<_003CCreateItem_003Ed__5<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateHotKeyComponent_003Ed__6))]
	public static UniTask<HotKeyComponent?> CreateHotKeyComponent(AActor actor, int hotKeyMapId, HotKeyTypeBase hotKeyType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateHotKeyComponent_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<HotKeyComponent>.Create();
		obj.actor = actor;
		obj.hotKeyMapId = hotKeyMapId;
		obj.hotKeyType = hotKeyType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateHotKeyComponent_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void CreateStaticDefaultValue()
	{
		_hotKeyComponentTypeMap = new Dictionary<string, Type>
		{
			{
				"MarkBookNext",
				typeof(MarkBookNextComponent)
			},
			{
				"MarkBookPrev",
				typeof(MarkBookPrevComponent)
			},
			{
				"NavigationNext",
				typeof(NavigationGroupNextComponent)
			},
			{
				"NavigationUpNext",
				typeof(NavigationGroupUpNextComponent)
			},
			{
				"NavigationDownNext",
				typeof(NavigationGroupDownNextComponent)
			},
			{
				"NavigationLeftNext",
				typeof(NavigationGroupLeftNextComponent)
			},
			{
				"NavigationPrev",
				typeof(NavigationGroupPrevComponent)
			},
			{
				"NavigationRightPrev",
				typeof(NavigationGroupRightPrevComponent)
			},
			{
				"NavigationRightPrevLink",
				typeof(NavigationGroupRightPrevLinkComponent)
			},
			{
				"NavigationInside",
				typeof(NavigationGroupInsideComponent)
			},
			{
				"Back",
				typeof(BackComponent)
			},
			{
				"Interact",
				typeof(InteractComponent)
			},
			{
				"ClickButton",
				typeof(ClickBtnComponent)
			},
			{
				"ClickButtonInScroll",
				typeof(ClickBtnInScrollComponent)
			},
			{
				"ClickButtonInside",
				typeof(ClickBtnInsideComponent)
			},
			{
				"ScrollBar",
				typeof(ScrollBarComponent)
			},
			{
				"ScrollBarInside",
				typeof(ScrollBarInsideComponent)
			},
			{
				"ScrollSwitch",
				typeof(ScrollSwitchComponent)
			},
			{
				"HorizontalScrollBar",
				typeof(HorizontalScrollBarComponent)
			},
			{
				"VerticalScrollBar",
				typeof(VerticalScrollBarComponent)
			},
			{
				"InteractRelease",
				typeof(InteractReleaseComponent)
			},
			{
				"InteractReleaseWithoutInterrupt",
				typeof(InteractReleaseWithoutInterruptComponent)
			},
			{
				"ClickButtonRelease",
				typeof(ClickBtnReleaseComponent)
			},
			{
				"ClickButtonInScrollRelease",
				typeof(ClickBtnInScrollReleaseComponent)
			},
			{
				"ClickButtonInsideRelease",
				typeof(ClickBtnInsideReleaseComponent)
			},
			{
				"MarkBookNextRelease",
				typeof(MarkBookNextReleaseComponent)
			},
			{
				"MarkBookPrevRelease",
				typeof(MarkBookPrevReleaseComponent)
			},
			{
				"LongPress",
				typeof(LongPressComponent)
			},
			{
				"LongPressInside",
				typeof(LongPressInsideComponent)
			},
			{
				"InteractWheel",
				typeof(InteractWheelComponent)
			},
			{
				"SliderIncrease",
				typeof(SliderIncreaseComponent)
			},
			{
				"SliderReduce",
				typeof(SliderReduceComponent)
			},
			{
				"SliderIncreaseInside",
				typeof(SliderIncreaseInsideComponent)
			},
			{
				"SliderReduceInside",
				typeof(SliderReduceInsideComponent)
			},
			{
				"SliderIncreaseReverse",
				typeof(SliderIncreaseReverseComponent)
			},
			{
				"SliderReduceReverse",
				typeof(SliderReduceReverseComponent)
			},
			{
				"LongTimeToTrigger",
				typeof(LongTimeToTriggerComponent)
			},
			{
				"LongTimeToTriggerInScroll",
				typeof(LongTimeToTriggerInScrollComponent)
			},
			{
				"TextInput",
				typeof(TextInputComponent)
			},
			{
				"TextInputInside",
				typeof(TextInputInsideComponent)
			},
			{
				"FreeDrag2D",
				typeof(FreeDrag2DComponent)
			},
			{
				"DraggablePrev",
				typeof(DraggablePrevComponent)
			},
			{
				"DraggableNext",
				typeof(DraggableNextComponent)
			},
			{
				"DraggablePrevInside",
				typeof(DraggablePrevInsideComponent)
			},
			{
				"DraggableNextInside",
				typeof(DraggableNextInsideComponent)
			},
			{
				"StaticJoyStickLeft",
				typeof(StaticJoyStickLeftComponent)
			},
			{
				"StaticJoyStickRight",
				typeof(StaticJoyStickRightComponent)
			},
			{
				"Mask",
				typeof(MaskComponent)
			},
			{
				"ShowOnly",
				typeof(ShowOnlyComponent)
			},
			{
				"WorldMapShowOnly",
				typeof(WorldMapShowOnlyComponent)
			},
			{
				"ShowOnlyLink",
				typeof(ShowOnlyLinkComponent)
			},
			{
				"FollowItem",
				typeof(FollowItemComponent)
			},
			{
				"BagTagNavigationNext",
				typeof(BagTagNavigationNextComponent)
			},
			{
				"CommonConsumeNavigationNext",
				typeof(CommonConsumeNavigationNext)
			},
			{
				"CommonConsumeNavigationInsideNext",
				typeof(CommonConsumeNavigationInsideNext)
			},
			{
				"NavigationNextLatest",
				typeof(NavigationNextLatest)
			},
			{
				"BattleViewCamera",
				typeof(BattleViewCameraComponent)
			},
			{
				"RouletteNavigation",
				typeof(RouletteNavigationComponent)
			},
			{
				"SettingSliderIncreaseInside",
				typeof(SettingSliderIncreaseInsideComponent)
			},
			{
				"SettingSliderReduceInside",
				typeof(SettingSliderReduceInsideComponent)
			},
			{
				"SettingSliderIncreaseReverseInside",
				typeof(SettingSliderIncreaseReverseInsideComponent)
			},
			{
				"SettingSliderReduceReverseInside",
				typeof(SettingSliderReduceReverseInsideComponent)
			},
			{
				"SettingSliderIncrease",
				typeof(SettingSliderIncreaseComponent)
			},
			{
				"SettingSliderReduce",
				typeof(SettingSliderReduceComponent)
			},
			{
				"SettingSliderIncreaseReverse",
				typeof(SettingSliderIncreaseReverseComponent)
			},
			{
				"SettingSliderReduceReverse",
				typeof(SettingSliderReduceReverseComponent)
			},
			{
				"RewardTake",
				typeof(RewardTakeComponent)
			},
			{
				"CommonFilterReset",
				typeof(CommonFilterResetComponent)
			},
			{
				"MapCheck",
				typeof(MapCheckComponent)
			},
			{
				"MapFocusPlayer",
				typeof(MapFocusPlayerComponent)
			},
			{
				"MapMoveForward",
				typeof(MapMoveForwardComponent)
			},
			{
				"MapMoveRight",
				typeof(MapMoveRightComponent)
			},
			{
				"MapZoom",
				typeof(MapZoomComponent)
			},
			{
				"RoleLookUp",
				typeof(RoleLookUpComponent)
			},
			{
				"RoleTurn",
				typeof(RoleTurnComponent)
			},
			{
				"RoleZoom",
				typeof(RoleZoomComponent)
			},
			{
				"RoleReset",
				typeof(RoleResetComponent)
			},
			{
				"GamepadMoveForward",
				typeof(GamepadMoveForwardComponent)
			},
			{
				"GamepadMoveRight",
				typeof(GamepadMoveRightComponent)
			},
			{
				"GamepadCheck",
				typeof(GamepadCheckComponent)
			},
			{
				"GamepadCheckDrag",
				typeof(GamepadCheckDragComponent)
			},
			{
				"GamepadWheel",
				typeof(GamepadWheelComponent)
			},
			{
				"GamepadClick",
				typeof(GamepadClickComponent)
			},
			{
				"PlotMoveForward",
				typeof(PlotMoveForwardComponent)
			},
			{
				"PlotMoveRight",
				typeof(PlotMoveRightComponent)
			},
			{
				"PlotZoom",
				typeof(PlotZoomComponent)
			},
			{
				"PlotNextPage",
				typeof(PlotNextPageComponent)
			},
			{
				"OpenRouletteSetView",
				typeof(OpenRouletteSetViewComponent)
			},
			{
				"RouletteSwitchToggle",
				typeof(RouletteSwitchToggleComponent)
			},
			{
				"PhotographSetVisible",
				typeof(PhotographSetVisibleComponent)
			},
			{
				"PhotoMenu",
				typeof(PhotoMenuComponent)
			},
			{
				"SelectPhotoStickerItem",
				typeof(SelectPhotoStickerItemComponent)
			},
			{
				"DeselectPhotoStickerItem",
				typeof(DeselectPhotoStickerItemComponent)
			},
			{
				"PhotoStickerItemScaleIncrease",
				typeof(PhotoStickerItemScaleIncreaseComponent)
			},
			{
				"PhotoStickerItemScaleReduce",
				typeof(PhotoStickerItemScaleReduceComponent)
			},
			{
				"PhonePetInteract",
				typeof(PhonePetInteractComponent)
			},
			{
				"MapTravelTaskNavigationNext",
				typeof(MapTravelTaskNavigationNextComponent)
			},
			{
				"ShipTowerSwitchRightTeam",
				typeof(ShipTowerSwitchRightTeamComponent)
			},
			{
				"ShipTowerAutoLeftTeam",
				typeof(ShipTowerAutoLeftTeamComponent)
			},
			{
				"OpenTermExplanationView",
				typeof(TermExplanationComponent)
			},
			{
				"MapRogueQuicklyMove",
				typeof(MapRogueQuicklyMoveComponent)
			},
			{
				"MapDragForward",
				typeof(MapDragForwardComponent)
			},
			{
				"MapDragRight",
				typeof(MapDragRightComponent)
			},
			{
				"DangoLevelUp",
				typeof(InstanceDungeonWorldClickComponent)
			},
			{
				"DangoShop",
				typeof(InstanceDungeonWorldClickComponent)
			},
			{
				"PhantomArenaBattleCardTips",
				typeof(PhantomArenaBattleCardTipsComponent)
			},
			{
				"PhantomArenaBattleCardCancel",
				typeof(PhantomArenaBattleCardCancelComponent)
			},
			{
				"PhantomArenaBattleCardSelect",
				typeof(PhantomArenaBattleCardSelectComponent)
			},
			{
				"PhantomArenaBattleLayoutHoist",
				typeof(PhantomArenaBattleLayoutHoistComponent)
			},
			{
				"PhantomArenaBattleCardRecycle",
				typeof(PhantomArenaBattleCardRecycleComponent)
			},
			{
				"PhantomArenaCardInfo",
				typeof(PhantomArenaCardInfoComponent)
			},
			{
				"PhantomArenaBattleNavigationNext",
				typeof(PhantomArenaBattleNavigationNextComponent)
			},
			{
				"SeekTraceMoveUp",
				typeof(SeekTraceMoveUpComponent)
			},
			{
				"SeekTraceMoveDown",
				typeof(SeekTraceMoveDownComponent)
			},
			{
				"SeekTraceMoveLeft",
				typeof(SeekTraceMoveLeftComponent)
			},
			{
				"SeekTraceMoveRight",
				typeof(SeekTraceMoveRightComponent)
			},
			{
				"SeekTraceSelectItem",
				typeof(SeekTraceSelectItemComponent)
			},
			{
				"SeekTraceResetItem",
				typeof(SeekTraceResetItemComponent)
			},
			{
				"HonamiStoryMoveLeft",
				typeof(HonamiStoryMoveLeftComponent)
			},
			{
				"HonamiStoryMoveRight",
				typeof(HonamiStoryMoveRightComponent)
			},
			{
				"HonamiStoryPickUpDown",
				typeof(HonamiStoryPickUpDownComponent)
			},
			{
				"HonamiStoryQuickEquip",
				typeof(HonamiStoryQuickEquipOnComponent)
			},
			{
				"HonamiStoryQuickEquipOff",
				typeof(HonamiStoryQuickEquipOffComponent)
			},
			{
				"HonamiStoryDiscard",
				typeof(HonamiStoryDiscardComponent)
			},
			{
				"HonamiStoryLock",
				typeof(HonamiStoryLockComponent)
			},
			{
				"HonamiStoryCancel",
				typeof(HonamiStoryCancelComponent)
			},
			{
				"HonamiStoryLook",
				typeof(HonamiStoryLookComponent)
			},
			{
				"HonamiStoryCollect",
				typeof(HonamiStoryCollectComponent)
			},
			{
				"HonamiStorySell",
				typeof(HonamiStorySellComponent)
			},
			{
				"HonamiStoryCancelShowOnly",
				typeof(HonamiStoryCancelShowOnlyComponent)
			},
			{
				"TeachScrollMove",
				typeof(TeachScrollMoveComponent)
			},
			{
				"CloseButton",
				typeof(CloseBtnComponent)
			},
			{
				"KujiLongTimeToTrigger",
				typeof(KujiLongTimeToTriggerComponent)
			},
			{
				"AutoPilotRideShareBtn",
				typeof(AutoPilotRideShareBtnComponent)
			},
			{
				"MotorMusicSortDragCancel",
				typeof(MotorMusicSortDragCancelComponent)
			},
			{
				"FormationChoseRole",
				typeof(FormationChoseRoleComponent)
			},
			{
				"FormationCancelChoseRole",
				typeof(FormationCancelChoseRoleComponent)
			},
			{
				"FormationEditSort",
				typeof(FormationEditSortComponent)
			},
			{
				"FormationEditSortMove",
				typeof(FormationEditSortMoveComponent)
			},
			{
				"FormationEditSortConfirm",
				typeof(FormationEditSortConfirmComponent)
			},
			{
				"FormationEditSortCancel",
				typeof(FormationEditSortCancelComponent)
			},
			{
				"ProjectionPhotoItemDragCancel",
				typeof(ProjectionPhotoItemDragCancelComponent)
			},
			{
				"ZitherHighPitch",
				typeof(ZitherHighPitchComponent)
			},
			{
				"ZitherCameraZoom",
				typeof(ZitherCameraZoomComponent)
			},
			{
				"ZitherLowPitch",
				typeof(ZitherLowPitchComponent)
			},
			{
				"MatchThreeSwapPiece",
				typeof(MatchThreeSwapPieceComponent)
			},
			{
				"DangobrawlJumpBackpack",
				typeof(DangobrawlJumpBackpackComponent)
			},
			{
				"DangobrawlJumpShop",
				typeof(DangobrawlJumpShopComponent)
			},
			{
				"DangobrawlJumpBench",
				typeof(DangobrawlJumpBenchComponent)
			},
			{
				"DangobrawlJumpQucikCombine",
				typeof(DangobrawlJumpQucikCombineComponent)
			},
			{
				"DangobrawlMoveRotate",
				typeof(DangobrawlMoveRotateComponent)
			},
			{
				"DangobrawlLockShopGoods",
				typeof(DangobrawlLockShopGoodsComponent)
			},
			{
				"DangobrawlOpenCombineTips",
				typeof(DangobrawlOpenCombineTipsComponent)
			},
			{
				"DangobrawlCancel",
				typeof(DangobrawlCancelComponent)
			},
			{
				"DangobrawlReplace",
				typeof(DangobrawlReplaceComponent)
			},
			{
				"DangobrawlStartFight",
				typeof(DangobrawlStartFightComponent)
			},
			{
				"DangobrawlOpenItemTips",
				typeof(DangobrawlOpenItemTipsComponent)
			},
			{
				"TetrisRotate",
				typeof(TetrisRotateComponent)
			},
			{
				"TetrisPickShape",
				typeof(TetrisPickShapeComponent)
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_hotKeyComponentTypeMap = null;
	}
}
