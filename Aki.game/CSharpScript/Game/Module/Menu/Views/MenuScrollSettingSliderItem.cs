using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuScrollSettingSliderItem : MenuScrollSettingBaseItem
{
	private class EComponents
	{
		public const int Title = 0;

		public const int Slider = 1;

		public const int SliderText = 2;

		public const int DetailItem = 3;

		public const int DetailText = 4;

		public const int DetailSprite = 5;

		public const int DetailToggleTransition = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDetailSprite_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingSliderItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MenuScrollSettingSliderItem menuScrollSettingSliderItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0092;
				}
				if (menuScrollSettingSliderItem.Data != null)
				{
					(string, string) detailSpritePath = menuScrollSettingSliderItem.Data.GetDetailSpritePath();
					string item = detailSpritePath.Item1;
					string item2 = detailSpritePath.Item2;
					UniTask val2 = menuScrollSettingSliderItem.SetToggleSprite(item, item2, 6, 5);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDetailSprite_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0092;
				}
				goto end_IL_000e;
				IL_0092:
				val.GetResult();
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

	private float DisableValue;

	private bool IsSavingSliderValue;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISliderComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIExtendToggleSpriteTransition))
		};
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetSlider(1)).SetCanClickWhenDisable(true);
		AddSliderEvent();
	}

	protected override void OnClear()
	{
		FLGUISliderDynamicDelegate onValueChangeCb = GetSlider(1).OnValueChangeCb;
		if (onValueChangeCb != null)
		{
			((FScriptDelegate)onValueChangeCb).Unbind();
		}
		FLGUISliderEndDragDelegate onEndDragCb = GetSlider(1).OnEndDragCb;
		if (onEndDragCb != null)
		{
			((FScriptDelegate)onEndDragCb).Unbind();
		}
		if (Data != null)
		{
			Data = null;
		}
	}

	public override void Update(MenuData data, bool bGameSettingsUpdate)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RefreshTitle();
		if (!bGameSettingsUpdate || !IsSavingSliderValue)
		{
			RefreshSlider();
		}
		RefreshDetailText();
		RefreshDetailSpriteVisible();
		UniTaskExtensions.Forget(RefreshDetailSprite());
	}

	private void RefreshTitle()
	{
		GetText(0).ShowTextNew(Data.FunctionName ?? "");
	}

	private void RefreshSlider()
	{
		float[] sliderRange = Data.SliderRange;
		float num = sliderRange[0];
		float num2 = sliderRange[1];
		float? num3 = MenuModel.Instance?.GetDataCacheOrCurValueFloat(Data.FunctionId);
		float floatPointFloor = MathUtils.Instance.GetFloatPointFloor(num3.GetValueOrDefault(), Data.SliderDigits);
		UUISliderComponent? slider = GetSlider(1);
		UUIItem rootComponent = ((ULGUIBehaviour)slider).GetRootComponent();
		if (rootComponent != null)
		{
			rootComponent.SetUIActive(true);
		}
		slider.SetMaxValue(num2, true, false);
		slider.SetMinValue(num, true, false);
		SetSlider(MathUtils.Instance.Clamp(floatPointFloor, num, num2), fire: false);
	}

	private void AddSliderEvent()
	{
		UUISliderComponent? slider = GetSlider(1);
		if (slider != null)
		{
			slider.OnValueChangeCb.Bind((Action<float>)OnSliderChangeCallback);
		}
		UUISliderComponent? slider2 = GetSlider(1);
		if (slider2 != null)
		{
			slider2.OnEndDragCb.Bind((Action)OnSliderEndDragCallback);
		}
	}

	private void OnSliderChangeCallback(float position)
	{
		OnSliderChangeCallback(position, true);
	}

	private void OnSliderChangeCallback(float position, bool fire = true)
	{
		if (GetItemClickLimit((UUISelectableComponent)(object)GetSlider(1)))
		{
			SetSlider(DisableValue, fire);
		}
		else
		{
			SetSliderText(position, fire);
		}
	}

	private void OnSliderEndDragCallback()
	{
		if (!GetItemClickLimit((UUISelectableComponent)(object)GetSlider(1)))
		{
			OnSliderEnd();
		}
	}

	private void SetSlider(float position, bool fire = true)
	{
		GetSlider(1).SetValue(position, fire);
		SetSliderText(position, fire);
	}

	private void SetSliderText(float position, bool fire = true)
	{
		float sliderDisplayValue = FunctionItemViewTool.GetSliderDisplayValue(Data, position);
		GetText(2).SetText(sliderDisplayValue.ToString(), true);
		if (fire)
		{
			IsSavingSliderValue = true;
			FireSaveMenuChange(sliderDisplayValue);
			IsSavingSliderValue = false;
		}
	}

	private void OnSliderEnd()
	{
		MenuModel.Instance.IsEdited = true;
		PlaySequenceByName("Flashing".ToString());
	}

	public override void SetInteractionActive(bool val)
	{
		((UUISelectableComponent)GetSlider(1)).SetSelfInteractive(val);
		if (!val)
		{
			DisableValue = GetSlider(1).GetValue();
		}
	}

	protected override void OnSetDetailVisible(bool bVisible)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		if (Data != null && Data.CanClickWhenDisable && !Data.GetEnable())
		{
			FColor color = (bVisible ? FColor.FromHex("FFF7B6FF") : FColor.FromHex("FFFFFFFF"));
			((UUIItem)GetSprite(5)).SetColor(color);
			GetUiExtendToggleSpriteTransition(6).TransitionState.UnDetermineUnHoverState.Color = color;
			GetUiExtendToggleSpriteTransition(6).TransitionState.UnDetermineHoverState.Color = color;
			GetUiExtendToggleSpriteTransition(6).TransitionState.UnDeterminePressedState.Color = color;
		}
	}

	private void RefreshDetailText()
	{
		if (Data != null && Data.HasDetailText())
		{
			UUIText text = GetText(4);
			string detailTextId = Data.GetDetailTextId();
			LguiUtil.Instance.SetLocalTextNew(text, detailTextId);
		}
	}

	private void RefreshDetailSpriteVisible()
	{
		if (Data != null)
		{
			UUISprite? sprite = GetSprite(5);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(Data.ShowHelpBtn());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDetailSprite_003Ed__20))]
	public UniTask RefreshDetailSprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDetailSprite_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDetailSprite_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
