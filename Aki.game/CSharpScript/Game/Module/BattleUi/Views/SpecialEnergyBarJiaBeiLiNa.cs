using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarJiaBeiLiNa : SpecialEnergyBarBase
{
	private enum EChildType
	{
		MorphItem,
		SlotBarItemMorph,
		MorphExtraBarSprite,
		MorphExtraBarLightItem,
		NormalItem,
		SlotBarItemNormal,
		ExtraBarSprite,
		ExtraBarLightItem,
		AniDefault,
		AniRed,
		AniBlue,
		AniMorphIn,
		AniMorphOut,
		MorphEffect
	}

	private enum EState
	{
		Normal,
		Morph
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarJiaBeiLiNa _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarJiaBeiLiNa specialEnergyBarJiaBeiLiNa = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0164;
					}
					specialEnergyBarJiaBeiLiNa.BarItemNormal = new SpecialEnergyBarJiaBeiLiNaSlot();
					specialEnergyBarJiaBeiLiNa.BarItemNormal.InitData(specialEnergyBarJiaBeiLiNa.RoleData, specialEnergyBarJiaBeiLiNa.Config);
					specialEnergyBarJiaBeiLiNa.BarItemNormal.ForceHideBottomLine = true;
					specialEnergyBarJiaBeiLiNa.BarItemNormal.PercentCallback = specialEnergyBarJiaBeiLiNa.OnPercentCallback;
					val2 = specialEnergyBarJiaBeiLiNa.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarJiaBeiLiNa.GetItem(5)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				specialEnergyBarJiaBeiLiNa.BarItemMorph = new SpecialEnergyBarJiaBeiLiNaMorphSlot();
				specialEnergyBarJiaBeiLiNa.BarItemMorph.InitData(specialEnergyBarJiaBeiLiNa.RoleData, specialEnergyBarJiaBeiLiNa.MorphConfig, needInitKeyItem: false);
				specialEnergyBarJiaBeiLiNa.BarItemMorph.ForceHideBottomLine = true;
				val2 = specialEnergyBarJiaBeiLiNa.BarItemMorph.InitByActorAsync(((UActorComponent)specialEnergyBarJiaBeiLiNa.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0164;
				IL_0164:
				val.GetResult();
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

		public SpecialEnergyBarJiaBeiLiNa _003C_003E4__this;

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
			SpecialEnergyBarJiaBeiLiNa specialEnergyBarJiaBeiLiNa = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarJiaBeiLiNa.InitBarItem();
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

	private const int MORPH_CONFIG_ID = 120801;

	private const int SUB_CONFIG_ID = 120802;

	[StaticVariableRuleIgnore]
	private static readonly int MorphTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1CalbrenaMd10011.状态标识.强化状态"];

	private const int EXTRA_SUB_BUFF_ID = 1208003423;

	private SpecialEnergyBarInfo? MorphConfig;

	private SpecialEnergyBarInfo? SubConfig;

	private SpecialEnergyBarJiaBeiLiNaSlot? BarItemNormal;

	private SpecialEnergyBarJiaBeiLiNaMorphSlot? BarItemMorph;

	private EState CurState;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool ShowSubBar;

	private float SubBarPercent = -1f;

	private readonly bool[] FullStateList = new bool[2];

	protected override void OnRegisterComponent()
	{
		int num = 14;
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
		span[num2] = (6, typeof(UUISprite));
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
		span[num2] = (13, typeof(UUINiagara));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		MorphConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(120801);
		SubConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(120802);
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(MorphTagId, OnMorphTagChange);
		ListenForTagAddOrRemoveChanged(SubConfig.KeyEnableTagId, OnSubTagChange);
	}

	private void OnMorphTagChange(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Morph : EState.Normal);
	}

	private void OnSubTagChange(int tagId, bool tagExist)
	{
		ShowSubBar = tagExist;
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

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__22))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		PlayTweenAnim(8);
		for (int i = 0; i < FullStateList.Length; i++)
		{
			if (FullStateList[i])
			{
				PlayTweenAnim((i == 0) ? 9 : 10);
			}
		}
		RefreshState(isStart: true);
		OnBarPercentChanged();
		RefreshSubBarPercent(isStart: true);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		UUINiagara? uiNiagara = GetUiNiagara(13);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	private void RefreshSubBarPercent(bool isStart = false)
	{
		float num = 0f;
		if (ShowSubBar)
		{
			if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
			{
				RefreshBuff();
			}
			if (Buff != null)
			{
				num = Buff.GetRemainDuration() / Buff.Duration;
			}
		}
		if (num != SubBarPercent || isStart)
		{
			SubBarPercent = num;
			UUISprite? sprite = GetSprite(6);
			if (sprite != null)
			{
				sprite.SetFillAmount(num);
			}
			UUISprite? sprite2 = GetSprite(2);
			if (sprite2 != null)
			{
				sprite2.SetFillAmount(num);
			}
			UUIItem? item = GetItem(7);
			if (item != null)
			{
				item.SetAnchorOffsetX(320f * (num - 0.5f));
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetAnchorOffsetX(289f * (num - 0.5f));
			}
		}
	}

	private void RefreshState(bool isStart = false)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(MorphTagId))
		{
			SetState(EState.Morph, isStart);
		}
		else
		{
			SetState(EState.Normal, isStart);
		}
		ShowSubBar = TagComponent?.HasTag(SubConfig.KeyEnableTagId) ?? false;
	}

	private void SetState(EState state, bool isStart = false)
	{
		if (state == CurState && !isStart)
		{
			return;
		}
		CurState = state;
		switch (CurState)
		{
		case EState.Normal:
			if (!isStart)
			{
				StopTweenAnim(11);
				PlayTweenAnim(12);
			}
			break;
		case EState.Morph:
			if (!isStart)
			{
				StopTweenAnim(12);
			}
			PlayTweenAnim(11);
			break;
		}
	}

	private void OnPercentCallback(int index, float percent)
	{
		bool flag = percent >= 1f;
		if (FullStateList[index] != flag)
		{
			FullStateList[index] = flag;
			if (flag)
			{
				PlayTweenAnim((index == 0) ? 9 : 10);
			}
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		BarItemMorph?.Tick(delta);
		RefreshSubBarPercent();
	}

	private void RefreshBuff()
	{
		SpecialEnergyBarInfo? subConfig = SubConfig;
		if (subConfig != null)
		{
			_ = subConfig.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(1208003423L) ?? BuffComponent?.GetBuffById(SubConfig.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}
}
