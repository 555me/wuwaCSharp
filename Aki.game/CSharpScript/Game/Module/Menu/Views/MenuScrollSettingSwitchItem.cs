using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.Views;

public class MenuScrollSettingSwitchItem : MenuScrollSettingBaseItem
{
	private class EComponents
	{
		public const int Title = 0;

		public const int TitleName = 1;

		public const int LeftBtn = 2;

		public const int RightBtn = 3;

		public const int DetailItem = 4;

		public const int DetailText = 5;

		public const int DetailSprite = 6;

		public const int RecommendIcon = 7;

		public const int DetailToggleTransition = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshDetailSprite_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MenuScrollSettingSwitchItem _003C_003E4__this;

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
			MenuScrollSettingSwitchItem menuScrollSettingSwitchItem = _003C_003E4__this;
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
				if (menuScrollSettingSwitchItem.Data != null)
				{
					(string, string) detailSpritePath = menuScrollSettingSwitchItem.Data.GetDetailSpritePath();
					string item = detailSpritePath.Item1;
					string item2 = detailSpritePath.Item2;
					UniTask val2 = menuScrollSettingSwitchItem.SetToggleSprite(item, item2, 8, 6);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshDetailSprite_003Ed__19>(ref val, ref this);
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

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(7, typeof(UUISprite)),
			(6, typeof(UUISprite)),
			(8, typeof(UUIExtendToggleSpriteTransition))
		};
	}

	protected override void OnStart()
	{
		((UUISelectableComponent)GetButton(3)).SetCanClickWhenDisable(true);
		((UUISelectableComponent)GetButton(2)).SetCanClickWhenDisable(true);
		AddOptionsEvent();
	}

	protected override void OnClear()
	{
		if (Data != null)
		{
			Data = null;
		}
		((FScriptDelegate)GetButton(2).OnClickCallBack).Unbind();
		((FScriptDelegate)GetButton(3).OnClickCallBack).Unbind();
	}

	public override void Update(MenuData data, bool bGameSettingsUpdate)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RefreshTitle();
		RefreshOptions();
		RefreshDetailText();
		RefreshDetailSpriteVisible();
		UniTaskExtensions.Forget(RefreshDetailSprite());
	}

	private void RefreshTitle()
	{
		GetText(0).ShowTextNew(Data.FunctionName ?? "");
	}

	private void RefreshOptions()
	{
		GetRootItem().SetUIActive(true);
		int index = GetIndex();
		SetOptionsText(index);
		RefreshInteractionGroup(index);
	}

	private void AddOptionsEvent()
	{
		GetButton(2).OnClickCallBack.Bind((Action)OnLeftClickCallback);
		GetButton(3).OnClickCallBack.Bind((Action)OnRightClickCallback);
	}

	public override void SetInteractionActive(bool val)
	{
		int index = GetIndex();
		RefreshInteractionGroup(index, val);
	}

	private void SetOptionsText(int index)
	{
		if (!Data.GetEnable())
		{
			string disableOverrideText = Data.GetDisableOverrideText();
			if (disableOverrideText != null)
			{
				GetText(1).ShowTextNew(disableOverrideText);
				return;
			}
		}
		string text = Data.OptionsNameList[index];
		if (NeedImageQualityCustomSpecial())
		{
			text = "MenuConfig_5_OptionsName_4";
		}
		GetText(1).ShowTextNew(text);
		((UUIItem)GetSprite(7)).SetUIActive(Data.IsRecommendIndex(index));
	}

	public void RefreshInteractionGroup(int index, bool active = true)
	{
		if (active)
		{
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(NeedImageQualityCustomSpecial() || index != Data.OptionsNameList.Count - 1);
			((UUISelectableComponent)GetButton(2)).SetSelfInteractive(NeedImageQualityCustomSpecial() || index != 0);
		}
		else
		{
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(false);
			((UUISelectableComponent)GetButton(2)).SetSelfInteractive(false);
		}
	}

	private void OnLeftClickCallback()
	{
		if (!GetItemClickLimit((UUISelectableComponent)(object)GetButton(2)))
		{
			ClickCallbackFromCheckIndex(-1);
		}
	}

	private void OnRightClickCallback()
	{
		if (!GetItemClickLimit((UUISelectableComponent)(object)GetButton(3)))
		{
			ClickCallbackFromCheckIndex(1);
		}
	}

	private void ClickCallbackFromCheckIndex(int index)
	{
		int index2 = (int)Math.Floor((float)GetIndex() + (float)index);
		if (NeedImageQualityCustomSpecial())
		{
			index2 = ((index <= 0) ? (Data.OptionsNameList.Count - 1) : 0);
		}
		FireSaveMenuChange(Data.OptionsValueList[index2]);
	}

	private bool NeedImageQualityCustomSpecial()
	{
		if (Data.FunctionId == EFunction.IMAGEQUALITY)
		{
			return MenuModel.Instance.IsImageQualityCustom;
		}
		return false;
	}

	protected int GetIndex()
	{
		int? num = MenuModel.Instance?.GetDataCacheOrCurValue(Data.FunctionId);
		IReadOnlyList<int> optionsValueList = Data.OptionsValueList;
		int num2 = (num.HasValue ? ListExtensions.IndexOf<int>(optionsValueList, num.Value) : (-1));
		if (num2 < 0)
		{
			int optionsDefault = Data.OptionsDefault;
			int num3 = ListExtensions.IndexOf<int>(optionsValueList, optionsDefault);
			if (num3 < 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("functionId", Data.FunctionId);
				buffer[1] = ("Default Value", optionsDefault);
				instance.Error((ELogModule)129, (ELogAuthor)65, "默认值不存在于可选值列表中，请策划策划策划检查配置", (ReadOnlySpan<(string, object)>)buffer);
			}
			num2 = num3;
		}
		return num2;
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
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		if (Data != null && Data.CanClickWhenDisable && !Data.GetEnable())
		{
			FColor color = (bVisible ? FColor.FromHex("FFF7B6FF") : FColor.FromHex("FFFFFFFF"));
			((UUIItem)GetSprite(6)).SetColor(color);
			GetUiExtendToggleSpriteTransition(8).TransitionState.UnDetermineUnHoverState.Color = color;
			GetUiExtendToggleSpriteTransition(8).TransitionState.UnDetermineHoverState.Color = color;
			GetUiExtendToggleSpriteTransition(8).TransitionState.UnDeterminePressedState.Color = color;
		}
	}

	private void RefreshDetailText()
	{
		if (Data != null && Data.HasDetailText())
		{
			UUIText text = GetText(5);
			string detailTextId = Data.GetDetailTextId();
			LguiUtil.Instance.SetLocalTextNew(text, detailTextId);
		}
	}

	private void RefreshDetailSpriteVisible()
	{
		if (Data != null)
		{
			UUISprite? sprite = GetSprite(6);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(Data.ShowHelpBtn());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshDetailSprite_003Ed__19))]
	public UniTask RefreshDetailSprite()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshDetailSprite_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshDetailSprite_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
