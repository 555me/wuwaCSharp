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

public class SpecialEnergyBarKaTiXiYa : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SmallItem,
		BigItem,
		StarItem,
		SlotBarItemBig,
		StarLeftItem,
		StarRightItem,
		KeyItem,
		AniSmallToBig,
		AniBigToSmall,
		AniChangeUltraSmall,
		AniChangeUltraBig,
		AniUltraSmallOut,
		AniSmall,
		AniBig,
		AniUltraSmall,
		AniWarning,
		AniBurst,
		BigWarnItem
	}

	private enum EState
	{
		Small,
		Big,
		UltraSmall
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKaTiXiYa _003C_003E4__this;

		private SpecialEnergyBarKaTiXiYaStar _003CstarLeft_003E5__2;

		private SpecialEnergyBarKaTiXiYaStar _003CstarRight_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarKaTiXiYa specialEnergyBarKaTiXiYa = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					specialEnergyBarKaTiXiYa.BarItemSmall = new SpecialEnergyBarKaTiXiYaSlot();
					specialEnergyBarKaTiXiYa.BarItemSmall.InitData(specialEnergyBarKaTiXiYa.RoleData, specialEnergyBarKaTiXiYa.Config);
					specialEnergyBarKaTiXiYa.BarItemSmall.UiKeyItem = specialEnergyBarKaTiXiYa.GetItem(6);
					val2 = specialEnergyBarKaTiXiYa.BarItemSmall.InitByActorAsync(((UActorComponent)specialEnergyBarKaTiXiYa.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01db;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_015f:
					val.GetResult();
					_003CstarLeft_003E5__2 = new SpecialEnergyBarKaTiXiYaStar();
					val2 = _003CstarLeft_003E5__2.CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarKaTiXiYa.GetItem(4)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01db;
					IL_00c1:
					val.GetResult();
					specialEnergyBarKaTiXiYa.BarItemBig = new SpecialEnergyBarKaTiXiYaAdultSlot();
					specialEnergyBarKaTiXiYa.BarItemBig.InitData(specialEnergyBarKaTiXiYa.RoleData, specialEnergyBarKaTiXiYa.BigConfig);
					specialEnergyBarKaTiXiYa.BarItemBig.ForceHideBottomLine = true;
					val2 = specialEnergyBarKaTiXiYa.BarItemBig.InitByActorAsync(((UActorComponent)specialEnergyBarKaTiXiYa.GetItem(3)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_015f;
					IL_01db:
					val.GetResult();
					specialEnergyBarKaTiXiYa.StarList.Add(_003CstarLeft_003E5__2);
					_003CstarRight_003E5__3 = new SpecialEnergyBarKaTiXiYaStar();
					val2 = _003CstarRight_003E5__3.CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarKaTiXiYa.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__25>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				specialEnergyBarKaTiXiYa.StarList.Add(_003CstarRight_003E5__3);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstarLeft_003E5__2 = null;
				_003CstarRight_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstarLeft_003E5__2 = null;
			_003CstarRight_003E5__3 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarKaTiXiYa _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarKaTiXiYa specialEnergyBarKaTiXiYa = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarKaTiXiYa.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val2, ref this);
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

	private const int ULTRA_CONFIG_ID = 140901;

	private const int ANIM_DURATION = 500;

	private SpecialEnergyBarInfo? BigConfig;

	private SpecialEnergyBarKaTiXiYaSlot? BarItemSmall;

	private SpecialEnergyBarKaTiXiYaAdultSlot? BarItemBig;

	private readonly List<SpecialEnergyBarKaTiXiYaStar> StarList = new List<SpecialEnergyBarKaTiXiYaStar>();

	private bool IsUltra;

	private bool IsAdult;

	private bool IsUltraSkill;

	private EState State;

	private EState LastState;

	private float NextAnimTime;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	private bool IsPlayBurstAnim;

	protected override void OnRegisterComponent()
	{
		int num = 18;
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
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		BigConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(140901);
		AttributeId = (EAttributeType)BigConfig.AttributeId;
		MaxAttributeId = (EAttributeType)BigConfig.MaxAttributeId;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.凭依时间"], OnUltraTagChange);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.Katixiya.解放状态.状态.大形态标记"], OnAdultTagChange);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.Katixiya.技能.大招变身"], OnUltarSkillTagChange);
	}

	private void OnUltraTagChange(int tagId, bool tagExist)
	{
		SetUltraState(tagExist);
	}

	private void OnAdultTagChange(int tagId, bool tagExist)
	{
		SetAdultState(tagExist);
	}

	private void OnUltarSkillTagChange(int tagId, bool tagExist)
	{
		SetUltraSkillState(tagExist);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__25))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetAlpha(1f);
		}
		UUIItem? item3 = GetItem(17);
		if (item3 != null)
		{
			item3.SetAlpha(1f);
		}
		UUIItem? item4 = GetItem(2);
		if (item4 != null)
		{
			item4.SetAlpha(1f);
		}
		SetUltraState(TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Katixiya.状态.凭依时间"]) ?? false, isStart: true);
		SetAdultState(TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Katixiya.解放状态.状态.大形态标记"]) ?? false, isStart: true);
		SetUltraSkillState(TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Katixiya.技能.大招变身"]) ?? false, isStart: true);
		RefreshState(isStart: true);
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(15);
		base.ClearAllTweenAnim();
	}

	private void SetUltraState(bool isUltra, bool isStart = false)
	{
		if (isUltra != IsUltra || isStart)
		{
			IsUltra = isUltra;
			if (!isStart)
			{
				RefreshState();
			}
		}
	}

	private void SetAdultState(bool isAdult, bool isStart = false)
	{
		if (isAdult != IsAdult || isStart)
		{
			IsAdult = isAdult;
			if (!isStart)
			{
				RefreshState();
			}
		}
	}

	private void SetUltraSkillState(bool isUltraSkill, bool isStart = false)
	{
		if (isUltraSkill != IsUltraSkill || isStart)
		{
			IsUltraSkill = isUltraSkill;
			if (!isStart)
			{
				RefreshState();
			}
		}
	}

	private void RefreshState(bool isStart = false)
	{
		EState eState = EState.Small;
		if (IsAdult || (IsUltraSkill && IsUltra))
		{
			eState = EState.Big;
		}
		else if (IsUltra)
		{
			eState = EState.UltraSmall;
		}
		if (State == eState && !isStart)
		{
			return;
		}
		State = eState;
		if (isStart)
		{
			switch (State)
			{
			case EState.Small:
				PlayTweenAnim(12);
				break;
			case EState.Big:
				PlayTweenAnim(13);
				break;
			case EState.UltraSmall:
				PlayTweenAnim(14);
				break;
			}
			LastState = State;
		}
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(State != EState.Big);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(State != EState.Big);
		}
	}

	private void PlayChangeStateAnim()
	{
		if (LastState == State || (float)Time.Instance.WorldTime < NextAnimTime)
		{
			return;
		}
		switch (State)
		{
		case EState.Small:
			if (LastState == EState.Big)
			{
				PlayTweenAnim(8);
			}
			else
			{
				PlayTweenAnim(11);
			}
			break;
		case EState.Big:
			if (LastState == EState.Small)
			{
				PlayTweenAnim(7);
			}
			else
			{
				PlayTweenAnim(10);
			}
			break;
		case EState.UltraSmall:
			if (LastState == EState.Small)
			{
				PlayTweenAnim(14);
			}
			else
			{
				PlayTweenAnim(9);
			}
			break;
		}
		LastState = State;
		NextAnimTime = (float)Time.Instance.WorldTime + 500f;
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemSmall?.Tick(delta);
		BarItemBig?.Tick(delta);
		PlayChangeStateAnim();
		if (!IsUltra)
		{
			PlayWarnAnim(bPlay: false);
			foreach (SpecialEnergyBarKaTiXiYaStar star in StarList)
			{
				star.SetStarNum(0);
			}
		}
		else
		{
			if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
			{
				RefreshBuff();
			}
			if (Buff != null)
			{
				float remainDuration = Buff.GetRemainDuration();
				float num = MathF.Ceiling(remainDuration / Buff.Duration * 6f);
				PlayWarnAnim(IsAdult && remainDuration < BigConfig.ExtraFloatParams[0] && num <= 1f);
				foreach (SpecialEnergyBarKaTiXiYaStar star2 in StarList)
				{
					star2.SetStarNum((int)num);
				}
			}
			else
			{
				PlayWarnAnim(bPlay: false);
				foreach (SpecialEnergyBarKaTiXiYaStar star3 in StarList)
				{
					star3.SetStarNum(0);
				}
			}
		}
		foreach (SpecialEnergyBarKaTiXiYaStar star4 in StarList)
		{
			star4.Tick(delta);
		}
	}

	private void RefreshBuff()
	{
		SpecialEnergyBarInfo? bigConfig = BigConfig;
		if (bigConfig != null)
		{
			_ = bigConfig.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(BigConfig.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim == bPlay)
		{
			return;
		}
		IsPlayWarnAnim = bPlay;
		if (bPlay)
		{
			PlayTweenAnim(15);
			return;
		}
		StopTweenAnim(15);
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetAlpha(1f);
		}
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		PlayBurstAnim(curPercent >= 1f);
	}

	private void PlayBurstAnim(bool bPlay)
	{
		if (IsPlayBurstAnim != bPlay)
		{
			IsPlayBurstAnim = bPlay;
			if (bPlay && State == EState.Big)
			{
				PlayTweenAnim(16);
			}
		}
	}
}
