using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarSuoMingSlot : SpecialEnergyBarSlot
{
	private class SpecialEnergyBarSuoMingSlotItem : SpecialEnergyBarSlotItem
	{
		private enum ESlotItemChildType
		{
			FullEffect = 3,
			FinalFullEffect = 9
		}

		private bool? IsUsingFinalEffect;

		protected override void OnRegisterComponent()
		{
			base.OnRegisterComponent();
			ComponentRegisterInfos.Add((9, typeof(UUINiagara)));
		}

		public void SwitchFullEffect(bool useFinalEffect, bool normalEffectVisible)
		{
			if (IsUsingFinalEffect != useFinalEffect)
			{
				IsUsingFinalEffect = useFinalEffect;
				UUINiagara? uiNiagara = GetUiNiagara(3);
				if (uiNiagara != null)
				{
					((UUIItem)uiNiagara).SetUIActive(!useFinalEffect & normalEffectVisible);
				}
				UUINiagara? uiNiagara2 = GetUiNiagara(9);
				if (uiNiagara2 != null)
				{
					((UUIItem)uiNiagara2).SetUIActive(useFinalEffect);
				}
			}
		}

		public void UpdateFinalEffectPercent(float percent)
		{
			UUINiagara? uiNiagara = GetUiNiagara(9);
			if (uiNiagara != null)
			{
				uiNiagara.SetNiagaraVarFloat("Dissolve", percent);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitSlotItem_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem slotItem;

		public SpecialEnergyBarSuoMingSlot _003C_003E4__this;

		private SpecialEnergyBarSuoMingSlotItem _003Citem_003E5__2;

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
			SpecialEnergyBarSuoMingSlot specialEnergyBarSuoMingSlot = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003Citem_003E5__2 = new SpecialEnergyBarSuoMingSlotItem();
					UniTask val = _003Citem_003E5__2.CreateThenShowByActorAsync(((UActorComponent)slotItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitSlotItem_003Ed__4>(ref val2, ref this);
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
				specialEnergyBarSuoMingSlot.SlotItemList.Add(_003Citem_003E5__2);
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

	private bool? IsInFinalState;

	private bool? IsInPrepareState;

	private List<SpecialEnergyBarKeyInfo> FinalKeyInfos = new List<SpecialEnergyBarKeyInfo>();

	[AsyncStateMachine(typeof(_003CInitSlotItem_003Ed__4))]
	protected override UniTask InitSlotItem(UUIItem slotItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitSlotItem_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotItem = slotItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitSlotItem_003Ed__4>(ref obj);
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

	private void SetItemStyle(int index, string? barColor, string? pointColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(barColor))
		{
			SlotItemList[index].SetBarColor(FColor.FromHex(barColor));
		}
		if (!string.IsNullOrEmpty(pointColor))
		{
			SlotItemList[index].SetPointColor(FColor.FromHex(pointColor));
		}
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		FinalKeyInfos.Add(new SpecialEnergyBarKeyInfo
		{
			Action = 1,
			ActionType = 4
		});
		FinalKeyInfos.Add(new SpecialEnergyBarKeyInfo
		{
			Action = 1,
			ActionType = 6
		});
	}

	protected override void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		bool keyEnable = GetKeyEnable();
		for (int i = 0; i < SlotItemList.Count; i++)
		{
			SpecialEnergyBarSlotItem specialEnergyBarSlotItem = SlotItemList[i];
			specialEnergyBarSlotItem.SetFullEffectPercent(curPercent * (float)SlotNum - (float)i);
			specialEnergyBarSlotItem.UpdatePercent(curPercent * (float)SlotNum - (float)i, curPercent >= 1f);
		}
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	protected override bool GetKeyEnable()
	{
		if (IsInPrepareState == true)
		{
			return true;
		}
		if (IsInFinalState == true)
		{
			return false;
		}
		return PercentMachine.GetCurPercent() >= 1f;
	}

	public void SetIsInFinalState(bool isInFinalState)
	{
		if (IsInFinalState != isInFinalState)
		{
			IsInFinalState = isInFinalState;
			SwitchFullEffect();
			SwitchKeyConfig();
			RefreshBarPercent();
		}
	}

	public void SetIsInPrepareState(bool isInPrepareState)
	{
		if (IsInPrepareState != isInPrepareState)
		{
			IsInPrepareState = isInPrepareState;
			SwitchFullEffect();
			SwitchKeyConfig();
			RefreshBarPercent();
		}
	}

	public void SwitchFullEffect()
	{
		float curPercent = PercentMachine.GetCurPercent();
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			(slotItem as SpecialEnergyBarSuoMingSlotItem)?.SwitchFullEffect(IsInPrepareState == true || IsInFinalState == true, curPercent >= 1f);
		}
	}

	public void SwitchKeyConfig()
	{
		if (IsInPrepareState == true || IsInFinalState == true)
		{
			KeyItem?.SetKeyType(2);
			KeyItem?.SwitchToKeyInfoList(FinalKeyInfos);
		}
		else
		{
			KeyItem?.SwitchToDefault();
		}
	}

	public void UpdateFinalStateRemainingPercent(float percent)
	{
		foreach (SpecialEnergyBarSlotItem slotItem in SlotItemList)
		{
			(slotItem as SpecialEnergyBarSuoMingSlotItem)?.UpdateFinalEffectPercent(percent);
		}
	}
}
