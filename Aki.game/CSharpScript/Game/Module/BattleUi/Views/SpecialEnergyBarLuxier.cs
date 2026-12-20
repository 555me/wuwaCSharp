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

public class SpecialEnergyBarLuxier : SpecialEnergyBarBase
{
	private enum EChildType
	{
		BarSlotNormal,
		BarSlotBurst,
		BarDragonHp,
		SprHeartforgeLight01,
		SprHeartforgeLight02,
		SprHeartforgeLight03,
		SprHeartforgeLight04,
		AniNormal2BurstBlack,
		AniBurstBlack2Normal,
		AniBurstBlack2BurstPink,
		AniBurstPink2Normal,
		AniNormal,
		AniBurstBlack,
		AniBurstPink,
		AniBurstPink2BurstBlack,
		AniFullHeartforge,
		SprHeartforge01,
		SprHeartforge02,
		SprHeartforge03,
		SprHeartforge04,
		AniNormal2BurstPink,
		AniHeartforgeNoFull,
		SprOnHeartforgeFull
	}

	private enum EState
	{
		Normal,
		BurstBlack,
		BurstPink,
		Max
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarSlotBurst_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuxier _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuxier specialEnergyBarLuxier = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				if (specialEnergyBarLuxier.ConfigBurst != null)
				{
					specialEnergyBarLuxier.BarSlotBurst = new SpecialEnergyBarPointSlot();
					specialEnergyBarLuxier.BarSlotBurst.SlotPointNum = 17;
					specialEnergyBarLuxier.BarSlotBurst.ForceEffectBasePercent = 1f;
					specialEnergyBarLuxier.BarSlotBurst.ForceHideBottomLine = true;
					specialEnergyBarLuxier.BarSlotBurst.InitData(specialEnergyBarLuxier.RoleData, specialEnergyBarLuxier.ConfigBurst, needInitKeyItem: false);
					UniTask val2 = specialEnergyBarLuxier.BarSlotBurst.InitByActorAsync(((UActorComponent)specialEnergyBarLuxier.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarSlotBurst_003Ed__33>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				goto end_IL_000e;
				IL_00d2:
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
	private struct _003CInitBarSlotNormal_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuxier _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLuxier specialEnergyBarLuxier = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarLuxier.BarSlotNormal = new SpecialEnergyBarLuxierNormalSlot();
					specialEnergyBarLuxier.BarSlotNormal.ForceHideBottomLine = true;
					specialEnergyBarLuxier.BarSlotNormal.InitData(specialEnergyBarLuxier.RoleData, specialEnergyBarLuxier.Config, needInitKeyItem: false);
					UniTask val = specialEnergyBarLuxier.BarSlotNormal.InitByActorAsync(((UActorComponent)specialEnergyBarLuxier.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarSlotNormal_003Ed__32>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLuxier _003C_003E4__this;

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
			SpecialEnergyBarLuxier specialEnergyBarLuxier = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						specialEnergyBarLuxier.InitBarSlotNormal(),
						specialEnergyBarLuxier.InitBarSlotBurst()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__26>(ref val2, ref this);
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

	private const int FORM_BURST_CONFIG_ID = 151301;

	private const EAttributeType HEARTFORGE_ENERGY_ATTR_ID = (EAttributeType)64;

	private const EAttributeType HEARTFORGE_ENERGY_MAX_ATTR_ID = (EAttributeType)63;

	private const EAttributeType DRAGON_HP_ATTR_ID = (EAttributeType)147;

	private const EAttributeType DRAGON_HP_MAX_ATTR_ID = (EAttributeType)146;

	private const int HEARTFORGE_UI_NUMBER = 4;

	private static readonly int NormalStateTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1LuxierMd10011.状态标识.常规形态"];

	private static readonly int BurstBlackStateTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1LuxierMd10011.状态标识.能量条.有黑甲"];

	private static readonly int BurstPinkStateTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1LuxierMd10011.状态标识.能量条.无黑甲"];

	private const int STATE_COUNT = 4;

	private static readonly IReadOnlyDictionary<int, EChildType> StateAnimMap = new Dictionary<int, EChildType>
	{
		[0] = EChildType.AniNormal,
		[5] = EChildType.AniBurstBlack,
		[10] = EChildType.AniBurstPink,
		[12] = EChildType.AniNormal,
		[13] = EChildType.AniBurstBlack,
		[14] = EChildType.AniBurstPink,
		[1] = EChildType.AniNormal2BurstBlack,
		[4] = EChildType.AniBurstBlack2Normal,
		[6] = EChildType.AniBurstBlack2BurstPink,
		[8] = EChildType.AniBurstPink2Normal,
		[9] = EChildType.AniBurstPink2BurstBlack,
		[2] = EChildType.AniNormal2BurstPink
	};

	private SpecialEnergyBarInfo? ConfigBurst;

	private SpecialEnergyBarSlot? BarSlotNormal;

	private SpecialEnergyBarPointSlot? BarSlotBurst;

	private readonly SpecialEnergyBarPercentMachinePro DragonHpPercentMachine = new SpecialEnergyBarPercentMachinePro();

	private int CurHeartforgeLevel = -1;

	private int MaxHeartforgeLevel;

	private bool IsFullHeartforge;

	private EState CurState = EState.Max;

	private TimerHandle? StateRefreshTimer;

	protected override void OnRegisterComponent()
	{
		int num = 23;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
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
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		ConfigBurst = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(151301);
		MaxHeartforgeLevel = (int)(AttributeComponent?.GetCurrentValue((EAttributeType)63) ?? 0f);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(NormalStateTagId, OnStateTagChanged);
		ListenForTagAddOrRemoveChanged(BurstBlackStateTagId, OnStateTagChanged);
		ListenForTagAddOrRemoveChanged(BurstPinkStateTagId, OnStateTagChanged);
		ListenForAttributeChanged((EAttributeType)64, OnHeartforgeEnergyChanged);
		ListenForAttributeChanged((EAttributeType)147, OnDragonHpChanged);
		ListenForAttributeChanged((EAttributeType)146, OnDragonHpChanged);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		RemoveListenAttributeChanged((EAttributeType)64, OnHeartforgeEnergyChanged);
		RemoveListenAttributeChanged((EAttributeType)147, OnDragonHpChanged);
		RemoveListenAttributeChanged((EAttributeType)146, OnDragonHpChanged);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__26))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		List<float> list = Config?.ExtraFloatParams;
		if (list != null && list.Count > 0)
		{
			DragonHpPercentMachine.Init(0f, list[0]);
		}
		InitTweenAnims();
		RefreshStateImmediately(isForced: true);
		RefreshDragonHp(isForced: true);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshDragonHp(isForced: true);
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlotNormal?.Tick(delta);
		BarSlotBurst?.Tick(delta);
		if (DragonHpPercentMachine.Update(delta))
		{
			RefreshDragonHpBar();
		}
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(15);
		base.ClearAllTweenAnim();
	}

	protected override void OnBeforeDestroy()
	{
		CancelStateRefresh();
		base.OnBeforeDestroy();
	}

	[AsyncStateMachine(typeof(_003CInitBarSlotNormal_003Ed__32))]
	private UniTask InitBarSlotNormal()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarSlotNormal_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarSlotNormal_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarSlotBurst_003Ed__33))]
	private UniTask InitBarSlotBurst()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarSlotBurst_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarSlotBurst_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitTweenAnims()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(15);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(20);
		InitTweenAnim(21);
	}

	protected override void OnBarPercentChanged()
	{
		base.OnBarPercentChanged();
	}

	private void OnHeartforgeEnergyChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		int num = Math.Clamp((int)newValue, 0, 4);
		bool isFull = num == 4 && CurState != EState.Normal;
		SetHeartforgeLevel(num, isFull);
	}

	private void RefreshHeartforgeLevel(bool isForced = false)
	{
		int num = Math.Clamp((int)(AttributeComponent?.GetCurrentValue((EAttributeType)64) ?? 0f), 0, 4);
		bool isFull = num == 4 && CurState != EState.Normal;
		SetHeartforgeLevel(num, isFull, isForced);
	}

	private void SetHeartforgeLevel(int newLevel, bool isFull, bool isForced = false)
	{
		if (isForced || newLevel != CurHeartforgeLevel)
		{
			_ = CurHeartforgeLevel;
			CurHeartforgeLevel = newLevel;
			if (4 != MaxHeartforgeLevel)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("UI格子数", 4);
				buffer[1] = ("属性最大值", MaxHeartforgeLevel);
				buffer[2] = ("塑心能量最大值属性编号", (object)(EAttributeType)63);
				instance.Error((ELogModule)35, (ELogAuthor)18, "[SpecialEnergyBarLuxier] 露希尔塑心能量 UI 格子数与属性最大值不一致, 请检查预制体和配置表", (ReadOnlySpan<(string, object)>)buffer);
			}
			for (int i = 0; i < 4; i++)
			{
				UUIItem? item = GetItem(3 + i);
				if (item != null)
				{
					item.SetUIActive(i < CurHeartforgeLevel);
				}
			}
			UUIItem? item2 = GetItem(22);
			if (item2 != null)
			{
				item2.SetUIActive(isFull);
			}
		}
		if (!isForced && isFull == IsFullHeartforge)
		{
			return;
		}
		_ = IsFullHeartforge;
		IsFullHeartforge = isFull;
		if (IsFullHeartforge)
		{
			StopTweenAnim(21);
			PlayTweenAnim(15);
			return;
		}
		UUIItem? item3 = GetItem(22);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		StopTweenAnim(15);
		PlayTweenAnim(21);
	}

	private void OnStateTagChanged(int tagId, bool tagExist)
	{
		RequestRefreshState();
	}

	private void RequestRefreshState()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		if (StateRefreshTimer == null || !TimerSystem.GameplayTimeInstance.Has(StateRefreshTimer))
		{
			StateRefreshTimer = TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
			{
				StateRefreshTimer = null;
				RefreshStateImmediately();
			}), (Stat)null, (string)null);
		}
	}

	private void CancelStateRefresh()
	{
		if (StateRefreshTimer != null && TimerSystem.GameplayTimeInstance.Has(StateRefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(StateRefreshTimer);
		}
		StateRefreshTimer = null;
	}

	private void RefreshStateImmediately(bool isForced = false)
	{
		SetState(CalcCurState(), isForced);
	}

	private EState CalcCurState()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(NormalStateTagId))
		{
			return EState.Normal;
		}
		BaseTagComponent? tagComponent2 = TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(BurstBlackStateTagId))
		{
			return EState.BurstBlack;
		}
		BaseTagComponent? tagComponent3 = TagComponent;
		if (tagComponent3 != null && tagComponent3.HasTag(BurstPinkStateTagId))
		{
			return EState.BurstPink;
		}
		return EState.Max;
	}

	private void SetState(EState state, bool isForced = false)
	{
		if (!isForced && state == CurState)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		BarSlotNormal?.SetUiActive(state == EState.Normal);
		SpecialEnergyBarPointSlot barSlotBurst = BarSlotBurst;
		if (barSlotBurst != null)
		{
			bool uiActive = (uint)(state - 1) <= 1u;
			barSlotBurst.SetUiActive(uiActive);
		}
		BattleUiTweenAnimPlayer? tweenAnimPlayer = TweenAnimPlayer;
		if (tweenAnimPlayer != null)
		{
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = 15;
			tweenAnimPlayer.StopAllBut(list);
		}
		int key = (int)(4 * (int)curState + state);
		if (StateAnimMap.TryGetValue(key, out var value))
		{
			PlayTweenAnim((int)value);
		}
		else
		{
			if (CurState == EState.Max)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("旧形态", curState);
				buffer[1] = ("新形态", state);
				instance.Error((ELogModule)35, (ELogAuthor)18, "[SpecialEnergyBarLuxier] 露希尔当前缺少标识形态的Tag", (ReadOnlySpan<(string, object)>)buffer);
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("旧形态", curState);
			buffer2[1] = ("新形态", state);
			instance2.Error((ELogModule)35, (ELogAuthor)18, "[SpecialEnergyBarLuxier] 露希尔能量条形态切换缺少对应过渡动画", (ReadOnlySpan<(string, object)>)buffer2);
		}
		RefreshHeartforgeLevel(isForced);
	}

	private void OnDragonHpChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshDragonHp();
	}

	private void RefreshDragonHp(bool isForced = false)
	{
		float num = AttributeComponent?.GetCurrentValue((EAttributeType)147) ?? 0f;
		float num2 = AttributeComponent?.GetCurrentValue((EAttributeType)146) ?? 0f;
		float num3 = 0f;
		if (num2 > 0f)
		{
			num3 = Math.Clamp(num / num2, 0f, 1f);
		}
		float targetPercent = DragonHpPercentMachine.GetTargetPercent();
		if (isForced || num3 != targetPercent)
		{
			DragonHpPercentMachine.SetTargetPercent(num3, isForced);
			if (isForced)
			{
				RefreshDragonHpBar();
			}
		}
	}

	private void RefreshDragonHpBar()
	{
		float curPercent = DragonHpPercentMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
	}
}
