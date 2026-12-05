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

public class SpecialEnergyBarSuoMing : SpecialEnergyBarBase
{
	private enum EChildType
	{
		BarSlotNormal,
		BarSlotStrength,
		TexDescBg,
		TexDescMiddle,
		PnlMiddle,
		TexCircleBg,
		TexLightAdd,
		TexLight,
		AniStart,
		AniBottomGlow,
		AniBottomRes,
		Ani2SlotStrength,
		AniFinal,
		AniBlink,
		AniFinalReady
	}

	public enum EState
	{
		Normal,
		Strength,
		Final,
		Max
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSuoMing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSuoMing specialEnergyBarSuoMing = _003C_003E4__this;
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
						goto IL_014d;
					}
					specialEnergyBarSuoMing.BarItemNormal = new SpecialEnergyBarSlot();
					specialEnergyBarSuoMing.BarItemNormal.InitData(specialEnergyBarSuoMing.RoleData, specialEnergyBarSuoMing.Config);
					specialEnergyBarSuoMing.BarItemNormal.ForceHideBottomLine = true;
					val2 = specialEnergyBarSuoMing.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarSuoMing.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__25>(ref val, ref this);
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
				specialEnergyBarSuoMing.BarItemStrength = new SpecialEnergyBarSuoMingSlot();
				specialEnergyBarSuoMing.BarItemStrength.InitData(specialEnergyBarSuoMing.RoleData, specialEnergyBarSuoMing.StrengthConfig);
				specialEnergyBarSuoMing.BarItemStrength.ForceHideBottomLine = true;
				val2 = specialEnergyBarSuoMing.BarItemStrength.InitByActorAsync(((UActorComponent)specialEnergyBarSuoMing.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_014d;
				IL_014d:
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarSuoMing _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarSuoMing specialEnergyBarSuoMing = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask> { specialEnergyBarSuoMing.InitBarItem() });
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

	[StaticVariableRuleIgnore]
	private static readonly int STRENGTH_CONFIG_ID = 131201;

	private SpecialEnergyBarInfo? StrengthConfig;

	private static readonly int StateStrengthTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuomingMd10011.变形状态.进阶阶段"];

	private static readonly int StateFinalTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuomingMd10011.变形状态.终结阶段"];

	private static readonly int PrepareTriggerFinalTagId = GameplayTagDefine.EGameplayTagId["角色.R2T1SuomingMd10011.动作状态.触发电钻蓄力"];

	private static readonly EAttributeType STRENGTH_ATTR_ID = (EAttributeType)64;

	private static readonly EAttributeType MAX_STRENGTH_ATTR_ID = (EAttributeType)63;

	private EState CurState = EState.Max;

	private SpecialEnergyBarSlot? BarItemNormal;

	private SpecialEnergyBarSuoMingSlot? BarItemStrength;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	private float LastPercent;

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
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
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		StrengthConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(STRENGTH_CONFIG_ID);
	}

	protected override void AddEvents()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(StateStrengthTagId, OnStateTagChange);
		ListenForTagAddOrRemoveChanged(StateFinalTagId, OnStateTagChange);
		ListenForTagAddOrRemoveChanged(PrepareTriggerFinalTagId, OnPrepareTagChange);
		ListenForAttributeChanged(STRENGTH_ATTR_ID, OnStrengthEnergyChange);
		ListenForAttributeChanged(MAX_STRENGTH_ATTR_ID, OnStrengthEnergyChange);
	}

	private void OnStateTagChange(int tagId, bool tagExist)
	{
		RefreshState();
	}

	private void OnPrepareTagChange(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			BarItemStrength?.UpdateFinalStateRemainingPercent(1f);
			PlayTweenAnim(14);
		}
		else
		{
			if (CurState == EState.Strength)
			{
				StopTweenAnim(14);
				PlayTweenAnim(11);
			}
			if (CurState == EState.Final)
			{
				StopTweenAnim(14);
				PlayTweenAnim(12);
			}
		}
		BarItemStrength?.SetIsInPrepareState(tagExist);
	}

	protected float GetAttributePercent(EAttributeType attrId, EAttributeType maxAttrId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		float currentValue = AttributeComponent.GetCurrentValue(attrId);
		float currentValue2 = AttributeComponent.GetCurrentValue(maxAttrId);
		float result = 0f;
		if (currentValue2 > 0f)
		{
			result = currentValue / currentValue2;
		}
		return result;
	}

	private void OnStrengthEnergyChange(EAttributeType attributeId, float newValue, float oldValue)
	{
		UpdateStrengthBarStyle();
	}

	protected void UpdateStrengthBarStyle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		float attributePercent = GetAttributePercent(STRENGTH_ATTR_ID, MAX_STRENGTH_ATTR_ID);
		float attributePercent2 = GetAttributePercent((EAttributeType)Config.AttributeId, (EAttributeType)Config.MaxAttributeId);
		UUITexture? texture = GetTexture(6);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(attributePercent > 0f);
		}
		UUITexture? texture2 = GetTexture(7);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(attributePercent >= 1f && attributePercent2 >= 1f);
		}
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
		InitTweenAnim(8);
		InitTweenAnim(9);
		InitTweenAnim(10);
		InitTweenAnim(11);
		InitTweenAnim(12);
		InitTweenAnim(13);
		InitTweenAnim(14);
		PlayTweenAnim(8);
		RefreshState();
		UpdateStrengthBarStyle();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		BarItemStrength?.Tick(delta);
		RefreshBuff();
		TickWarnAnim();
		TickFinalStateRemaining();
	}

	protected void RefreshState()
	{
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(StateFinalTagId))
		{
			SetState(EState.Final);
			return;
		}
		BaseTagComponent? tagComponent2 = TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(StateStrengthTagId))
		{
			SetState(EState.Strength);
		}
		else
		{
			SetState(EState.Normal);
		}
	}

	protected void SetState(EState state)
	{
		if (CurState != state)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(state == EState.Normal);
			}
			UUIItem? item2 = GetItem(1);
			if (item2 != null)
			{
				item2.SetUIActive(state != EState.Normal);
			}
			PlayStateChangeAnim(CurState, state);
			CurState = state;
			OnBarPercentChanged();
			BarItemStrength?.SetIsInFinalState(EState.Final == state);
		}
	}

	protected void PlayStateChangeAnim(EState oldState, EState newState)
	{
		if (oldState != EState.Max && newState == EState.Normal)
		{
			StopTweenAnim(11);
			StopTweenAnim(12);
			StopTweenAnim(9);
			PlayTweenAnim(10);
		}
		if (newState == EState.Strength)
		{
			StopTweenAnim(14);
			StopTweenAnim(10);
			StopTweenAnim(12);
			StopTweenAnim(8);
			if (LastPercent < 1f && oldState == EState.Normal)
			{
				PlayTweenAnim(9);
			}
			PlayTweenAnim(11);
		}
		if (newState == EState.Final)
		{
			StopTweenAnim(14);
			StopTweenAnim(10);
			StopTweenAnim(11);
			StopTweenAnim(8);
			PlayTweenAnim(12);
		}
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		if (CurState == EState.Normal)
		{
			if (LastPercent < 1f && curPercent >= 1f)
			{
				StopTweenAnim(8);
				PlayTweenAnim(9);
			}
			if (LastPercent >= 1f && curPercent < 1f)
			{
				StopTweenAnim(9);
				PlayTweenAnim(8);
			}
		}
		else
		{
			UpdateStrengthBarStyle();
		}
		LastPercent = curPercent;
	}

	private void TickWarnAnim()
	{
		bool bPlay = CurState == EState.Final && Buff != null && Buff.GetRemainDuration() < StrengthConfig.ExtraFloatParams[0];
		PlayWarnAnim(bPlay);
	}

	private void TickFinalStateRemaining()
	{
		if (CurState == EState.Final)
		{
			float percent = 0f;
			if (CurState == EState.Final && Buff != null && Buff.Duration > 0f)
			{
				percent = Buff.GetRemainDuration() / Buff.Duration;
			}
			BarItemStrength?.UpdateFinalStateRemainingPercent(percent);
		}
	}

	private void RefreshBuff()
	{
		if (CurState != EState.Final || (Buff != null && BuffComponent?.GetBuffByHandle(BuffHandle) != null))
		{
			return;
		}
		SpecialEnergyBarInfo? strengthConfig = StrengthConfig;
		if (strengthConfig != null)
		{
			_ = strengthConfig.BuffId;
			if (true && StrengthConfig.BuffId != 0L)
			{
				Buff = BuffComponent?.GetBuffById(StrengthConfig.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}

	private void PlayWarnAnim(bool bPlay)
	{
		if (IsPlayWarnAnim != bPlay)
		{
			IsPlayWarnAnim = bPlay;
			if (bPlay)
			{
				PlayTweenAnim(13);
				return;
			}
			StopTweenAnim(13);
			GetItem(0).SetAlpha(1f);
			GetItem(1).SetAlpha(1f);
		}
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(13);
		base.ClearAllTweenAnim();
	}

	static SpecialEnergyBarSuoMing()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
	}
}
