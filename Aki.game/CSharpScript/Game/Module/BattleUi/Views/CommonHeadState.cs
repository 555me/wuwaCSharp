using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class CommonHeadState : HeadStateViewBase
{
	private enum EChildComponentType
	{
		NormalHpBarSprite,
		BarBufferSprite,
		HpLight,
		LevelText,
		DetailItem,
		BuffHorizontalItem,
		ShieldBarSprite,
		ExtraItem,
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
	private struct _003CInitDefenseItemAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonHeadState _003C_003E4__this;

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
			CommonHeadState commonHeadState = _003C_003E4__this;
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
					commonHeadState.DefenseItem = new MonsterDefenseItem();
					UUIItem item = commonHeadState.GetItem(14);
					UniTask val2 = commonHeadState.DefenseItem.InitializeAsync(item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitDefenseItemAsync_003Ed__10>(ref val, ref this);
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
	private struct _003CInitWeaknessItemAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonHeadState _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			CommonHeadState commonHeadState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					commonHeadState.WeaknessItem = new HeadStateWeaknessItem();
					commonHeadState.WeaknessContainer = commonHeadState.GetItem(8);
					UniTask val = commonHeadState.WeaknessItem.InitializeAsync((USceneComponent)(object)commonHeadState.WeaknessContainer, 0.5f);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitWeaknessItemAsync_003Ed__9>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonHeadState _003C_003E4__this;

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
			CommonHeadState commonHeadState = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						commonHeadState.InitWeaknessItemAsync(),
						commonHeadState.InitDefenseItemAsync()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__8>(ref val2, ref this);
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

	private readonly BuffItemContainer BuffItemContainer = new BuffItemContainer();

	private float HpParentWidth;

	private UUIItem? WeaknessContainer;

	private HeadStateWeaknessItem? WeaknessItem;

	private MonsterDefenseItem? DefenseItem;

	private bool BarBufferSpriteAcitve;

	private readonly Dictionary<int, List<ULGUIPlayTweenComponent>> TweenAnimMap = new Dictionary<int, List<ULGUIPlayTweenComponent>>();

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		span[num2] = (3, typeof(UUIText));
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
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUINiagara));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__8))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitWeaknessItemAsync_003Ed__9))]
	private UniTask InitWeaknessItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitWeaknessItemAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitWeaknessItemAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitDefenseItemAsync_003Ed__10))]
	private UniTask InitDefenseItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitDefenseItemAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitDefenseItemAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void ActiveBattleHeadState(HeadStateData headStateData)
	{
		base.ActiveBattleHeadState(headStateData);
		RefreshHpAndShield();
		RefreshLevelText();
		RefreshHeadStateDetail();
		RefreshLevelTextVisible();
		RefreshBuffVisible();
		RefreshBuff();
		RefreshHpColor();
		RefreshWeaknessItem(isStart: true);
		RefreshDefenseItem(isStart: true);
	}

	protected override void OnStart()
	{
		UseRenderableOnStart();
		InitAllTweenAnim();
		HpParentWidth = ((UUIItem)GetSprite(2)).GetParentAsUIItem().GetWidth();
		BuffItemContainer.Init(GetItem(5), 6, isSmallContainer: true);
	}

	protected override void OnBeforeDestroy()
	{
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
		UUIItem item = GetItem(7);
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

	protected override void ResetBattleHeadState()
	{
		BuffItemContainer.ClearAll();
		WeaknessItem?.Refresh(null);
		DefenseItem?.Refresh(null);
		base.ResetBattleHeadState();
	}

	private void RefreshWeaknessItem(bool isStart = false)
	{
		((UUIItem)GetUiNiagara(11)).SetUIActive(false);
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
			GetSprite(10).SetFillAmount(CurrentBarPercent);
		}
	}

	private void RefreshHpWeaknessState(bool isStart = false)
	{
		if (WeaknessItem.IsInBreakAnim())
		{
			GetItem(9).SetUIActive(true);
			if (!isStart)
			{
				PlayTweenAnim(13);
			}
		}
		else if (WeaknessItem.IsFullState())
		{
			GetItem(9).SetUIActive(true);
			if (!isStart)
			{
				PlayTweenAnim(12);
			}
		}
		else
		{
			GetItem(9).SetUIActive(false);
		}
	}

	private void OnWeaknessStateChanged()
	{
		RefreshHpWeaknessPercent();
		RefreshHpWeaknessState();
	}

	private void RefreshDefenseItem(bool isStart = false)
	{
		if (HeadStateData != null && DefenseItem != null && HeadStateData.MarkMonsterDefense)
		{
			HeadStateData.MarkMonsterDefense = false;
			Entity entity = HeadStateData.GetEntity();
			DefenseItem.Refresh(entity);
			if (entity != null)
			{
				EventSystem.Instance.Emit<Entity>(EEventName.CommonHeadStateDefenseRefresh, entity);
			}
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

	protected override string GetResourceId()
	{
		return "UiItem_LittleMonsterState_Prefab";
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

	private void RefreshHeadStateDetail()
	{
		bool flag = IsDetailVisible();
		GetItem(4).SetUIActive(flag);
		ExtraItem?.SetUiActive(flag);
		WeaknessContainer.SetUIActive(flag);
	}

	private void RefreshLevelTextVisible()
	{
		bool uIActive = IsLevelTextVisible();
		((UUIItem)GetText(3)).SetUIActive(uIActive);
	}

	private void RefreshBuffVisible()
	{
		bool uIActive = IsBuffVisible();
		GetItem(5).SetUIActive(uIActive);
	}

	private void TickBuffItem(float delta)
	{
		if (IsBuffVisible())
		{
			BuffItemContainer.Tick(delta);
		}
	}

	public void RefreshHpAndShield(bool bPlayBarAnimation = false)
	{
		var (num, shieldBarPercent) = GetHpAndShieldPercent();
		SetHpBarPercent(num);
		SetShieldBarPercent(shieldBarPercent);
		if (bPlayBarAnimation)
		{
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
		UUISprite sprite = GetSprite(1);
		if (BarBufferSpriteAcitve)
		{
			BarBufferSpriteAcitve = false;
			((UUIItem)sprite).SetAlpha(0f);
		}
	}

	protected override void OnLerpBarBufferPercent(float percent)
	{
		SetBarBufferPercent(percent);
	}

	private void SetHpBarPercent(float percent)
	{
		GetSprite(0).SetFillAmount(percent);
	}

	private void SetBarBufferPercent(float percent)
	{
		UUISprite sprite = GetSprite(1);
		sprite.SetFillAmount(percent);
		if (!BarBufferSpriteAcitve)
		{
			BarBufferSpriteAcitve = true;
			((UUIItem)sprite).SetAlpha(0.9f);
		}
		UUISprite? sprite2 = GetSprite(2);
		((UUIItem)sprite2).SetStretchLeft(HpParentWidth * CurrentBarPercent - 2f);
		((UUIItem)sprite2).SetStretchRight(HpParentWidth * (1f - percent) - 2f);
	}

	private void SetShieldBarPercent(float percent)
	{
		UUISprite sprite = GetSprite(6);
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
		RefreshHpAndShield();
	}

	protected override void OnChangeTeam()
	{
		RefreshLevelText();
	}

	protected override void OnLevelChanged(EAttributeType attributeId, float newValue, float oldValue)
	{
		RefreshLevelText();
	}

	protected override void OnRoleLevelChange(int configId, int exp, int level)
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
			UUIText text = GetText(3);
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

	private void InitAllTweenAnim()
	{
		InitTweenAnim(12);
		InitTweenAnim(13);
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
}
