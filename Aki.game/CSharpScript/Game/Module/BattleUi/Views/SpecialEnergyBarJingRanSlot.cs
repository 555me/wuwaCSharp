using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarJingRanSlot : SpecialEnergyBarSlot
{
	private class SpecialEnergyBarJingRanSlotItem : SpecialEnergyBarSlotItem
	{
		private enum ESlotItemChildType
		{
			BgSprite = 0,
			BarSprite = 1,
			PointBgSprite = 7,
			PointFgSprite = 8,
			FullEffect = 3,
			FullBgEffect = 4,
			ConsumeEffect = 9,
			TextEffect = 10
		}

		private float InitConsumeEffectOffsetX;

		private bool IsConsumeEffectActive;

		private bool? IsFullEffectEnable;

		protected override void OnStart()
		{
			base.OnStart();
			((UUIItem)GetUiNiagara(9)).SetUIActive(false);
			((UUIItem)GetUiNiagara(3)).SetUIActive(true);
			((UUIItem)GetUiNiagara(4)).SetUIActive(true);
			((UUIItem)GetUiNiagara(10)).SetUIActive(true);
			InitConsumeEffectOffsetX = ((UUIItem)GetUiNiagara(9)).GetAnchorOffsetX();
		}

		protected override void OnRegisterComponent()
		{
			base.OnRegisterComponent();
			ComponentRegisterInfos.Add((9, typeof(UUINiagara)));
			ComponentRegisterInfos.Add((10, typeof(UUINiagara)));
		}

		public void UpdateConsumePercent(float percent)
		{
			GetUiNiagara(9).SetNiagaraVarFloat("Dissolve", percent);
		}

		public void UpdateTextEffectPercent(float percent)
		{
			GetUiNiagara(10).SetNiagaraVarFloat("Dissolve", percent);
		}

		public void SetConsumeEffectActive(bool active)
		{
			if (IsConsumeEffectActive != active)
			{
				((UUIItem)GetUiNiagara(9)).SetUIActive(active);
				SetConsumeEffectAlpha(active ? 1 : 0);
				IsConsumeEffectActive = active;
			}
		}

		public void SetConsumeEffectOffsetX(float percent)
		{
			float num = percent;
			if (num < 0f)
			{
				num = 0f;
			}
			if (num > 1f)
			{
				num = 1f;
			}
			UUINiagara? uiNiagara = GetUiNiagara(9);
			float width = GetRootItem().Width;
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetAnchorOffsetX(InitConsumeEffectOffsetX + width * num);
			}
		}

		public void EnableFullEffect(bool enable)
		{
			if (IsFullEffectEnable != enable)
			{
				IsFullEffectEnable = enable;
				((UUIItem)GetUiNiagara(3)).SetUIActive(enable);
				((UUIItem)GetUiNiagara(4)).SetUIActive(enable);
				((UUIItem)GetUiNiagara(10)).SetUIActive(enable);
				SetFullEffectAlpha(enable ? 1 : 0);
				((UUIItem)GetSprite(0)).SetUIActive(!enable);
				((UUIItem)GetSprite(7)).SetUIActive(true);
				((UUIItem)GetSprite(8)).SetUIActive(!enable);
				((UUIItem)GetSprite(1)).SetUIActive(!enable);
				State = 3;
			}
		}

		public void SetFullEffectAlpha(float alpha)
		{
			((UUIItem)GetUiNiagara(3)).SetAlpha(alpha);
			((UUIItem)GetUiNiagara(4)).SetAlpha(alpha);
			((UUIItem)GetUiNiagara(10)).SetAlpha(alpha);
		}

		public void SetConsumeEffectAlpha(float alpha)
		{
			((UUIItem)GetUiNiagara(9)).SetAlpha(alpha);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem slotItem;

		public SpecialEnergyBarJingRanSlot _003C_003E4__this;

		private SpecialEnergyBarJingRanSlotItem _003Citem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarJingRanSlot specialEnergyBarJingRanSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarJingRanSlotItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__17>(ref val2, ref this);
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
				specialEnergyBarJingRanSlot.SlotItemList.Add(_003Citem_003E5__2);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Citem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Citem_003E5__2 = null;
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

	private bool IsKeyEnable;

	private float CurrentPercent;

	private float BarPercent;

	private float FadeOutTime;

	private float ConsumeTime;

	private float RemainingFadeOutTime;

	private float RemainingConsumeTime;

	private static readonly float BaseBgEffectLength = 0.4f;

	private bool IsConsumeEffectActive;

	private float WaitingTime;

	private bool IsInStrengthState;

	private bool IsWaitingStateChange;

	private static readonly float DEFAULT_FADE_OUT_TIME = 1.2f;

	private static readonly float DEFAULT_CONSUME_TIME = 0.5f;

	public void MarkStateChange()
	{
		IsWaitingStateChange = false;
	}

	public void SetStrengthState(bool isStrength)
	{
		if (IsInStrengthState != isStrength)
		{
			IsInStrengthState = isStrength;
			IsWaitingStateChange = false;
			SetUseEffectMode(IsInStrengthState ? EUseEffectMode.EnergyDecreaseSegment : EUseEffectMode.Default);
		}
	}

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__17))]
	protected override UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		OverrideColor = true;
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SetItemStyle(i, Config.EffectColor, Config.PointColor);
		}
		base.OnStart();
	}

	private void SetItemStyle(int index, string barColor, string pointColor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		SlotItemList[index].SetBarColor(FColor.FromHex(barColor));
		SlotItemList[index].SetPointColor(FColor.FromHex(pointColor));
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		CurrentPercent = GetTargetAttributePercent();
		CurrentPercent = GetTargetAttributePercent();
		FadeOutTime = Config?.ExtraFloatParams[0] ?? DEFAULT_FADE_OUT_TIME;
		ConsumeTime = Config?.ExtraFloatParams[1] ?? DEFAULT_CONSUME_TIME;
	}

	protected override void OnAttributeChanged()
	{
		CurrentPercent = GetTargetAttributePercent();
		OnBarPercentChanged();
	}

	protected override void OnMaxAttributeChanged()
	{
		CurrentPercent = GetTargetAttributePercent();
		OnBarPercentChanged();
	}

	private float CalcConsumeEnergyLength(int slotIndex)
	{
		float currentPercent = CurrentPercent;
		float num = (float)slotIndex / (float)SlotNum;
		float num2 = (float)(slotIndex + 1) / (float)SlotNum;
		if (BarPercent < num2)
		{
			num2 = BarPercent;
		}
		if (currentPercent > num)
		{
			num = currentPercent;
		}
		return (num2 - num) * (float)SlotNum;
	}

	private void SetAllItemAlpha(float alpha)
	{
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarJingRanSlotItem obj = SlotItemList[i] as SpecialEnergyBarJingRanSlotItem;
			obj?.SetFullEffectAlpha(alpha);
			obj?.SetConsumeEffectAlpha(alpha);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (IsPlayingConsumeAnim())
		{
			float delta2 = delta / (float)TimeUtil.Instance.InverseMillisecond;
			UpdateConsume(delta2);
			UpdateFadeOut(delta2);
			UpdateWaitingTime(delta2);
			if (!IsPlayingConsumeAnim())
			{
				RefreshBarPercent();
			}
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		if (IsPlayingConsumeAnim() && IsInStrengthState)
		{
			return;
		}
		float currentPercent = CurrentPercent;
		float barPercent = BarPercent;
		bool isInStrengthState = IsInStrengthState;
		if (barPercent <= currentPercent)
		{
			SetConsumeEffectActive(active: false);
			SetAllItemAlpha(1f);
		}
		else if (isInStrengthState)
		{
			SetConsumeEffectActive(active: true);
			RemainingFadeOutTime = FadeOutTime;
			RemainingConsumeTime = ConsumeTime;
			WaitingTime = 0f;
			IsWaitingStateChange = true;
		}
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarJingRanSlotItem specialEnergyBarJingRanSlotItem = SlotItemList[i] as SpecialEnergyBarJingRanSlotItem;
			float num = currentPercent * (float)SlotNum - (float)i;
			specialEnergyBarJingRanSlotItem.EnableFullEffect(keyEnable || IsPlayingConsumeAnim());
			if (keyEnable || IsPlayingConsumeAnim())
			{
				specialEnergyBarJingRanSlotItem.UpdatePercentWithFullEffect(num, num * BaseBgEffectLength, isStart);
				specialEnergyBarJingRanSlotItem.UpdateTextEffectPercent(num);
			}
			else
			{
				specialEnergyBarJingRanSlotItem.UpdatePercentWithFullEffectEnable(num, fullEffectEnable: false);
			}
			specialEnergyBarJingRanSlotItem.SetConsumeEffectOffsetX(num);
			float percent = CalcConsumeEnergyLength(i);
			specialEnergyBarJingRanSlotItem.UpdateConsumePercent(percent);
			if (isInStrengthState)
			{
				specialEnergyBarJingRanSlotItem.UpdateUseEffectByMode(num, isStart);
			}
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
		BarPercent = currentPercent;
	}

	private void UpdateConsume(float delta)
	{
		if (!(RemainingConsumeTime <= 0f))
		{
			RemainingConsumeTime -= delta;
			float consumeEffectAlpha = MathUtils.Instance.Clamp(RemainingConsumeTime / ConsumeTime, 0f, 1f);
			for (int i = 0; i < SlotItemList.Count; i++)
			{
				(SlotItemList[i] as SpecialEnergyBarJingRanSlotItem).SetConsumeEffectAlpha(consumeEffectAlpha);
			}
		}
	}

	private void UpdateFadeOut(float delta)
	{
		if (!(RemainingFadeOutTime <= 0f))
		{
			RemainingFadeOutTime -= delta;
			float fullEffectAlpha = MathUtils.Instance.Clamp(RemainingFadeOutTime / FadeOutTime, 0f, 1f);
			for (int i = 0; i < SlotItemList.Count; i++)
			{
				(SlotItemList[i] as SpecialEnergyBarJingRanSlotItem).SetFullEffectAlpha(fullEffectAlpha);
			}
		}
	}

	private void UpdateWaitingTime(float delta)
	{
		if (IsWaitingStateChange)
		{
			WaitingTime += delta;
			if ((double)WaitingTime >= (double)FadeOutTime + 0.15)
			{
				IsWaitingStateChange = false;
			}
		}
	}

	protected override bool GetKeyEnable()
	{
		return IsKeyEnable;
	}

	private void SetConsumeEffectActive(bool active)
	{
		if (IsConsumeEffectActive != active)
		{
			for (int i = 0; i < SlotItemList.Count; i++)
			{
				(SlotItemList[i] as SpecialEnergyBarJingRanSlotItem)?.SetConsumeEffectActive(active);
			}
			IsConsumeEffectActive = active;
		}
	}

	public void SetKeyEnable(bool enable)
	{
		IsKeyEnable = enable;
		KeyItem?.RefreshKeyEnable(enable, bForce: true);
		RefreshBarPercent();
	}

	public bool IsPlayingConsumeAnim()
	{
		if (!(RemainingFadeOutTime > 0f) && !(RemainingConsumeTime > 0f))
		{
			return IsWaitingStateChange;
		}
		return true;
	}
}
