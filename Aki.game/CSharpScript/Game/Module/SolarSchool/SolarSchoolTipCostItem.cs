using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTipCostItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnTipCost = 0;

		public const int TexIcon = 1;

		public const int TxtValue = 2;

		public const int TexCoinIcon = 3;

		public const int TxtNum = 4;

		public const int PnlState = 5;

		public const int SldBar = 6;

		public const int SprFill = 7;

		public const int SprUp = 8;

		public const int PnlTips = 9;

		public const int TxtTips = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolTipCostItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolTipCostItem solarSchoolTipCostItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolTipCostItem.FatigueState = new SolarSchoolFatigueStateItem();
					UniTask val = solarSchoolTipCostItem.FatigueState.CreateThenShowByActorAsync(((UActorComponent)solarSchoolTipCostItem.GetItem(5)).GetOwner());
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

	private const int HelpGroupId = 699;

	private const string HealthyFillColor = "#ADD87C";

	private const string TiredFillColor = "#F7B163";

	private const string SickFillColor = "#FF8181";

	private const float FatigueCatchUpMs = 250f;

	private const float FatigueSnapDistance = 0.5f;

	private SolarSchoolFatigueStateItem? FatigueState;

	private bool HasFatiguePreview;

	private int FatiguePreview;

	private bool HasHeldFatigue;

	private int HeldFatigue;

	private bool HasDisplayFatigue;

	private float DisplayFatigue;

	private int TargetFatigue;

	private TimerHandle? FatigueTimer;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISliderComponent));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnTipCostClick));
		BtnBindInfo = list2;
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

	protected override void OnStart()
	{
		Refresh();
		EventSystem.Instance.Add<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Add<int, bool>(EEventName.SolarSchoolBehaviorSettled, OnBehaviorSettled);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<ESolarSchoolSecondAttr>(EEventName.SolarSchoolAttrChanged, OnAttrChanged);
		EventSystem.Instance.Remove<int, bool>(EEventName.SolarSchoolBehaviorSettled, OnBehaviorSettled);
		ClearFatigueTimer();
		HasFatiguePreview = false;
		HasHeldFatigue = false;
		HasDisplayFatigue = false;
		FatigueState = null;
	}

	public void Refresh()
	{
		RefreshFatigue();
		RefreshAttr(ESolarSchoolSecondAttr.Money, 3, 4);
	}

	public void SetFatiguePreview(int fatigue)
	{
		if (!HasFatiguePreview || FatiguePreview != fatigue)
		{
			HasFatiguePreview = true;
			FatiguePreview = fatigue;
			RefreshFatigue();
		}
	}

	public void ClearFatiguePreview()
	{
		if (HasFatiguePreview)
		{
			HasFatiguePreview = false;
			RefreshFatigue();
		}
	}

	public void HoldFatigueUntilSettled(int fatigue)
	{
		HasHeldFatigue = true;
		HeldFatigue = fatigue;
		RefreshFatigue();
	}

	private void RefreshFatigue()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(HasFatiguePreview);
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.PlayerData != null)
		{
			ref int targetFatigue = ref TargetFatigue;
			int num;
			if (HasFatiguePreview)
			{
				num = FatiguePreview;
			}
			else
			{
				num = (HasHeldFatigue ? HeldFatigue : instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Fatigue));
			}
			targetFatigue = num;
			if (!HasDisplayFatigue)
			{
				HasDisplayFatigue = true;
				DisplayFatigue = TargetFatigue;
				ApplyFatigue(DisplayFatigue);
			}
			else if (FatigueTimer == null && Math.Abs((float)TargetFatigue - DisplayFatigue) >= 0.5f)
			{
				FatigueTimer = TimerSystem.Instance.Forever((TTimerAction)TickFatigue, 20f, 1f, (Stat)null, (string)null, true);
			}
		}
	}

	private void TickFatigue(float deltaMs)
	{
		float num = 1f - MathF.Pow(0.1f, deltaMs / 250f);
		DisplayFatigue += ((float)TargetFatigue - DisplayFatigue) * num;
		if (Math.Abs((float)TargetFatigue - DisplayFatigue) < 0.5f)
		{
			DisplayFatigue = TargetFatigue;
			ClearFatigueTimer();
		}
		ApplyFatigue(DisplayFatigue);
	}

	private void ClearFatigueTimer()
	{
		if (FatigueTimer != null)
		{
			FatigueTimer.Remove();
			FatigueTimer = null;
		}
	}

	private void ApplyFatigue(float displayFatigue)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int num = (int)MathF.Round(displayFatigue);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"{num}%", true);
		}
		Nullable attrConfig = instance.GetAttrConfig(ESolarSchoolSecondAttr.Fatigue);
		if (attrConfig.HasValue)
		{
			SolarSchoolAttr value = attrConfig.Value;
			int minValue = value.MinValue;
			value = attrConfig.Value;
			int maxValue = value.MaxValue;
			float value2 = ((maxValue > minValue) ? ((displayFatigue - (float)minValue) / (float)(maxValue - minValue)) : 0f);
			UUISliderComponent? slider = GetSlider(6);
			if (slider != null)
			{
				slider.SetValue(Math.Clamp(value2, 0f, 1f), true);
			}
		}
		int paramInt = SolarSchoolConfig.Instance.GetParamInt(instance.ActivityId, "TiredThreshold");
		int paramInt2 = SolarSchoolConfig.Instance.GetParamInt(instance.ActivityId, "SickThreshold");
		ESolarSchoolFatigueStage stage = SolarSchoolUtils.CalcFatigueStage(num, paramInt, paramInt2);
		FatigueState?.SetStage(stage);
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(FColor.FromHex(GetFillColorHex(stage)));
		}
	}

	private string GetFillColorHex(ESolarSchoolFatigueStage stage)
	{
		return stage switch
		{
			ESolarSchoolFatigueStage.Healthy => "#ADD87C", 
			ESolarSchoolFatigueStage.Tired => "#F7B163", 
			_ => "#FF8181", 
		};
	}

	private void RefreshAttr(ESolarSchoolSecondAttr attr, int iconComponent, int textComponent)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.PlayerData != null)
		{
			UUIText? text = GetText(textComponent);
			if (text != null)
			{
				text.SetText(instance.PlayerData.GetAttr(attr).ToString(), true);
			}
		}
		Nullable attrConfig = instance.GetAttrConfig(attr);
		if (attrConfig.HasValue)
		{
			SolarSchoolAttr value = attrConfig.Value;
			SetTextureByPath(value.IconSmall, GetTexture(iconComponent));
		}
	}

	private void OnAttrChanged(ESolarSchoolSecondAttr attr)
	{
		if (attr == ESolarSchoolSecondAttr.Fatigue || attr == ESolarSchoolSecondAttr.Money)
		{
			Refresh();
		}
	}

	private void OnBehaviorSettled(int behaviorId, bool success)
	{
		if (HasHeldFatigue)
		{
			HasHeldFatigue = false;
			RefreshFatigue();
		}
	}

	private void OnBtnTipCostClick()
	{
		HelpController.Instance.OpenHelpById(699);
	}
}
