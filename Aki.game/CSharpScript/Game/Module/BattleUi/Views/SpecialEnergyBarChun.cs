using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarChun : SpecialEnergyBarBase
{
	private enum EChildType
	{
		PointItem,
		KeyContainerItem,
		ItemA,
		ItemA1,
		ItemA2,
		ItemA3,
		ItemA4,
		ItemA5,
		ItemB,
		ItemB1,
		ItemB2,
		ItemB3,
		ItemB4,
		ItemB5,
		ItemStar,
		ItemStar1,
		ItemStar2,
		AniStageA,
		AniStageB,
		AniStrengthIn,
		AniStrengthOut,
		AniStrengthWarn,
		AniEnergyIn,
		AniEnergyOut
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitPointItem_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarChun _003C_003E4__this;

		public UUIItem pointItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarChun specialEnergyBarChun = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					specialEnergyBarChun.PointItem = new SpecialEnergyBarPointItem();
					specialEnergyBarChun.PointItem.InitPrefabInfo(41, 9f);
					UniTask val = specialEnergyBarChun.PointItem.CreateThenShowByActorAsync(((UActorComponent)pointItem).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitPointItem_003Ed__15>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarChun _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarChun specialEnergyBarChun = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						specialEnergyBarChun.InitPointItem(specialEnergyBarChun.GetItem(0)),
						specialEnergyBarChun.LoadEffects(),
						specialEnergyBarChun.InitKeyItem(specialEnergyBarChun.GetItem(1))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	private const int POINT_NUM = 41;

	private const float POINT_WIDTH = 9f;

	[StaticVariableRuleIgnore]
	private static readonly int TagEvil = GameplayTagDefine.EGameplayTagId["角色.R2T1ChunMd10011.标记机制.魔人化启动"];

	[StaticVariableRuleIgnore]
	private static readonly int TagStrength = GameplayTagDefine.EGameplayTagId["角色.R2T1ChunMd10011.标记机制.强化状态"];

	private bool IsEvilStage;

	private bool IsStrengthStage;

	private bool IsEnergyStage;

	private SpecialEnergyBarPointItem? PointItem;

	private BattleUiTweenAnimPlayer? TweenPlayer;

	private IActiveBuff? Buff;

	private int BuffHandle;

	private bool IsPlayWarnAnim;

	protected override void OnRegisterComponent()
	{
		int num = 24;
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
		num2++;
		span[num2] = (23, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitPointItem_003Ed__15))]
	protected UniTask InitPointItem(UUIItem pointItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitPointItem_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pointItem = pointItem;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitPointItem_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnInitData()
	{
		base.OnInitData();
		IsEvilStage = TagComponent.HasTag(TagEvil);
		IsStrengthStage = TagComponent.HasTag(TagStrength);
		IsEnergyStage = GetKeyEnable();
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(TagEvil, OnTagEvilChange);
		ListenForTagAddOrRemoveChanged(TagStrength, OnTagStrengthChange);
	}

	protected override void OnStart()
	{
		base.OnStart();
		InitAllTweenAnim();
		UpdatePointItemEffect();
		UpdateEvilState();
		UpdateStrengthState();
		RefreshBarPercent(isStart: true);
	}

	private void InitAllTweenAnim()
	{
		TweenPlayer = new BattleUiTweenAnimPlayer();
		TweenPlayer.InitTweenAnim(17, GetItem(17));
		TweenPlayer.InitTweenAnim(18, GetItem(18));
		TweenPlayer.InitTweenAnim(19, GetItem(19));
		TweenPlayer.InitTweenAnim(20, GetItem(20));
		TweenPlayer.InitTweenAnim(21, GetItem(21));
		TweenPlayer.InitTweenAnim(22, GetItem(22));
		TweenPlayer.InitTweenAnim(23, GetItem(23));
	}

	private void UpdatePointItemEffect()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsStrengthStage)
		{
			PointItem.ResetFullEffect();
			FColor val = FColor.FromHex(Config.EffectColor);
			FLinearColor color = new FLinearColor(ref val);
			PointItem.SetFullEffectColor(in color);
		}
		else
		{
			UNiagaraSystem valueOrDefault = ListExtensions.GetValueOrDefault<UNiagaraSystem>((IReadOnlyList<UNiagaraSystem>)NiagaraList, 0);
			if (valueOrDefault != null && PointItem != null)
			{
				PointItem.ReplaceFullEffect(valueOrDefault);
			}
		}
	}

	private void UpdateEvilState(bool playAnim = false)
	{
		if (!IsEvilStage)
		{
			GetItem(2).SetUIActive(true);
			GetItem(4).SetUIActive(IsEnergyStage);
			GetItem(5).SetUIActive(!IsEnergyStage);
			GetItem(6).SetUIActive(IsEnergyStage);
			GetItem(8).SetUIActive(false);
			if (!playAnim)
			{
				GetItem(3).SetAlpha(1f);
				GetItem(4).SetAlpha(1f);
				GetItem(9).SetAlpha(1f);
				GetItem(10).SetAlpha(1f);
				GetItem(7).SetUIActive(false);
			}
			else
			{
				TweenPlayer?.StopTweenAnim(18);
				TweenPlayer?.PlayTweenAnim(17);
			}
		}
		else
		{
			GetItem(8).SetUIActive(true);
			GetItem(10).SetUIActive(IsEnergyStage);
			GetItem(11).SetUIActive(!IsEnergyStage);
			GetItem(12).SetUIActive(IsEnergyStage);
			GetItem(2).SetUIActive(false);
			if (!playAnim)
			{
				GetItem(3).SetAlpha(1f);
				GetItem(4).SetAlpha(1f);
				GetItem(9).SetAlpha(1f);
				GetItem(10).SetAlpha(1f);
				GetItem(13).SetUIActive(false);
			}
			else
			{
				TweenPlayer?.StopTweenAnim(17);
				TweenPlayer?.PlayTweenAnim(18);
			}
		}
	}

	private void UpdateStrengthState(bool playAnim = false)
	{
		if (!IsStrengthStage)
		{
			GetItem(3).SetUIActive(true);
			GetItem(9).SetUIActive(true);
			if (!playAnim)
			{
				GetItem(14).SetUIActive(false);
				return;
			}
			TweenPlayer?.StopTweenAnim(19);
			TweenPlayer?.PlayTweenAnim(20);
		}
		else if (!playAnim)
		{
			GetItem(3).SetUIActive(false);
			GetItem(9).SetUIActive(false);
			GetItem(14).SetUIActive(true);
			GetItem(15).SetUIActive(true);
			GetItem(16).SetUIActive(false);
		}
		else
		{
			TweenPlayer?.StopTweenAnim(20);
			TweenPlayer?.PlayTweenAnim(19);
		}
	}

	private void UpdateEnergyState()
	{
		if (IsEnergyStage)
		{
			GetItem(4).SetUIActive(true);
			GetItem(10).SetUIActive(true);
			TweenPlayer?.StopTweenAnim(23);
			TweenPlayer?.PlayTweenAnim(22);
		}
		else
		{
			TweenPlayer?.StopTweenAnim(22);
			TweenPlayer?.PlayTweenAnim(23);
		}
	}

	protected void RefreshBarPercent(bool isStart = false)
	{
		float curPercent = PercentMachine.GetCurPercent();
		PointItem.UpdatePercent(curPercent);
		bool flag = curPercent > 0f;
		if (flag != IsEnergyStage)
		{
			IsEnergyStage = flag;
			UpdateEnergyState();
		}
		KeyItem?.RefreshKeyEnable(flag, isStart);
	}

	protected void RefreshBuff()
	{
		SpecialEnergyBarInfo? config = Config;
		if (config != null)
		{
			_ = config.BuffId;
			if (true)
			{
				Buff = BuffComponent?.GetBuffById(Config.BuffId);
				BuffHandle = Buff?.Handle ?? 0;
				return;
			}
		}
		Buff = null;
		BuffHandle = 0;
	}

	private void OnTagEvilChange(int tagId, bool tagExist)
	{
		if (tagExist != IsEvilStage)
		{
			IsEvilStage = tagExist;
			UpdateEvilState(playAnim: true);
		}
	}

	private void OnTagStrengthChange(int tagId, bool tagExist)
	{
		if (tagExist != IsStrengthStage)
		{
			IsStrengthStage = tagExist;
			UpdatePointItemEffect();
			UpdateStrengthState(playAnim: true);
		}
	}

	protected override void OnBarPercentChanged()
	{
		RefreshBarPercent();
	}

	public override void Tick(float delta)
	{
		base.Tick(delta);
		PointItem?.Tick(delta);
		if (Buff == null || BuffComponent?.GetBuffByHandle(BuffHandle) == null)
		{
			RefreshBuff();
		}
		bool flag = Buff != null && Buff.GetRemainDuration() < Config.ExtraFloatParams[0];
		if (IsPlayWarnAnim == flag)
		{
			return;
		}
		IsPlayWarnAnim = flag;
		if (flag)
		{
			TweenPlayer?.PlayTweenAnim(21);
			return;
		}
		TweenPlayer?.StopTweenAnim(21);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetAlpha(1f);
		}
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetAlpha(1f);
		}
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		if (IsPlayWarnAnim)
		{
			IsPlayWarnAnim = false;
			TweenPlayer?.StopTweenAnim(21);
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetAlpha(1f);
			}
			UUIItem? item2 = GetItem(8);
			if (item2 != null)
			{
				item2.SetAlpha(1f);
			}
			UUIItem? item3 = GetItem(14);
			if (item3 != null)
			{
				item3.SetAlpha(1f);
			}
		}
		TweenPlayer?.Clear();
	}
}
