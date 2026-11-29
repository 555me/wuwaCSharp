using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class RouletteGridBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CRefreshGrid_003Eb__9_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridBase rouletteGridBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rouletteGridBase.Init();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRefreshGrid_003Eb__9_0_003Ed>(ref val2, ref this);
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
				rouletteGridBase.RefreshGridState();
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
	private struct _003CLoadIconByItemId_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridBase _003C_003E4__this;

		public int itemId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridBase rouletteGridBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUITexture texture = rouletteGridBase.GetTexture(2);
					UniTask val = rouletteGridBase.SetItemIconAsync(texture, itemId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadIconByItemId_003Ed__16>(ref val2, ref this);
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
	private struct _003CLoadSpriteIcon_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridBase _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridBase rouletteGridBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIExtendToggleSpriteTransition icon = rouletteGridBase.GetUiExtendToggleSpriteTransition(5);
					UUISprite spriteLoad = rouletteGridBase.GetSprite(6);
					UniTaskCompletionSource customPromise = new UniTaskCompletionSource();
					rouletteGridBase.SetSpriteByPath(path, spriteLoad, setSize: true, null, (bool _) =>
					{
						icon.SetAllStateSprite(((UUISpriteBase)spriteLoad).GetSprite());
						customPromise.TrySetResult();
					});
					UniTask task = customPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadSpriteIcon_003Ed__14>(ref val, ref this);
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
	private struct _003CLoadTextureIcon_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RouletteGridBase _003C_003E4__this;

		public string path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RouletteGridBase rouletteGridBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUITexture texture = rouletteGridBase.GetTexture(2);
					UniTask val = rouletteGridBase.SetTextureAsync(path, texture);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTextureIcon_003Ed__15>(ref val2, ref this);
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

	public RouletteData? Data;

	protected UUIExtendToggle? Toggle;

	protected bool IsIconTexture;

	private ERedDotName? RedDotName;

	private Func<RouletteData, EToggleState, bool>? OnCanToggleClicked;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggleSpriteTransition)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		IsIconTexture = false;
		UUIExtendToggleSpriteTransition? uiExtendToggleSpriteTransition = GetUiExtendToggleSpriteTransition(5);
		UUITexture texture = GetTexture(2);
		((ULGUIBehaviour)uiExtendToggleSpriteTransition).RootUIComp.Get().SetUIActive(false);
		((UUIItem)texture).SetUIActive(false);
		Toggle = GetExtendToggle(0);
		Toggle.SetToggleState((EToggleState)0, false, false, false);
		Toggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		SetGridEquipped(bSelect: false);
		SetRedDotVisible(bVisible: false);
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
		Data = null;
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			((FScriptDelegate)toggle.CanExecuteChange).Unbind();
		}
		Toggle = null;
	}

	protected virtual UniTask Init()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	[MemberNotNullWhen(true, "Data")]
	public bool IsDataValid()
	{
		if (Data != null)
		{
			return Data.Id != 0;
		}
		return false;
	}

	public void RefreshGrid(RouletteData data)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		data.ShouldShowSkillChangeCircleIcon = data.GridType == ERouletteGridType.Explore && data.Id == 7013;
		Data = data;
		HideBeforeRefreshState();
		UiAsyncTask task = new UiAsyncTask("RouletteGridBase.RefreshGrid", [AsyncStateMachine(typeof(_003C_003CRefreshGrid_003Eb__9_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRefreshGrid_003Eb__9_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRefreshGrid_003Eb__9_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		RunAsyncTask(task);
	}

	public void BindRedDot(ERedDotName redDotName, int uId = 0)
	{
		UUIItem item = GetItem(11);
		if (item != null)
		{
			UnBindRedDot();
			RedDotName = redDotName;
			if (RedDotName.HasValue)
			{
				RedDotController.Instance.BindRedDot(RedDotName.Value, item, null, uId);
			}
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			UUIItem item = GetItem(11);
			RedDotController.Instance.UnBindGivenUi(RedDotName.Value, item);
			RedDotName = null;
		}
	}

	public void SetRedDotVisible(bool bVisible)
	{
		GetItem(11).SetUIActive(bVisible);
	}

	protected UUIItem GetIconItem(bool? isTexture = null)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (isTexture ?? IsIconTexture)
		{
			return (UUIItem)(object)GetTexture(2);
		}
		return ((ULGUIBehaviour)GetUiExtendToggleSpriteTransition(5)).RootUIComp.Get();
	}

	[AsyncStateMachine(typeof(_003CLoadSpriteIcon_003Ed__14))]
	protected UniTask LoadSpriteIcon(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadSpriteIcon_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadSpriteIcon_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTextureIcon_003Ed__15))]
	protected UniTask LoadTextureIcon(string path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTextureIcon_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTextureIcon_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadIconByItemId_003Ed__16))]
	protected UniTask LoadIconByItemId(int itemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadIconByItemId_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadIconByItemId_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideBeforeRefreshState()
	{
		SetSkillChangeCircleIconActive(isActive: false);
		GetItem(1).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((UUIItem)GetText(10)).SetUIActive(false);
		GetIconItem(true).SetUIActive(false);
		GetIconItem(false).SetUIActive(false);
	}

	private void RefreshGridState()
	{
		if (Data == null)
		{
			return;
		}
		EGridBehavior state = Data.State;
		if (state == EGridBehavior.NotShow)
		{
			SetActive(visibility: false);
			return;
		}
		GetItem(1).SetUIActive(state == EGridBehavior.CanAdd);
		GetItem(4).SetUIActive(state == EGridBehavior.Forbidden);
		bool showIndex = Data.ShowIndex;
		GetItem(8).SetUIActive(showIndex);
		if (showIndex)
		{
			string text = (Data.GridIndex + 1).ToString();
			GetText(9).SetText(text, true);
		}
		((UUIItem)GetText(10)).SetUIActive(Data.ShowNum);
		if (Data.ShowNum)
		{
			GetText(10).SetText(Data.DataNum.ToString(), true);
		}
		GetIconItem(!IsIconTexture).SetUIActive(false);
		GetIconItem(IsIconTexture).SetUIActive(state == EGridBehavior.Normal || state == EGridBehavior.Forbidden || state == EGridBehavior.Lock);
		SetSkillChangeCircleIconActive(Data.ShouldShowSkillChangeCircleIcon);
	}

	public void SetGridEquipped(bool bSelect)
	{
		GetItem(3).SetUIActive(bSelect);
	}

	public void BindOnCanToggleExecuteChange(Func<RouletteData, EToggleState, bool> onItemClicked)
	{
		OnCanToggleClicked = onItemClicked;
	}

	private bool CanToggleExecuteChange()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (OnCanToggleClicked != null && Data != null && Toggle != null)
		{
			return OnCanToggleClicked(Data, Toggle.GetToggleState());
		}
		return true;
	}

	private void SetRouletteGridSelectEvent(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			EventSystem.Instance.Emit(EEventName.OnRouletteItemSelect, Data);
		}
	}

	private void SetGridEmitEquipRing(EToggleState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		SetGridEquipped((int)state == 1);
	}

	public void AddToggleStateChangeEvent(Action<EToggleState> eventHandler)
	{
		Toggle.OnStateChange.Add(eventHandler);
	}

	public void RemoveToggleStateChangeEvent(Action<EToggleState> eventHandler)
	{
		Toggle.OnStateChange.Remove(eventHandler);
	}

	public void SetGridToggleChangeEvent()
	{
		AddToggleStateChangeEvent(SetRouletteGridSelectEvent);
		AddToggleStateChangeEvent(SetGridEmitEquipRing);
	}

	public void RemoveGridToggleChangeEvent()
	{
		RemoveToggleStateChangeEvent(SetRouletteGridSelectEvent);
		RemoveToggleStateChangeEvent(SetGridEmitEquipRing);
	}

	public void SetToggleSelfInteractive(bool bActive)
	{
		((UUISelectableComponent)Toggle).SetSelfInteractive(bActive);
	}

	public void SetGridToggleState(bool bSelect, bool bFireEvent = true)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bSelect ? 1 : 0);
		Toggle.SetToggleState(val, bFireEvent, false, false);
	}

	public void SetGridToggleNavigation(bool bSelect)
	{
		if (bSelect)
		{
			UiNavigationNewController.Instance.SetNavigationFocusForView(RootItem);
		}
	}

	public void SelectOnGrid(bool bSelect)
	{
		OnSelect(bSelect);
	}

	protected virtual void OnSelect(bool bSelect)
	{
	}

	protected void SetSkillChangeCircleIconActive(bool isActive)
	{
		GetItem(12).SetUIActive(isActive);
	}
}
