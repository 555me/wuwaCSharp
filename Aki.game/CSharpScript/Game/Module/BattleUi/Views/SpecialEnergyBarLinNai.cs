using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLinNai : SpecialEnergyBarBase
{
	private class NeedleNumber
	{
		private bool IsTargetMode = true;

		private float Current;

		private readonly List<float> Targets = new List<float>();

		private int TargetIndex;

		private float SpeedInner = 1f;

		private float SpeedNext = 1f;

		private bool NeedUpdate;

		public float Speed => SpeedInner;

		public void SetTargetMode(bool b)
		{
			IsTargetMode = b;
		}

		public void ResetTarget(float t1, float? t2 = null)
		{
			TargetIndex = 0;
			Targets.Clear();
			Targets.Add(t1);
			if (t2.HasValue)
			{
				Targets.Add(t2.Value);
			}
			SpeedInner = Math.Abs(SpeedInner);
		}

		public void SetSpeed(float v, bool force = false)
		{
			if (IsTargetMode)
			{
				v = Math.Abs(v);
			}
			SpeedNext = v;
			if (force || !IsTargetMode || (IsTargetMode && (IsDone() || v != 0f)))
			{
				SpeedInner = v;
			}
		}

		public void SetCurrent(float v)
		{
			NeedUpdate = Current != v;
			Current = v;
		}

		public void ForceTo(float v)
		{
			SetCurrent(v);
			if (IsTargetMode)
			{
				ResetTarget(v);
			}
		}

		public void Restart()
		{
			if (!IsTargetMode)
			{
				SetCurrent(MathCommon.Clamp(Current, 0f, 1f));
			}
		}

		public bool IsDone()
		{
			if (IsTargetMode)
			{
				if (!NeedUpdate)
				{
					return TargetIndex >= Targets.Count;
				}
				return false;
			}
			if (!NeedUpdate)
			{
				if (SpeedInner != 0f && !(Current < 0f))
				{
					return Current > 1f;
				}
				return true;
			}
			return false;
		}

		public void Tick(float delta)
		{
			if (IsTargetMode)
			{
				if (TargetIndex >= Targets.Count)
				{
					return;
				}
				float num = Targets[TargetIndex];
				int num2 = Math.Sign(num - Current);
				Current += (float)num2 * SpeedInner * delta;
				if ((num2 > 0 && Current >= num) || (num2 < 0 && Current <= num))
				{
					Current = num;
					SpeedInner = SpeedNext;
					TargetIndex++;
				}
			}
			else
			{
				Current += SpeedInner * delta;
			}
			NeedUpdate = false;
		}

		public float Get()
		{
			return Current;
		}
	}

	private enum EState
	{
		PaintState,
		EnergyState,
		JumpState
	}

	private enum EChildType
	{
		RechareBar,
		ArtTxtBlack,
		ArtTxtLight,
		PnlLight,
		PnlWheel,
		SlotBarItem,
		SubWheel,
		SubWheelBgL,
		SubWheelBgR,
		PnlSlot1,
		PnlSlot1Hor1,
		PnlSlot1Hor1Dot,
		PnlSlot1Hor2,
		PnlSlot1Hor2Dot,
		PnlSlot1Hor3,
		PnlSlot1Hor3Dot,
		SprLine1,
		SprLine2,
		PnlNeedle,
		FxSprLine1,
		FxSprLine2,
		FxNiaJump1,
		FxNiaJump2,
		RechareBarBg,
		AnimStartA,
		AnimStartB,
		AnimStartC,
		AnimNl1,
		AnimNl2,
		AnimNl3,
		AnimStartC2A,
		AnimBMax,
		AnimAMax,
		AnimNlOut1,
		AnimNlOut2,
		AnimNlOut3,
		AnimStartA2C,
		AnimEKeyIn,
		AnimEKeyOut,
		MaxCount
	}

	private enum EEnergySpeedPhase2 : long
	{
		Life0 = 15090000104L,
		Life6 = 15090000129L
	}

	private enum EEnergySpeedPhase3 : long
	{
		Life0Sub = 15090000141L,
		Life0Add = 15090000142L,
		Life6Sub = 15090000148L,
		Life6Add = 15090000149L
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLinNai _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarLinNai specialEnergyBarLinNai = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarLinNai.BarSlot = new SpecialEnergyBarLinNaiSlot();
					specialEnergyBarLinNai.BarSlot.InitData(specialEnergyBarLinNai.RoleData, specialEnergyBarLinNai.Config);
					specialEnergyBarLinNai.BarSlot.OwnerLogic = specialEnergyBarLinNai;
					specialEnergyBarLinNai.BarSlot.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarLinNai.BarSlot.InitByActorAsync(((UActorComponent)specialEnergyBarLinNai.GetItem(5)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__50>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarLinNai _003C_003E4__this;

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
			SpecialEnergyBarLinNai specialEnergyBarLinNai = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = specialEnergyBarLinNai.InitBarItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__49>(ref val2, ref this);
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

	private const EAttributeType PAINT_ATTR_ID = (EAttributeType)64;

	private const EAttributeType PAINT_MAX_ATTR_ID = (EAttributeType)63;

	private const EAttributeType ENERGY_ATTR_ID = (EAttributeType)62;

	private const EAttributeType ENERGY_MAX_ATTR_ID = (EAttributeType)61;

	private const EAttributeType JUMP_ATTR_ID = (EAttributeType)66;

	private const int SPACEBTN_CONFIG = 150901;

	private const int E_SPACEBTN_CONFIG = 150902;

	private const float ENERGY_DELTA_SEC = 0.2f;

	private const int CHECK_LOST_MOVETAG = 50;

	[StaticVariableRuleIgnore]
	private static readonly int MoveTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.加速度值0"];

	[StaticVariableRuleIgnore]
	private static readonly int DashTag = GameplayTagDefine.EGameplayTagId["行为状态.动作状态.冲刺"];

	[StaticVariableRuleIgnore]
	private static readonly int SubSpeedTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.减速度值0"];

	[StaticVariableRuleIgnore]
	private static readonly int Life6Tag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.共鸣.共鸣6"];

	[StaticVariableRuleIgnore]
	private static readonly int SkateTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.轮滑状态"];

	[StaticVariableRuleIgnore]
	private static readonly int EnergyTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.轮滑蓄力"];

	[StaticVariableRuleIgnore]
	private static readonly int EKeyCooldownTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.下砸冷却"];

	[StaticVariableRuleIgnore]
	private static readonly int EKeyHighlightTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.飞跃下砸按钮高亮"];

	[StaticVariableRuleIgnore]
	private static readonly int EKeyActiveTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.激活飞跃下砸标记"];

	[StaticVariableRuleIgnore]
	private static readonly int SpaceHighlightTag = GameplayTagDefine.EGameplayTagId["角色.LinnaiMd10011.常态.跳跃按钮高亮"];

	private SpecialEnergyBarLinNaiSlot? BarSlot;

	private EState CurState;

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private int DurationC2A = 300;

	private TimerHandle? TimerStartA;

	private bool PlayedStartA;

	private float LastPaintPercent;

	private float TargetEnergyPct;

	private readonly NeedleNumber NeedleFx = new NeedleNumber();

	private bool IsEnergySpeedDirty;

	private bool PendingMoveFlag;

	private TimerHandle? TimerMoveFlag;

	private readonly Dictionary<int, int> LastJumpValueMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> JumpAnimAddMap = new Dictionary<int, int>
	{
		{ 1, 27 },
		{ 2, 28 },
		{ 3, 29 }
	};

	private readonly Dictionary<int, int> JumpAnimReduceMap = new Dictionary<int, int>
	{
		{ 1, 33 },
		{ 2, 34 },
		{ 3, 35 }
	};

	private bool IsInCdFx;

	protected override void OnRegisterComponent()
	{
		Dictionary<int, Type> dictionary = new Dictionary<int, Type>
		{
			[0] = typeof(UUITexture),
			[23] = typeof(UUITexture),
			[1] = typeof(UUIArtText),
			[2] = typeof(UUIArtText),
			[6] = typeof(UUISliderComponent)
		};
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 39; i++)
		{
			ComponentRegisterInfos.Add((i, dictionary.TryGetValue(i, out var value) ? value : typeof(UUIItem)));
		}
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		ConfigList.Add(Config);
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(150901));
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(150902));
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForAttributeChanged((EAttributeType)62, AttributeChanged1);
		ListenForAttributeChanged((EAttributeType)66, AttributeChanged2);
		ListenForTagAddOrRemoveChanged(SkateTag, OnTagChanged);
		ListenForTagAddOrRemoveChanged(EnergyTag, OnTagChanged);
		ListenForTagAddOrRemoveChanged(SubSpeedTag, OnSpeedTagChanged);
		ListenForTagAddOrRemoveChanged(MoveTag, OnSpeedTagChanged);
		ListenForTagAddOrRemoveChanged(Life6Tag, OnSpeedTagChanged);
		ListenForTagAddOrRemoveChanged(EKeyCooldownTag, OnEkeyTagChanged);
		ListenForTagAddOrRemoveChanged(EKeyHighlightTag, OnBtnTagChanged);
		ListenForTagAddOrRemoveChanged(EKeyActiveTag, OnBtnTagChanged);
		ListenForTagAddOrRemoveChanged(SpaceHighlightTag, OnBtnSpaceStateChanged);
	}

	private void AttributeChanged1(EAttributeType attributeId, float newValue, float oldValue)
	{
		UpdateEnergyValue(newValue);
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)61);
		if ((double)(Math.Abs(newValue - oldValue) / currentValue) > 0.3)
		{
			NeedleFx.ForceTo(newValue / currentValue);
			IsEnergySpeedDirty = true;
		}
		else if ((CurState == EState.EnergyState && (double)Math.Abs(NeedleFx.Get() - newValue / currentValue) > 0.2) || (CurState == EState.JumpState && (double)Math.Abs(NeedleFx.Get() - newValue / currentValue) > 0.1))
		{
			NeedleFx.ForceTo(newValue / currentValue);
			IsEnergySpeedDirty = true;
		}
	}

	private void AttributeChanged2(EAttributeType attributeId, float newValue, float oldValue)
	{
		UpdateJumpValue(newValue);
	}

	private void OnTagChanged(int tagId, bool tagExist)
	{
		RefreshState();
	}

	private void OnBtnSpaceStateChanged(int tagId, bool tagExist)
	{
		SwitchKeyItem();
	}

	private void OnBtnTagChanged(int tagId, bool tagExist)
	{
		SwitchKeyItem();
	}

	private void OnEkeyTagChanged(int tagId, bool tagExist)
	{
		RefreshInCdFx(force: true);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__49))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__50))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		base.OnStart();
		for (int i = 24; i <= 38; i++)
		{
			InitTweenAnim(i);
		}
		DurationC2A = (int)((TweenAnimPlayer?.GetDuration(30) ?? 0.3f) * 1000f);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshState(isStart: true);
		RefreshInCdFx(force: true);
		if (CurState == EState.PaintState)
		{
			float percent = AttributeComponent.GetCurrentValue((EAttributeType)64) / AttributeComponent.GetCurrentValue((EAttributeType)63);
			UpdatePaintPercent(percent);
		}
		else
		{
			UpdateJumpValue();
			UpdateEnergySpeed();
			TickEnergyPercent(0f);
		}
	}

	protected override void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear(stopAll: true);
		base.ClearAllTweenAnim();
	}

	protected override void OnBarPercentChanged()
	{
		float curPercent = PercentMachine.GetCurPercent();
		UpdatePaintPercent(curPercent);
	}

	private void RefreshState(bool isStart = false)
	{
		if (TagComponent.HasTag(EnergyTag))
		{
			SetState(EState.EnergyState, isStart);
		}
		else if (TagComponent.HasTag(SkateTag))
		{
			SetState(EState.JumpState, isStart);
		}
		else
		{
			SetState(EState.PaintState, isStart);
		}
	}

	private void SetState(EState state, bool isStart = false)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		if (state == CurState && !isStart)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		LastPaintPercent = 0f;
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)62);
		float currentValue2 = AttributeComponent.GetCurrentValue((EAttributeType)61);
		TweenAnimPlayer?.StopAll();
		bool flag = state == EState.PaintState;
		((UUIItem)GetArtText(2)).SetUIActive(!flag);
		switch (state)
		{
		case EState.PaintState:
		{
			PlayedStartA = false;
			float currentValue3 = AttributeComponent.GetCurrentValue((EAttributeType)64);
			float num = currentValue3 / AttributeComponent.GetCurrentValue((EAttributeType)63);
			GetSlider(6).SetValue(num, true);
			GetArtText(1).SetText("000");
			if (curState == EState.JumpState)
			{
				PlayTweenAnim(30);
				if (!(currentValue3 > 0f))
				{
					break;
				}
				TimerStartA = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					TimerStartA = null;
					if (state == EState.PaintState)
					{
						PlayedStartA = true;
						PlayTweenAnim(24);
					}
				}), (float)DurationC2A, (Stat)null, (string)null, true, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
			}
			else if (currentValue3 > 0f)
			{
				PlayedStartA = true;
				PlayTweenAnim(24);
			}
			break;
		}
		case EState.EnergyState:
			NeedleFx.SetCurrent(currentValue / currentValue2);
			IsEnergySpeedDirty = true;
			PlayTweenAnim(25);
			break;
		case EState.JumpState:
			NeedleFx.SetCurrent(currentValue / currentValue2);
			IsEnergySpeedDirty = true;
			PlayTweenAnim((curState == EState.PaintState) ? 36 : 26);
			break;
		}
		UpdateJumpValueState();
		RefreshInCdFx();
		SwitchKeyItem();
	}

	private void RefreshInCdFx(bool force = false)
	{
		bool flag = TagComponent?.HasTag(EKeyCooldownTag) ?? false;
		if (force || IsInCdFx != flag)
		{
			PlayTweenAnim(flag ? 38 : 37);
		}
		IsInCdFx = flag;
	}

	internal bool Internal_GetKeyEnable()
	{
		return GetKeyEnable();
	}

	protected override bool GetKeyEnable()
	{
		if (CurState == EState.PaintState)
		{
			return base.GetKeyEnable();
		}
		if (CurState == EState.EnergyState)
		{
			return true;
		}
		if (!TagComponent.HasTag(SpaceHighlightTag) && !TagComponent.HasTag(EKeyHighlightTag))
		{
			return TagComponent.HasTag(EKeyActiveTag);
		}
		return true;
	}

	private void SwitchKeyItem()
	{
		if (CurState == EState.JumpState)
		{
			if (TagComponent.HasTag(EKeyHighlightTag) || TagComponent.HasTag(EKeyActiveTag))
			{
				BarSlot?.SwitchKeyItem(ConfigList[2], pureHotkey: true);
				BarSlot?.RefreshKeyEnable(enable: true, bForce: true);
			}
			else
			{
				BarSlot?.SwitchKeyItem(ConfigList[1], pureHotkey: true);
				BarSlot?.RefreshKeyEnable(TagComponent.HasTag(SpaceHighlightTag), bForce: true);
			}
		}
		else
		{
			BarSlot?.SwitchKeyItem(ConfigList[0]);
			if (CurState == EState.EnergyState)
			{
				BarSlot?.RefreshKeyEnable(enable: true, bForce: true);
			}
		}
	}

	private void UpdatePaintPercent(float percent)
	{
		if (CurState != EState.EnergyState || percent == 0f)
		{
			GetSlider(6).SetValue(percent, true);
		}
		if (CurState == EState.PaintState)
		{
			if (LastPaintPercent < 1f && percent >= 1f)
			{
				PlayTweenAnim(32);
			}
			else if (!PlayedStartA && TimerStartA == null)
			{
				PlayedStartA = true;
				PlayTweenAnim(24);
			}
		}
		LastPaintPercent = percent;
	}

	private void OnSpeedTagChanged(int tagId, bool tagExist)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (tagId == MoveTag && TagComponent.HasTag(DashTag))
		{
			if (!tagExist)
			{
				PendingMoveFlag = true;
				TimerMoveFlag = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
				{
					TimerMoveFlag = null;
					PendingMoveFlag = false;
					IsEnergySpeedDirty = true;
				}), 50f, (Stat)null, (string)null, true, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
			}
			else
			{
				PendingMoveFlag = false;
			}
		}
		IsEnergySpeedDirty = true;
	}

	private void UpdateEnergySpeed()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		IsEnergySpeedDirty = false;
		Buff valueOrDefault;
		if (CurState == EState.EnergyState)
		{
			Nullable config = ConfigBuffById.GetConfig(TagComponent.HasTag(Life6Tag) ? 15090000129L : 15090000104L, true);
			int num;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = config.GetValueOrDefault();
				num = valueOrDefault.ModifierMagnitude(0);
			}
			int num2 = num;
			if ((float)Math.Abs(num2) > float.Epsilon)
			{
				float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)61);
				NeedleFx.SetSpeed((float)num2 / currentValue / 0.2f, force: true);
			}
			else
			{
				NeedleFx.SetSpeed(0.7f, force: true);
			}
			FixEnergyValue();
		}
		else
		{
			if (CurState != EState.JumpState)
			{
				return;
			}
			long num3 = 0L;
			bool flag = TagComponent.HasTag(MoveTag) || PendingMoveFlag;
			bool flag2 = TagComponent.HasTag(SubSpeedTag);
			if (flag & flag2)
			{
				FixEnergyValue();
				NeedleFx.SetSpeed(0f);
			}
			else if (flag)
			{
				num3 = (TagComponent.HasTag(Life6Tag) ? 15090000149L : 15090000142L);
			}
			else if (flag2)
			{
				num3 = (TagComponent.HasTag(Life6Tag) ? 15090000148L : 15090000141L);
			}
			else
			{
				FixEnergyValue();
				NeedleFx.SetSpeed(0f);
			}
			if (num3 != 0L)
			{
				Nullable config = ConfigBuffById.GetConfig(num3, true);
				int num4;
				if (!config.HasValue)
				{
					num4 = 0;
				}
				else
				{
					valueOrDefault = config.GetValueOrDefault();
					num4 = valueOrDefault.ModifierMagnitude(0);
				}
				int num5 = num4;
				if (num5 != 0)
				{
					float v = (float)num5 / 0.2f / AttributeComponent.GetCurrentValue((EAttributeType)61);
					NeedleFx.SetTargetMode(b: false);
					NeedleFx.SetSpeed(v);
				}
				else
				{
					FixEnergyValue();
				}
			}
		}
	}

	private void FixEnergyValue()
	{
		float targetEnergyPct = TargetEnergyPct;
		NeedleFx.SetTargetMode(b: true);
		NeedleFx.ResetTarget(targetEnergyPct);
	}

	private void UpdateEnergyValue(float curr)
	{
		float targetEnergyPct = curr / AttributeComponent.GetCurrentValue((EAttributeType)61);
		if (NeedleFx.IsDone())
		{
			NeedleFx.Restart();
		}
		TargetEnergyPct = targetEnergyPct;
		if (CurState == EState.EnergyState)
		{
			FixEnergyValue();
		}
	}

	private void TickEnergyPercent(float delta)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (CurState == EState.PaintState)
		{
			return;
		}
		if (IsEnergySpeedDirty)
		{
			UpdateEnergySpeed();
		}
		if (NeedleFx.IsDone())
		{
			return;
		}
		float num = BuffComponent?.GetTimeScale() ?? 1f;
		NeedleFx.Tick(delta * 0.001f * num);
		float num2 = NeedleFx.Get();
		num2 = MathCommon.Clamp(num2, 0f, 1f);
		float num3 = MathCommon.Lerp(0.437f, 0.562f, num2);
		if (num3 >= 0.562f)
		{
			num3 = 0.58f;
		}
		GetTexture(0).SetFillAmount(num3);
		GetTexture(23).SetFillAmount(num3);
		FRotator val = new FRotator();
		val.Yaw = MathCommon.Lerp(15f, -15f, num2);
		FRotator val2 = val;
		GetItem(18).SetUIRelativeRotation(ref val2);
		int num4 = (int)Math.Floor(AttributeComponent.GetCurrentValue((EAttributeType)61) / 100f * num2);
		GetArtText(1).SetText(num4.ToString().PadLeft(3, '0'));
		GetArtText(2).SetText(num4.ToString());
		if (TargetEnergyPct >= 1f && NeedleFx.IsDone() && CurState == EState.EnergyState)
		{
			PlayTweenAnim(31);
		}
		if (CurState == EState.EnergyState)
		{
			num2 = 1f - num2;
			float curPercent = PercentMachine.GetCurPercent();
			if ((double)Math.Abs(num2 - curPercent) > 0.2)
			{
				num2 = MathCommon.Clamp(num2, curPercent - 0.2f, curPercent + 0.2f);
			}
			GetSlider(6).SetValue(num2, true);
		}
	}

	private void UpdateJumpValue(float? value = null)
	{
		float num = value ?? AttributeComponent.GetCurrentValue((EAttributeType)66);
		if (CurState == EState.JumpState)
		{
			for (int i = 1; i <= 3; i++)
			{
				int value3;
				if ((float)i <= num)
				{
					if (!LastJumpValueMap.TryGetValue(i, out var value2) || value2 != 1)
					{
						LastJumpValueMap[i] = 1;
						PlayTweenAnim(JumpAnimAddMap[i]);
					}
				}
				else if (!LastJumpValueMap.TryGetValue(i, out value3) || value3 != -1)
				{
					LastJumpValueMap[i] = -1;
					PlayTweenAnim(JumpAnimReduceMap[i]);
				}
			}
			return;
		}
		for (int j = 1; j <= 3; j++)
		{
			if (!LastJumpValueMap.TryGetValue(j, out var value4) || value4 != -1)
			{
				LastJumpValueMap[j] = -1;
				PlayTweenAnim(JumpAnimReduceMap[j]);
			}
		}
	}

	private void UpdateJumpValueState()
	{
		UpdateJumpValue();
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(CurState == EState.JumpState);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(CurState == EState.JumpState);
		}
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetUIActive(CurState == EState.JumpState);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlot?.Tick(delta);
		TickEnergyPercent(delta);
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerStartA != null)
		{
			TimerSystem.Instance.Remove(TimerStartA);
			TimerStartA = null;
		}
		if (TimerMoveFlag != null)
		{
			TimerSystem.Instance.Remove(TimerMoveFlag);
			TimerMoveFlag = null;
		}
		base.OnBeforeDestroy();
	}
}
