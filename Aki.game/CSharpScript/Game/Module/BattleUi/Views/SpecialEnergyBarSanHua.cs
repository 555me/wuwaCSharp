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

public class SpecialEnergyBarSanHua : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PointItem,
		SliderItem,
		PointTipEffect,
		PointSuccessEffect,
		KeyContainerItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPointItem_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSanHua _003C_003E4__this;

		public UUIItem pointItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSanHua specialEnergyBarSanHua = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarSanHua.PointItem = new SpecialEnergyBarPointItem();
					specialEnergyBarSanHua.PointItem.InitPrefabInfo(41, 9f);
					UniTask val = specialEnergyBarSanHua.PointItem.CreateThenShowByActorAsync(((UActorComponent)pointItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointItem_003Ed__14>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSanHua _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSanHua specialEnergyBarSanHua = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarSanHua.InitPointItem(specialEnergyBarSanHua.GetItem(0)),
						specialEnergyBarSanHua.InitKeyItem(specialEnergyBarSanHua.GetItem(4))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val2, ref this);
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

	private const int POINT_NUM = 41;

	private const float POINT_WIDTH = 9f;

	private const float TOTAL_WIDTH = 369f;

	[StaticVariableRuleIgnore]
	private static readonly int SuccessTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SanhuaMd10011.状态标识.蓄力判定成功暂停"];

	[StaticVariableRuleIgnore]
	private static readonly int BuffTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SanhuaMd10011.状态标识.蓄力被动触发"];

	private const int BUFF_ID = 1102012003;

	private SpecialEnergyBarPointItem? PointItem;

	private bool TipEffectEnable;

	private float CurLeftPercent;

	private float CurRightPercent = 1f;

	private float LastPercent;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointItem_003Ed__14))]
	protected UniTask InitPointItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointItem_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointItem_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (Config != null)
		{
			if (!string.IsNullOrEmpty(Config.EffectColor))
			{
				FColor val = FColor.FromHex(Config.EffectColor);
				FLinearColor color = new FLinearColor(ref val);
				PointItem.SetFullEffectColor(in color);
			}
			RefreshPercentRange();
			RefreshBarPercent(isStart: true);
			((UUIItem)GetUiNiagara(3)).SetUIActive(false);
			KeyItem?.RefreshKeyEnable(enable: true, bForce: true);
		}
	}

	private void RefreshPercentRange()
	{
		int buffCountByBuffId = GetBuffCountByBuffId(1102012003L);
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)Config.MaxAttributeId);
		CurLeftPercent = Config.ExtraFloatParams[buffCountByBuffId * 2] / currentValue;
		CurRightPercent = Config.ExtraFloatParams[buffCountByBuffId * 2 + 1] / currentValue;
	}

	protected void RefreshBarPercent(bool isStart = false)
	{
		float targetPercent = PercentMachine.GetTargetPercent();
		if (targetPercent > 0f)
		{
			LastPercent = targetPercent;
		}
		PointItem.UpdateLeftRightPercent(CurLeftPercent, CurRightPercent);
		GetItem(1).SetAnchorOffsetX(369f * (targetPercent - 0.5f));
		bool flag = targetPercent > CurLeftPercent && targetPercent <= CurRightPercent;
		if (isStart || flag != TipEffectEnable)
		{
			TipEffectEnable = flag;
			((UUIItem)GetUiNiagara(2)).SetUIActive(flag);
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		PointItem?.Tick(delta);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagCountChanged(SuccessTagId, OnSuccessTagCountChange);
		ListenForTagCountChanged(BuffTagId, OnBuffTagCountChange);
	}

	private void OnSuccessTagCountChange(int count, int tagId, int exactTagId, int oldCount)
	{
		UUINiagara uiNiagara = GetUiNiagara(3);
		if (count > 0)
		{
			((UUIItem)uiNiagara).SetAnchorOffsetX(369f * (LastPercent - 0.5f));
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		else
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	private void OnBuffTagCountChange(int count, int tagId, int exactTagId, int oldCount)
	{
		RefreshPercentRange();
		RefreshBarPercent();
	}
}
