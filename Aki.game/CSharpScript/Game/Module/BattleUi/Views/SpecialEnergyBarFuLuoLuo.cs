using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarFuLuoLuo : SpecialEnergyBarBase
{
	private enum EChildType
	{
		KeyItem,
		SlotItem1,
		SlotItem2,
		SlotItem3,
		SlotItem4,
		SlotItem5,
		SlotItem6,
		PosItem1,
		PosItem2,
		PosItem3,
		PosItem4,
		PosItem5,
		PosItem6,
		AniNoteOffset,
		AniNoteReset,
		AniLock,
		AniDefault,
		AniBurst,
		NoteItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitBurstKeyItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFuLuoLuo _003C_003E4__this;

		public UUIItem keyItemContainer;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFuLuoLuo specialEnergyBarFuLuoLuo = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				if (!Info.Instance.IsInTouch() && specialEnergyBarFuLuoLuo.BurstConfig.KeyInfoList.Count > 0)
				{
					specialEnergyBarFuLuoLuo.BurstKeyItem = new SpecialEnergyBarKeyItem();
					specialEnergyBarFuLuoLuo.BurstKeyItem.SetConfig(specialEnergyBarFuLuoLuo.BurstConfig);
					UniTask val2 = specialEnergyBarFuLuoLuo.BurstKeyItem.CreateThenShowByResourceIdAsync("UiItem_EnergyBarHotKey", keyItemContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBurstKeyItem_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_00be;
				}
				goto end_IL_000e;
				IL_00be:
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
	private struct _003CInitNoteItems_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFuLuoLuo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFuLuoLuo specialEnergyBarFuLuoLuo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					AActor owner = ((UActorComponent)specialEnergyBarFuLuoLuo.GetItem(18)).GetOwner();
					for (int i = 0; i < 7; i++)
					{
						AActor actor = owner;
						if (i != 0)
						{
							actor = LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)specialEnergyBarFuLuoLuo.RootItem);
						}
						SpecialEnergyBarFuLuoLuoNoteItem specialEnergyBarFuLuoLuoNoteItem = new SpecialEnergyBarFuLuoLuoNoteItem();
						specialEnergyBarFuLuoLuo.NoteItemList.Add(specialEnergyBarFuLuoLuoNoteItem);
						list.Add(specialEnergyBarFuLuoLuoNoteItem.CreateThenShowByActorAsync(actor));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitNoteItems_003Ed__28>(ref val2, ref this);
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
	private struct _003COnBeforeStartAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpecialEnergyBarFuLuoLuo _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpecialEnergyBarFuLuoLuo specialEnergyBarFuLuoLuo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						specialEnergyBarFuLuoLuo.InitKeyItem(specialEnergyBarFuLuoLuo.GetItem(0)),
						specialEnergyBarFuLuoLuo.InitBurstKeyItem(specialEnergyBarFuLuoLuo.GetItem(0)),
						specialEnergyBarFuLuoLuo.InitNoteItems()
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

	private const int SPECIAL_ENERGY_COUNT = 6;

	[StaticVariableRuleIgnore]
	private static readonly int LockTag = GameplayTagDefine.EGameplayTagId["角色.R2T1FuluoluoMd10011.状态标识.乐谱锁定"];

	[StaticVariableRuleIgnore]
	private static readonly int BurstTag = GameplayTagDefine.EGameplayTagId["角色.R2T1FuluoluoMd10011.状态标识.大招状态"];

	[StaticVariableRuleIgnore]
	private static readonly int DisableTag = GameplayTagDefine.EGameplayTagId["角色.R2T1FuluoluoMd10011.状态标识.强化重击CD"];

	private const int FIRST_NOTE_TIME = 1250;

	private const int NOTE_INTERVAL_TIME = 4000;

	private const int BURST_CONFIG_ID = 160801;

	private Entity? Entity;

	private SpecialEnergyBarInfo? BurstConfig;

	private SpecialEnergyBarKeyItem? BurstKeyItem;

	private List<int> SpecialEnergyTypeList = new List<int>();

	private List<int> LastSpecialEnergyTypeList = new List<int>();

	private readonly List<FColor> ColorList = new List<FColor>();

	private readonly List<SpecialEnergyBarFuLuoLuoNoteItem> NoteItemList = new List<SpecialEnergyBarFuLuoLuoNoteItem>();

	private readonly List<UUIItem> SlotItemList = new List<UUIItem>();

	private readonly List<UUIItem> PosItemList = new List<UUIItem>();

	private bool LockState;

	private bool BurstState;

	private bool KeyDisableState;

	private bool IsPerforming;

	private TimerHandle? PerformTimer;

	private int NoteCount;

	private float TimeScale = -1f;

	protected override void OnRegisterComponent()
	{
		int num = 19;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnInitData()
	{
		BurstConfig = BattleUiModel.Instance.SpecialEnergyBarData.GetSpecialEnergyBarInfo(160801);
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

	[AsyncStateMachine(typeof(_003CInitBurstKeyItem_003Ed__27))]
	protected UniTask InitBurstKeyItem(UUIItem keyItemContainer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBurstKeyItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.keyItemContainer = keyItemContainer;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBurstKeyItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitNoteItems_003Ed__28))]
	private UniTask InitNoteItems()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitNoteItems_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitNoteItems_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		Entity = (Entity?)(object)RoleData?.EntityHandle?.Entity;
		if (!string.IsNullOrEmpty(Config?.EffectColor))
		{
			FColor item = FColor.FromHex(Config.EffectColor);
			ColorList.Add(item);
		}
		if (Config?.OtherEffectColorList != null)
		{
			foreach (string otherEffectColor in Config.OtherEffectColorList)
			{
				FColor item2 = FColor.FromHex(otherEffectColor);
				ColorList.Add(item2);
			}
		}
		InitTweenAnim(13);
		InitTweenAnim(14);
		InitTweenAnim(15);
		InitTweenAnim(16);
		InitTweenAnim(17);
		for (int i = 0; i < 6; i++)
		{
			UUIItem item3 = GetItem(7 + i);
			PosItemList.Add(item3);
			UUIItem item4 = GetItem(1 + i);
			SlotItemList.Add(item4);
		}
		RefreshBar(isStart: true);
		RefreshTimeScale();
	}

	protected override void AddEvents()
	{
		base.AddEvents();
		ListenForTagAddOrRemoveChanged(LockTag, OnLockTagChange);
		ListenForTagAddOrRemoveChanged(BurstTag, OnBurstTagChange);
		ListenForTagAddOrRemoveChanged(DisableTag, OnDisableTagChange);
		if (Entity != null)
		{
			EventSystem.Instance.AddWithTarget<float, ETimeScaleSourceType>(Entity, EEventName.CharBeHitTimeScale, CharBeHitTimeScale);
		}
		EventSystem.Instance.Add(EEventName.TriggerUiTimeDilation, (Action)OnTimeScaleChange);
		EventSystem.Instance.Add<int>(EEventName.FuLuoLuoAddDuplicatedEnergy, OnAddDuplicatedEnergy);
	}

	protected override void RemoveEvents()
	{
		base.RemoveEvents();
		if (Entity != null)
		{
			EventSystem.Instance.RemoveWithTarget<float, ETimeScaleSourceType>(Entity, EEventName.CharBeHitTimeScale, CharBeHitTimeScale);
		}
		EventSystem.Instance.Remove(EEventName.TriggerUiTimeDilation, (Action)OnTimeScaleChange);
		EventSystem.Instance.Remove<int>(EEventName.FuLuoLuoAddDuplicatedEnergy, OnAddDuplicatedEnergy);
	}

	protected override void OnBeforeDestroy()
	{
		if (BurstKeyItem != null)
		{
			BurstKeyItem?.Destroy();
			BurstKeyItem = null;
		}
		RemovePerformTimer();
		base.OnBeforeDestroy();
	}

	private void OnLockTagChange(int tagId, bool tagExist)
	{
		SetLockState(tagExist);
	}

	private void OnBurstTagChange(int tagId, bool tagExist)
	{
		SetBurstState(tagExist);
	}

	private void OnDisableTagChange(int tagId, bool tagExist)
	{
		SetKeyDisableState(tagExist);
	}

	private void CharBeHitTimeScale(float _1, ETimeScaleSourceType _2)
	{
		OnTimeScaleChange();
	}

	private void OnTimeScaleChange()
	{
		if (IsPerforming)
		{
			RefreshTimeScale();
		}
	}

	private void RefreshTimeScale()
	{
		float num = 1f;
		if (BuffComponent != null)
		{
			num = BuffComponent.GetTimeScale();
		}
		if (TimeScale == num)
		{
			return;
		}
		TimeScale = num;
		if (PerformTimer != null && TimerSystem.Instance.Has(PerformTimer))
		{
			if (TimeScale <= 0f)
			{
				if (!TimerSystem.Instance.IsPause(PerformTimer))
				{
					TimerSystem.Instance.Pause(PerformTimer, (string)null);
				}
			}
			else
			{
				if (TimerSystem.Instance.IsPause(PerformTimer))
				{
					TimerSystem.Instance.Resume(PerformTimer);
				}
				TimerSystem.Instance.ChangeDilation(PerformTimer, TimeScale, (string)null);
			}
		}
		float timeScale = num / Time.Instance.InverseSelfCenteredTimeDilation;
		SetTweenTimeScale(17, timeScale);
	}

	private void OnAddDuplicatedEnergy(int entityId)
	{
		if (SpecialEnergyTypeList.Count < 6)
		{
			return;
		}
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < 6; i++)
		{
			num2 = SpecialEnergyTypeList[i];
			if (num2 != 3)
			{
				num = i;
				break;
			}
		}
		if (num2 == 0)
		{
			return;
		}
		for (int j = num + 1; j < 6; j++)
		{
			if (SpecialEnergyTypeList[j] != num2)
			{
				return;
			}
		}
		PlayAniNoteOffset(num, 6);
	}

	protected override void OnAttributeChanged()
	{
		RefreshBar();
	}

	protected override void OnMaxAttributeChanged()
	{
	}

	private void RefreshBar(bool isStart = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!isStart)
		{
			List<int> lastSpecialEnergyTypeList = LastSpecialEnergyTypeList;
			LastSpecialEnergyTypeList = SpecialEnergyTypeList;
			SpecialEnergyTypeList = lastSpecialEnergyTypeList;
		}
		SpecialEnergyTypeList.Clear();
		int num = (int)AttributeComponent.GetCurrentValue(AttributeId);
		for (int i = 0; i < 6; i++)
		{
			int num2 = (6 - i - 1) * 2;
			int num3 = (num & (3 << num2)) >> num2;
			if (num3 > 0)
			{
				SpecialEnergyTypeList.Add(num3);
			}
		}
		if (isStart)
		{
			for (int j = 0; j < 6; j++)
			{
				SpecialEnergyBarFuLuoLuoNoteItem specialEnergyBarFuLuoLuoNoteItem = NoteItemList[j];
				int valueOrDefault = ListExtensions.GetValueOrDefault<int>((IReadOnlyList<int>)SpecialEnergyTypeList, j, 0);
				specialEnergyBarFuLuoLuoNoteItem.SetEnergyType(valueOrDefault);
				specialEnergyBarFuLuoLuoNoteItem.SetParent(SlotItemList[j]);
			}
			NoteItemList[6].SetEnergyType(0);
			SetLockState(TagComponent?.HasTag(LockTag) ?? false, isStart);
			SetBurstState(TagComponent?.HasTag(BurstTag) ?? false, isStart);
			SetKeyDisableState(TagComponent?.HasTag(DisableTag) ?? false);
		}
		else
		{
			int count = LastSpecialEnergyTypeList.Count;
			int count2 = SpecialEnergyTypeList.Count;
			if (count2 > count)
			{
				RefreshAllNoteItemEnergyType();
			}
			else if (count2 == count)
			{
				int num4 = -1;
				for (int k = 0; k < count2; k++)
				{
					if (LastSpecialEnergyTypeList[k] != 3)
					{
						num4 = k;
						break;
					}
				}
				if (num4 >= 0)
				{
					PlayAniNoteOffset(num4, count2);
				}
			}
			else if (!BurstState)
			{
				RefreshAllNoteItemEnergyType();
			}
		}
		RefreshKeyItem(isStart);
		RefreshKeyEnable(isStart);
	}

	private void PlayAniNoteOffset(int startIndex, int specialEnergyTypeNum)
	{
		SpecialEnergyBarFuLuoLuoNoteItem specialEnergyBarFuLuoLuoNoteItem = NoteItemList[startIndex];
		NoteItemList.RemoveAt(startIndex);
		NoteItemList.Add(specialEnergyBarFuLuoLuoNoteItem);
		StopTweenAnim(13);
		PosItemList[5].SetAlpha(1f);
		specialEnergyBarFuLuoLuoNoteItem.SetParent(SlotItemList[startIndex]);
		for (int i = 0; i < startIndex; i++)
		{
			NoteItemList[i].SetParent(SlotItemList[i]);
		}
		for (int j = startIndex; j < specialEnergyTypeNum; j++)
		{
			NoteItemList[j].SetParent(PosItemList[j]);
		}
		RefreshAllNoteItemEnergyType();
		PlayTweenAnim(13);
	}

	private void RefreshKeyItem(bool isStart)
	{
		if (BurstState)
		{
			KeyItem?.SetUiActive(visibility: false);
			BurstKeyItem?.SetUiActive(visibility: false);
		}
		else if (LockState)
		{
			KeyItem?.SetUiActive(visibility: false);
			BurstKeyItem?.SetUiActive(visibility: true);
			BurstKeyItem?.RefreshKeyEnable(enable: true, isStart);
		}
		else
		{
			KeyItem?.SetUiActive(visibility: true);
			BurstKeyItem?.SetUiActive(visibility: false);
		}
	}

	private void RefreshKeyEnable(bool isStart)
	{
		bool keyEnable = GetKeyEnable();
		KeyItem?.RefreshKeyEnable(keyEnable, isStart);
	}

	protected override bool GetKeyEnable()
	{
		if (SpecialEnergyTypeList.Count < 6)
		{
			return false;
		}
		if (KeyDisableState)
		{
			return false;
		}
		return true;
	}

	private void SetKeyDisableState(bool state)
	{
		if (KeyDisableState != state)
		{
			KeyDisableState = state;
			RefreshKeyEnable(isStart: false);
		}
	}

	private void RefreshAllNoteItemEnergyType()
	{
		for (int i = 0; i < NoteItemList.Count; i++)
		{
			SpecialEnergyBarFuLuoLuoNoteItem specialEnergyBarFuLuoLuoNoteItem = NoteItemList[i];
			int valueOrDefault = ListExtensions.GetValueOrDefault<int>((IReadOnlyList<int>)SpecialEnergyTypeList, i, 0);
			specialEnergyBarFuLuoLuoNoteItem.SetEnergyType(valueOrDefault);
		}
	}

	private void SetLockState(bool state, bool isStart = false)
	{
		if (LockState == state)
		{
			return;
		}
		LockState = state;
		if (state)
		{
			StopTweenAnim(16);
			PlayTweenAnim(15);
		}
		else
		{
			StopTweenAnim(15);
			PlayTweenAnim(16);
		}
		foreach (SpecialEnergyBarFuLuoLuoNoteItem noteItem in NoteItemList)
		{
			noteItem.SetLockState(state);
		}
		if (!isStart)
		{
			RefreshKeyItem(isStart);
		}
	}

	private void SetBurstState(bool state, bool isStart = false)
	{
		if (BurstState != state)
		{
			BurstState = state;
			if (state)
			{
				StartBurstAnim();
			}
			else
			{
				StopBurstAnim();
			}
			if (!isStart)
			{
				RefreshKeyItem(isStart);
			}
		}
	}

	private void StartBurstAnim()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		if (IsPerforming)
		{
			return;
		}
		IsPerforming = true;
		NoteCount = 0;
		for (int i = 0; i < 6; i++)
		{
			NoteItemList[i].SetParent(SlotItemList[i]);
		}
		StopTweenAnim(16);
		PlayTweenAnim(17);
		RefreshTimeScale();
		PerformTimer = TimerSystem.Instance.Delay((TTimerAction)OnFirstNoteTimer, 1250f, (Stat)null, (string)null, true, 1f);
		if (PerformTimer != null && TimeScale != 1f)
		{
			if (TimeScale <= 0f)
			{
				TimerSystem.Instance.Pause(PerformTimer, (string)null);
			}
			else
			{
				TimerSystem.Instance.ChangeDilation(PerformTimer, TimeScale, (string)null);
			}
		}
	}

	private void StopBurstAnim()
	{
		IsPerforming = false;
		StopTweenAnim(17);
		PlayTweenAnim(16);
		RefreshAllNoteItemEnergyType();
		foreach (UUIItem slotItem in SlotItemList)
		{
			slotItem.SetAlpha(1f);
		}
		for (int i = 0; i < 6; i++)
		{
			SpecialEnergyBarFuLuoLuoNoteItem specialEnergyBarFuLuoLuoNoteItem = NoteItemList[i];
			specialEnergyBarFuLuoLuoNoteItem.SetParent(SlotItemList[i]);
			specialEnergyBarFuLuoLuoNoteItem.SetPerformState(state: false);
		}
		NoteItemList[6].SetPerformState(state: false);
		RemovePerformTimer();
		RefreshTimeScale();
	}

	private void OnFirstNoteTimer(float _)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		NextNotePerform();
		NoteCount++;
		PerformTimer = TimerSystem.Instance.Loop((TTimerAction)OnTimer, 4000f, 5, TimeScale, (Stat)null, (string)null, true);
	}

	private void OnTimer(float _)
	{
		NextNotePerform();
		NoteCount++;
		if (NoteCount >= 6)
		{
			RemovePerformTimer();
		}
	}

	private void NextNotePerform()
	{
		SpecialEnergyBarFuLuoLuoNoteItem specialEnergyBarFuLuoLuoNoteItem = ListExtensions.Shift<SpecialEnergyBarFuLuoLuoNoteItem>((IList<SpecialEnergyBarFuLuoLuoNoteItem>)NoteItemList);
		NoteItemList.Add(specialEnergyBarFuLuoLuoNoteItem);
		specialEnergyBarFuLuoLuoNoteItem.SetPerformState(state: true);
	}

	private void RemovePerformTimer()
	{
		if (PerformTimer != null && TimerSystem.Instance.Has(PerformTimer))
		{
			TimerSystem.Instance.Remove(PerformTimer);
			PerformTimer = null;
		}
	}
}
