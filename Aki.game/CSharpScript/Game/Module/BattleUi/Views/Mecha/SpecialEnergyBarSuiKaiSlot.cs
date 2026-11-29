using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views.Mecha;

public class SpecialEnergyBarSuiKaiSlot : SpecialEnergyBarSlot
{
	private class SpecialEnergyBarSuiKaiSlotItem : SpecialEnergyBarSlotItem
	{
		private enum ESlotItemChildType
		{
			BgSprite,
			BarSprite,
			EffectMaskItem,
			FullEffect,
			FullBgEffect,
			ChangeEffect,
			UseEffect,
			PointBgSprite,
			PointFgSprite
		}

		public override void UpdatePercent(float percent, bool fullEffectEnable, bool ignoreUseEffect = false)
		{
			int num = 0;
			if ((double)percent <= 1E-08)
			{
				num = -1;
			}
			else if (((double)percent >= 0.99999999) & fullEffectEnable)
			{
				num = 1;
			}
			if (State != num)
			{
				switch (num)
				{
				case -1:
					((UUIItem)GetSprite(0)).SetUIActive(true);
					((UUIItem)GetSprite(7)).SetUIActive(true);
					((UUIItem)GetSprite(8)).SetUIActive(false);
					((UUIItem)GetUiNiagara(3)).SetUIActive(false);
					((UUIItem)GetUiNiagara(4)).SetUIActive(false);
					((UUIItem)GetUiNiagara(5)).SetUIActive(false);
					if (State == 1 && !ignoreUseEffect)
					{
						PlayUseEffect();
					}
					break;
				case 1:
					((UUIItem)GetSprite(0)).SetUIActive(false);
					((UUIItem)GetSprite(7)).SetUIActive(false);
					((UUIItem)GetSprite(8)).SetUIActive(false);
					((UUIItem)GetUiNiagara(3)).SetUIActive(true);
					((UUIItem)GetUiNiagara(4)).SetUIActive(true);
					((UUIItem)GetUiNiagara(6)).SetUIActive(false);
					PlayChangeEffect();
					break;
				default:
					((UUIItem)GetSprite(0)).SetUIActive(true);
					((UUIItem)GetSprite(7)).SetUIActive(true);
					((UUIItem)GetSprite(8)).SetUIActive(true);
					((UUIItem)GetUiNiagara(3)).SetUIActive(false);
					((UUIItem)GetUiNiagara(4)).SetUIActive(false);
					((UUIItem)GetUiNiagara(5)).SetUIActive(false);
					if (State == 1 && !ignoreUseEffect)
					{
						PlayUseEffect();
					}
					break;
				}
				State = num;
			}
			GetSprite(1).SetFillAmount(percent);
			if (num == 0)
			{
				SetPointPercent(percent);
			}
		}

		public void SetUseEffectColor(in FLinearColor color)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			GetUiNiagara(6).SetNiagaraVarLinearColor("Color", color);
		}

		protected override void OnStart()
		{
			base.OnStart();
			((UUIItem)GetSprite(1)).SetUIActive(false);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem slotItem;

		public SpecialEnergyBarSuiKaiSlot _003C_003E4__this;

		private SpecialEnergyBarSuiKaiSlotItem _003Citem_003E5__2;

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
			SpecialEnergyBarSuiKaiSlot specialEnergyBarSuiKaiSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarSuiKaiSlotItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__3>(ref val2, ref this);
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
				specialEnergyBarSuiKaiSlot.SlotItemList.Add(_003Citem_003E5__2);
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

	private float SegPoint = 0.3f;

	protected override void OnInitData()
	{
		SpecialEnergyBarInfo? config = Config;
		SegPoint = ((config != null) ? ListExtensions.GetValueOrDefault<float>((IReadOnlyList<float>)config.ExtraFloatParams, 0, SegPoint) : SegPoint);
	}

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__3))]
	protected override UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		OverrideColor = true;
		base.OnStart();
		SlotItemList[0].SetFullEffectPercent(SegPoint);
		SlotItemList[1].SetFullEffectPercent(1f - SegPoint);
		if (string.IsNullOrEmpty(Config?.EffectColor))
		{
			return;
		}
		FColor val = FColor.FromHex(Config.EffectColor);
		FLinearColor color = new FLinearColor(ref val);
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			(slotItem as SpecialEnergyBarSuiKaiSlotItem)?.SetUseEffectColor(in color);
		}
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		float percent = Math.Clamp(curPercent / SegPoint, 0f, 1f);
		SlotItemList[0].UpdatePercent(percent, keyEnable);
		float percent2 = Math.Clamp((curPercent - SegPoint) / (1f - SegPoint), 0f, 1f);
		SlotItemList[1].UpdatePercent(percent2, keyEnable);
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}
}
