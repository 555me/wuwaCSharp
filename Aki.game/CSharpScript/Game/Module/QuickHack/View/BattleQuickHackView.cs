using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ComboTimeline;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuickHack.View;

public class BattleQuickHackView : QuickHackViewBase
{
	private class EComponentType
	{
		public const int RamTitleText = 0;

		public const int RamBarLayout = 1;

		public const int RamItem = 2;

		public const int TipItem = 3;

		public const int TipText = 4;

		public const int SkillPanelLayout = 5;

		public const int SkillItem = 6;

		public const int InfoPanelItem = 7;

		public const int InfoTitleText = 8;

		public const int InfoTagBgSprite = 9;

		public const int InfoTagText = 10;

		public const int InfoDurationText = 11;

		public const int InfoUploadText = 12;

		public const int InfoDescText = 13;

		public const int DurationLimitItem = 14;

		public const int DurationLimitText = 15;

		public const int DurationLimitBarSprite = 16;

		public const int UseSkillButton = 17;

		public const int FinishButton = 18;

		public const int UnlockItem = 19;

		public const int LockItem = 20;

		public const int TargetItem = 21;

		public const int RamSpriteDarkBlue = 22;

		public const int RamSpriteBlue = 23;

		public const int RamSpriteRedA = 24;

		public const int RamSpriteRedB = 25;

		public const int UseSkillLongPressItem = 26;

		public const int UseSkillKeyItem = 27;

		public const int UseSkillNiagaraItem = 28;

		public const int InfoLineItem = 29;

		public const int SkillItem2 = 30;

		public const int SkillItem3 = 31;

		public const int SkillItem4 = 32;

		public const int SkillItem5 = 33;

		public const int SkillItem6 = 34;

		public const int SkillItem7 = 35;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleQuickHackView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleQuickHackView battleQuickHackView = _003C_003E4__this;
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
						goto IL_00e9;
					}
					val2 = ((QuickHackViewBase)battleQuickHackView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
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
				battleQuickHackView.UseSkillLongPressItem = new BattleQuickHackLongPressItem();
				val2 = battleQuickHackView.UseSkillLongPressItem.CreateThenShowByActorAsync(((UActorComponent)battleQuickHackView.GetItem(26)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_00e9;
				IL_00e9:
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

	private BattleQuickHackLongPressItem? UseSkillLongPressItem;

	private bool HasLockOnTarget;

	private bool IsUseSkillPressed;

	private TimerHandle? UseSkillLongPressTimer;

	private int AutoUseSkillLongPressTime;

	private int TryExitLongPressTime;

	public BattleQuickHackView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 36;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUISprite));
		num2++;
		span[num2] = (23, typeof(UUISprite));
		num2++;
		span[num2] = (24, typeof(UUISprite));
		num2++;
		span[num2] = (25, typeof(UUISprite));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIItem));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		num2++;
		span[num2] = (33, typeof(UUIItem));
		num2++;
		span[num2] = (34, typeof(UUIItem));
		num2++;
		span[num2] = (35, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override int GetUiComponentType(EQuickHackUiType uiType)
	{
		return uiType switch
		{
			EQuickHackUiType.RamItem => 2, 
			EQuickHackUiType.SkillPanelLayout => 5, 
			EQuickHackUiType.RamTitleText => 0, 
			EQuickHackUiType.TipItem => 3, 
			EQuickHackUiType.TipText => 4, 
			EQuickHackUiType.InfoTitleText => 8, 
			EQuickHackUiType.InfoTagText => 10, 
			EQuickHackUiType.InfoDescText => 13, 
			EQuickHackUiType.InfoDurationText => 11, 
			EQuickHackUiType.InfoUploadText => 12, 
			EQuickHackUiType.DurationLimitItem => 14, 
			EQuickHackUiType.DurationLimitText => 15, 
			EQuickHackUiType.DurationLimitBarSprite => 16, 
			EQuickHackUiType.TargetItem => 21, 
			EQuickHackUiType.RamSpriteDarkBlue => 22, 
			EQuickHackUiType.RamSpriteBlue => 23, 
			EQuickHackUiType.RamSpriteRedA => 24, 
			EQuickHackUiType.RamSpriteRedB => 25, 
			EQuickHackUiType.UseSkillKeyItem => 27, 
			EQuickHackUiType.InfoLineItem => 29, 
			_ => -1, 
		};
	}

	protected override void RefreshInput(bool enable)
	{
		if (enable)
		{
			EventSystem.Instance.Add<string, bool>(EEventName.OnComboTimelineReplayInput, OnReplayInput);
			UUIButtonComponent? button = GetButton(17);
			button.OnPointDownCallBack.Bind((Action)OnUseSkillButtonPress);
			button.OnPointUpCallBack.Bind((Action)OnUseSkillButtonRelease);
			button.OnPointCancelCallBack.Bind((Action)OnUseSkillButtonRelease);
			InputDistributeController.Instance.BindAxis("WheelAxis", OnInputWheelAxis);
		}
		else
		{
			EventSystem.Instance.Remove(EEventName.OnComboTimelineReplayInput, (Delegate)new Action<string, bool>(OnReplayInput));
			UseSkillRelease();
			UUIButtonComponent? button2 = GetButton(17);
			((FScriptDelegate)button2.OnPointDownCallBack).Unbind();
			((FScriptDelegate)button2.OnPointUpCallBack).Unbind();
			((FScriptDelegate)button2.OnPointCancelCallBack).Unbind();
			InputDistributeController.Instance.UnBindAxis("WheelAxis", OnInputWheelAxis);
		}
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

	protected override void OnStart()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		AutoUseSkillLongPressTime = ConfigCommonParamById.GetIntConfig("QuickHackAutoUseSkillLongPressTime").GetValueOrDefault();
		TryExitLongPressTime = ConfigCommonParamById.GetIntConfig("QuickHackTryExitLongPressTime").GetValueOrDefault();
		((ULGUIBehaviour)GetButton(18)).RootUIComp.Get().SetUIActive(false);
		base.OnStart();
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		HasLockOnTarget = (QuickHackModel.Instance.TargetSelector?.GetLockTargetInfo())?.HackType.HasValue ?? false;
		RefreshUseSkillLongPressMode(HasLockOnTarget);
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		UseSkillLongPressItem?.Update(delta);
		bool flag = (QuickHackModel.Instance.TargetSelector?.GetLockTargetInfo())?.HackType.HasValue ?? false;
		if (HasLockOnTarget != flag)
		{
			HasLockOnTarget = flag;
			RefreshUseSkillLongPressMode(flag);
		}
	}

	protected override bool ShouldShowTargetItem()
	{
		return false;
	}

	protected override string GetSelectSkillAudioPath()
	{
		return "play_role_lucy_bat_burst01_qh_select";
	}

	protected override List<UUIItem> GetSkillItems()
	{
		return new List<UUIItem>
		{
			GetItem(6),
			GetItem(30),
			GetItem(31),
			GetItem(32),
			GetItem(33),
			GetItem(34),
			GetItem(35)
		};
	}

	protected override string[] GetInputDistributeTags()
	{
		return new string[4] { "FightInputRoot.FightInput.ActionInput", "FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", "UiInputRoot.MouseInputTag", "UiInputRoot.Navigation" };
	}

	protected override bool UseCurrentSkill()
	{
		bool flag = base.UseCurrentSkill();
		if (flag)
		{
			AudioSystem.Instance.PostEvent("play_role_lucy_bat_burst01_qh_scanning");
		}
		return flag;
	}

	protected override bool CanRespondToPlayerInput()
	{
		return !ComboTimelineReplayController.IsReplaying;
	}

	private void OnUseSkillButtonPress()
	{
		if (CanRespondToPlayerInput())
		{
			UseSkillPress();
		}
	}

	private void OnUseSkillButtonRelease()
	{
		if (CanRespondToPlayerInput())
		{
			UseSkillRelease();
		}
	}

	private void OnInputWheelAxis(string name, float value, InputIdentification inputIdentification)
	{
		if (CanRespondToPlayerInput() && value != 0f)
		{
			AudioSystem.Instance.PostEvent("play_role_lucy_bat_burst01_qh_select");
			QuickHackController.Instance.SelectNextSkill(value < 0f, checkSkillCanUse: false);
		}
	}

	private void RefreshUseSkillLongPressMode(bool hasLockOnTarget)
	{
		UseSkillLongPressItem?.SetActive(!hasLockOnTarget);
		GetItem(28).SetUIActive(hasLockOnTarget);
		if (UseSkillLongPressTimer != null)
		{
			UseSkillLongPress();
		}
	}

	private void UseSkillPress()
	{
		QuickHackModel instance = QuickHackModel.Instance;
		if (IsUseSkillPressed || !instance.IsQuickHacking || instance.IsInteractFinish)
		{
			return;
		}
		IsUseSkillPressed = true;
		if (!QuickHackController.Instance.CheckRamEnoughUseAnySkill())
		{
			QuickHackController.Instance.InteractFinish();
			return;
		}
		if (UseCurrentSkill())
		{
			QuickHackController.Instance.SelectNextSkill(isForward: true, checkSkillCanUse: true);
		}
		UseSkillLongPress();
	}

	private void UseSkillLongPress()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		UseSkillLongPressItem?.StopLongPress();
		TimerHandle? useSkillLongPressTimer = UseSkillLongPressTimer;
		if (useSkillLongPressTimer != null)
		{
			useSkillLongPressTimer.Remove();
		}
		UseSkillLongPressTimer = null;
		QuickHackModel instance = QuickHackModel.Instance;
		if (!IsUseSkillPressed || !instance.IsQuickHacking || instance.IsInteractFinish)
		{
			return;
		}
		if (HasLockOnTarget)
		{
			if (AutoUseSkillLongPressTime <= 0)
			{
				return;
			}
			UseSkillLongPressTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
			{
				if (!QuickHackController.Instance.CheckAnySkillCanUse())
				{
					TimerHandle? useSkillLongPressTimer2 = UseSkillLongPressTimer;
					if (useSkillLongPressTimer2 != null)
					{
						useSkillLongPressTimer2.Remove();
					}
					UseSkillLongPressTimer = null;
					QuickHackController.Instance.InteractFinish();
				}
				else
				{
					UseCurrentSkill();
					QuickHackController.Instance.SelectNextSkill(isForward: true, checkSkillCanUse: true);
				}
			}), (float)AutoUseSkillLongPressTime, 1f, (Stat)null, (string)null, true);
		}
		else
		{
			if (TryExitLongPressTime <= 0)
			{
				return;
			}
			UseSkillLongPressItem?.StartLongPress(TryExitLongPressTime);
			UseSkillLongPressTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				UseSkillLongPressTimer = null;
				if (!QuickHackController.Instance.CheckAnySkillCanUse())
				{
					QuickHackController.Instance.InteractFinish();
				}
			}), (float)TryExitLongPressTime, (Stat)null, (string)null, true, 1f);
		}
	}

	private void UseSkillRelease()
	{
		IsUseSkillPressed = false;
		UseSkillLongPressItem?.StopLongPress();
		TimerHandle? useSkillLongPressTimer = UseSkillLongPressTimer;
		if (useSkillLongPressTimer != null)
		{
			useSkillLongPressTimer.Remove();
		}
		UseSkillLongPressTimer = null;
	}

	private void OnReplayInput(string actionName, bool isPressed)
	{
		if (!(actionName != "攻击"))
		{
			if (isPressed)
			{
				UseSkillPress();
			}
			else
			{
				UseSkillRelease();
			}
		}
	}
}
