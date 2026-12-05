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

public class SpecialEnergyBarXigelika : SpecialEnergyBarBase
{
	private enum EChildType
	{
		Slot4,
		RunneIconAS,
		RunneIconAM,
		RunneIconBS,
		RunneIconBM,
		RunneIconCS,
		RunneIconCM,
		RunneIconDS,
		RunneIconDM,
		BuffBar1,
		BuffBar2,
		BuffLightBar,
		AniReset,
		AniRuneA,
		AniRuneB,
		AniRuneC,
		AniRuneD,
		AniActiveA,
		AniActiveB,
		AniActiveC,
		AniActiveD,
		AniTransL,
		AniTransR,
		AniEnhance,
		AniBarHLight,
		PnlActiveBg,
		SprFrameL,
		SprFrameR,
		MaxCount
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBarItem1_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarXigelika _003C_003E4__this;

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
			SpecialEnergyBarXigelika specialEnergyBarXigelika = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarXigelika.BarSlot = new SpecialEnergyBarXigelikaSlot();
					specialEnergyBarXigelika.BarSlot.InitData(specialEnergyBarXigelika.RoleData, specialEnergyBarXigelika.Config);
					specialEnergyBarXigelika.BarSlot.ForceHideBottomLine = true;
					UniTask val = specialEnergyBarXigelika.BarSlot.InitByActorAsync(((UActorComponent)specialEnergyBarXigelika.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBarItem1_003Ed__22>(ref val2, ref this);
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

		public SpecialEnergyBarXigelika _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarXigelika specialEnergyBarXigelika = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarXigelika.ConfigList.Add(specialEnergyBarXigelika.Config);
					specialEnergyBarXigelika.ConfigList.Add(BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(141201));
					UniTask val = UniTask.WhenAll(new UniTask[1] { specialEnergyBarXigelika.InitBarItem1() });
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

	private const int BTN_E_CONFIG = 141201;

	private const EAttributeType ENERGY_B_ATTR_ID = (EAttributeType)64;

	private const EAttributeType ENERGY_B_MAX_ATTR_ID = (EAttributeType)63;

	private const EAttributeType ENERGY_C_ATTR_ID = (EAttributeType)66;

	private const EAttributeType ENERGY_C_MAX_ATTR_ID = (EAttributeType)65;

	[StaticVariableRuleIgnore]
	private static readonly int[] locTagA = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.A印记4"]
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] locTagB = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.B印记4"]
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] locUsedTagA = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用A印记4"]
	};

	[StaticVariableRuleIgnore]
	private static readonly int[] locUsedTagB = new int[4]
	{
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记1"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记2"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记3"],
		GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.已使用B印记4"]
	};

	private SpecialEnergyBarXigelikaSlot? BarSlot;

	private readonly bool[] RunneIconDataA = new bool[4];

	private readonly bool[] RunneIconDataB = new bool[4];

	private readonly int[] RunneIconState = new int[4] { -1, -1, -1, -1 };

	private readonly bool[] RunneHeadDataA = new bool[4];

	private readonly bool[] RunneHeadDataB = new bool[4];

	private readonly bool[] RunneHeadState = new bool[2];

	private readonly List<UUIItem> RunneIconItems = new List<UUIItem>();

	private readonly List<SpecialEnergyBarInfo> ConfigList = new List<SpecialEnergyBarInfo>();

	private int ValidHeadCount;

	private bool IsWaitingNextFrame;

	private TimerHandle? NextFrameTimer;

	private bool IsPlayTwoFx;

	private float LastPercentC;

	protected override void OnRegisterComponent()
	{
		Dictionary<int, Type> dictionary = new Dictionary<int, Type>
		{
			{
				9,
				typeof(UUISprite)
			},
			{
				10,
				typeof(UUISprite)
			},
			{
				11,
				typeof(UUISprite)
			}
		};
		ComponentRegisterInfos = new List<(int, Type)>();
		for (int i = 0; i < 28; i++)
		{
			ComponentRegisterInfos.Add((i, dictionary.TryGetValue(i, out var value) ? value : typeof(UUIItem)));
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

	[AsyncStateMachine(typeof(_003CInitBarItem1_003Ed__22))]
	protected UniTask InitBarItem1()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBarItem1_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBarItem1_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SwitchBarButton()
	{
		if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.信心值Max"]))
		{
			BarSlot?.SwitchKeyItem(ConfigList[1]);
		}
		else
		{
			BarSlot?.SwitchKeyItem(ConfigList[0]);
		}
	}

	private void UpdateTagState(bool[] arr, int[] tagIds)
	{
		for (int i = 0; i < tagIds.Length; i++)
		{
			arr[i] = TagComponent.HasTag(tagIds[i]);
		}
	}

	protected override void OnStart()
	{
		for (int i = 1; i <= 8; i++)
		{
			RunneIconItems.Add(GetItem(i));
		}
		for (int j = 12; j <= 24; j++)
		{
			InitTweenAnim(j);
		}
		UpdateTagState(RunneIconDataA, locTagA);
		UpdateTagState(RunneIconDataB, locTagB);
		UpdateTagState(RunneHeadDataA, locUsedTagA);
		UpdateTagState(RunneHeadDataB, locUsedTagB);
		RefreshIcons();
		RefreshHeads();
		UpdateBarC();
		if (PercentMachine.GetCurPercent() == 0f)
		{
			BattleUiTweenAnimPlayer? tweenAnimPlayer = TweenAnimPlayer;
			int num = 1;
			List<int> list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = 23;
			tweenAnimPlayer.StopAllBut(list);
			TweenAnimPlayer.PlayTweenAnim(12);
		}
		SwitchBarButton();
	}

	private void RemoveNextFrameTimer()
	{
		if (NextFrameTimer != null && TimerSystem.GameplayTimeInstance.Has(NextFrameTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(NextFrameTimer);
		}
		NextFrameTimer = null;
	}

	private void BindCountTags(int[] tagIds, bool[] outResult, Action onChanged)
	{
		for (int i = 0; i < tagIds.Length; i++)
		{
			int index = i;
			ListenForTagAddOrRemoveChanged(tagIds[i], (int tagId, bool exist) =>
			{
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Expected Obj, but got Unknown
				//IL_0073: Expected Obj, but got Unknown
				outResult[index] = exist;
				if (!IsWaitingNextFrame)
				{
					IsWaitingNextFrame = true;
					SpecialEnergyBarXigelika specialEnergyBarXigelika = this;
					TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
					TTimerAction val2 = default;
					TTimerAction val = val2;
					if (val == null)
					{
						val2 = (float delta) =>
						{
							IsWaitingNextFrame = false;
							RemoveNextFrameTimer();
							onChanged?.Invoke();
						};
						TTimerAction val3 = val2;
						val2 = val2;
						val = val3;
					}
					specialEnergyBarXigelika.NextFrameTimer = gameplayTimeInstance.Next(val, (Stat)null, (string)null);
				}
			});
		}
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		BindCountTags(locTagA, RunneIconDataA, OnRefreshIcons);
		BindCountTags(locTagB, RunneIconDataB, OnRefreshIcons);
		BindCountTags(locUsedTagA, RunneHeadDataA, OnRefreshHeads);
		BindCountTags(locUsedTagB, RunneHeadDataB, OnRefreshHeads);
		ListenForAttributeChanged((EAttributeType)64, OnEnergyBxChanged);
		ListenForAttributeChanged((EAttributeType)66, OnEnergyCxChanged);
		ListenForAttributeChanged((EAttributeType)65, OnEnergyCxChanged);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.信心值Max"], (int tagId, bool exist) =>
		{
			SwitchBarButton();
			if (!exist)
			{
				TweenAnimPlayer?.PlayTweenAnim(23);
			}
		});
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.速读"], MarkPlayTwoFx);
		ListenForTagAddOrRemoveChanged(GameplayTagDefine.EGameplayTagId["角色.R2T1XigelikaMd10011.状态标识.复读"], MarkPlayTwoFx);
	}

	private void MarkPlayTwoFx(int tagId, bool tagExist)
	{
		if (!tagExist)
		{
			IsPlayTwoFx = true;
		}
	}

	private void OnEnergyBxChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshIcons();
		RefreshHeads();
	}

	private void OnEnergyCxChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		UpdateBarC();
	}

	private void OnRefreshIcons()
	{
		RefreshIcons();
		RefreshHeads();
	}

	private void OnRefreshHeads()
	{
		RefreshIcons();
		RefreshHeads();
	}

	private void UpdateBarC()
	{
		float energyPercentC = GetEnergyPercentC();
		bool flag = energyPercentC <= 0.5f;
		float fillAmount = (flag ? (energyPercentC * 2f) : ((energyPercentC - 0.5f) * 2f));
		((UUIItem)GetSprite(10)).SetUIActive(!flag);
		if (flag)
		{
			GetSprite(9).SetFillAmount(fillAmount);
		}
		else
		{
			GetSprite(9).SetFillAmount(1f);
			GetSprite(10).SetFillAmount(fillAmount);
		}
		if (((double)energyPercentC < 0.5 && (double)LastPercentC == 0.5) || (energyPercentC < 1f && LastPercentC >= 1f))
		{
			PlayTweenAnim(24);
		}
		LastPercentC = energyPercentC;
	}

	private float GetEnergyPercentB()
	{
		float num = AttributeComponent?.GetCurrentValue((EAttributeType)64) ?? 0f;
		float num2 = AttributeComponent?.GetCurrentValue((EAttributeType)63) ?? 0f;
		if (!(num2 > 0f))
		{
			return 0f;
		}
		return num / num2;
	}

	private float GetEnergyPercentC()
	{
		float num = AttributeComponent?.GetCurrentValue((EAttributeType)66) ?? 0f;
		float num2 = AttributeComponent?.GetCurrentValue((EAttributeType)65) ?? 0f;
		if (!(num2 > 0f))
		{
			return 0f;
		}
		return num / num2;
	}

	private void RefreshIcons()
	{
		bool[] runneIconDataA = RunneIconDataA;
		bool[] runneIconDataB = RunneIconDataB;
		bool[] runneHeadDataA = RunneHeadDataA;
		bool[] runneHeadDataB = RunneHeadDataB;
		bool flag = (runneIconDataA[0] || runneIconDataB[0]) && (runneIconDataA[1] || runneIconDataB[1]);
		bool flag2 = (runneIconDataA[2] || runneIconDataB[2]) && (runneIconDataA[3] || runneIconDataB[3]);
		bool flag3 = false;
		for (int i = 0; i < 4; i++)
		{
			int num = RunneIconState[i];
			int num2 = ((!runneIconDataA[i]) ? (runneIconDataB[i] ? 1 : (-1)) : 0);
			if (((i <= 1) & flag) || ((i > 1) & flag2))
			{
				num2 += 2;
			}
			if (runneHeadDataA[i])
			{
				num2 = 4;
			}
			else if (runneHeadDataB[i])
			{
				num2 = 5;
			}
			if (num2 >= 0)
			{
				RunneIconItems[i * 2].SetUIActive(num2 % 2 == 0);
				RunneIconItems[i * 2 + 1].SetUIActive(num2 % 2 == 1);
				if (num < 0 && 0 <= num2 && num2 < 2)
				{
					TweenAnimPlayer?.PlayTweenAnim(13 + i);
				}
				bool num3 = num != num2 && ((i == 0 && !flag) || (i == 2 && !flag2));
				bool flag4 = num != num2 && num < 2 && (((i == 0) & flag) || ((i == 2) & flag2));
				bool flag5 = num != num2 && i % 2 == 0;
				bool flag6 = num != num2 && i % 2 == 1;
				bool num4 = (num3 | flag4 | flag6 | flag3) || IsPlayTwoFx;
				flag3 = flag5;
				if (num4 && num2 >= 2 && num2 <= 3)
				{
					TweenAnimPlayer?.PlayTweenAnim(17 + i);
				}
			}
			else
			{
				RunneIconItems[i * 2].SetUIActive(false);
				RunneIconItems[i * 2 + 1].SetUIActive(false);
			}
			RunneIconState[i] = num2;
		}
		IsPlayTwoFx = false;
	}

	private void RefreshHeads()
	{
		bool[] runneHeadDataA = RunneHeadDataA;
		bool[] runneHeadDataB = RunneHeadDataB;
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (runneHeadDataA[i] && runneHeadDataB[i])
			{
				Log.Instance.Warn((ELogModule)35, (ELogAuthor)97, "西格莉卡能量条 日月灵都是已用状态", default(ReadOnlySpan<(string, object)>));
			}
			num += ((runneHeadDataA[i] || runneHeadDataB[i]) ? 1 : 0);
			BarSlot?.SetSegmentVisible(i, !runneHeadDataA[i] && !runneHeadDataB[i]);
		}
		float energyPercentB = GetEnergyPercentB();
		bool flag = (runneHeadDataA[0] || runneHeadDataB[0]) && (runneHeadDataA[1] || runneHeadDataB[1]) && energyPercentB >= 0.5f;
		bool flag2 = (runneHeadDataA[2] || runneHeadDataB[2]) && (runneHeadDataA[3] || runneHeadDataB[3]) && energyPercentB >= 1f;
		if (flag)
		{
			if (!RunneHeadState[0])
			{
				TweenAnimPlayer?.PlayTweenAnim(21);
				RunneHeadState[0] = true;
			}
		}
		else
		{
			RunneHeadState[0] = false;
		}
		if (flag2)
		{
			if (!RunneHeadState[1])
			{
				TweenAnimPlayer?.PlayTweenAnim(22);
				RunneHeadState[1] = true;
			}
		}
		else
		{
			RunneHeadState[1] = false;
		}
		GetItem(25).SetUIActive(flag | flag2);
		GetItem(26).SetUIActive(flag);
		GetItem(27).SetUIActive(flag2);
		if (num == 0 && ValidHeadCount > 0)
		{
			BattleUiTweenAnimPlayer? tweenAnimPlayer = TweenAnimPlayer;
			if (tweenAnimPlayer != null)
			{
				int num2 = 1;
				List<int> list = new List<int>(num2);
				CollectionsMarshal.SetCount(list, num2);
				Span<int> span = CollectionsMarshal.AsSpan(list);
				int index = 0;
				span[index] = 23;
				tweenAnimPlayer.StopAllBut(list);
			}
			TweenAnimPlayer?.PlayTweenAnim(12);
		}
		ValidHeadCount = num;
	}

	protected override void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear(stopAll: true);
		base.ClearAllTweenAnim();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		BarSlot?.Tick(delta);
	}

	protected override void OnBeforeDestroy()
	{
		RunneIconItems.Clear();
		RemoveNextFrameTimer();
		base.OnBeforeDestroy();
	}
}
