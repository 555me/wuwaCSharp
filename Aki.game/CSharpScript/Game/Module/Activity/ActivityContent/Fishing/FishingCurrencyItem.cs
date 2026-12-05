using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingCurrencyItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Texture = 0;

		public const int CountText = 1;

		public const int Button = 2;

		public const int TextureButton = 3;

		public const int TextureTransition = 4;

		public const int SliderItem = 5;

		public const int SliderSprite = 6;

		public const int SpriteIcon = 7;

		public const int MaxItem = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FishingCurrencyItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FishingCurrencyItem fishingCurrencyItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					fishingCurrencyItem.LowPowerTips = new UiPanelBase();
					UniTask val = fishingCurrencyItem.LowPowerTips.CreateThenShowByResourceIdAsync("PnlNavigationMainCostTip", fishingCurrencyItem.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private UiPanelBase? LowPowerTips;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUITextureTransitionComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add(EEventName.FishingShipDataRefresh, (Action)FishingShipDataRefresh);
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUISprite sprite = GetSprite(7);
		((UUIItem)sprite).SetUIActive(true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_FightHp");
		SetSpriteByPath(resourcePath, sprite, setSize: false);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.FishingShipDataRefresh, (Action)FishingShipDataRefresh);
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		shipData.RemoveAttributeListener((EAttributeType)3, FishingShipAttributeRefresh);
		shipData.RemoveAttributeListener((EAttributeType)2, FishingShipAttributeRefresh);
	}

	protected override void OnBeforeShow()
	{
		RefreshItem();
	}

	public void RefreshItem()
	{
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		float currentHp = shipData.GetCurrentHp();
		float maxHp = shipData.GetMaxHp();
		GetText(1).SetText(currentHp + "/" + maxHp, true);
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("FishingLowFixTips").GetValueOrDefault();
		LowPowerTips?.SetUiActive(currentHp < (float)valueOrDefault);
	}

	private void OnClickButton()
	{
		HelpController.Instance.OpenHelpById(186);
	}

	private void FishingShipAttributeRefresh(EAttributeType attrId, float oldValue, float newValue)
	{
		RefreshItem();
	}

	private void FishingShipDataRefresh()
	{
		RefreshItem();
		FishingShipData shipData = FishingModel.Instance.GetShipData();
		shipData.AddAttributeListener((EAttributeType)3, FishingShipAttributeRefresh);
		shipData.AddAttributeListener((EAttributeType)2, FishingShipAttributeRefresh);
	}
}
