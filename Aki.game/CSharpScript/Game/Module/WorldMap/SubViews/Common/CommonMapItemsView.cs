using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common;

public class CommonMapItemsView : UiPanelBase
{
	private static class EComponent
	{
		public const int ZoomIn = 0;

		public const int ZoomOut = 1;

		public const int VerticalSlider = 2;

		public const int BtnMapChange = 3;

		public const int BtnSwitch = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateThenShow_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonMapItemsView _003C_003E4__this;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonMapItemsView commonMapItemsView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = commonMapItemsView.CreateThenShowByResourceIdAsync("UiItem_DynMapBtn", parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateThenShow_003Ed__18>(ref val2, ref this);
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

	private LongPressButton? ZoomInButton;

	private LongPressButton? ZoomOutButton;

	private Action? BtnMapChangeFunction;

	private Action? BtnSwitchFunction;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISliderComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnBtnMapChange));
		num++;
		span2[num] = (4, new Action(OnBtnSwitch));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitZoomButton();
		SetMapChangeButtonActive(active: false);
		SetSwitchButtonActive(active: false);
		SetScaleSliderActive(active: false);
	}

	private void InitZoomButton()
	{
		UUIButtonComponent button = GetButton(0);
		if (button != null)
		{
			ZoomInButton = new LongPressButton(button, (float _) =>
			{
				OnZoomIn();
			});
		}
		UUIButtonComponent button2 = GetButton(1);
		if (button2 != null)
		{
			ZoomOutButton = new LongPressButton(button2, (float _) =>
			{
				OnZoomOut();
			});
		}
	}

	private void OnZoomOut()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, -0.1f, EMapScaleSetType.ZoomButton);
	}

	private void OnZoomIn()
	{
		AudioSystem.Instance.PostEvent("play_ui_com_slider_tick");
		EventSystem.Instance.Emit(EEventName.WorldMapZoomBtnInput, 0.1f, EMapScaleSetType.ZoomButton);
	}

	public UUISliderComponent? GetScaleSlider()
	{
		return GetSlider(2);
	}

	public void SetMapChangeButtonActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	public void SetSwitchButtonActive(bool active)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
	}

	public void SetScaleSliderActive(bool active)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		UUISliderComponent? slider = GetSlider(2);
		if (slider != null)
		{
			UUIItem val = ((ULGUIBehaviour)slider).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(active);
			}
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(active);
			}
		}
		UUIButtonComponent? button2 = GetButton(1);
		if (button2 != null)
		{
			UUIItem val3 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(active);
			}
		}
	}

	public void SetBtnMapChangeFunction(Action callback)
	{
		BtnMapChangeFunction = callback;
	}

	public void SetBtnSwitchFunction(Action callback)
	{
		BtnSwitchFunction = callback;
	}

	private void OnBtnMapChange()
	{
		BtnMapChangeFunction?.Invoke();
	}

	private void OnBtnSwitch()
	{
		BtnSwitchFunction?.Invoke();
	}

	[AsyncStateMachine(typeof(_003CCreateThenShow_003Ed__18))]
	public UniTask CreateThenShow(UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateThenShow_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateThenShow_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroyImplement()
	{
		ZoomInButton?.OnDestroy();
		ZoomOutButton?.OnDestroy();
	}
}
