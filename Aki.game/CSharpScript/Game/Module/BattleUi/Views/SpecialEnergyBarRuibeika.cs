using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarRuibeika : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PnlNor,
		PnlBarC1,
		PnlItemC1,
		PnlBarC2,
		PnlItemC2,
		SlotNor,
		PnlIconGun,
		PnlIconRifle,
		PnlUlt,
		SprUltIcon,
		SprUltBar0,
		SprUltBar1,
		SprUltBar2,
		PnlHotKey,
		AniRedGun,
		AniGreenGun,
		AniNorToUlt,
		AniUltToNor,
		AniState1Done,
		AniState1To2,
		AniState2Done,
		AniState2To3,
		AniState3Done,
		AniState3Use,
		NiaUltGun,
		PnlUltBar,
		PnlUltCdDone,
		MaxCount
	}

	private enum EState
	{
		StateGun,
		StateRifle,
		StateUlt
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarRuibeika _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarRuibeika specialEnergyBarRuibeika = _003C_003E4__this;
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
						goto IL_0130;
					}
					specialEnergyBarRuibeika.SlotItem = new SpecialEnergyBarSlotItem();
					val2 = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarRuibeika.SlotItem.CreateThenShowByActorAsync(((UActorComponent)specialEnergyBarRuibeika.GetItem(5)).GetOwner()),
						specialEnergyBarRuibeika.InitKeyItem(specialEnergyBarRuibeika.GetItem(13))
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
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
				specialEnergyBarRuibeika.InitDotItems(specialEnergyBarRuibeika.C1DotItems, EChildType.PnlItemC1, EChildType.PnlBarC1, 1);
				specialEnergyBarRuibeika.InitDotItems(specialEnergyBarRuibeika.C2DotItems, EChildType.PnlItemC2, EChildType.PnlBarC2, 2);
				val2 = ((UiPanelBase)specialEnergyBarRuibeika).OnBeforeStartAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val, ref this);
					return;
				}
				goto IL_0130;
				IL_0130:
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

	private const int BTN_ULTCONFIG = 130801;

	private const EAttributeType ENERGY_ATTR_DOT = (EAttributeType)64;

	private const EAttributeType ENERGY_MAX_ATTR_DOT = (EAttributeType)63;

	private const EAttributeType ENERGY_ATTR_ULT = (EAttributeType)66;

	private const EAttributeType ENERGY_MAX_ATTR_ULT = (EAttributeType)65;

	private SpecialEnergyBarSlotItem? SlotItem;

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private readonly List<SpecialEnergyBarRuibeikaDot> C1DotItems = new List<SpecialEnergyBarRuibeikaDot>();

	private readonly List<SpecialEnergyBarRuibeikaDot> C2DotItems = new List<SpecialEnergyBarRuibeikaDot>();

	private readonly MotorcyclePercentMachine UltCdMachine = new MotorcyclePercentMachine();

	private float EnergyMaxB = 1f;

	private float EnergyMaxC = 1f;

	private EState CurState;

	private float BarTipsWidth = 1f;

	private bool IsDoubleColorMode;

	private bool DelayedDoubleColorMode;

	private bool PendingDoubleColorModeSwitch;

	private float DurationAniUse;

	private TimerHandle? TimerHandle;

	private UUISprite? UltCdBar;

	private int UltCdDoneAnim;

	private int UltLevel;

	private bool IsUltFinalDone;

	protected override void OnRegisterComponent()
	{
		Dictionary<int, Type> dictionary = new Dictionary<int, Type>
		{
			[9] = typeof(UUISprite),
			[10] = typeof(UUISprite),
			[11] = typeof(UUISprite),
			[12] = typeof(UUISprite)
		};
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 27; i++)
		{
			ComponentRegisterInfos.Add((i, dictionary.GetValueOrDefault(i, typeof(UUIItem))));
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitDotItems(List<SpecialEnergyBarRuibeikaDot> arr, EChildType org, EChildType parent, int mode)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem((int)org);
		UUIItem item2 = GetItem((int)parent);
		for (int i = 0; i < 34; i++)
		{
			AActor actor = (AActor)((i == 0) ? ((object)((UActorComponent)item).GetOwner()) : ((object)LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2)));
			SpecialEnergyBarRuibeikaDot specialEnergyBarRuibeikaDot = new SpecialEnergyBarRuibeikaDot(mode);
			specialEnergyBarRuibeikaDot.SkipDestroyActor = true;
			specialEnergyBarRuibeikaDot.Index = i;
			specialEnergyBarRuibeikaDot.CreateByActorAsync(actor);
			arr.Add(specialEnergyBarRuibeikaDot);
		}
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.手枪状态"], onStateChanged(EState.StateGun));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.铁胆状态"], onStateChanged(EState.StateRifle));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.机枪状态"], onStateChanged(EState.StateUlt));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.强化切枪开启中"], (int tagId, bool tagExist) =>
		{
			UpdateNorDotMode(tagExist);
		});
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射一阶"], onUltLevelChanged(1));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射二阶"], onUltLevelChanged(2));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射三阶"], onUltLevelChanged(3));
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.终结一击"], (int tagId, bool tagExist) =>
		{
			if (tagExist)
			{
				TweenAnimPlayer?.PlayTweenAnim(23);
			}
		});
		EnergyMaxB = AttributeComponent.GetCurrentValue((EAttributeType)63);
		UpdateNorDot(AttributeComponent.GetCurrentValue((EAttributeType)64));
		EnergyMaxC = AttributeComponent.GetCurrentValue((EAttributeType)65);
		UpdateUltBarPercent(AttributeComponent.GetCurrentValue((EAttributeType)66));
		ListenForAttributeChanged((EAttributeType)64, (EAttributeType attrId, float newValue, float oldValue) =>
		{
			UpdateNorDot(newValue);
		});
		ListenForAttributeChanged((EAttributeType)63, (EAttributeType attrId, float newValue, float oldValue) =>
		{
			EnergyMaxB = newValue;
		});
		ListenForAttributeChanged((EAttributeType)66, (EAttributeType attrId, float newValue, float oldValue) =>
		{
			UpdateUltBarPercent(newValue);
		});
		ListenForAttributeChanged((EAttributeType)65, (EAttributeType attrId, float newValue, float oldValue) =>
		{
			EnergyMaxC = newValue;
		});
		BaseTagComponent.TTagSwitchedCallback onStateChanged(EState state)
		{
			return (int tagId, bool tagExist) =>
			{
				if (tagExist)
				{
					SetState(state);
				}
			};
		}
		BaseTagComponent.TTagSwitchedCallback onUltLevelChanged(int lv)
		{
			return (int tagId, bool tagExist) =>
			{
				if (tagExist)
				{
					UpdateUltLevel(lv);
				}
			};
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		ConfigList.Add(Config);
		ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(130801));
		BarTipsWidth = ((UUIItem)GetSprite(9)).Width;
		for (int i = 14; i <= 23; i++)
		{
			InitTweenAnim(i);
		}
		if (TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.机枪状态"]) == true)
		{
			SetState(EState.StateUlt, force: true);
		}
		else
		{
			SetState((TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.状态.铁胆状态"]) == true) ? EState.StateRifle : EState.StateGun, force: true);
		}
		OnBarPercentChanged();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveTimer();
		base.OnBeforeDestroy();
	}

	private void SetState(EState state, bool force = false)
	{
		if (CurState == state && !force)
		{
			return;
		}
		EState curState = CurState;
		CurState = state;
		if (state == EState.StateUlt)
		{
			IsUltFinalDone = false;
			SwitchKeyItem(ConfigList[1]);
			KeyItem?.RefreshKeyEnable(enable: false, bForce: true);
			if ((curState != EState.StateUlt) | force)
			{
				PlayTweenAnim(16);
			}
			UpdateUltBarPercent(AttributeComponent.GetCurrentValue((EAttributeType)66));
			UpdateUltLevel(0);
			return;
		}
		SwitchKeyItem(ConfigList[0]);
		KeyItem?.RefreshKeyEnable(GetKeyEnable(), bForce: true);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(state == EState.StateGun);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(state == EState.StateRifle);
		}
		UUIItem? item3 = GetItem(1);
		if (item3 != null)
		{
			item3.SetUIActive(!IsDoubleColorMode);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetUIActive(IsDoubleColorMode);
		}
		if ((curState == EState.StateUlt) | force)
		{
			PlayTweenAnim(17);
		}
		PlayTweenAnim((state == EState.StateGun) ? 14 : 15);
		UpdateNorDot(AttributeComponent.GetCurrentValue((EAttributeType)64), force: true);
	}

	private void SwitchKeyItem(SpecialEnergyBarInfo? cfg)
	{
		if (cfg != null)
		{
			Config = cfg;
			KeyItem?.SetConfig(cfg);
			KeyItem?.SwitchToKeyInfoList(Config.KeyInfoList);
		}
	}

	private void RemoveTimer()
	{
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}

	private void UpdateNorDotMode(bool doubleColor)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected Obj, but got Unknown
		DelayedDoubleColorMode = doubleColor;
		PendingDoubleColorModeSwitch = true;
		if (DurationAniUse == 0f)
		{
			DurationAniUse = Math.Max((C2DotItems.Count <= 0) ? 0.2f : (C2DotItems[0]?.GetAniUseDuration() ?? 0.2f), 0.2f);
		}
		TimerHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			TimerHandle = null;
			if (IsShowOrShowing)
			{
				UpdateNorDotModeInner();
			}
		}), DurationAniUse * 1000f, (Stat)null, (string)null, true, CharacterModel.Instance.InverseSelfCenteredTimeDilation);
	}

	private void UpdateNorDotModeInner()
	{
		PendingDoubleColorModeSwitch = false;
		IsDoubleColorMode = DelayedDoubleColorMode;
		RemoveTimer();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!IsDoubleColorMode);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(IsDoubleColorMode);
		}
		UpdateNorDot(AttributeComponent.GetCurrentValue((EAttributeType)64), force: true);
	}

	private void UpdateNorDot(float attrValue, bool force = false)
	{
		float num = attrValue / EnergyMaxB;
		if (PendingDoubleColorModeSwitch && num * (float)C2DotItems.Count > 1f)
		{
			UpdateNorDotModeInner();
		}
		List<SpecialEnergyBarRuibeikaDot> list = (IsDoubleColorMode ? C2DotItems : C1DotItems);
		float num2 = num * (float)list.Count;
		for (int i = 0; i < list.Count; i++)
		{
			list[i].SetVisible((float)i < num2, CurState == EState.StateGun, force);
		}
	}

	protected override void OnBarPercentChanged()
	{
		SlotItem?.UpdatePercent(PercentMachine.GetCurPercent(), GetKeyEnable());
		if (CurState != EState.StateUlt)
		{
			KeyItem?.RefreshKeyEnable(GetKeyEnable(), bForce: false);
		}
	}

	private void UpdateUltBarPercent(float attrValue)
	{
		float num = attrValue / EnergyMaxC;
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			sprite.SetFillAmount(num);
		}
		if (!IsUltFinalDone)
		{
			UUIItem? item = GetItem(24);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		UUIItem? item2 = GetItem(24);
		if (item2 != null)
		{
			item2.SetAnchorOffsetX(BarTipsWidth * (num - 0.5f));
		}
	}

	private void UpdateUltLevel(int lv)
	{
		if (UltLevel == lv)
		{
			return;
		}
		IsUltFinalDone = false;
		UltLevel = lv;
		switch (lv)
		{
		case 1:
			UltCdDoneAnim = 18;
			break;
		case 2:
			PlayTweenAnim(19);
			UltCdDoneAnim = 20;
			break;
		case 3:
			PlayTweenAnim(21);
			UltCdDoneAnim = 22;
			break;
		}
		UUISprite? sprite = GetSprite(10);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(lv == 1);
		}
		UUISprite? sprite2 = GetSprite(11);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(lv == 2);
		}
		UUISprite? sprite3 = GetSprite(12);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(lv == 3);
		}
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(lv != 3);
		}
		UUIItem? item2 = GetItem(26);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		if (lv > 0)
		{
			UltCdMachine.Init(0f, 1000f);
			UltCdMachine.SetTargetPercent(1f);
			UltCdBar = GetSprite(10 + lv - 1);
			UUISprite? ultCdBar = UltCdBar;
			if (ultCdBar != null)
			{
				ultCdBar.SetFillAmount(0f);
			}
			KeyItem?.RefreshKeyEnable(enable: false, bForce: true);
		}
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		if (!UltCdMachine.Update(delta))
		{
			return;
		}
		UUISprite? ultCdBar = UltCdBar;
		if (ultCdBar != null)
		{
			ultCdBar.SetFillAmount(UltCdMachine.GetCurPercent());
		}
		if (UltCdMachine.GetCurPercent() >= 1f)
		{
			if (CurState == EState.StateUlt && UltLevel <= 2)
			{
				KeyItem?.RefreshKeyEnable(enable: true, bForce: true);
			}
			UUIItem? item = GetItem(26);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			if (UltLevel == 3)
			{
				IsUltFinalDone = true;
			}
			PlayTweenAnim(UltCdDoneAnim);
		}
	}
}
