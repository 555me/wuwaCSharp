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

public class SpecialEnergyBarZanni : SpecialEnergyBarBase
{
	private enum EState
	{
		Normal,
		Morph
	}

	private enum EChildType
	{
		SlotBarItemNormal,
		BarSprite,
		ActivateItem,
		SlotBarItemMorph,
		ArrowItem,
		NormalItem,
		MorphItem,
		AniMorphIn,
		AniMorphOut,
		AnimDriveIn,
		AnimDriveOut,
		AnimWarning,
		DarkLeftItem,
		DarkRightItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarZanni _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarZanni specialEnergyBarZanni = _003C_003E4__this;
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
						goto IL_019b;
					}
					specialEnergyBarZanni.BarItemNormal = new SpecialEnergyBarZanniSlot();
					specialEnergyBarZanni.BarItemNormal.InitData(specialEnergyBarZanni.RoleData, specialEnergyBarZanni.Config);
					specialEnergyBarZanni.BarItemNormal.ForceHideBottomLine = true;
					specialEnergyBarZanni.BarItemNormal.BottomLineLight = specialEnergyBarZanni.GetItem(2);
					specialEnergyBarZanni.BarItemNormal.DarkItemList.Add(specialEnergyBarZanni.GetItem(12));
					specialEnergyBarZanni.BarItemNormal.DarkItemList.Add(specialEnergyBarZanni.GetItem(13));
					val2 = specialEnergyBarZanni.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarZanni.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__16>(ref val, ref this);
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
				specialEnergyBarZanni.BarItemMorph = new SpecialEnergyBarZanniSlot();
				specialEnergyBarZanni.BarItemMorph.InitData(specialEnergyBarZanni.RoleData, specialEnergyBarZanni.MorphConfig);
				specialEnergyBarZanni.BarItemMorph.ForceHideBottomLine = true;
				specialEnergyBarZanni.BarItemMorph.FullEffectWhenEnable = true;
				val2 = specialEnergyBarZanni.BarItemMorph.InitByActorAsync(((UActorComponent)specialEnergyBarZanni.GetItem(3)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_019b;
				IL_019b:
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
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarZanni _003C_003E4__this;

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
			SpecialEnergyBarZanni specialEnergyBarZanni = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarZanni.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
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

	private const int MORPH_CONFIG_ID = 150701;

	private SpecialEnergyBarInfo? MorphConfig;

	private SpecialEnergyBarZanniSlot? BarItemNormal;

	private SpecialEnergyBarZanniSlot? BarItemMorph;

	private EState CurState;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	private bool InDrive;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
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
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		MorphConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(150701);
		AttributeId = (EAttributeType)MorphConfig.AttributeId;
		MaxAttributeId = (EAttributeType)MorphConfig.MaxAttributeId;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1ZanniMd10011.技能标识.认真状态"], OnMorphTagChange);
	}

	private void OnMorphTagChange(int tagId, bool tagExist)
	{
		SetState(tagExist ? EState.Morph : EState.Normal);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__16))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		InitTweenAnim(7);
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		RefreshState(isStart: true);
		OnBarPercentChanged();
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(11);
		base.ClearAllTweenAnim();
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount(curPercent);
		}
		bool flag = curPercent >= MorphConfig.ExtraFloatParams[1];
		if (InDrive != flag)
		{
			InDrive = flag;
			PlayTweenAnim(flag ? 9 : 10);
		}
	}

	private void RefreshState(bool isStart = false)
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1ZanniMd10011.技能标识.认真状态"]))
		{
			SetState(EState.Morph, isStart);
		}
		else
		{
			SetState(EState.Normal, isStart);
		}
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
			if (isStart)
			{
				UUIItem? item3 = GetItem(5);
				if (item3 != null)
				{
					item3.SetUIActive(true);
				}
				UUIItem? item4 = GetItem(6);
				if (item4 != null)
				{
					item4.SetUIActive(false);
				}
			}
			else
			{
				PlayTweenAnim(8);
			}
			break;
		case EState.Morph:
			if (isStart)
			{
				UUIItem? item = GetItem(5);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = GetItem(6);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
			}
			else
			{
				PlayTweenAnim(7);
			}
			break;
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		BarItemMorph?.Tick(delta);
		if (CurState == EState.Normal)
		{
			PlayWarnAnim(bPlay: false);
			return;
		}
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		if (Buff != null)
		{
			PlayWarnAnim(Buff.GetRemainDuration() < MorphConfig.ExtraFloatParams[0]);
		}
	}

	private void RefreshBuff()
	{
		SpecialEnergyBarInfo? morphConfig = MorphConfig;
		if (morphConfig != null)
		{
			_ = morphConfig.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(MorphConfig.BuffId);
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
			PlayTweenAnim(11);
			return;
		}
		StopTweenAnim(11);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}
}
