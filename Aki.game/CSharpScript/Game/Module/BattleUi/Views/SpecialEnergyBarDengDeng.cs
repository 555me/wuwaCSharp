using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarDengDeng : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotLeftItem,
		SlotRightItem,
		KeyContainerItem,
		LeftGraduateItem,
		RightGraduateItem,
		LeftGraduateEffect,
		RightGraduateEffect
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPointLeftItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarDengDeng _003C_003E4__this;

		public UUIItem pointItem;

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
			SpecialEnergyBarDengDeng specialEnergyBarDengDeng = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarDengDeng.SlotLeftItem = new SpecialEnergyBarSlotItem();
					UniTask val = specialEnergyBarDengDeng.SlotLeftItem.CreateThenShowByActorAsync(((UActorComponent)pointItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointLeftItem_003Ed__15>(ref val2, ref this);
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
	private struct _003CInitPointRightItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarDengDeng _003C_003E4__this;

		public UUIItem pointItem;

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
			SpecialEnergyBarDengDeng specialEnergyBarDengDeng = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarDengDeng.SlotRightItem = new SpecialEnergyBarSlotItem();
					UniTask val = specialEnergyBarDengDeng.SlotRightItem.CreateThenShowByActorAsync(((UActorComponent)pointItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointRightItem_003Ed__16>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarDengDeng _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarDengDeng specialEnergyBarDengDeng = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						specialEnergyBarDengDeng.InitPointLeftItem(specialEnergyBarDengDeng.GetItem(0)),
						specialEnergyBarDengDeng.InitPointRightItem(specialEnergyBarDengDeng.GetItem(1)),
						specialEnergyBarDengDeng.LoadEffects(),
						specialEnergyBarDengDeng.InitKeyItem(specialEnergyBarDengDeng.GetItem(2))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private const float WIDTH = 190f;

	private const float EFFECT_BASE_PERCENT = 0.4878049f;

	[StaticVariableRuleIgnore]
	private static readonly int TagRed = GameplayTagDefine.EGameplayTagId["角色.R2T1DengDengMd10011.状态标识.红剑"];

	private SpecialEnergyBarSlotItem? SlotLeftItem;

	private SpecialEnergyBarSlotItem? SlotRightItem;

	private readonly SpecialEnergyBarPercentMachine SecondPercentMachine = new SpecialEnergyBarPercentMachine();

	private readonly EAttributeType SecondAttributeId = (EAttributeType)64;

	private readonly EAttributeType SecondMaxAttributeId = (EAttributeType)63;

	private bool IsRedState;

	private bool IsLeftGraduateEffectVisible;

	private bool IsRightGraduateEffectVisible;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		IsRedState = TagComponent.HasTag(TagRed);
		SecondPercentMachine.Init(GetSecondTargetAttributePercent());
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointLeftItem_003Ed__15))]
	private UniTask InitPointLeftItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointLeftItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointLeftItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointRightItem_003Ed__16))]
	private UniTask InitPointRightItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointRightItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointRightItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void AddEvents()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.AddEvents();
		ListenForAttributeChanged(SecondAttributeId, SecondAttributeChanged);
		ListenForAttributeChanged(SecondMaxAttributeId, SecondMaxAttributeChanged);
		ListenForTagAddOrRemoveChanged(TagRed, OnTagRedChange);
	}

	protected override void RemoveEvents()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		base.RemoveEvents();
		RemoveListenAttributeChanged(SecondAttributeId, SecondAttributeChanged);
		RemoveListenAttributeChanged(SecondMaxAttributeId, SecondMaxAttributeChanged);
	}

	protected override void OnStart()
	{
		if (Config != null)
		{
			SlotLeftItem.SetEffectBasePercent(0.4878049f);
			SlotRightItem.SetEffectBasePercent(0.4878049f);
			InitColor(SlotLeftItem, Config.PointColorList[0], Config.PointColorList[1], Config.EffectColor);
			InitColor(SlotRightItem, Config.PointColorList[2], Config.PointColorList[3], Config.OtherEffectColorList[0]);
			SlotLeftItem.ReplaceFullEffect(NiagaraList[0]);
			SlotRightItem.ReplaceFullEffect(NiagaraList[1]);
			UpdateRedState(isStart: true);
			RefreshBarPercent(isStart: true);
			RefreshSecondBarPercent(isStart: true);
			RefreshKeyEnable(isStart: true);
		}
	}

	private void InitColor(SpecialEnergyBarSlotItem slotItem, string pointBgColorStr, string pointColorStr, string effectColorStr)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		FColor color = FColor.FromHex(pointBgColorStr);
		FColor color2 = FColor.FromHex(pointColorStr);
		FColor val = FColor.FromHex(effectColorStr);
		FLinearColor color3 = new FLinearColor(ref val);
		slotItem.SetPointBgColor(in color);
		slotItem.SetBarColor(in color2);
		slotItem.SetPointColor(in color2);
		slotItem.SetBgAndUseEffectColor(in color3);
	}

	private void UpdateRedState(bool isStart = false)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!IsRedState);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(IsRedState);
		}
		if (!isStart)
		{
			RefreshKeyEnable();
		}
	}

	private void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		SlotLeftItem.UpdatePercent(curPercent, curPercent >= Config.DisableKeyOnPercent);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetAnchorOffsetX((0f - curPercent) * 190f);
		}
		if (!IsRedState && !isStart)
		{
			RefreshKeyEnable();
		}
		bool flag = curPercent > 0f;
		if (isStart || flag != IsLeftGraduateEffectVisible)
		{
			IsLeftGraduateEffectVisible = flag;
			UUINiagara? uiNiagara = GetUiNiagara(5);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(flag);
			}
		}
	}

	private void RefreshSecondBarPercent(bool isStart = false)
	{
		float curPercent = SecondPercentMachine.GetCurPercent();
		SlotRightItem.UpdatePercent(curPercent, curPercent >= Config.DisableKeyOnPercent);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetAnchorOffsetX(curPercent * 190f);
		}
		if (IsRedState && !isStart)
		{
			RefreshKeyEnable(isStart);
		}
		bool flag = curPercent > 0f;
		if (isStart || flag != IsRightGraduateEffectVisible)
		{
			IsRightGraduateEffectVisible = flag;
			UUINiagara? uiNiagara = GetUiNiagara(6);
			if (uiNiagara != null)
			{
				((UUIItem)uiNiagara).SetUIActive(flag);
			}
		}
	}

	private void RefreshKeyEnable(bool isStart = false)
	{
		KeyItem?.RefreshKeyEnable(GetKeyEnable(), isStart);
	}

	protected override bool GetKeyEnable()
	{
		return (IsRedState ? SecondPercentMachine.GetCurPercent() : PercentMachine.GetCurPercent()) >= Config.DisableKeyOnPercent;
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	private void OnSecondBarPercentChanged()
	{
		RefreshSecondBarPercent();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (SecondPercentMachine.Update(delta))
		{
			OnSecondBarPercentChanged();
		}
		SlotLeftItem?.Tick(delta);
		SlotRightItem?.Tick(delta);
	}

	private void SecondAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		SecondPercentMachine.SetTargetPercent(GetSecondTargetAttributePercent());
		OnSecondBarPercentChanged();
	}

	private void SecondMaxAttributeChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		SecondPercentMachine.SetTargetPercent(GetSecondTargetAttributePercent());
		OnSecondBarPercentChanged();
	}

	private float GetSecondTargetAttributePercent()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = AttributeComponent.GetCurrentValue(SecondAttributeId);
		float currentValue2 = AttributeComponent.GetCurrentValue(SecondMaxAttributeId);
		float result = 0f;
		if (currentValue2 > 0f)
		{
			result = currentValue / currentValue2;
		}
		return result;
	}

	private void OnTagRedChange(int tagId, bool tagExist)
	{
		if (tagExist != IsRedState)
		{
			IsRedState = tagExist;
			UpdateRedState();
		}
	}

	public SpecialEnergyBarDengDeng()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
	}
}
