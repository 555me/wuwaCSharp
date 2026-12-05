using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.TabView.VisionSubView;

public abstract class RoleVisionCommonItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleVisionCommonItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleVisionCommonItem roleVisionCommonItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roleVisionCommonItem.CreateByActorAsync(((UActorComponent)roleVisionCommonItem.SourceItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__10>(ref val2, ref this);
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
				roleVisionCommonItem.SetUiActive(visibility: true);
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

	protected bool AnimationState;

	protected EPhantomItemIndex? CurrentIndex;

	protected PhantomDataBase? CurrentData;

	protected RoleDataBase? RoleData;

	protected int ShowType;

	private readonly UUIItem? SourceItem;

	protected bool NeedRedDot;

	protected bool NeedShowOccupyDetail;

	protected ERoleViewSource Source;

	protected Action<EToggleState> OnClickVision => (EToggleState toggleState) =>
	{
	};

	public RoleVisionCommonItem(UUIItem uiItem, EPhantomItemIndex index, RoleDataBase? roleData, bool needRedDot = false, bool needShowOccupyDetail = false, ERoleViewSource source = ERoleViewSource.Normal)
	{
		CurrentIndex = index;
		SourceItem = uiItem;
		RoleData = roleData;
		NeedRedDot = needRedDot;
		NeedShowOccupyDetail = needShowOccupyDetail;
		Source = source;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__10))]
	public UniTask Init()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnDragItemDragBegin(int _)
	{
		OnDragBegin();
	}

	public void OnDragItemDragEnd(int _)
	{
		OnDragEnd();
	}

	protected virtual void OnDragBegin()
	{
	}

	protected virtual void OnDragEnd()
	{
	}

	public void SetShowType(int type)
	{
		ShowType = type;
	}

	public void ResetPosition()
	{
		OnResetPosition();
	}

	protected virtual void OnResetPosition()
	{
	}

	public void SetAnimationState(bool state)
	{
		AnimationState = state;
		OnChangeAnimationState();
	}

	protected virtual void OnChangeAnimationState()
	{
	}

	public int GetCurrentIndex()
	{
		return (int)CurrentIndex.Value;
	}

	public PhantomDataBase? GetCurrentData()
	{
		return CurrentData;
	}

	public virtual void SetAniLightState(bool state)
	{
	}

	public void UpdateItem(PhantomDataBase? data, RoleDataBase? roleData)
	{
		CurrentData = data;
		RoleData = roleData ?? RoleData;
		RefreshPlusItem(data);
		RefreshIcon(data);
		RefreshQuality(data);
		OnUpdateItem(data);
	}

	private void RefreshIcon(PhantomDataBase? data)
	{
		((UUIItem)GetVisionTextureComponent()).SetUIActive(data != null);
		if (data != null)
		{
			ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data.GetConfigId(useSkin: true));
			SetTextureByPath(itemConfigData.IconMiddle, GetVisionTextureComponent(), EUiViewName.VisionEquipmentView);
		}
	}

	private void RefreshQuality(PhantomDataBase? data)
	{
		((UUIItem)GetVisionQualitySprite()).SetUIActive(data != null);
	}

	public void PlaySequence(string sequence)
	{
		OnPlaySequence(sequence);
	}

	protected virtual void OnPlaySequence(string sequence)
	{
	}

	private void RefreshPlusItem(PhantomDataBase? data)
	{
	}

	public void SetSelected()
	{
		OnSelected();
	}

	protected virtual void OnSelected()
	{
	}

	public void SetUnSelected()
	{
		OnUnSelected();
	}

	protected virtual void OnUnSelected()
	{
	}

	protected virtual void OnUpdateItem(PhantomDataBase? data)
	{
	}

	public void OnUnOverlay(int _)
	{
		OnItemUnOverlay();
	}

	protected virtual void OnItemUnOverlay()
	{
	}

	public void OnOverlay(int _)
	{
		OnItemOverlay();
	}

	public void OnScrollToScrollView(int _)
	{
		OnScrollToScrollViewEvent();
	}

	protected virtual void OnScrollToScrollViewEvent()
	{
	}

	public void OnRemoveFromScrollView(int _)
	{
		OnRemoveFromScrollViewEvent();
	}

	protected virtual void OnRemoveFromScrollViewEvent()
	{
	}

	protected virtual void OnItemOverlay()
	{
	}

	protected override void OnBeforeDestroy()
	{
		OnBeforeClearComponent();
	}

	public void SetToggleState(EToggleState state, bool fireEvent = false, bool ignoreAniState = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (GetSelectToggle().ToggleState != state)
		{
			GetSelectToggle().SetToggleStateForce(state, fireEvent, ignoreAniState, false);
		}
	}

	protected virtual void OnBeforeClearComponent()
	{
	}

	protected abstract UUITexture? GetVisionTextureComponent();

	protected abstract UUISprite? GetVisionQualitySprite();

	protected abstract UUIItem? GetVisionCostItem();

	protected abstract UUIText? GetVisionCostText();

	public abstract UUIDraggableComponent? GetDragComponent();

	protected abstract UUIExtendToggle? GetSelectToggle();

	protected abstract UUIItem? GetPlusItem();
}
