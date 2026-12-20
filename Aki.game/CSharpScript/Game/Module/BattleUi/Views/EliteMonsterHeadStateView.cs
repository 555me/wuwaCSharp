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

public class EliteMonsterHeadStateView : HeadStateViewBase
{
	private enum EChildComponentType
	{
		NormalHpBarSprite,
		BarBufferSprite,
		HpLight,
		ShieldBarSprite,
		LevelText,
		RageItem,
		MaxHardnessEffect,
		DetailItem,
		ToughItem,
		BuffHorizontalItem,
		RageBar,
		FallDownItem,
		FallDownBar,
		FallDownBarSign,
		RageReduceLittle,
		HpFlicker,
		RageReduceLargeCanvas,
		RageReduceLarge,
		RageEmpty,
		AnimSmallHit,
		AnimBigHit,
		AnimToughStart,
		AnimToughHit,
		AnimToughFlick,
		AnimToughClose,
		MoraleLevelItem,
		WeaknessContainer,
		HpWeaknessNode,
		HpWeaknessSprite1,
		HpWeaknessEffect,
		AniHpWeaknessFull,
		AniHpWeaknessBreak,
		TopItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitDefenseItemAsync_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EliteMonsterHeadStateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EliteMonsterHeadStateView eliteMonsterHeadStateView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008c;
				}
				if (MonsterDefenseItemUtil.IsEnableCurDungeon())
				{
					eliteMonsterHeadStateView.DefenseItem = new MonsterDefenseItem();
					UUIItem item = eliteMonsterHeadStateView.GetItem(32);
					UniTask val2 = eliteMonsterHeadStateView.DefenseItem.InitializeAsync(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDefenseItemAsync_003Ed__31>(ref val, ref this);
						return;
					}
					goto IL_008c;
				}
				goto end_IL_000e;
				IL_008c:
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
	private struct _003CInitWeaknessItemAsync_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EliteMonsterHeadStateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EliteMonsterHeadStateView eliteMonsterHeadStateView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					eliteMonsterHeadStateView.WeaknessItem = new HeadStateWeaknessItem();
					eliteMonsterHeadStateView.WeaknessContainer = eliteMonsterHeadStateView.GetItem(26);
					UniTask val = eliteMonsterHeadStateView.WeaknessItem.InitializeAsync((USceneComponent)(object)eliteMonsterHeadStateView.WeaknessContainer, 0.5f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWeaknessItemAsync_003Ed__30>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EliteMonsterHeadStateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EliteMonsterHeadStateView eliteMonsterHeadStateView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						eliteMonsterHeadStateView.InitWeaknessItemAsync(),
						eliteMonsterHeadStateView.InitDefenseItemAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__29>(ref val2, ref this);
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

	private const float SCALE_TOLERATION = 0.003f;

	private const float FALL_DOWN_DISAPPEAR_PERCENT = 0.8f;

	private const float FALL_DOWN_DISAPPEAR_TAIL_COUNT_FACTOR = 5f;

	private const float TOUGH_ANIM_TIME = 250f;

	private const EAttributeType fallDownAttributeId = (EAttributeType)136;

	private const EAttributeType fallDownMaxAttributeId = (EAttributeType)135;

	private LevelSequencePlayer? LevelSequencePlayer;

	private VisibleAnimMachine? ToughVisibleMachine;

	private float HitLargePercent;

	private bool IsMaxHardnessEffectVisible;

	private readonly BuffItemContainer BuffItemContainer = new BuffItemContainer();

	private readonly RageBufferStateMachine RageMachine = new RageBufferStateMachine();

	private float CurRage = 1f;

	private float HpParentWidth;

	private float RageWidth = 1f;

	private bool ToughItemVisible = true;

	private bool IsShowFallDownBar;

	private bool FallDownBarVisible;

	private bool IsShowRage = true;

	private bool RageVisible = true;

	private bool RefreshRageEffectNextVisible;

	private bool HpFlickerVisible;

	private float FallDownBarWidth;

	private float TailCount;

	private UUIItem? WeaknessContainer;

	private HeadStateWeaknessItem? WeaknessItem;

	private MonsterDefenseItem? DefenseItem;

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	protected override void OnRegisterComponent()
	{
		int num = 33;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUINiagara));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUINiagara));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUINiagara));
		num2++;
		span[num2] = (18, typeof(UUINiagara));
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
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUISprite));
		num2++;
		span[num2] = (29, typeof(UUINiagara));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		ComponentRegisterInfos = list;
		ScaleToleration = 0.003f;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__29))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWeaknessItemAsync_003Ed__30))]
	private UniTask InitWeaknessItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWeaknessItemAsync_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWeaknessItemAsync_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDefenseItemAsync_003Ed__31))]
	private UniTask InitDefenseItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDefenseItemAsync_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDefenseItemAsync_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		ToughItemVisible = GetItem(8).bIsUIActive;
		RageVisible = GetItem(5).bIsUIActive;
		FallDownBarVisible = ((UUIItem)GetSprite(12)).bIsUIActive;
		ToughVisibleMachine.InitVisible(ToughItemVisible);
		GetItem(8).SetAlpha(1f);
		HpFlickerVisible = headStateData.HasTag(GameplayTagDefine.EGameplayTagId["怪物.common.状态标识.瘫痪易伤"]);
		((UUIItem)GetSprite(15)).SetUIActive(HpFlickerVisible);
		IsShowFallDownBar = headStateData.HasFallDownTag;
		RefreshNeedCorrectionOutside();
		RefreshHpAndShield();
		RefreshLevelText();
		RefreshHeadStateRotation();
		RefreshHeadStateDetail();
		RefreshLevelTextVisible();
		RefreshBuffVisible();
		RefreshFallDownBarVisible();
		RefreshRageVisible();
		RefreshToughItemVisible();
		RefreshRage();
		StopRageEmptyAnimation();
		RefreshBuff();
		RefreshHpColor();
		RefreshWeaknessItem(isStart: true);
		RefreshDefenseItem(isStart: true);
	}

	protected override void OnStart()
	{
		UseRenderableOnStart();
		InitAllTweenAnim();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		HitLargePercent = (float)ConfigCommonParamById.GetIntConfig("HitLargeBufferPercent").Value / 10000f;
		RageMachine.SetUpdateCallback(PlayRageLittleReduceAnimation, PlayRageLargeReduceAnimation, PlayRageEmptyAnimation);
		HpParentWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
		RageWidth = ((UUIItem)GetSprite(14)).GetParentAsUIItem().GetWidth();
		ToughVisibleMachine = new VisibleAnimMachine();
		ToughVisibleMachine.InitCallback(OnToughRealVisibleChanged, OnPlayToughVisibleAnim, OnStopToughVisibleAnim);
		BuffItemContainer.Init(GetItem(9), 6, isSmallContainer: true);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
		StopRageLittleReduceAnimation();
		StopRageEmptyAnimation();
		RageMachine.Reset();
		ToughVisibleMachine.Deactivate();
		ToughVisibleMachine = null;
		if (WeaknessItem != null)
		{
			WeaknessItem.Destroy();
			WeaknessItem = null;
		}
		if (DefenseItem != null)
		{
			DefenseItem.Destroy();
			DefenseItem = null;
		}
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		UUIItem item = GetItem(25);
		if (ExtraItem != null)
		{
			ExtraItem.GetRootItem().SetUIParent(item, false);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnFallDownVisibleChange()
	{
		if (HeadStateData.HasFallDownTag)
		{
			RageMachine.GetHit(0f, CurRage);
			RefreshFallDownBar();
			SetFallDownBar(state: true);
		}
		else
		{
			SetFallDownBar(state: false);
		}
	}

	protected override void ResetBattleHeadState()
	{
		BuffItemContainer.ClearAll();
		WeaknessItem?.Refresh(null);
		DefenseItem?.Refresh(null);
		base.ResetBattleHeadState();
	}

	private void RefreshDefenseItem(bool isStart = false)
	{
		if (HeadStateData != null && DefenseItem != null && HeadStateData.MarkMonsterDefense)
		{
			HeadStateData.MarkMonsterDefense = false;
			DefenseItem.Refresh(HeadStateData.GetEntity());
		}
	}

	protected override void OnFightTagChanged(bool bTagExists)
	{
		base.OnFightTagChanged(bTagExists);
		if (bTagExists)
		{
			RefreshDefenseItem();
		}
	}

	protected override void OnScanTagChanged(bool bTagExists)
	{
		base.OnScanTagChanged(bTagExists);
		if (bTagExists)
		{
			RefreshDefenseItem();
		}
	}

	private void RefreshWeaknessItem(bool isStart = false)
	{
		((UUIItem)GetUiNiagara(29)).SetUIActive(false);
		if (WeaknessItem != null)
		{
			WeaknessItem.Refresh(HeadStateData?.GetEntity());
			RefreshHpWeaknessPercent();
			RefreshHpWeaknessState(isStart);
			WeaknessItem.SetStateChangeCallback(OnWeaknessStateChanged);
		}
	}

	private void RefreshHpWeaknessPercent()
	{
		if (WeaknessItem != null && WeaknessItem.IsFullState())
		{
			GetSprite(28).SetFillAmount(CurrentBarPercent);
		}
	}

	private void RefreshHpWeaknessState(bool isStart = false)
	{
		if (WeaknessItem.IsInBreakAnim())
		{
			GetItem(27).SetUIActive(true);
			if (!isStart)
			{
				PlayTweenAnim(31);
			}
		}
		else if (WeaknessItem.IsFullState())
		{
			GetItem(27).SetUIActive(true);
			if (!isStart)
			{
				PlayTweenAnim(30);
			}
		}
		else
		{
			GetItem(27).SetUIActive(false);
		}
	}

	private void OnWeaknessStateChanged()
	{
		RefreshHpWeaknessPercent();
		RefreshHpWeaknessState();
	}

	protected override string GetResourceId()
	{
		return "UiItem_EliteMonsterState_Prefab";
	}

	public override void OnRefresh(float distance, float scale, float delta)
	{
		base.OnRefresh(distance, scale, delta);
		if (IsActivated)
		{
			RefreshHeadStateDetail();
			RefreshLevelTextVisible();
			RefreshBuffVisible();
			TickBuffItem(delta);
			WeaknessItem?.Tick(delta);
			RageMachine.Update(delta);
			RefreshFallDownBar();
		}
	}

	protected override void OnAddOrRemoveBuff(int entityId, in GameplayCue cueConfig, bool isAdd, int handleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (HeadStateData.GetEntityId() == entityId)
		{
			if (isAdd)
			{
				BuffItemContainer.AddBuffByCue(cueConfig, handleId, playAnim: true);
			}
			else
			{
				BuffItemContainer.RemoveBuffByCue(in cueConfig, handleId, playAnim: true);
			}
		}
	}

	private void RefreshBuff()
	{
		if (HeadStateData == null)
		{
			BuffItemContainer.ClearAll();
			return;
		}
		EntityHandle handle = CharacterModel.Instance.GetHandle(HeadStateData.GetEntityId());
		BuffItemContainer.RefreshBuff(handle);
	}

	private void RefreshHeadStateDetail()
	{
		bool flag = IsDetailVisible();
		GetItem(7).SetUIActive(flag);
		ExtraItem?.SetUiActive(flag);
		WeaknessContainer.SetUIActive(flag);
	}

	private void RefreshLevelTextVisible()
	{
		bool uIActive = IsLevelTextVisible();
		((UUIItem)GetText(4)).SetUIActive(uIActive);
	}

	private void RefreshBuffVisible()
	{
		bool uIActive = IsBuffVisible();
		GetItem(9).SetUIActive(uIActive);
	}

	private void TickBuffItem(float delta)
	{
		if (IsBuffVisible())
		{
			BuffItemContainer.Tick(delta);
		}
	}

	protected override void OnEliteStateChange()
	{
		RefreshRageVisible();
		RefreshToughItemVisible();
	}

	private void RefreshNeedCorrectionOutside()
	{
		if (HeadStateData.ActorComponent is CharacterActorComponent characterActorComponent && characterActorComponent.HalfHeight > HeadStateData.CommonParam.OutMonsterHalfHeight)
		{
			NeedCorrectionOutside = true;
		}
	}

	public void RefreshHpAndShield(bool bPlayBarAnimation = false)
	{
		var (num, shieldBarPercent) = GetHpAndShieldPercent();
		SetHpBarPercent(num);
		SetShieldBarPercent(shieldBarPercent);
		if (bPlayBarAnimation)
		{
			if (num < CurrentBarPercent)
			{
				if (CurrentBarPercent - num < HitLargePercent)
				{
					PlayTweenAnim(19);
				}
				else
				{
					PlayTweenAnim(20);
				}
			}
			PlayBarAnimation(num);
		}
		else
		{
			StopBarLerpAnimation();
		}
		RefreshHpWeaknessPercent();
	}

	protected override void OnBeginBarAnimation(float hpPercent)
	{
		SetBarBufferPercent(hpPercent);
	}

	protected override void StopBarLerpAnimation()
	{
		base.StopBarLerpAnimation();
		((UUIItem)GetSprite(1)).SetUIActive(false);
	}

	protected override void OnLerpBarBufferPercent(float percent)
	{
		SetBarBufferPercent(percent);
	}

	private void SetHpBarPercent(float percent)
	{
		GetSprite(0).SetFillAmount(percent);
		if (HpFlickerVisible)
		{
			GetSprite(15).SetFillAmount(percent);
		}
	}

	private void SetBarBufferPercent(float percent)
	{
		UUISprite? sprite = GetSprite(1);
		sprite.SetFillAmount(percent);
		((UUIItem)sprite).SetUIActive(true);
		UUISprite? sprite2 = GetSprite(2);
		((UUIItem)sprite2).SetStretchLeft(HpParentWidth * CurrentBarPercent - 2f);
		((UUIItem)sprite2).SetStretchRight(HpParentWidth * (1f - percent) - 2f);
	}

	private void SetShieldBarPercent(float percent)
	{
		UUISprite sprite = GetSprite(3);
		if (percent > 0f)
		{
			sprite.SetFillAmount(percent);
			((UUIItem)sprite).SetUIActive(true);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	protected override void OnShieldChanged(float shield)
	{
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	protected override void OnHardnessHideChanged(bool bTagExists)
	{
		RefreshRageVisible();
		RefreshToughItemVisible();
	}

	protected override void OnHardnessAttributeChanged()
	{
		base.OnHardnessAttributeChanged();
		RefreshRage();
	}

	protected override void OnHardnessChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (attributeId == HardnessAttributeId || attributeId == MaxHardnessAttributeId)
		{
			RefreshRage();
		}
	}

	protected override void VulnerabilityActivated(bool bTagExists)
	{
		HpFlickerVisible = bTagExists;
		UUISprite sprite = GetSprite(15);
		((UUIItem)sprite).SetUIActive(bTagExists);
		if (HpFlickerVisible)
		{
			float item = GetHpAndShieldPercent().hpPercent;
			sprite.SetFillAmount(item);
			LevelSequencePlayer?.PlaySequencePurely("Flicker");
		}
		else
		{
			LevelSequencePlayer?.StopSequenceByKey("Flicker");
		}
	}

	protected override void OnLevelChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshLevelText();
	}

	protected override void OnRoleLevelChange(int configId, int exp, int level)
	{
		RefreshLevelText();
	}

	protected override void OnChangeTeam()
	{
		RefreshLevelText();
	}

	protected override void OnHealthChanged()
	{
		RefreshHpAndShield(bPlayBarAnimation: true);
	}

	private void RefreshLevelText()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (HeadStateData != null)
		{
			int level = GetLevel();
			UUIText text = GetText(4);
			string threadColor = BattleUiConfig.Instance.GetThreadColor(level, HeadStateData.Camp);
			((UUIItem)text).SetColor(FColor.FromHex(threadColor));
			LguiUtil.Instance.SetLocalText(text, "LevelShow", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
		}
	}

	protected override void RefreshOnCampChanged()
	{
		RefreshLevelText();
		RefreshHpColor();
	}

	private void RefreshToughItemVisible()
	{
		bool flag = IsShowFallDownBar || IsShowRage;
		if (ToughItemVisible != flag)
		{
			ToughItemVisible = flag;
			ToughVisibleMachine.SetVisible(flag, 250f);
			if (flag)
			{
				GetItem(8).SetAlpha(1f);
			}
		}
	}

	private void OnToughRealVisibleChanged(bool visible)
	{
		GetItem(8).SetUIActive(visible);
	}

	private void OnPlayToughVisibleAnim(bool visible)
	{
		if (visible)
		{
			PlayTweenAnim(21);
		}
		else
		{
			PlayTweenAnim(24);
		}
	}

	private void OnStopToughVisibleAnim(bool visible)
	{
		if (visible)
		{
			StopTweenAnim(21);
		}
		else
		{
			StopTweenAnim(24);
		}
	}

	private void RefreshRage()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((int)HardnessAttributeId == 128)
		{
			float attributeCurrentValueById = HeadStateData.GetAttributeCurrentValueById(MaxHardnessAttributeId);
			float attributeCurrentValueById2 = HeadStateData.GetAttributeCurrentValueById(HardnessAttributeId);
			float num = attributeCurrentValueById2 / attributeCurrentValueById;
			GetSprite(10).SetFillAmount(num);
			RageMachine.GetHit(num, CurRage);
			CurRage = attributeCurrentValueById2 / attributeCurrentValueById;
			SetRageEffect(num);
		}
	}

	private void SetRageEffect(float percent)
	{
		if (percent < 1f)
		{
			IsMaxHardnessEffectVisible = false;
		}
		else if (!IsMaxHardnessEffectVisible)
		{
			if (!IsShowRage)
			{
				RefreshRageEffectNextVisible = true;
				return;
			}
			RefreshRageEffectNextVisible = false;
			IsMaxHardnessEffectVisible = true;
			GetUiNiagara(6).ActivateSystem(true);
			StopRageEmptyAnimation();
		}
	}

	private void RefreshRageVisible()
	{
		RefreshIsShowRage();
		if (RageVisible != IsShowRage)
		{
			RageVisible = IsShowRage;
			GetItem(5).SetUIActive(RageVisible);
			if (RageVisible && RefreshRageEffectNextVisible)
			{
				RefreshRage();
			}
		}
	}

	private void RefreshIsShowRage()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (IsShowFallDownBar)
		{
			IsShowRage = false;
		}
		else if ((int)HardnessAttributeId != 128)
		{
			IsShowRage = false;
		}
		else if (HeadStateData.ContainsTagById(GameplayTagDefine.EGameplayTagId["功能.功能制作.白条隐藏"]))
		{
			IsShowRage = false;
		}
		else if (HeadStateData.GetAttributeCurrentValueById(MaxHardnessAttributeId) <= 0f)
		{
			IsShowRage = false;
		}
		else
		{
			IsShowRage = true;
		}
	}

	private void PlayRageLittleReduceAnimation(float curPercent, float targetPercent, bool isNewHit)
	{
		if (curPercent <= targetPercent)
		{
			StopRageLittleReduceAnimation();
			return;
		}
		UUISprite? sprite = GetSprite(14);
		((UUIItem)sprite).SetUIActive(true);
		((UUIItem)sprite).SetStretchRight(RageWidth * (1f - curPercent));
		((UUIItem)sprite).SetStretchLeft(RageWidth * targetPercent);
		if (isNewHit)
		{
			PlayTweenAnim(22);
		}
	}

	private void StopRageLittleReduceAnimation()
	{
		((UUIItem)GetSprite(14)).SetUIActive(false);
	}

	private void PlayRageLargeReduceAnimation(float curPercent, float targetPercent)
	{
		PlayTweenAnim(20);
	}

	private void PlayRageEmptyAnimation()
	{
		UUINiagara uiNiagara = GetUiNiagara(18);
		if (!((UUIItem)uiNiagara).bIsUIActive)
		{
			((UUIItem)uiNiagara).SetUIActive(true);
		}
		uiNiagara.ActivateSystem(true);
	}

	private void StopRageEmptyAnimation()
	{
		UUINiagara uiNiagara = GetUiNiagara(18);
		if (((UUIItem)uiNiagara).bIsUIActive)
		{
			((UUIItem)uiNiagara).SetUIActive(false);
		}
	}

	private void SetFallDownBar(bool state)
	{
		IsShowFallDownBar = state;
		RefreshFallDownBarVisible();
		RefreshRageVisible();
		RefreshToughItemVisible();
	}

	private void RefreshFallDownBarVisible()
	{
		if (IsShowFallDownBar != FallDownBarVisible)
		{
			FallDownBarVisible = IsShowFallDownBar;
			((UUIItem)GetSprite(12)).SetUIActive(FallDownBarVisible);
			if (FallDownBarVisible)
			{
				PlayTweenAnim(23);
			}
			else
			{
				StopTweenAnim(23);
			}
		}
	}

	private void RefreshFallDownBar()
	{
		if (!IsShowFallDownBar)
		{
			return;
		}
		float attributeCurrentValueById = HeadStateData.GetAttributeCurrentValueById((EAttributeType)136);
		float attributeCurrentValueById2 = HeadStateData.GetAttributeCurrentValueById((EAttributeType)135);
		float num = 1f - attributeCurrentValueById / attributeCurrentValueById2;
		if (num >= 0f && num <= 1f)
		{
			UUISprite? sprite = GetSprite(12);
			if (FallDownBarWidth == 0f)
			{
				FallDownBarWidth = GetItem(11).GetWidth();
			}
			((UUIItem)sprite).SetStretchRight(FallDownBarWidth * num);
			float num2 = 1f;
			if (num > 0.8f)
			{
				num2 = (1f - num) * 5f;
			}
			if (TailCount != num2)
			{
				TailCount = num2;
				GetUiNiagara(13).SetNiagaraVarFloat("Count", num2);
			}
		}
	}

	private void RefreshHpColor()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		string hpColor = GetHpColor();
		if (!string.IsNullOrEmpty(hpColor))
		{
			FColor color = FColor.FromHex(hpColor);
			UUISprite? sprite = GetSprite(0);
			if (sprite != null)
			{
				((UUIItem)sprite).SetColor(color);
			}
		}
	}

	private void InitAllTweenAnim()
	{
		InitTweenAnim(19);
		InitTweenAnim(20);
		InitTweenAnim(21);
		InitTweenAnim(22);
		InitTweenAnim(23);
		InitTweenAnim(24);
		InitTweenAnim(30);
		InitTweenAnim(31);
	}

	private void InitTweenAnim(int componentType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		TArray<UActorComponent> val = ((UActorComponent)GetItem(componentType)).GetOwner().K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass()));
		List<ULGUIPlayTweenComponent> list = new List<ULGUIPlayTweenComponent>(val.Count);
		Enumerator<UActorComponent> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				UActorComponent current = enumerator.Current;
				list.Add((ULGUIPlayTweenComponent)current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		TweenAnimMap[componentType] = list;
	}

	private void PlayTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Play();
		}
	}

	private void StopTweenAnim(int componentType)
	{
		if (!TweenAnimMap.TryGetValue(componentType, out List<ULGUIPlayTweenComponent> value))
		{
			return;
		}
		foreach (ULGUIPlayTweenComponent item in value)
		{
			item.Stop();
		}
	}
}
