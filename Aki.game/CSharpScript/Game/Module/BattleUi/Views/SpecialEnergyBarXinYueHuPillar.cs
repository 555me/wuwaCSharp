using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXinYueHuPillar
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXinYueHuPillar _003C_003E4__this;

		public UUINiagara fullEffect;

		public UUIItem pillarItem;

		public int pillarNum;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXinYueHuPillar specialEnergyBarXinYueHuPillar = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarXinYueHuPillar.FullEffect = fullEffect;
					((UUIItem)specialEnergyBarXinYueHuPillar.FullEffect).SetUIActive(false);
					UUIItem parentAsUIItem = pillarItem.GetParentAsUIItem();
					specialEnergyBarXinYueHuPillar.PillarUiItemList.Add(pillarItem);
					for (int i = 0; i < pillarNum - 1; i++)
					{
						UActorComponent componentByClass = LguiUtil.Instance.DuplicateActor(((UActorComponent)pillarItem).GetOwner(), (USceneComponent?)(object)parentAsUIItem).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass()));
						UUIItem item = (UUIItem)(object)((componentByClass is UUIItem) ? componentByClass : null);
						specialEnergyBarXinYueHuPillar.PillarUiItemList.Add(item);
					}
					specialEnergyBarXinYueHuPillar.PillarUiItemList.Reverse();
					List<UniTask> list = new List<UniTask>();
					for (int j = 0; j < pillarNum; j++)
					{
						specialEnergyBarXinYueHuPillar.PillarItemList.Add(new SpecialEnergyBarXinYueHuPillarItem());
					}
					for (int k = 0; k < pillarNum; k++)
					{
						list.Add(specialEnergyBarXinYueHuPillar.PillarItemList[k].CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarXinYueHuPillar.PillarUiItemList[k]).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitAsync_003Ed__6>(ref val2, ref this);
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

	private List<UUIItem> PillarUiItemList = new List<UUIItem>();

	private List<SpecialEnergyBarXinYueHuPillarItem> PillarItemList = new List<SpecialEnergyBarXinYueHuPillarItem>();

	private TimerHandle? Timer;

	private int NextAnimIndex;

	private int CurFullCount;

	private UUINiagara? FullEffect;

	[AsyncStateMachine(typeof(_003CInitAsync_003Ed__6))]
	public UniTask InitAsync(int pillarNum, UUIItem pillarItem, UUINiagara fullEffect)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pillarNum = pillarNum;
		obj.pillarItem = pillarItem;
		obj.fullEffect = fullEffect;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Destroy()
	{
		StopTimer();
		foreach (SpecialEnergyBarXinYueHuPillarItem pillarItem in PillarItemList)
		{
			pillarItem.Destroy();
		}
		PillarItemList.Clear();
		PillarUiItemList.Clear();
		FullEffect = null;
	}

	public void InitByBarPercent(float percent)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		StopTimer();
		UUINiagara? fullEffect = FullEffect;
		if (fullEffect != null)
		{
			((UUIItem)fullEffect).SetUIActive(percent <= 0f);
		}
		int num = (CurFullCount = (int)Math.Floor((1f - percent) * 8f));
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				PillarItemList[i].InitByState(isFull: true);
			}
			for (int j = num; j < PillarItemList.Count; j++)
			{
				PillarItemList[j].InitByState(isFull: false);
			}
		}
		else
		{
			for (int k = 0; k < PillarItemList.Count; k++)
			{
				PillarItemList[k].Reset();
			}
			PillarItemList[0].PlayStart();
			NextAnimIndex = 1;
			Timer = TimerSystem.Instance.Loop((TTimerAction)OnTimer, 20f, PillarItemList.Count - num - 1, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnTimer(float delta)
	{
		if (NextAnimIndex < PillarItemList.Count)
		{
			if (NextAnimIndex >= CurFullCount)
			{
				PillarItemList[NextAnimIndex].PlayStart();
			}
			NextAnimIndex++;
		}
	}

	private void StopTimer()
	{
		if (TimerSystem.Instance.Has(Timer))
		{
			TimerSystem.Instance.Remove(Timer);
		}
		Timer = null;
	}

	public void OnBarPercentChanged(float percent)
	{
		int num = (int)Math.Floor((1f - percent) * 8f);
		if (num == CurFullCount)
		{
			return;
		}
		if (num > CurFullCount)
		{
			for (int i = CurFullCount; i < num; i++)
			{
				PillarItemList[i].PlayFull();
			}
		}
		else
		{
			for (int j = num; j < CurFullCount; j++)
			{
				PillarItemList[j].PlayStart();
			}
		}
		CurFullCount = num;
		UUINiagara? fullEffect = FullEffect;
		if (fullEffect != null)
		{
			((UUIItem)fullEffect).SetUIActive(percent <= 0f);
		}
	}
}
