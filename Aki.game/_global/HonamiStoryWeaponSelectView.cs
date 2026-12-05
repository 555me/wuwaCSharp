using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryWeaponSelectView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EHonamiStoryWeaponSelectComponent
	{
		SkillModeToggle,
		WeaponPanelVerticalLayout,
		WeaponPanelItem,
		ConfirmButton,
		ItemCaption,
		DetailPanel,
		WeaponName,
		WeaponSkillTitle,
		WeaponSkillDesc,
		TagTitle,
		TagLayout,
		TagItem,
		SuitTitle,
		SuitVerticalLayout,
		SuitItem,
		GetTitleText,
		GetDescText,
		TagPanel,
		SuitPanel,
		GetPanel,
		LockPanel
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryWeaponSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryWeaponSelectView honamiStoryWeaponSelectView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				EHonamiStoryWeaponType[] weaponTypeList;
				List<EHonamiStoryWeaponType> list;
				EHonamiStoryWeaponType[] array;
				switch (num)
				{
				default:
					honamiStoryWeaponSelectView.InitData();
					honamiStoryWeaponSelectView.InitComponents();
					honamiStoryWeaponSelectView.PanelLock = new FunctionalPanelConditionLock();
					val2 = honamiStoryWeaponSelectView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)honamiStoryWeaponSelectView.GetItem(20)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00a3;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a3;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0147;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0147:
					val.GetResult();
					honamiStoryWeaponSelectView.InitWeaponToggleList();
					honamiStoryWeaponSelectView.DescToggleItem = new HonamiStorySkillDescToggle();
					val2 = honamiStoryWeaponSelectView.DescToggleItem.CreateThenShowByActorAsync(((UActorComponent)honamiStoryWeaponSelectView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_00a3:
					val.GetResult();
					weaponTypeList = HonamiStoryModel.Instance.GetWeaponTypeList();
					list = new List<EHonamiStoryWeaponType>();
					array = weaponTypeList;
					foreach (EHonamiStoryWeaponType item in array)
					{
						list.Add(item);
					}
					val2 = honamiStoryWeaponSelectView.WeaponPanelVerticalLayout.RefreshByDataAsync(list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0147;
				}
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

	public PopupCaptionItem PopupCaption;

	private HonamiStoryRoleEquipData? EquipData;

	private HonamiStoryWeaponToggleItem? CurSelectWeaponToggleItem;

	private readonly List<HonamiStoryWeaponToggleItem> WeaponToggleList = new List<HonamiStoryWeaponToggleItem>();

	private GenericLayout<HonamiStoryWeaponPanelItem, EHonamiStoryWeaponType> WeaponPanelVerticalLayout;

	private GenericLayout<HonamiStoryWeaponTagItem, int> TagLayout;

	private GenericLayout<HonamiStoryWeaponSuitInfoItem, IHonamiStoryWeaponSuitData> SuitVerticalLayout;

	private ButtonItem ConfirmButtonItem;

	private FunctionalPanelConditionLock PanelLock;

	private HonamiStorySkillDescToggle? DescToggleItem;

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnHonamiStorySkillDescModeChange, OnSkillDescModeChange);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<bool>(EEventName.OnHonamiStorySkillDescModeChange, OnSkillDescModeChange);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(8),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.HonamiStory
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	protected override void OnBeforeShow()
	{
		UUIItem? item = GetItem(19);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UpdateDetailView();
	}

	protected override void OnBeforeHide()
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet) ?? new HashSet<int>();
		hashSet.Clear();
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet, hashSet);
		EventSystem.Instance.Emit(EEventName.OnHonamiStoryBackpackClickWeapon);
	}

	private void UpdateDetailView()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectWeaponToggleItem == null)
		{
			return;
		}
		bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
		bool flag2 = FunctionModel.Instance.IsOpen(10123);
		HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(CurSelectWeaponToggleItem.WeaponId);
		if (weaponData == null)
		{
			return;
		}
		bool isUnlock = weaponData.IsUnlock;
		UUIItem? item = GetItem(18);
		if (item != null)
		{
			item.SetUIActive(isUnlock);
		}
		UUIItem? item2 = GetItem(17);
		if (item2 != null)
		{
			item2.SetUIActive(isUnlock);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive((isUnlock && !flag) & flag2);
		}
		PanelLock.SetActive(!isUnlock);
		HonamiStoryWeapon value = weaponData.Config.Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(6), value.Name);
		bool skillDescMode = HonamiStoryModel.Instance.GetSkillDescMode();
		string textStringId = (skillDescMode ? value.AttributesDescriptionSimple : value.AttributesDescription);
		string[] args = (skillDescMode ? value.AttributesDescriptionSimpleArgs() : value.AttributesDescriptionArgs());
		LguiUtil.Instance.SetLocalTextNew(GetText(8), textStringId, args);
		UUIText? text = GetText(16);
		if (text != null)
		{
			text.ShowTextNew(value.GetWayDes);
		}
		if (isUnlock)
		{
			TagLayout?.RefreshByData(value.PluginTags());
			int[] array = value.SuitId();
			List<IHonamiStoryWeaponSuitData> list = new List<IHonamiStoryWeaponSuitData>();
			int[] array2 = array;
			foreach (int suitId in array2)
			{
				list.Add(new HonamiStoryWeaponSuitData
				{
					SuitId = suitId,
					EquipData = EquipData
				});
			}
			SuitVerticalLayout?.RefreshByData(list);
		}
		else
		{
			FunctionalPanelConditionLock panelLock = PanelLock;
			HonamiStoryWeapon value2 = weaponData.Config.Value;
			panelLock.SetTextByTextId(value2.LockDescription);
		}
		RefreshConfirmButton();
	}

	private void RefreshConfirmButton()
	{
		switch (HonamiStoryModel.Instance.CheckSelectWeaponState(CurSelectWeaponToggleItem.WeaponId, EquipData))
		{
		case EHonamiStoryWeaponState.Equip:
			ConfirmButtonItem.SetLocalTextNew("HonamiStory_Equip");
			break;
		case EHonamiStoryWeaponState.Change:
			ConfirmButtonItem.SetLocalTextNew("HonamiStory_Change");
			break;
		case EHonamiStoryWeaponState.Remove:
			ConfirmButtonItem.SetLocalTextNew("HonamiStory_Remove");
			break;
		}
	}

	private void InitData()
	{
		EquipData = (HonamiStoryRoleEquipData)OpenParam;
	}

	private void InitComponents()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		WeaponPanelVerticalLayout = new GenericLayout<HonamiStoryWeaponPanelItem, EHonamiStoryWeaponType>((UUILayoutBase)(object)GetVerticalLayout(1), CreateWeaponPanelItem, (AUIBaseActor)((UActorComponent)GetItem(2)).GetOwner(), isRefreshAsync: true);
		TagLayout = new GenericLayout<HonamiStoryWeaponTagItem, int>((UUILayoutBase)(object)GetMultiTemplateLayout(10), CreateTagItem);
		SuitVerticalLayout = new GenericLayout<HonamiStoryWeaponSuitInfoItem, IHonamiStoryWeaponSuitData>((UUILayoutBase)(object)GetVerticalLayout(13), CreateSuitItem);
		PopupCaption = new PopupCaptionItem(GetItem(4));
		PopupCaption.SetCloseCallBack(OnClickBack);
		PopupCaption.SetHelpBtnActive(state: true);
		PopupCaption.SetHelpCallBack(() =>
		{
			HelpController.Instance.OpenHelpById(436);
		});
		ConfirmButtonItem = new ButtonItem(GetItem(3));
		ConfirmButtonItem.SetFunction(OnClickConfirm);
	}

	private HonamiStoryWeaponPanelItem CreateWeaponPanelItem()
	{
		HonamiStoryWeaponPanelItem honamiStoryWeaponPanelItem = new HonamiStoryWeaponPanelItem();
		honamiStoryWeaponPanelItem.BindWeaponToggleClick(OnWeaponToggleClick);
		return honamiStoryWeaponPanelItem;
	}

	private HonamiStoryWeaponTagItem CreateTagItem()
	{
		return new HonamiStoryWeaponTagItem();
	}

	private HonamiStoryWeaponSuitInfoItem CreateSuitItem()
	{
		return new HonamiStoryWeaponSuitInfoItem();
	}

	private void InitWeaponToggleList()
	{
		if (CurSelectWeaponToggleItem != null)
		{
			CurSelectWeaponToggleItem.OnDeselected();
			CurSelectWeaponToggleItem = null;
		}
		int weaponId = EquipData.GetWeaponId();
		List<HonamiStoryWeaponPanelItem> layoutItemList = WeaponPanelVerticalLayout.GetLayoutItemList();
		WeaponToggleList.Clear();
		foreach (HonamiStoryWeaponPanelItem item in layoutItemList)
		{
			foreach (HonamiStoryWeaponToggleItem weaponToggle in item.WeaponToggleList)
			{
				WeaponToggleList.Add(weaponToggle);
				if (weaponToggle.WeaponId == weaponId)
				{
					CurSelectWeaponToggleItem = weaponToggle;
				}
			}
		}
		if (CurSelectWeaponToggleItem == null && WeaponToggleList.Count > 0)
		{
			CurSelectWeaponToggleItem = WeaponToggleList[0];
		}
		CurSelectWeaponToggleItem?.OnSelected();
		UpdateDetailView();
	}

	private void OnWeaponToggleClick(HonamiStoryWeaponToggleItem toggleItem)
	{
		if (CurSelectWeaponToggleItem != toggleItem)
		{
			CurSelectWeaponToggleItem?.OnDeselected();
			CurSelectWeaponToggleItem = toggleItem;
			CurSelectWeaponToggleItem.OnSelected();
			UpdateDetailView();
		}
	}

	private void OnClickConfirm(int _)
	{
		if (CurSelectWeaponToggleItem == null || EquipData == null)
		{
			return;
		}
		EHonamiStoryWeaponState eHonamiStoryWeaponState = HonamiStoryModel.Instance.CheckSelectWeaponState(CurSelectWeaponToggleItem.WeaponId, EquipData);
		int weaponId = 0;
		switch (eHonamiStoryWeaponState)
		{
		case EHonamiStoryWeaponState.Equip:
		case EHonamiStoryWeaponState.Change:
			weaponId = CurSelectWeaponToggleItem.WeaponId;
			break;
		case EHonamiStoryWeaponState.Remove:
			weaponId = 0;
			break;
		}
		HonamiStoryRoleEquipData honamiStoryRoleEquipData = HonamiStoryModel.Instance.GetWeaponEquipState(weaponId) ?? CurSelectWeaponToggleItem.GetEquipData();
		if (honamiStoryRoleEquipData != null && honamiStoryRoleEquipData.GetRoleId() != 0 && EquipData.GetRoleId() != honamiStoryRoleEquipData.GetRoleId())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.HonamiStoryEquipWeaponConfirm);
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				DressRequest(weaponId, EquipData.GetPosition());
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			DressRequest(weaponId, EquipData.GetPosition());
		}
	}

	private void DressRequest(int weaponId, int position)
	{
		HonamiStoryController.Instance.SendHonamiStoryWeaponDressRequest(weaponId, position, () =>
		{
			UpdateDetailView();
			foreach (HonamiStoryWeaponToggleItem weaponToggle in WeaponToggleList)
			{
				if (weaponToggle != null)
				{
					weaponToggle.RefreshItem();
					weaponToggle.RefreshCurSelectLightSprite(EquipData);
				}
			}
		});
	}

	private void OnClickBack()
	{
		CloseMe();
	}

	private void OnSkillDescModeChange(bool _)
	{
		UpdateDetailView();
	}
}
