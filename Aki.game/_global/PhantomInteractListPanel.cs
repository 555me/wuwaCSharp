using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PhantomInteractListPanel : UiPanelBase
{
	private enum EComponent
	{
		TogItemT1,
		TogItemT2,
		TogItemT3,
		TogItemT4,
		TogItemB1,
		TogItemB2,
		TogItemB3,
		TogItemB4,
		ItemLongPress
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomInteractListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomInteractListPanel phantomInteractListPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					EComponent[] allTogItems = phantomInteractListPanel.allTogItems;
					foreach (EComponent name in allTogItems)
					{
						UUIItem item = phantomInteractListPanel.GetItem((int)name);
						PhantomInteractListItem phantomInteractListItem = new PhantomInteractListItem();
						phantomInteractListPanel.TogItems.Add(phantomInteractListItem);
						list.Add(phantomInteractListItem.CreateByActorAsync(((UActorComponent)item).GetOwner()));
					}
					phantomInteractListPanel.LongPressPanel = new PhantomInteractListLongPressPanel();
					list.Add(phantomInteractListPanel.LongPressPanel.CreateByActorAsync(((UActorComponent)phantomInteractListPanel.GetItem(8)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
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
				List<PhantomInteractListItem>.Enumerator enumerator = phantomInteractListPanel.TogItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						PhantomInteractListItem current = enumerator.Current;
						current.SetUiActive(visibility: true);
						if (phantomInteractListPanel.UseLongPress)
						{
							current.OnPointerDownCb = phantomInteractListPanel.OnListItemPointerDown;
							current.OnPointerUpCb = phantomInteractListPanel.OnListItemPointerUp;
						}
						else
						{
							current.OnClickCb = phantomInteractListPanel.OnListItemClick;
							current.OnHoverCb = phantomInteractListPanel.OnListItemHover;
						}
						current.OnToggleStateChangeCb = phantomInteractListPanel.OnListItemToggleChange;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				phantomInteractListPanel.LongPressPanel.SetUiActive(visibility: false);
				phantomInteractListPanel.LongPressContext = new LongPressContext(phantomInteractListPanel.LongPressParam = LoadLongPressParam());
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

	private EComponent[] allTogItems = new EComponent[8]
	{
		EComponent.TogItemT1,
		EComponent.TogItemT2,
		EComponent.TogItemT3,
		EComponent.TogItemT4,
		EComponent.TogItemB1,
		EComponent.TogItemB2,
		EComponent.TogItemB3,
		EComponent.TogItemB4
	};

	private readonly List<PhantomInteractListItem> TogItems = new List<PhantomInteractListItem>();

	private PhantomInteractListLongPressPanel? LongPressPanel;

	private ILongPressParam? LongPressParam;

	private LongPressContext? LongPressContext;

	private int LongPressTick = -1;

	private IPhantomInteractItemData? LongPressItemData;

	public Action<IPhantomInteractItemData>? OnClickCb;

	public Action<IPhantomInteractItemData, bool>? OnHoverCb;

	private int SelectIndex = -1;

	public bool UseLongPress { get; set; }

	public PhantomInteractListPanel(bool useLongPress)
	{
		UseLongPress = useLongPress;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshLongPressItemPosition()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Nullable pointerEventDataPosition = LguiEventSystemManager.Instance.GetPointerEventDataPosition(0);
		Vector2D val = Vector2D.Create((double)pointerEventDataPosition.Value.X, (double)pointerEventDataPosition.Value.Y);
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		FVector2D val2 = val.ToUeVector2D(false);
		val.FromUeVector2D((IVector2D)(object)canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2));
		float offsetX = LongPressParam.OffsetX;
		float offsetY = LongPressParam.OffsetY;
		float num = (float)val.X + offsetX;
		float num2 = (float)val.Y + offsetY;
		UUIItem? item = GetItem(8);
		FVector val3 = new FVector(num, num2, 0f);
		item.SetLGUISpaceAbsolutePosition(ref val3);
	}

	private void ClearDragClickTick()
	{
		if (LongPressTick != -1)
		{
			TickSystem.Instance.Remove(LongPressTick);
			LongPressTick = -1;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearDragClickTick();
	}

	private void OnLongPressTick(float _)
	{
		var (flag, flag2) = LongPressContext.Update(Time.Instance.DeltaTime);
		if (LongPressContext.IsBeforeLongPressThreshold())
		{
			return;
		}
		if (LongPressContext.CheckIsMoved())
		{
			OnListItemPointerUp(LongPressItemData);
			return;
		}
		if (flag)
		{
			RefreshLongPressItemPosition();
		}
		if (LongPressContext.LongPressProgress < 1f)
		{
			LongPressPanel?.SetUiActive(visibility: true);
			LongPressPanel?.SetFillProgress(LongPressContext.LongPressProgress);
		}
		else
		{
			LongPressPanel?.SetUiActive(visibility: false);
		}
		if (flag2 && OnHoverCb != null && LongPressItemData != null)
		{
			OnHoverCb(LongPressItemData, arg2: true);
		}
	}

	private void OnListItemClick(IPhantomInteractItemData itemData)
	{
		if (OnClickCb != null)
		{
			OnClickCb(itemData);
		}
	}

	private void OnListItemHover(IPhantomInteractItemData itemData, bool isHover)
	{
		if (OnHoverCb != null)
		{
			OnHoverCb(itemData, isHover);
		}
	}

	private void OnListItemPointerDown(IPhantomInteractItemData itemData)
	{
		if (itemData.MonsterId > 0)
		{
			ClearDragClickTick();
			LongPressItemData = itemData;
			Ticker val = TickSystem.Instance.Add((Action<float>)OnLongPressTick, "PhantomInteractDetailPressTick", (ETickingGroup)0, true, 0, true);
			if (val != null)
			{
				LongPressTick = val.Id;
			}
			LongPressContext?.Reset();
			LongPressContext?.Start();
			LongPressPanel?.SetFillProgress(0f);
		}
	}

	private void OnListItemPointerUp(IPhantomInteractItemData itemData)
	{
		if (LongPressContext.IsBeforeLongPressThreshold())
		{
			if (OnClickCb != null)
			{
				OnClickCb(itemData);
			}
		}
		else if (OnHoverCb != null)
		{
			OnHoverCb(itemData, arg2: false);
		}
		ClearDragClickTick();
		LongPressItemData = null;
		LongPressPanel?.SetUiActive(visibility: false);
		LongPressContext.Reset();
	}

	private void OnListItemToggleChange(PhantomInteractListItem item, IPhantomInteractItemData itemData, bool isOn)
	{
		bool flag = itemData.ItemIndex == SelectIndex;
		if (isOn != flag)
		{
			item.SetSelected(flag);
		}
	}

	public void Refresh(List<IPhantomInteractItemData> itemDataList, bool showIndex, bool needAnim = true)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < TogItems.Count; i++)
		{
			IPhantomInteractItemData itemData = null;
			if (i < itemDataList.Count)
			{
				itemData = itemDataList[i];
			}
			TogItems[i].Refresh(itemData, showIndex, needAnim);
		}
	}

	public void SetSelectedItem(int index)
	{
		SelectIndex = index;
		foreach (PhantomInteractListItem togItem in TogItems)
		{
			togItem.SetSelected(index == togItem.ItemIndex);
		}
	}

	private static ILongPressParam LoadLongPressParam()
	{
		return new LongPressParam
		{
			BeforeLongPressThreshold = ConfigCommonParamById.GetIntConfig("PhantomInteractBeforeLongPressTime").GetValueOrDefault(),
			LongPressThreshold = ConfigCommonParamById.GetIntConfig("PhantomInteractLongPressTime").GetValueOrDefault(),
			InvalidMoveDistance = ConfigCommonParamById.GetIntConfig("PhantomInteractLongPressMoveDistance").GetValueOrDefault(),
			OffsetX = ConfigCommonParamById.GetFloatConfig("VisionScrollerOffsetX").GetValueOrDefault(),
			OffsetY = ConfigCommonParamById.GetFloatConfig("VisionScrollerOffsetY").GetValueOrDefault()
		};
	}
}
