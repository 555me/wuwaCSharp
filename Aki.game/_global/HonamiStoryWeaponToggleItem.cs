using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryWeaponToggleItem : UiPanelBase, IGridProxy<IHonamiStoryWeaponToggleItemData>
{
	private enum EHonamiStoryWeaponToggleItemComponent
	{
		IconTexture,
		SuitItemOne,
		SuitItemTwo,
		SuitItemThree,
		NewItem,
		Toggle,
		SuitPanel,
		LockPanel,
		InfoPanel,
		RoleItem,
		RoleTexture,
		NumItem,
		NumText,
		SpriteEmpty,
		SpriteRoleLight,
		SpriteNumLight
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryWeaponToggleItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryWeaponToggleItem honamiStoryWeaponToggleItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					honamiStoryWeaponToggleItem.SuitActiveItemList = new List<HonamiStoryWeaponSuitActiveItem>();
					for (int i = 0; i < 3; i++)
					{
						HonamiStoryWeaponSuitActiveItem honamiStoryWeaponSuitActiveItem = new HonamiStoryWeaponSuitActiveItem();
						honamiStoryWeaponToggleItem.SuitActiveItemList.Add(honamiStoryWeaponSuitActiveItem);
						list.Add(honamiStoryWeaponSuitActiveItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryWeaponToggleItem.GetItem(1 + i)).GetOwner()));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				UUIExtendToggle? extendToggle = honamiStoryWeaponToggleItem.GetExtendToggle(5);
				if (extendToggle != null)
				{
					extendToggle.OnUndeterminedClicked.Add((Action)honamiStoryWeaponToggleItem.OnUndeterminedClicked);
				}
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

	private const int SUIT_ITEM_COUNT = 3;

	private int WeaponIdInternal;

	private EHonamiStoryWeaponUseWay UseWayInternal;

	private Action<HonamiStoryWeaponToggleItem> OnWeaponToggleClick;

	private List<HonamiStoryWeaponSuitActiveItem> SuitActiveItemList = new List<HonamiStoryWeaponSuitActiveItem>();

	private HonamiStoryRoleEquipData? EquipData;

	public IScrollViewDelegate<IGridProxy<IHonamiStoryWeaponToggleItemData>, IHonamiStoryWeaponToggleItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public int WeaponId => WeaponIdInternal;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action<EToggleState>(OnToggle));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(IHonamiStoryWeaponToggleItemData data, bool isSelected, int gridIndex)
	{
		WeaponIdInternal = data.WeaponId;
		UseWayInternal = data.UseWay;
		if (data.EquipData != null)
		{
			EquipData = data.EquipData;
		}
		RefreshItem();
	}

	public void RefreshItem()
	{
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(WeaponIdInternal);
		if (WeaponIdInternal <= 0 || weaponData == null)
		{
			UUIItem? item3 = GetItem(8);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			string resourceId = (HonamiStoryUtil.CheckInHonamiStoryDungeon() ? "SP_EquipBozaiLock" : "SP_EquipBozaiNor");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			UUISprite sprite = GetSprite(13);
			SetSpriteByPath(resourcePath, sprite, setSize: false, null, (bool _) =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				UActorComponent componentByClass = ((UActorComponent)sprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass()));
				UActorComponent obj = ((componentByClass is UUIExtendToggleSpriteTransition) ? componentByClass : null);
				if (obj != null)
				{
					((UUIExtendToggleSpriteTransition)obj).SetAllStateSprite(((UUISpriteBase)sprite).GetSprite());
				}
			});
			((UUIItem)sprite).SetUIActive(true);
			return;
		}
		Nullable config = weaponData.Config;
		bool isUnlock = weaponData.IsUnlock;
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(!isUnlock);
		}
		UUIItem? item5 = GetItem(6);
		if (item5 != null)
		{
			item5.SetUIActive(isUnlock);
		}
		HonamiStoryWeapon value;
		if (isUnlock)
		{
			value = config.Value;
			int[] suitIdList = value.SuitId();
			RefreshSuitActiveItems(suitIdList);
			if (UseWayInternal == EHonamiStoryWeaponUseWay.Change)
			{
				HonamiStoryRoleEquipData honamiStoryRoleEquipData = EquipData;
				if (honamiStoryRoleEquipData == null)
				{
					honamiStoryRoleEquipData = HonamiStoryModel.Instance.GetWeaponEquipState(WeaponIdInternal);
				}
				if (honamiStoryRoleEquipData != null)
				{
					int roleId = honamiStoryRoleEquipData.GetRoleId();
					if (roleId > 0)
					{
						Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
						if (roleConfig.HasValue)
						{
							RoleInfo value2 = roleConfig.Value;
							SetRoleIcon(value2.RoleHeadIcon, GetTexture(10), roleId);
							UUIItem? item6 = GetItem(9);
							if (item6 != null)
							{
								item6.SetUIActive(true);
							}
						}
					}
					else
					{
						int position = honamiStoryRoleEquipData.GetPosition();
						GetText(12).SetText((position + 1).ToString(), true);
						UUIItem? item7 = GetItem(11);
						if (item7 != null)
						{
							item7.SetUIActive(true);
						}
					}
				}
			}
		}
		SetNewItemShow(needEmit: false);
		value = config.Value;
		SetTextureByPath(value.IconToggle, GetTexture(0));
		UUIItem? item8 = GetItem(8);
		if (item8 != null)
		{
			item8.SetUIActive(true);
		}
		((UUIItem)GetSprite(13)).SetUIActive(false);
	}

	public void RefreshCurSelectLightSprite(HonamiStoryRoleEquipData curSelectEquipData)
	{
		((UUIItem)GetSprite(14)).SetUIActive(false);
		((UUIItem)GetSprite(15)).SetUIActive(false);
		if (UseWayInternal == EHonamiStoryWeaponUseWay.Change)
		{
			HonamiStoryRoleEquipData honamiStoryRoleEquipData = EquipData;
			if (honamiStoryRoleEquipData == null)
			{
				honamiStoryRoleEquipData = HonamiStoryModel.Instance.GetWeaponEquipState(WeaponIdInternal);
			}
			if (honamiStoryRoleEquipData != null && honamiStoryRoleEquipData.GetPosition() == curSelectEquipData.GetPosition())
			{
				((UUIItem)GetSprite(14)).SetUIActive(true);
				((UUIItem)GetSprite(15)).SetUIActive(true);
			}
		}
	}

	private void RefreshSuitActiveItems(IReadOnlyList<int> suitIdList)
	{
		HonamiStoryRoleEquipData honamiStoryRoleEquipData = EquipData;
		if (honamiStoryRoleEquipData == null)
		{
			honamiStoryRoleEquipData = HonamiStoryModel.Instance.GetWeaponEquipState(WeaponIdInternal);
		}
		int num = Math.Min(suitIdList.Count, 3);
		for (int i = 0; i < num; i++)
		{
			int suitId = suitIdList[i];
			SuitActiveItemList[i].Refresh(new HonamiStoryWeaponSuitData
			{
				SuitId = suitId,
				EquipData = honamiStoryRoleEquipData
			});
			SuitActiveItemList[i].SetUiActive(visibility: true);
		}
		for (int j = num; j < 3; j++)
		{
			SuitActiveItemList[j].SetUiActive(visibility: false);
		}
	}

	public HonamiStoryRoleEquipData? GetEquipData()
	{
		return EquipData;
	}

	public void BindWeaponToggleClick(Action<HonamiStoryWeaponToggleItem> callback)
	{
		OnWeaponToggleClick = callback;
	}

	private void OnUndeterminedClicked()
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet) ?? new HashSet<int>();
		hashSet.Remove(WeaponIdInternal);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet, hashSet);
		OnWeaponToggleClick?.Invoke(this);
		SetNewItemShow();
	}

	private void OnToggle(EToggleState toggleState)
	{
		OnUndeterminedClicked();
	}

	public void OnSelected()
	{
		GetExtendToggle(5).SetToggleStateForce((EToggleState)1, false, false, false);
	}

	public void OnDeselected()
	{
		GetExtendToggle(5).SetToggleStateForce((EToggleState)0, false, false, false);
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(IHonamiStoryWeaponToggleItemData data, int gridIndex)
	{
		return GridIndex;
	}

	public void SetIsEnable(bool value)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetAlpha(value ? 1f : 0.4f);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(value);
		}
	}

	public void SetNewItemShow(bool needEmit = true)
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet) ?? new HashSet<int>();
		if (UseWayInternal == EHonamiStoryWeaponUseWay.Equip)
		{
			bool uIActive = hashSet.Count > 0;
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(uIActive);
			}
		}
		else
		{
			bool uIActive2 = hashSet.Contains(WeaponIdInternal);
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(uIActive2);
			}
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.OnHonamiStoryBackpackClickWeapon);
		}
	}

	public void ResetToggleState()
	{
		GetExtendToggle(5).SetToggleStateForce((EToggleState)0, false, false, false);
	}
}
