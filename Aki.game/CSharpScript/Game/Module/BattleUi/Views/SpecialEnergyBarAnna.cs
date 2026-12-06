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

public class SpecialEnergyBarAnna : SpecialEnergyBarBase
{
	private enum EChildType
	{
		BarSlotSpear,
		BarSlotScythe,
		SprFlowerD,
		AniRose01,
		AniRose02,
		AniRose03,
		AniRose04,
		AniRose05,
		AniRoseN,
		AniFormSpearFull,
		AniSpear2Scythe,
		AniScythe2Spear,
		AniBuffIn,
		AniBuffOut,
		AniFormSpearNoFull,
		AniRoseReset
	}

	private enum EForm
	{
		Spear,
		Scythe,
		Max
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarSlotScythe_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAnna _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAnna specialEnergyBarAnna = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				if (specialEnergyBarAnna.ConfigScythe != null)
				{
					specialEnergyBarAnna.BarSlotScythe = new SpecialEnergyBarAnnaScytheSlot
					{
						ForceHideBottomLine = true
					};
					specialEnergyBarAnna.BarSlotScythe.InitData(specialEnergyBarAnna.RoleData, specialEnergyBarAnna.ConfigScythe);
					UniTask val2 = specialEnergyBarAnna.BarSlotScythe.InitByActorAsync(((UActorComponent)specialEnergyBarAnna.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarSlotScythe_003Ed__26>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_000e;
				IL_00b0:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003CInitBarSlotSpear_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAnna _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAnna specialEnergyBarAnna = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarAnna.BarSlotSpear = new SpecialEnergyBarSlot
					{
						ForceHideBottomLine = true
					};
					specialEnergyBarAnna.BarSlotSpear.InitData(specialEnergyBarAnna.RoleData, specialEnergyBarAnna.Config);
					UniTask val = specialEnergyBarAnna.BarSlotSpear.InitByActorAsync(((UActorComponent)specialEnergyBarAnna.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarSlotSpear_003Ed__25>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAnna _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAnna specialEnergyBarAnna = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarAnna.InitBarSlotSpear(),
						specialEnergyBarAnna.InitBarSlotScythe()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val2, ref this);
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

	private const int FORM_SCYTHE_CONFIG_ID = 121301;

	private const long ENHANCED_BUFF_ID = 1213603001L;

	private const int MAX_ROSE_LEVEL = 5;

	private const EAttributeType ROSE_ENERGY_ATTR_ID = (EAttributeType)64;

	private const EAttributeType ROSE_ENERGY_MAX_ATTR_ID = (EAttributeType)63;

	private static readonly int SpearFormTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1AnnaMd10011.状态标识.普通形态"];

	private static readonly int ScytheFormTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1AnnaMd10011.状态标识.渴血形态"];

	private SpecialEnergyBarInfo? ConfigScythe;

	private SpecialEnergyBarSlot? BarSlotSpear;

	private SpecialEnergyBarAnnaScytheSlot? BarSlotScythe;

	private EForm CurForm = EForm.Max;

	private TimerHandle? FormRefreshTimer;

	private bool IsFull;

	private int CurRoseLevel;

	private bool IsEnhanced;

	protected override void OnRegisterComponent()
	{
		int num = 16;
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
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		ConfigScythe = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(121301);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(SpearFormTagId, OnFormTagChanged);
		ListenForTagAddOrRemoveChanged(ScytheFormTagId, OnFormTagChanged);
		ListenForAttributeChanged((EAttributeType)64, OnRoseEnergyChanged);
		ListenForAttributeChanged((EAttributeType)63, OnRoseEnergyChanged);
		WorldEntity worldEntity = RoleData?.EntityHandle?.Entity;
		if (worldEntity != null)
		{
			AbilityEvent.Instance.Add(worldEntity, EAbilityEventName.BuffStackChanged, 1213603001L, new Action<long, int, int, Entity>(OnEnhancedBuffChanged));
		}
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenAttributeChanged((EAttributeType)64, OnRoseEnergyChanged);
		RemoveListenAttributeChanged((EAttributeType)63, OnRoseEnergyChanged);
		WorldEntity worldEntity = RoleData?.EntityHandle?.Entity;
		if (worldEntity != null)
		{
			AbilityEvent.Instance.Remove(worldEntity, EAbilityEventName.BuffStackChanged, 1213603001L, new Action<long, int, int, Entity>(OnEnhancedBuffChanged));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnims();
		RefreshFormImmediately(isForced: true);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlotSpear?.Tick(delta);
		BarSlotScythe?.Tick(delta);
	}

	protected override void OnBeforeDestroy()
	{
		CancelFormRefresh();
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CInitBarSlotSpear_003Ed__25))]
	private UniTask InitBarSlotSpear()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarSlotSpear_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarSlotSpear_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarSlotScythe_003Ed__26))]
	private UniTask InitBarSlotScythe()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarSlotScythe_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarSlotScythe_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTweenAnims()
	{
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
	}

	protected override void OnBarPercentChanged()
	{
		SetFullState();
	}

	private void SetFullState(bool isForced = false)
	{
		bool flag = PercentMachine.GetCurPercent() >= 1f;
		if ((IsFull != flag || isForced) && CurForm == EForm.Spear)
		{
			IsFull = flag;
			if (flag)
			{
				StopTweenAnim(14);
				PlayTweenAnim(9);
			}
			else
			{
				StopTweenAnim(9);
				PlayTweenAnim(14);
			}
		}
	}

	private void OnFormTagChanged(int tagId, bool tagExist)
	{
		RequestRefreshForm();
	}

	private void RequestRefreshForm()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		if (FormRefreshTimer == null || !TimerSystem.GameplayTimeInstance.Has(FormRefreshTimer))
		{
			FormRefreshTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				FormRefreshTimer = null;
				RefreshFormImmediately();
			}), (Stat)null, (string)null);
		}
	}

	private void CancelFormRefresh()
	{
		if (FormRefreshTimer != null && TimerSystem.GameplayTimeInstance.Has(FormRefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(FormRefreshTimer);
		}
		FormRefreshTimer = null;
	}

	private void RefreshFormImmediately(bool isForced = false)
	{
		SetForm(CalcCurForm(), isForced);
	}

	private EForm CalcCurForm()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(SpearFormTagId))
		{
			return EForm.Spear;
		}
		BaseTagComponent? tagComponent2 = TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(ScytheFormTagId))
		{
			return EForm.Scythe;
		}
		return EForm.Max;
	}

	private void SetForm(EForm newForm, bool isForced = false)
	{
		if (isForced || newForm != CurForm)
		{
			_ = CurForm;
			CurForm = newForm;
			switch (newForm)
			{
			case EForm.Spear:
				StopTweenAnim(10);
				PlayTweenAnim(11);
				SetFullState(isForced);
				break;
			case EForm.Scythe:
				StopTweenAnim(11);
				PlayTweenAnim(10);
				SetRoseLevel(CalcCurRoseLevel(), isForced);
				SetEnhancedState(CalcEnhancedState(), isForced);
				break;
			}
		}
	}

	private void OnRoseEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		SetRoseLevel(CalcCurRoseLevel());
	}

	private int CalcCurRoseLevel()
	{
		float num = AttributeComponent?.GetCurrentValue((EAttributeType)64) ?? 0f;
		float num2 = AttributeComponent?.GetCurrentValue((EAttributeType)63) ?? 0f;
		float num3 = 0f;
		if (num2 > 0f)
		{
			num3 = num / num2;
		}
		return Math.Clamp((int)(num3 * 5f), 0, 5);
	}

	private void SetRoseLevel(int newLevel, bool isForced = false)
	{
		if ((!isForced && newLevel == CurRoseLevel) || CurForm != EForm.Scythe)
		{
			return;
		}
		int curRoseLevel = CurRoseLevel;
		CurRoseLevel = newLevel;
		BarSlotScythe?.SetKeyAction(newLevel == 5, isForced);
		if (curRoseLevel == 5 && newLevel == 0)
		{
			BattleUiTweenAnimPlayer? tweenAnimPlayer = TweenAnimPlayer;
			if (tweenAnimPlayer != null && tweenAnimPlayer.CheckIsPlaying(7))
			{
				TweenAnimPlayer.ForceCompleteTweenAnim(7);
			}
			StopAllRoseTweenAnim();
			PlayTweenAnim(8);
			return;
		}
		if (newLevel == 5)
		{
			StopAllRoseTweenAnim();
			PlayTweenAnim(7);
			return;
		}
		if (newLevel <= curRoseLevel)
		{
			StopAllRoseTweenAnim();
			PlayTweenAnim(15);
		}
		for (int i = ((newLevel > curRoseLevel) ? curRoseLevel : 0); i < newLevel; i++)
		{
			PlayTweenAnim(3 + i);
		}
	}

	private void StopAllRoseTweenAnim()
	{
		StopTweenAnim(3);
		StopTweenAnim(4);
		StopTweenAnim(5);
		StopTweenAnim(6);
		StopTweenAnim(7);
		StopTweenAnim(8);
		StopTweenAnim(15);
	}

	private void OnEnhancedBuffChanged(long buffId, int oldStack, int newStack, Entity victim)
	{
		SetEnhancedState(CalcEnhancedState());
	}

	private bool CalcEnhancedState()
	{
		CharacterBuffComponent? buffComponent = BuffComponent;
		if (buffComponent != null && buffComponent.HasBuff(1213603001L))
		{
			return CurForm == EForm.Scythe;
		}
		return false;
	}

	private void SetEnhancedState(bool bEnhanced, bool isForced = false)
	{
		if ((isForced || IsEnhanced != bEnhanced) && CurForm == EForm.Scythe)
		{
			_ = IsEnhanced;
			IsEnhanced = bEnhanced;
			IsEnhanced = bEnhanced;
			if (bEnhanced)
			{
				StopTweenAnim(13);
				PlayTweenAnim(12);
			}
			else
			{
				StopTweenAnim(12);
				PlayTweenAnim(13);
			}
		}
	}
}
