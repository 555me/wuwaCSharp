using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryPlayerStateView : BattleVisibleChildView
{
	private enum EComponentType
	{
		LevelItem,
		RolePanel,
		RoleItem,
		RankPointA,
		RankPointB,
		RankPointC,
		RoleItemPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BattleHonamiStoryPlayerStateView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleHonamiStoryPlayerStateView battleHonamiStoryPlayerStateView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("HonamiStoryRankLevelList");
					if (intArrayConfig != null)
					{
						IEnumerator<int> enumerator = intArrayConfig.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								battleHonamiStoryPlayerStateView.RankLevelList.Add(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
					}
					battleHonamiStoryPlayerStateView.LevelView = new BattleHonamiStoryPlayerLevelView();
					list.Add(battleHonamiStoryPlayerStateView.LevelView.CreateThenShowByActorAsync(((UActorComponent)battleHonamiStoryPlayerStateView.GetItem(0)).GetOwner()));
					battleHonamiStoryPlayerStateView.RoleTipsDuration = ConfigCommonParamById.GetIntConfig("HonamiStoryRoleAutoEquipTipsDuration").GetValueOrDefault();
					int valueOrDefault = ConfigCommonParamById.GetIntConfig("HonamiStoryRoleAutoEquipTipsMaxSize").GetValueOrDefault();
					UUIItem item = battleHonamiStoryPlayerStateView.GetItem(1);
					UUIItem item2 = battleHonamiStoryPlayerStateView.GetItem(2);
					item2.SetUIActive(false);
					for (int i = 0; i < valueOrDefault; i++)
					{
						UUIItem val = LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item);
						BattleHonamiStoryRoleItem battleHonamiStoryRoleItem = new BattleHonamiStoryRoleItem();
						battleHonamiStoryRoleItem.RegisterOnAfterHide(battleHonamiStoryPlayerStateView.OnRoleItemAfterHide);
						battleHonamiStoryPlayerStateView.RoleItems.Add(battleHonamiStoryRoleItem);
						battleHonamiStoryPlayerStateView.WaitingRoleItems.Add(i);
						list.Add(battleHonamiStoryRoleItem.CreateByActorAsync(((UActorComponent)val).GetOwner()));
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	private int CurrentRank = -1;

	private readonly List<int> RankLevelList = new List<int>();

	private BattleHonamiStoryPlayerLevelView? LevelView;

	private int RoleTipsDuration;

	private readonly List<BattleHonamiStoryRoleItem> RoleItems = new List<BattleHonamiStoryRoleItem>();

	private readonly Queue<HonamiStoryRoleItemData> RoleItemDataQueue = new Queue<HonamiStoryRoleItemData>(4);

	private readonly List<int> WaitingRoleItems = new List<int>();

	private readonly Queue<int> ShowingRoleItemQueue = new Queue<int>(4);

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 7;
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
		ComponentRegisterInfos = list;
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

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		int powerLevel = HonamiStoryModel.Instance.PlayerData.PowerLevel;
		LevelView?.RefreshLevel(0, powerLevel, isInit: true);
		RefreshPlayerRank(powerLevel, isInit: true);
		SequencePlayer = new UiSequencePlayer(RootItem);
		GetItem(6).SetUIActive(true);
		PlayRolePanelSequence(isExtended: false);
		AddEvents();
	}

	public override void Reset()
	{
		RemoveEvents();
		SequencePlayer?.Clear();
		SequencePlayer = null;
		base.Reset();
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnHonamiStoryPowerLevelUpdate, (Delegate)new Action<int, int>(OnRefreshLevel));
		EventSystem.Instance.Add(EEventName.OnHonamiStoryPickUpAutoEquip, (Delegate)new Action<int>(OnPickUpAutoEquip));
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryPowerLevelUpdate, (Delegate)new Action<int, int>(OnRefreshLevel));
		EventSystem.Instance.Remove(EEventName.OnHonamiStoryPickUpAutoEquip, (Delegate)new Action<int>(OnPickUpAutoEquip));
	}

	private void OnRefreshLevel(int oldValue, int newValue)
	{
		LevelView?.RefreshLevel(oldValue, newValue);
		RefreshPlayerRank(newValue);
	}

	private void RefreshPlayerRank(int newLevel, bool isInit = false)
	{
		int num = -1;
		for (int i = 0; i < RankLevelList.Count; i++)
		{
			int num2 = RankLevelList[i];
			if (newLevel < num2)
			{
				break;
			}
			num = i;
		}
		if (isInit || num != CurrentRank)
		{
			CurrentRank = num;
			_003C_003Ey__InlineArray3<EComponentType> buffer = default;
			buffer[0] = EComponentType.RankPointB;
			buffer[1] = EComponentType.RankPointA;
			buffer[2] = EComponentType.RankPointC;
			Span<EComponentType> span = buffer;
			for (int j = 0; j < span.Length; j++)
			{
				GetItem((int)span[j]).SetUIActive(num >= j);
			}
		}
	}

	private void OnPickUpAutoEquip(int position)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryRoleEquipData roleItemDataByPosition = HonamiStoryModel.Instance.GetRoleItemDataByPosition(position);
		if (roleItemDataByPosition == null)
		{
			return;
		}
		HonamiStoryEquipItemData itemDataByPosition = roleItemDataByPosition.GetItemDataByPosition(position);
		if (itemDataByPosition == null)
		{
			return;
		}
		List<int> list = null;
		List<HonamiStoryWeaponSuitActiveData> list2 = null;
		HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(roleItemDataByPosition.GetWeaponId());
		if (weaponData != null)
		{
			list = new List<int>();
			list2 = new List<HonamiStoryWeaponSuitActiveData>();
			HonamiStoryWeapon value = weaponData.Config.Value;
			foreach (int item in value.SuitIdIter())
			{
				list.Add(item);
				list2.Add(roleItemDataByPosition.IsSuitActivate(item));
			}
		}
		HonamiStoryRoleItemData honamiStoryRoleItemData = new HonamiStoryRoleItemData
		{
			RoleId = roleItemDataByPosition.GetRoleId(),
			ItemSubType = itemDataByPosition.GetSubType(),
			BuffActive = roleItemDataByPosition.CheckItemBuffIsActive(itemDataByPosition),
			SuitIdList = list,
			SuitDataList = list2
		};
		RoleItemDataQueue.Push(honamiStoryRoleItemData);
		TryShowRoleItem();
	}

	private void TryShowRoleItem()
	{
		if (RoleItemDataQueue.Size == 0)
		{
			if (WaitingRoleItems.Count == RoleItems.Count)
			{
				PlayRolePanelSequence(isExtended: false);
			}
		}
		else if (WaitingRoleItems.Count <= 0)
		{
			int index = default;
			if (ShowingRoleItemQueue.TryGetFront(ref index))
			{
				RoleItems[index].HideRoleItem();
			}
		}
		else
		{
			int num = default;
			if (!ListExtensions.TryPop<int>((IList<int>)WaitingRoleItems, ref num))
			{
				return;
			}
			if (ShowingRoleItemQueue.Size == 0)
			{
				PlayRolePanelSequence(isExtended: true);
			}
			HonamiStoryRoleItemData honamiStoryRoleItemData = RoleItemDataQueue.Pop();
			if (honamiStoryRoleItemData == null)
			{
				return;
			}
			RoleItems[num].ShowRoleItem(honamiStoryRoleItemData, RoleTipsDuration);
			ShowingRoleItemQueue.Push(num);
			int num2 = 0;
			foreach (int item in ShowingRoleItemQueue)
			{
				RoleItems[item].GetRootItem().SetHierarchyIndex(num2++);
			}
		}
	}

	private void OnRoleItemAfterHide()
	{
		int item = default;
		if (ShowingRoleItemQueue.TryPop(ref item))
		{
			WaitingRoleItems.Add(item);
		}
		TryShowRoleItem();
	}

	private void PlayRolePanelSequence(bool isExtended)
	{
		SequencePlayer?.StopPrevSequence(needEvent: false, toLastFrame: true);
		SequencePlayer?.PlaySequencePurely(isExtended ? "Extended" : "Basics");
	}
}
