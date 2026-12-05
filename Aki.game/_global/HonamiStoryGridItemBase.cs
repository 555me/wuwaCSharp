using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryGridItemBase : UiPanelBase
{
	private enum EComponent
	{
		Self,
		SpriteBg,
		Btn
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__76_0;

		internal void _003COnPointerDown_003Eb__76_0(float _)
		{
			AudioSystem.Instance.PostEvent("play_ui_honamistory_backpack_drag");
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItemGridItem_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryGridItemBase _003C_003E4__this;

		public HonamiStoryItemDataBase data;

		public int position;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryGridItemBase honamiStoryGridItemBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryGridItemBase.ItemGridItem = honamiStoryGridItemBase.CreateGridItem(data);
					if (honamiStoryGridItemBase.Panel != null)
					{
						honamiStoryGridItemBase.ItemGridItem.SetBackpackType((EHonamiStoryBackpackType)honamiStoryGridItemBase.Panel.GetBackpackType());
					}
					honamiStoryGridItemBase.ItemGridItem.OnClickedGridTipsCb = honamiStoryGridItemBase.OnClickedItem;
					UniTask val = honamiStoryGridItemBase.ItemGridItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItem", honamiStoryGridItemBase.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItemGridItem_003Ed__48>(ref val2, ref this);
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
				honamiStoryGridItemBase.ItemGridItem.SetUiActive(data != null);
				honamiStoryGridItemBase.ItemGridItem.GetRootItem().SetAsLastHierarchy();
				if (data != null)
				{
					honamiStoryGridItemBase.InitDraggable();
					honamiStoryGridItemBase.CheckOverflowEnable(position, notEmpty: true);
					Nullable qualityConfig = data.GetQualityConfig();
					HonamiStoryItemQuality value = qualityConfig.Value;
					honamiStoryGridItemBase.SetSpriteByPath(value.GridBg, honamiStoryGridItemBase.GetSprite(1), setSize: false);
					honamiStoryGridItemBase.ItemGridItem.Refresh(data, needCheckOverflow: false);
				}
				HonamiStoryModel.Instance.GetGamepadLogic().RegisterItemToGrid(honamiStoryGridItemBase.ItemGridItem.GetRootItem(), honamiStoryGridItemBase);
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
	private struct _003CInitSweepItem_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryGridItemBase _003C_003E4__this;

		private HonamiStoryItemSweepItem _003CsweepItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryGridItemBase honamiStoryGridItemBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				}
				if (honamiStoryGridItemBase.SweepItem == null)
				{
					_003CsweepItem_003E5__2 = new HonamiStoryItemSweepItem();
					UniTask val2 = _003CsweepItem_003E5__2.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemSweep", honamiStoryGridItemBase.RootItem);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSweepItem_003Ed__49>(ref val, ref this);
						return;
					}
					goto IL_0091;
				}
				goto end_IL_000e;
				IL_0091:
				val.GetResult();
				if (honamiStoryGridItemBase.SweepItem == null)
				{
					honamiStoryGridItemBase.SweepItem = _003CsweepItem_003E5__2;
				}
				else
				{
					_003CsweepItem_003E5__2.Destroy();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsweepItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsweepItem_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryGridItemBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryGridItemBase honamiStoryGridItemBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				UniTask val2;
				if (honamiStoryGridItemBase.IsForDrag)
				{
					val2 = honamiStoryGridItemBase.InitItemGridItem(null, -1);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				if (honamiStoryGridItemBase.NeedItem)
				{
					val2 = honamiStoryGridItemBase.InitItemGridItem(honamiStoryGridItemBase.ItemData, -1);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00f1;
				}
				goto end_IL_000e;
				IL_00f1:
				val.GetResult();
				goto end_IL_000e;
				IL_0079:
				val.GetResult();
				honamiStoryGridItemBase.ItemGridItem.SetIsForDrag(value: true);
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
	private struct _003CPlaySequenceByName_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryGridItemBase _003C_003E4__this;

		public string sequenceName;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryGridItemBase honamiStoryGridItemBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (honamiStoryGridItemBase.SweepItem != null)
					{
						goto IL_007d;
					}
					UniTask val = honamiStoryGridItemBase.InitSweepItem(honamiStoryGridItemBase.Data);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceByName_003Ed__54>(ref val2, ref this);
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
				goto IL_007d;
				IL_007d:
				honamiStoryGridItemBase.SweepItem?.SetData(honamiStoryGridItemBase.Data, (EHonamiStoryBackpackType)honamiStoryGridItemBase.Panel.GetBackpackType());
				honamiStoryGridItemBase.SweepItem?.PlaySequenceByNamePurely(sequenceName);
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

	public Action<HonamiStoryItemGridItem?>? OnEnterGridCb;

	public Action? OnExitGridCb;

	public Action? OnDownGridCb;

	public Action<HonamiStoryItemGridItem?, Vector2D, Vector2D>? OnClickedGridCb;

	protected HonamiStoryBackpackPanelBase Panel;

	public HonamiStoryItemDataBase? Data;

	private UiPanelBase? OverflowItem;

	private bool CanDrag;

	private double LastPointerDownTime;

	private TimerHandle? LastPointerTimer;

	private readonly Vector LastPosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector CurrentPosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector LastSellPosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector CurrentSellPosition = Vector.Create(0.0, 0.0, 0.0);

	private double MoveDistanceX;

	private double MoveDistanceY;

	private float DragDistanceThreshold = 40f;

	private float ScreenHeight;

	private bool IsStartDrag;

	private bool IsDragging;

	private bool IsGamepadDragging;

	private bool IsUseCancel;

	private bool IsForDrag;

	private float DragSpeedThreshold;

	private int EmptyPosition;

	protected HonamiStoryItemGridItem? ItemGridItem;

	protected UUISprite SpriteBg;

	protected HonamiStoryItemSweepItem? SweepItem;

	private const int DRAG_MIN_ANGLE = 75;

	private const int DRAG_MAX_ANGLE = 105;

	private const int DARG_MOVE_DISTANCE = 40;

	private const int POINTER_DOWN_DELAY = 500;

	private bool NeedItem { get; }

	private HonamiStoryItemDataBase? ItemData => Data;

	public HonamiStoryGridItemBase(bool needItem, HonamiStoryBackpackPanelBase? panel = null, HonamiStoryItemDataBase? itemData = null)
	{
		NeedItem = needItem;
		if (panel != null)
		{
			Panel = panel;
		}
		if (itemData != null)
		{
			Data = itemData;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClickedGridButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__38))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float viewportScale = UWidgetLayoutLibrary.GetViewportScale((UObject)(object)GlobalData.World);
		ScreenHeight = viewportSize.Y / viewportScale;
		DragDistanceThreshold = viewportScale * 40f;
		DragSpeedThreshold = HonamiStoryConfig.Instance.GetDragThresholdSpeed();
		SpriteBg = GetSprite(1);
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			button.OnPointDownCallBack.Bind((Action)OnBtnPointDown);
		}
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			button2.OnPointEnterCallBack.Bind((Action)OnBtnPointEnter);
		}
		UUIButtonComponent? button3 = GetButton(2);
		if (button3 != null)
		{
			button3.OnPointExitCallBack.Bind((Action)OnBtnPointExit);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((FScriptDelegate)button.OnPointDownCallBack).Unbind();
		}
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnPointEnterCallBack).Unbind();
		}
		UUIButtonComponent? button3 = GetButton(2);
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnPointExitCallBack).Unbind();
		}
	}

	public HonamiStoryBackpackPanelBase GetPanel()
	{
		return Panel;
	}

	public int GetEmptyPosition()
	{
		return EmptyPosition;
	}

	public HonamiStoryItemGridItem? GetItemGridItem()
	{
		return ItemGridItem;
	}

	public void RegisterPanel(HonamiStoryBackpackPanelBase panel)
	{
		Panel = panel;
	}

	protected virtual HonamiStoryItemGridItem CreateGridItem(HonamiStoryItemDataBase? data)
	{
		return new HonamiStoryItemGridItem(data);
	}

	[AsyncStateMachine(typeof(_003CInitItemGridItem_003Ed__48))]
	protected UniTask InitItemGridItem(HonamiStoryItemDataBase? data, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItemGridItem_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.position = position;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItemGridItem_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitSweepItem_003Ed__49))]
	protected UniTask InitSweepItem(HonamiStoryItemDataBase? data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSweepItem_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSweepItem_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Refresh(HonamiStoryItemDataBase? data, int position)
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		if (IsForDrag)
		{
			UUISprite? sprite = GetSprite(1);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		if (data == null)
		{
			EmptyPosition = position;
			CheckOverflowEnable(position, notEmpty: false);
			SetSpriteByPath("/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity28/HonamiStory/HonamiStoryBackpack/SP_GridEmpty.SP_GridEmpty", GetSprite(1), setSize: false);
			ItemGridItem?.SetUiActive(visibility: false);
			ClearSequence();
		}
		else if (ItemGridItem == null)
		{
			UniTaskExtensions.ContinueWith(InitItemGridItem(data, position), (Action)(() =>
			{
				PlayNewlyPickedUpSweepAnimation(data);
			}));
		}
		else
		{
			ItemGridItem.SetUiActive(visibility: true);
			ItemGridItem.Refresh(data, position != -1);
			CheckOverflowEnable(position, notEmpty: true);
			Nullable qualityConfig = data.GetQualityConfig();
			HonamiStoryItemQuality value = qualityConfig.Value;
			SetSpriteByPath(value.GridBg, GetSprite(1), setSize: false);
			PlayNewlyPickedUpSweepAnimation(data);
		}
	}

	public int GetIncId()
	{
		return ItemData?.GetIncId() ?? (-1);
	}

	public HonamiStoryItemDataBase? GetData()
	{
		return Data;
	}

	public void SetIsForDrag(bool value)
	{
		IsForDrag = value;
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceByName_003Ed__54))]
	public UniTask PlaySequenceByName(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceByName_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceByName_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlayPosChangeSweepAnimation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PlaySequenceByName("Sweep_In");
	}

	public void PlayNewlyPickedUpSweepAnimation(HonamiStoryItemDataBase data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (data.GetNewInBackpack())
		{
			PlaySequenceByName("Sweep_Tips");
			data.SetNewInBackpack(value: false);
		}
	}

	protected void ClearSequence()
	{
		SweepItem?.ClearSequence();
	}

	protected bool CheckOverflowEnable(int position, bool notEmpty)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (Panel == null)
		{
			return false;
		}
		bool flag = Panel.GetBackpackType() == 0;
		if (position == -1 || !flag)
		{
			return false;
		}
		HonamiStoryBackpackData backpackData = HonamiStoryModel.Instance.GetBackPackData(1);
		if (!notEmpty)
		{
			int capacity = backpackData.GetCapacity();
			if (position < capacity)
			{
				OverflowItem?.SetUiActive(visibility: false);
				return false;
			}
			if (OverflowItem != null && !OverflowItem.InAsyncLoading())
			{
				OverflowItem.SetUiActive(visibility: true);
			}
			else
			{
				OverflowItem = new UiPanelBase();
				UniTaskExtensions.ContinueWith(OverflowItem.CreateThenShowByResourceIdAsync("UiItem_HonamiStoryItemTagEmptyOverflow", RootItem), (Action)(() =>
				{
					if (ItemGridItem != null && ItemGridItem.IsUiActiveInHierarchy())
					{
						OverflowItem?.SetUiActive(visibility: false);
					}
					else
					{
						int capacity2 = backpackData.GetCapacity();
						OverflowItem?.SetUiActive(EmptyPosition >= capacity2);
					}
				}));
			}
			return true;
		}
		OverflowItem?.SetUiActive(visibility: false);
		int heightCount = backpackData.GetHeightCount(false);
		bool flag2 = ItemData.GetRow() + ItemData.GetGridHeight() > heightCount;
		ItemGridItem?.SetOverFlowEnable(flag2);
		return flag2;
	}

	private void OnClickedGridButton()
	{
		DoClickedGridButton();
	}

	protected virtual void OnBtnPointDown()
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		if (backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins || backpackLogicState == EHonamiStoryBackpackLogicState.Tips)
		{
			HonamiStoryModel.Instance.GetBackpackLogic().CloseTips();
		}
	}

	private void OnBtnPointEnter()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryModel.Instance.GetInteractController().OnHoverItem(isEmptyGrid: true, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(2)).RootUIComp));
	}

	private void OnBtnPointExit()
	{
		HonamiStoryModel.Instance.GetInteractController().OnUnHover();
	}

	protected virtual void DoClickedGridButton()
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		switch (backpackLogicState)
		{
		case EHonamiStoryBackpackLogicState.Normal:
			return;
		case EHonamiStoryBackpackLogicState.Tips:
		case EHonamiStoryBackpackLogicState.TipsWithPlugins:
			HonamiStoryModel.Instance.GetBackpackLogic().CloseTips();
			break;
		}
		if (backpackLogicState == EHonamiStoryBackpackLogicState.Instead)
		{
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		}
	}

	public void CancelItemToggleSelect()
	{
		ItemGridItem?.CancelToggleSelect();
	}

	private bool IsCanDragState(bool isBegin)
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		if (isBegin)
		{
			if (Data != null)
			{
				if (backpackLogicState != EHonamiStoryBackpackLogicState.Normal && backpackLogicState != EHonamiStoryBackpackLogicState.Tips)
				{
					return backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins;
				}
				return true;
			}
			return false;
		}
		if (CanDrag)
		{
			if (backpackLogicState != EHonamiStoryBackpackLogicState.Normal && backpackLogicState != EHonamiStoryBackpackLogicState.DraggingPlugins)
			{
				return backpackLogicState == EHonamiStoryBackpackLogicState.Dragging;
			}
			return true;
		}
		return false;
	}

	private bool TrySellStateDragLogic(bool isBegin, ULGUIPointerEventData? eventData)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (HonamiStoryModel.Instance.GetBackpackLogicState() != EHonamiStoryBackpackLogicState.Sell)
		{
			return false;
		}
		HonamiStoryInteractController interactController = HonamiStoryModel.Instance.GetInteractController();
		if (!isBegin)
		{
			interactController.IsSellDragging = false;
			return true;
		}
		if (IsGamepadDragging)
		{
			interactController.IsSellDragging = true;
			ItemGridItem.DoSellLogic();
			return true;
		}
		Vector currentSellPosition = CurrentSellPosition;
		FVector pointerPosition = eventData.pointerPosition;
		FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
		currentSellPosition.DeepCopy(ref val);
		double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)CurrentSellPosition.SubtractionEqual(LastSellPosition));
		if (Math.Abs(angleByVector2D) < 75.0 || Math.Abs(angleByVector2D) > 105.0)
		{
			interactController.IsSellDragging = true;
			ItemGridItem.DoSellLogic();
			return true;
		}
		return false;
	}

	private void CloseTipsWhenBeginDrag()
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		if (backpackLogicState == EHonamiStoryBackpackLogicState.Tips || backpackLogicState == EHonamiStoryBackpackLogicState.TipsWithPlugins)
		{
			HonamiStoryModel.Instance.GetBackpackLogic().CloseTips();
		}
	}

	public void PlayMoveItemSeq()
	{
		if (IsForDrag)
		{
			ItemGridItem.PlayMoveItemSeq();
		}
	}

	private void RemovePointerDownTimer()
	{
		if (LastPointerTimer != null && LastPointerTimer.Valid())
		{
			TimerSystem.GameplayTimeInstance.Remove(LastPointerTimer);
		}
		LastPointerTimer = null;
	}

	public void MarkUseCancel()
	{
		IsUseCancel = true;
	}

	public bool GetIsUseCancel()
	{
		return IsUseCancel;
	}

	public void TriggerOnEnterGridCb()
	{
		if (Info.Instance.IsInGamepad())
		{
			OnEnterGridCb?.Invoke(ItemGridItem);
		}
	}

	protected void InitDraggable()
	{
		UUIExtendToggle draggableComponent = ItemGridItem.DraggableComponent;
		draggableComponent.OnPointEnterCallBack.Bind((Action<EToggleState>)OnPointerEnter);
		draggableComponent.OnPointExitCallBack.Bind((Action<EToggleState>)OnPointerExit);
		draggableComponent.OnPointDownCallBack.Bind((Action<EToggleState>)OnPointerDown);
		draggableComponent.OnPointCancelCallBack.Bind((Action<EToggleState>)OnPointerCancel);
		draggableComponent.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointerUp);
		draggableComponent.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDragBegin);
		draggableComponent.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDrag);
		draggableComponent.OnPointerEndDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnDragEnd);
	}

	public void OnPointerEnter(EToggleState _)
	{
		if (HonamiStoryModel.Instance.GetInteractController().IsSellDragging)
		{
			ItemGridItem.DoSellLogic();
		}
		if (!IsDragging && OnEnterGridCb != null)
		{
			OnEnterGridCb(ItemGridItem);
			HonamiStoryModel.Instance.GetInteractController().OnHoverItem(isEmptyGrid: false, ItemGridItem.GetPanelForHover());
		}
	}

	public void OnPointerExit(EToggleState _)
	{
		if (!IsDragging && OnExitGridCb != null)
		{
			OnExitGridCb();
			HonamiStoryModel.Instance.GetInteractController().OnUnHover();
		}
	}

	public void OnPointerDown(EToggleState _)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		OnDownGridCb?.Invoke();
		switch (HonamiStoryModel.Instance.GetBackpackLogicState())
		{
		case EHonamiStoryBackpackLogicState.Sell:
		{
			ULGUIPointerEventData pointerEventData2 = LguiEventSystemManager.Instance.GetPointerEventData(0);
			if (pointerEventData2 != null)
			{
				Vector lastSellPosition = LastSellPosition;
				FVector pointerPosition = pointerEventData2.pointerPosition;
				FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
				lastSellPosition.DeepCopy(ref val);
			}
			break;
		}
		case EHonamiStoryBackpackLogicState.Normal:
		{
			ItemGridItem.SetCanOpenTips(value: true);
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			if (pointerEventData != null)
			{
				MoveDistanceX = 0.0;
				MoveDistanceY = 0.0;
				Vector lastPosition = LastPosition;
				FVector pointerPosition = pointerEventData.pointerPosition;
				FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
				lastPosition.DeepCopy(ref val);
				CanDrag = true;
				LastPointerDownTime = Time.Instance.Now;
				TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
				TTimerAction val2 = _003C_003Ec._003C_003E9__76_0;
				if (val2 == null)
				{
					TTimerAction val3 = (float num) =>
					{
						AudioSystem.Instance.PostEvent("play_ui_honamistory_backpack_drag");
					};
					_003C_003Ec._003C_003E9__76_0 = val3;
					val2 = val3;
				}
				LastPointerTimer = gameplayTimeInstance.Delay(val2, 500f, (Stat)null, (string)null, true, 1f);
			}
			IsGamepadDragging = UiNavigationNewController.Instance.IsNavigationMousePositionDragging();
			if (IsGamepadDragging)
			{
				HonamiStoryModel.Instance.GetGamepadLogic()?.PickUp(this);
				RefreshBackpackLogicStateByDrag();
				Panel.OnDragBegin(pointerEventData, this);
				Panel.OnDrag(pointerEventData, this);
			}
			break;
		}
		}
	}

	public void OnPointerCancel(EToggleState _)
	{
		if (!IsStartDrag)
		{
			OnPointerUp((EToggleState)0);
		}
	}

	public void OnPointerUp(EToggleState _)
	{
		EHonamiStoryBackpackLogicState backpackLogicState = HonamiStoryModel.Instance.GetBackpackLogicState();
		RemovePointerDownTimer();
		ItemGridItem.SetCanOpenTips(backpackLogicState != EHonamiStoryBackpackLogicState.Dragging && backpackLogicState != EHonamiStoryBackpackLogicState.DraggingPlugins);
		if (IsGamepadDragging)
		{
			HonamiStoryModel.Instance.GetGamepadLogic()?.PutDown(this);
			ULGUIPointerEventData pointerEventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
			Panel.OnDragEnd(pointerEventData, this);
			IsGamepadDragging = false;
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		}
	}

	public bool OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		IsStartDrag = true;
		if (TrySellStateDragLogic(isBegin: true, eventData))
		{
			return false;
		}
		if (IsGamepadDragging)
		{
			return false;
		}
		if (!IsCanDragState(isBegin: true))
		{
			return false;
		}
		Vector currentPosition = CurrentPosition;
		FVector pointerPosition = eventData.pointerPosition;
		FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
		currentPosition.DeepCopy(ref val);
		double num = Time.Instance.Now - LastPointerDownTime;
		if (num >= 500.0)
		{
			CloseTipsWhenBeginDrag();
			return false;
		}
		RemovePointerDownTimer();
		double angleByVector2D = MathUtils.Instance.GetAngleByVector2D((IVector)(object)CurrentPosition.SubtractionEqual(LastPosition));
		if (Math.Abs(angleByVector2D) < 75.0 || Math.Abs(angleByVector2D) > 105.0)
		{
			CloseTipsWhenBeginDrag();
			return false;
		}
		Vector currentPosition2 = CurrentPosition;
		pointerPosition = eventData.pointerPosition;
		val = FVectorDouble.op_Implicit(ref pointerPosition);
		currentPosition2.DeepCopy(ref val);
		double num2 = Vector.Distance(CurrentPosition, LastPosition) * 1000.0 / (double)(float)num;
		if ((double)ScreenHeight / num2 > (double)DragSpeedThreshold)
		{
			CloseTipsWhenBeginDrag();
			return false;
		}
		CanDrag = false;
		return true;
	}

	private void RefreshBackpackLogicStateByDrag()
	{
		if (GetData().GetItemType() == EHonamiStoryItemType.Plugin)
		{
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.DraggingPlugins);
		}
		else
		{
			HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Dragging);
		}
	}

	public bool OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCanDragState(isBegin: false))
		{
			return true;
		}
		Vector currentPosition = CurrentPosition;
		FVector pointerPosition = eventData.pointerPosition;
		FVectorDouble val = FVectorDouble.op_Implicit(ref pointerPosition);
		currentPosition.DeepCopy(ref val);
		double num = CurrentPosition.X - LastPosition.X;
		MoveDistanceX += num;
		double num2 = CurrentPosition.Y - LastPosition.Y;
		MoveDistanceY += num2;
		LastPosition.DeepCopy(CurrentPosition);
		if (!IsDragging && Math.Abs(MoveDistanceX) + Math.Abs(MoveDistanceY) > (double)DragDistanceThreshold)
		{
			if (!IsGamepadDragging)
			{
				RefreshBackpackLogicStateByDrag();
				Panel.OnDragBegin(eventData, this);
			}
			IsDragging = true;
			return false;
		}
		if (IsDragging)
		{
			Panel.OnDrag(eventData, this);
			return false;
		}
		return true;
	}

	public bool OnDragEnd(ULGUIPointerEventData? eventData)
	{
		TrySellStateDragLogic(isBegin: false, null);
		IsStartDrag = false;
		if (!IsCanDragState(isBegin: false))
		{
			return true;
		}
		Panel.OnDragEnd(eventData, this);
		AudioSystem.Instance.PostEvent("play_ui_honamistory_backpack_equip");
		HonamiStoryModel.Instance.SetBackpackLogicState(EHonamiStoryBackpackLogicState.Normal);
		IsDragging = false;
		IsGamepadDragging = false;
		IsUseCancel = false;
		return false;
	}

	protected void OnClickedItem()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		if (!IsDragging && OnClickedGridCb != null)
		{
			FVector uIWorldPosition = RootItem.GetUIWorldPosition();
			Vector2D arg = new Vector2D((double)uIWorldPosition.X, (double)uIWorldPosition.Z);
			Vector2D arg2 = new Vector2D((double)RootItem.Width, (double)RootItem.Height);
			OnClickedGridCb(ItemGridItem, arg, arg2);
		}
	}

	public UUIItem? GetBtnItem()
	{
		UUIButtonComponent? button = GetButton(2);
		if (button == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)button).GetRootComponent();
	}
}
