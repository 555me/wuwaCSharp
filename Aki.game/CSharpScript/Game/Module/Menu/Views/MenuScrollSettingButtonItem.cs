using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuScrollSettingButtonItem : MenuScrollSettingBaseItem
{
	private class EComponents
	{
		public const int Title = 0;

		public const int Button = 1;

		public const int Name = 2;

		public const int DetailItem = 3;

		public const int DetailText = 4;

		public const int DetailSprite = 5;

		public const int DetailToggleTransition = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDetailSprite_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingButtonItem _003C_003E4__this;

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
			MenuScrollSettingButtonItem menuScrollSettingButtonItem = _003C_003E4__this;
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
				if (menuScrollSettingButtonItem.Data != null)
				{
					(string, string) detailSpritePath = menuScrollSettingButtonItem.Data.GetDetailSpritePath();
					string item = detailSpritePath.Item1;
					string item2 = detailSpritePath.Item2;
					UniTask val2 = menuScrollSettingButtonItem.SetToggleSprite(item, item2, 6, 5);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDetailSprite_003Ed__13>(ref val, ref this);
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

	private readonly string ButtonResolutionFormatStr = "{0}x{1}";

	private readonly string AccountSettingPrefix = "Account,";

	private ButtonItem? ButtonItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIExtendToggleSpriteTransition))
		};
	}

	protected override void OnStart()
	{
		ButtonItem = new ButtonItem(GetItem(1));
		((UUISelectableComponent)ButtonItem.GetBtn()).SetCanClickWhenDisable(true);
		ButtonItem.SetFunction(OnButtonClickCallback);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data = null;
		}
	}

	private void OnButtonClickCallback(int _)
	{
		if (GetItemClickLimit((UUISelectableComponent)(object)ButtonItem.GetBtn()))
		{
			return;
		}
		EUiViewName eUiViewName = (EUiViewName)Data.ButtonViewName;
		if (eUiViewName.ToString().Contains(AccountSettingPrefix))
		{
			if (int.TryParse(eUiViewName.ToString().Substring(AccountSettingPrefix.Length), out var result))
			{
				ChannelController.Instance.ProcessAccountSetting((EChannelAccountSetting)result);
			}
			return;
		}
		if (MenuController.Instance.OpenViewFuncMap.TryGetValue(eUiViewName, out Action value))
		{
			value();
			return;
		}
		UiManager.Instance.OpenView(eUiViewName, new object[2]
		{
			Data,
			(Action<int, float>)((int functionId, float index) =>
			{
				ChangeButton(functionId, (int)index);
			})
		});
	}

	public override void Update(MenuData data, bool bGameSettingsUpdate)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RefreshTitle();
		RefreshButton();
		RefreshDetailText();
		RefreshDetailSpriteVisible();
		UniTaskExtensions.Forget(RefreshDetailSprite());
		SetInteractionActive(data.GetEnable());
		Data.OnRefresh();
		RefreshRedDot();
	}

	protected void RefreshTitle()
	{
		if (Data.CustomTitleArgs != null && Data.CustomTitleArgs.Length != 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.FunctionName, Data.CustomTitleArgs);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), Data.FunctionName);
		}
	}

	private void RefreshButton()
	{
		GetRootItem().SetUIActive(true);
		if (!Data.GetEnable())
		{
			string disableOverrideText = Data.GetDisableOverrideText();
			if (disableOverrideText != null)
			{
				GetText(2).ShowTextNew(disableOverrideText);
				return;
			}
		}
		int targetConfig = MenuController.Instance.GetTargetConfig(Data.FunctionId);
		if (Data.FunctionId == EFunction.RESOLUTION)
		{
			SetButtonTextForResolution(targetConfig);
		}
		else
		{
			SetButtonText((Data.OptionsNameList.Count > targetConfig) ? Data.OptionsNameList[targetConfig] : null, targetConfig);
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

	[AsyncStateMachine(typeof(_003CRefreshDetailSprite_003Ed__13))]
	public UniTask RefreshDetailSprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDetailSprite_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDetailSprite_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ChangeButton(int functionId, int index)
	{
		if (Data != null && functionId == (int)Data.FunctionId)
		{
			switch (functionId)
			{
			case 6:
				SetButtonTextForResolution(index, fire: true);
				break;
			case 7:
				FireSaveMenuChange(index);
				break;
			default:
				SetButtonText(Data.OptionsNameList[index], index, fire: true);
				break;
			}
		}
	}

	private void SetButtonTextForResolution(int index, bool fire = false)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		if (MenuController.Instance.GetTargetConfig(EFunction.DISPLAYMODE) == 0)
		{
			FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
			text = string.Format(ButtonResolutionFormatStr, viewportSize.X, viewportSize.Y);
		}
		else
		{
			FIntPoint resolutionByList = GameSettingsDeviceRender.Instance.GetResolutionByList(index);
			text = string.Format(ButtonResolutionFormatStr, resolutionByList.X, resolutionByList.Y);
		}
		GetText(2).SetText(text, true);
		if (fire)
		{
			FireSaveMenuChange(index);
		}
	}

	public void SetButtonText(string? value, int index, bool fire = false)
	{
		string buttonTextId = Data.ButtonTextId;
		UUIText text = GetText(2);
		if (!string.IsNullOrEmpty(buttonTextId))
		{
			text.ShowTextNew(buttonTextId);
		}
		else
		{
			text.ShowTextNew(value ?? "");
		}
		if (fire)
		{
			FireSaveMenuChange(index);
		}
	}

	public override void SetInteractionActive(bool val)
	{
		ButtonItem.SetEnableClick(val && Data.GetButtonEnable());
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

	private void RefreshRedDot()
	{
		ButtonItem?.SetRedDotVisible(Data.EnableRedDot);
	}
}
