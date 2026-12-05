using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarZheZhiEffectItem : UiPanelBase
{
	private enum EChildType
	{
		EnergyItem,
		IconItem,
		EnergyEffect,
		StartEffect,
		CloseEffect,
		AnimStart,
		AnimClose
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarZheZhiEffectItem _003C_003E4__this;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarZheZhiEffectItem specialEnergyBarZheZhiEffectItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarZheZhiEffectItem.CreateThenShowByResourceIdAsync("UiItem_BarSlot_1105", parentItem, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__3>(ref val2, ref this);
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

	private Dictionary<int, ULGUIPlayTweenComponent[]>? TweenAnimMap;

	private bool Visible;

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__3))]
	public UniTask InitAsync(UUIItem parentItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parentItem = parentItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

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
		span[num2] = (2, typeof(UUINiagara));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		((UUIItem)GetUiNiagara(3)).SetUIActive(false);
		((UUIItem)GetUiNiagara(4)).SetUIActive(false);
		InitTweenAnim(5);
		InitTweenAnim(6);
	}

	public void SetNiagaraParam(string varName, float value)
	{
		GetUiNiagara(2).SetNiagaraVarFloat(varName, value);
	}

	public void SetVisible(bool value)
	{
		if (Visible != value)
		{
			Visible = value;
			if (value)
			{
				StopTweenAnim(6);
				((UUIItem)GetUiNiagara(4)).SetUIActive(false);
				PlayTweenAnim(5);
			}
			else
			{
				StopTweenAnim(5);
				((UUIItem)GetUiNiagara(3)).SetUIActive(false);
				PlayTweenAnim(6);
			}
		}
	}

	protected override void OnBeforeHide()
	{
		TweenAnimMap = null;
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		int num = val.Num();
		ULGUIPlayTweenComponent[] array = new ULGUIPlayTweenComponent[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = (ULGUIPlayTweenComponent)val.Get(i);
		}
		if (TweenAnimMap == null)
		{
			TweenAnimMap = new Dictionary<int, ULGUIPlayTweenComponent[]>();
		}
		TweenAnimMap[componentType] = array;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (TweenAnimMap != null && TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value))
		{
			ULGUIPlayTweenComponent[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Play();
			}
		}
	}

	private void StopTweenAnim(int componentType)
	{
		if (TweenAnimMap != null && TweenAnimMap.TryGetValue(componentType, out ULGUIPlayTweenComponent[] value))
		{
			ULGUIPlayTweenComponent[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Stop();
			}
		}
	}
}
