using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Core.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarAiMiSi : SpecialEnergyBarBase
{
	private enum EChildType
	{
		SlotBarItemNormal,
		NormalItem,
		MorphItem,
		TexProgress,
		AniDefault,
		AniCharge0,
		AniCharge1,
		AniCharge2,
		AniCharge3,
		AniCharge4,
		AniBurst,
		AniMorphIn,
		AniMorphOut,
		AniWarning,
		AniWarningReset,
		AniMorphBurstOut,
		AniStarReset,
		TexStarBg1,
		TexStarBg2,
		TexStarBg3,
		TexStarBg4,
		StarItem1,
		StarItem2,
		StarItem3,
		StarItem4,
		KeyNode
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAiMiSi _003C_003E4__this;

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
			SpecialEnergyBarAiMiSi specialEnergyBarAiMiSi = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarAiMiSi.BarItemNormal = new SpecialEnergyBarAiMiSiSlot();
					specialEnergyBarAiMiSi.BarItemNormal.InitData(specialEnergyBarAiMiSi.RoleData, specialEnergyBarAiMiSi.Config);
					specialEnergyBarAiMiSi.BarItemNormal.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarAiMiSi.BarItemNormal.InitByActorAsync(((UActorComponent)specialEnergyBarAiMiSi.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem_003Ed__27>(ref val2, ref this);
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
	private struct _003CInitKeyItem_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAiMiSi _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAiMiSi specialEnergyBarAiMiSi = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				}
				if (!Info.Instance.IsInTouch())
				{
					specialEnergyBarAiMiSi.KeyItem = new SpecialEnergyBarKeyItem();
					specialEnergyBarAiMiSi.KeyItem.SetConfig(specialEnergyBarAiMiSi.SubConfig);
					UniTask val2 = specialEnergyBarAiMiSi.KeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitKeyItem_003Ed__28>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				}
				goto end_IL_000e;
				IL_00a3:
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarAiMiSi _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarAiMiSi specialEnergyBarAiMiSi = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						specialEnergyBarAiMiSi.InitBarItem(),
						specialEnergyBarAiMiSi.InitKeyItem(specialEnergyBarAiMiSi.GetItem(25))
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

	private const int SUB_CONFIG_ID = 121001;

	[StaticVariableRuleIgnore]
	private static readonly int modeTag = GameplayTagDefine.EGameplayTagId["角色.Common.双模式.模式1"];

	[StaticVariableRuleIgnore]
	private static readonly int burstTag = GameplayTagDefine.EGameplayTagId["角色.AimisiMd10011.状态.炮大招激活"];

	private SpecialEnergyBarInfo? SubConfig;

	private SpecialEnergyBarAiMiSiSlot? BarItemNormal;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool ShowSubBar;

	private float SubBarPercent = -1f;

	private UUITexture? TexProgress;

	private bool IsPlayWarnAnim;

	private int StarNum;

	private bool ModeOneTag;

	private bool BurstTag;

	private bool IsPlayBurstAnim;

	private readonly List<UUITexture> TexStarBgList = new List<UUITexture>();

	private readonly List<UUIItem> StarItemList = new List<UUIItem>();

	private bool IsPlayAniStarReset;

	private TimerHandle? DelayResetStarTimer;

	protected override void OnRegisterComponent()
	{
		int num = 26;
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
		span[num2] = (3, typeof(UUITexture));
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
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIItem));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		SubConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(121001);
		MaxAttributeId = (EAttributeType)SubConfig.MaxAttributeId;
		AttributeId = (EAttributeType)SubConfig.AttributeId;
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(SubConfig.KeyEnableTagId, OnSubTagChange);
		ListenForTagAddOrRemoveChanged(modeTag, OnModeTagChange);
		ListenForTagAddOrRemoveChanged(burstTag, OnBurstTagChange);
	}

	private void OnSubTagChange(int tagId, bool tagExist)
	{
		ShowSubBar = tagExist;
		RefreshSubBar();
	}

	private void OnModeTagChange(int tagId, bool tagExist)
	{
		ModeOneTag = tagExist;
		RefreshEffectColor();
	}

	private void OnBurstTagChange(int tagId, bool tagExist)
	{
		if (BurstTag != tagExist)
		{
			BurstTag = tagExist;
			RefreshBurstState();
		}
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

	[AsyncStateMachine(typeof(_003CInitBarItem_003Ed__27))]
	protected UniTask InitBarItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitKeyItem_003Ed__28))]
	protected override UniTask InitKeyItem(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitKeyItem_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitKeyItem_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		for (EChildType eChildType = EChildType.AniDefault; eChildType <= EChildType.AniStarReset; eChildType++)
		{
			InitTweenAnim((int)eChildType);
		}
		TexStarBgList.Clear();
		StarItemList.Clear();
		for (int i = 0; i < 4; i++)
		{
			TexStarBgList.Add(GetTexture(17 + i));
			StarItemList.Add(GetItem(21 + i));
		}
		PlayTweenAnim(4);
		TexProgress = GetTexture(3);
		RefreshState(isStart: true);
		RefreshBuffPercent(isStart: true);
		RefreshStar(isStart: true);
	}

	protected override void OnBeforeDestroy()
	{
		StopDelayResetStar();
		base.OnBeforeDestroy();
	}

	protected override void ClearAllTweenAnim()
	{
		StopTweenAnim(13);
		base.ClearAllTweenAnim();
	}

	private void RefreshBuffPercent(bool isStart = false)
	{
		if (TexProgress == null)
		{
			return;
		}
		float num = 0f;
		bool bPlay = false;
		if (ShowSubBar)
		{
			if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
			{
				RefreshBuff();
			}
			if (Buff != null)
			{
				num = Buff.GetRemainDuration() / Buff.Duration;
				bPlay = Buff.GetRemainDuration() < SubConfig.ExtraFloatParams[0];
			}
		}
		PlayWarnAnim(bPlay);
		if (num != SubBarPercent || isStart)
		{
			SubBarPercent = num;
			TexProgress.SetFillAmount(num);
		}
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
			PlayTweenAnim(14);
		}
	}

	private void RefreshState(bool isStart = false)
	{
		ShowSubBar = TagComponent?.HasTag(SubConfig.KeyEnableTagId) ?? false;
		ModeOneTag = TagComponent?.HasTag(modeTag) ?? false;
		BurstTag = TagComponent?.HasTag(burstTag) ?? false;
		RefreshSubBar();
		RefreshEffectColor();
		RefreshBurstState();
	}

	private void RefreshSubBar()
	{
		Buff = null;
		if (ShowSubBar)
		{
			StopTweenAnim(12);
			StopTweenAnim(15);
			PlayTweenAnim(11);
			return;
		}
		StopTweenAnim(11);
		if (IsPlayBurstAnim)
		{
			IsPlayBurstAnim = false;
			StopTweenAnim(10);
			PlayTweenAnim(15);
			PlayTweenAnim(12);
		}
		else
		{
			PlayTweenAnim(12);
		}
	}

	private void RefreshEffectColor()
	{
		BarItemNormal?.SetBarColor((!ModeOneTag) ? 1 : 0);
	}

	private void RefreshBurstState()
	{
		if (BurstTag)
		{
			IsPlayBurstAnim = true;
			PlayTweenAnim(10);
		}
		UUIItem? item = GetItem(25);
		if (item != null)
		{
			item.SetUIActive(BurstTag);
		}
		BarItemNormal?.SetKeyVisible(!BurstTag);
	}

	private void RefreshStar(bool isStart = false)
	{
		int num = (int)MathF.Round(PercentMachine.GetTargetPercent() * 4f);
		if (StarNum == num && !isStart)
		{
			return;
		}
		if (num <= 0)
		{
			if (isStart)
			{
				ResetStarImmediately();
			}
			else
			{
				if (StarNum >= 4 && IsPlayBurstAnim)
				{
					PlayTweenAnim(5);
				}
				else
				{
					PlayTweenAnim(16);
				}
				IsPlayAniStarReset = true;
				DelayResetStar();
			}
		}
		else if (num > StarNum)
		{
			if (IsPlayAniStarReset)
			{
				IsPlayAniStarReset = false;
				StopTweenAnim(16);
			}
			if (StarNum <= 0)
			{
				ResetStarImmediately();
			}
			for (int i = StarNum; i < num; i++)
			{
				PlayTweenAnim(6 + i);
			}
		}
		else
		{
			ResetStarImmediately();
			for (int j = 0; j < num; j++)
			{
				PlayTweenAnim(6 + j);
			}
		}
		StarNum = num;
	}

	private void DelayResetStar()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		StopDelayResetStar();
		DelayResetStarTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ResetStar();
			DelayResetStarTimer = null;
		}), 250f, (Stat)null, (string)null, true, 1f);
	}

	private void StopDelayResetStar()
	{
		if (DelayResetStarTimer != null)
		{
			if (TimerSystem.Instance.Has(DelayResetStarTimer))
			{
				TimerSystem.Instance.Remove(DelayResetStarTimer);
			}
			DelayResetStarTimer = null;
		}
	}

	private void ResetStarImmediately()
	{
		StopDelayResetStar();
		ResetStar();
	}

	private void ResetStar()
	{
		foreach (UUIItem starItem in StarItemList)
		{
			starItem.SetUIActive(false);
		}
		foreach (UUITexture texStarBg in TexStarBgList)
		{
			((UUIItem)texStarBg).SetAlpha(1f);
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshStar();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarItemNormal?.Tick(delta);
		RefreshBuffPercent();
	}

	private void RefreshBuff()
	{
		SpecialEnergyBarInfo? subConfig = SubConfig;
		if (subConfig != null)
		{
			_ = subConfig.BuffId;
			if (true)
			{
				if (Buff == null)
				{
					Buff = BuffComponent?.GetBuffById(SubConfig.BuffId);
				}
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}
}
