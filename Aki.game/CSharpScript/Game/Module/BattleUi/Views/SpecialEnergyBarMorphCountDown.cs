using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarMorphCountDown : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PointLeftItem,
		PointRightItem,
		IconTexture,
		StartEffect,
		AnimItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPointLeftItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMorphCountDown _003C_003E4__this;

		public UUIItem pointItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarMorphCountDown specialEnergyBarMorphCountDown = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarMorphCountDown.PointLeftItem = new SpecialEnergyBarPointItem();
					specialEnergyBarMorphCountDown.PointLeftItem.InitPrefabInfo(specialEnergyBarMorphCountDown.PointNum, 9f);
					UniTask val = specialEnergyBarMorphCountDown.PointLeftItem.CreateThenShowByActorAsync(((UActorComponent)pointItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointLeftItem_003Ed__12>(ref val2, ref this);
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
	private struct _003CInitPointRightItem_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMorphCountDown _003C_003E4__this;

		public UUIItem pointItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarMorphCountDown specialEnergyBarMorphCountDown = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarMorphCountDown.PointRightItem = new SpecialEnergyBarPointItem();
					specialEnergyBarMorphCountDown.PointRightItem.InitPrefabInfo(specialEnergyBarMorphCountDown.PointNum, 9f);
					UniTask val = specialEnergyBarMorphCountDown.PointRightItem.CreateThenShowByActorAsync(((UActorComponent)pointItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointRightItem_003Ed__13>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarMorphCountDown _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarMorphCountDown specialEnergyBarMorphCountDown = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarMorphCountDown.PointNum = (((byte)specialEnergyBarMorphCountDown.Config.PrefabType == 5) ? PointNumList[0] : PointNumList[1]);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarMorphCountDown.InitPointLeftItem(specialEnergyBarMorphCountDown.GetItem(0)),
						specialEnergyBarMorphCountDown.InitPointRightItem(specialEnergyBarMorphCountDown.GetItem(1))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	private static readonly int[] PointNumList = new int[2] { 19, 20 };

	private const int TOTAL_NUM = 41;

	private const float POINT_WIDTH = 9f;

	private const double EFFECT_DURATION = 500.0;

	private SpecialEnergyBarPointItem? PointLeftItem;

	private SpecialEnergyBarPointItem? PointRightItem;

	private readonly SpecialEnergyBaIconHandle IconHandle = new SpecialEnergyBaIconHandle();

	private double StartEffectFinishTime;

	private int PointNum;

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
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUINiagara));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointLeftItem_003Ed__12))]
	protected UniTask InitPointLeftItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointLeftItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointLeftItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointRightItem_003Ed__13))]
	protected UniTask InitPointRightItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointRightItem_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointRightItem_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (Config != null)
		{
			float effectBasePercent = (float)PointNum / 41f;
			var (fullEffectPercent, value) = GetEffectBasePercents(effectBasePercent);
			var (fullEffectPointNum, value2) = GetEffectPointNums(PointNum);
			PointLeftItem.SetEffectBasePercents(fullEffectPercent, value, fullEffectPointNum, value2);
			PointRightItem.SetEffectBasePercents(fullEffectPercent, value, fullEffectPointNum, value2);
			if (!string.IsNullOrEmpty(Config.EffectColor))
			{
				FColor val = FColor.FromHex(Config.EffectColor);
				FLinearColor color = new FLinearColor(ref val);
				PointLeftItem.SetFullEffectColor(in color, isMorph: true);
				PointRightItem.SetFullEffectColor(in color, isMorph: true);
			}
			if (!string.IsNullOrEmpty(Config.IconPath))
			{
				UUITexture[] iconTextureList = new UUITexture[1] { GetTexture(2) };
				IconHandle.Init(iconTextureList, GetItem(4));
				IconHandle.SetIcon(Config.IconPath);
			}
			if (StartEffectFinishTime == 0.0)
			{
				((UUIItem)GetUiNiagara(3)).SetUIActive(false);
			}
			RefreshBarPercent();
		}
	}

	protected virtual (float, float) GetEffectBasePercents(float effectBasePercent)
	{
		return (effectBasePercent, effectBasePercent);
	}

	protected virtual (int, int) GetEffectPointNums(int pointNum)
	{
		return (pointNum, pointNum);
	}

	protected virtual int GetUseEffectPointOffsetNum(int pointNum)
	{
		return 0;
	}

	public override void OnChangeVisibleByTagChange(bool visible)
	{
		if (visible)
		{
			((UUIItem)GetUiNiagara(3)).SetUIActive(true);
			StartEffectFinishTime = 500.0 + Time.Instance.Now;
		}
	}

	protected override void OnBeforeShow()
	{
		if ((byte)Config.PrefabType == 9)
		{
			((UUIItem)GetUiNiagara(3)).SetUIActive(true);
			StartEffectFinishTime = 500.0 + Time.Instance.Now;
		}
	}

	protected void RefreshBarPercent()
	{
		float curPercent = PercentMachine.GetCurPercent();
		int useEffectPointOffsetNum = GetUseEffectPointOffsetNum(PointNum);
		PointLeftItem.UpdatePercent(curPercent, playPointEffect: true, useEffectPointOffsetNum);
		PointRightItem.UpdatePercent(curPercent, playPointEffect: true, useEffectPointOffsetNum);
		bool isPlay = Config.ExtraFloatParams.Count > 0 && curPercent < Config.ExtraFloatParams[0];
		IconHandle.PlayEndAnim(isPlay);
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		PointLeftItem?.Tick(delta);
		PointRightItem?.Tick(delta);
		if (StartEffectFinishTime > 0.0 && StartEffectFinishTime <= Time.Instance.Now)
		{
			((UUIItem)GetUiNiagara(3)).SetUIActive(false);
			StartEffectFinishTime = 0.0;
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		IconHandle.OnBeforeDestroy();
	}
}
