using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryRoleTipItem : UiPanelBase
{
	private enum EComponent
	{
		WeaponInfoPanel,
		WeaponInfoText,
		SuitInfoPanel,
		SuitActiveVerticalLayout,
		SuitActiveItem,
		SkillInfoPanel,
		SkillVerticalLayout,
		SkillItem,
		PropertyInfoPanel,
		PropertyInfoVerticalLayout,
		PropertyInfoItem,
		ArrowButton,
		WeaponEmptyPanel,
		ItemEmptyPanel,
		PanelSelf,
		ToggleClose,
		ScrollView,
		TagPanel,
		TagLayout,
		TagItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryRoleTipItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryRoleTipItem honamiStoryRoleTipItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryRoleTipItem.SuitVerticalLayout = new GenericLayout<HonamiStoryWeaponSuitInfoItem, IHonamiStoryWeaponSuitData>((UUILayoutBase)(object)honamiStoryRoleTipItem.GetVerticalLayout(3), honamiStoryRoleTipItem.CreateSuitItem);
					honamiStoryRoleTipItem.SkillLayout = new GenericLayout<HonamiStoryTipsTextItem, IHonamiStoryTipsBuffInfo>((UUILayoutBase)(object)honamiStoryRoleTipItem.GetVerticalLayout(6), honamiStoryRoleTipItem.CreateSkill);
					honamiStoryRoleTipItem.PropertyLayout = new GenericLayout<HonamiStoryTipsPropertyItem, IHonamiStoryTipsPropertyData>((UUILayoutBase)(object)honamiStoryRoleTipItem.GetVerticalLayout(9), honamiStoryRoleTipItem.CreateProperty);
					honamiStoryRoleTipItem.TagLayout = new GenericLayout<HonamiStoryWeaponTagItem, int>((UUILayoutBase)(object)honamiStoryRoleTipItem.GetMultiTemplateLayout(18), honamiStoryRoleTipItem.CreateTagItem);
					UniTask val = ((UiPanelBase)honamiStoryRoleTipItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private HonamiStoryRoleEquipData? EquipData;

	private GenericLayout<HonamiStoryWeaponSuitInfoItem, IHonamiStoryWeaponSuitData> SuitVerticalLayout;

	protected GenericLayout<HonamiStoryTipsTextItem, IHonamiStoryTipsBuffInfo>? SkillLayout;

	protected GenericLayout<HonamiStoryTipsPropertyItem, IHonamiStoryTipsPropertyData>? PropertyLayout;

	private GenericLayout<HonamiStoryWeaponTagItem, int> TagLayout;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private Action? CloseCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIText)),
			(0, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIVerticalLayout)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIExtendToggle)),
			(16, typeof(UUIScrollViewWithScrollbarComponent)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIMultiTemplateLayout)),
			(19, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(11, new Action(OnClickedArrowButton)),
			(15, new Action<EToggleState>(OnClickedButton))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(1),
			ViewType = ETermExplanationViewType.Center,
			ReportType = ETermExplanationReportType.HonamiStory
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		bool tipsOpen = HonamiStoryModel.Instance.GetBackpackLogic().GetTipsOpen();
		UUIExtendToggle? extendToggle = GetExtendToggle(15);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(tipsOpen);
		}
		EventSystem.Instance.Add<bool>(EEventName.OnHonamiStorySkillDescModeChange, OnSkillDescModeChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHonamiStorySkillDescModeChange, (Delegate)new Action<bool>(OnSkillDescModeChange));
	}

	private HonamiStoryWeaponSuitInfoItem CreateSuitItem()
	{
		return new HonamiStoryWeaponSuitInfoItem();
	}

	private HonamiStoryTipsTextItem CreateSkill()
	{
		return new HonamiStoryTipsTextItem();
	}

	private HonamiStoryTipsPropertyItem CreateProperty()
	{
		return new HonamiStoryTipsPropertyItem();
	}

	private HonamiStoryWeaponTagItem CreateTagItem()
	{
		return new HonamiStoryWeaponTagItem();
	}

	public void Refresh(HonamiStoryRoleEquipData equipData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(16);
		FVector2D val = new FVector2D(0f, 0f);
		if (scrollViewWithScrollbar != null)
		{
			scrollViewWithScrollbar.ScrollToTop(ref val, GetItem(0), true);
		}
		EquipData = equipData;
		RefreshItemTipsOpen();
		RefreshWeaponTips();
		RefreshPluginTips();
		ShowTips(isShow: true);
	}

	public void RefreshItemTipsOpen()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (IsUiActiveInHierarchy())
		{
			bool tipsOpen = HonamiStoryModel.Instance.GetBackpackLogic().GetTipsOpen();
			UUIExtendToggle? extendToggle = GetExtendToggle(15);
			if (extendToggle != null)
			{
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(tipsOpen);
			}
		}
	}

	private void RefreshWeaponTips()
	{
		if (EquipData == null)
		{
			return;
		}
		int weaponId = EquipData.GetWeaponId();
		bool flag = weaponId != 0;
		if (flag)
		{
			HonamiStoryWeaponData weaponData = HonamiStoryModel.Instance.GetWeaponData(weaponId);
			bool skillDescMode = HonamiStoryModel.Instance.GetSkillDescMode();
			string textStringId = (skillDescMode ? weaponData.DescSimple : weaponData.Desc);
			List<string> list = (skillDescMode ? weaponData.DescSimpleArgs : weaponData.DescArgs);
			if (list != null && list.Count > 0)
			{
				object[] array = new object[list.Count];
				for (int i = 0; i < list.Count; i++)
				{
					array[i] = list[i];
				}
				LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, array);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
			}
			List<int> suitId = weaponData.SuitId;
			List<IHonamiStoryWeaponSuitData> list2 = new List<IHonamiStoryWeaponSuitData>();
			foreach (int item5 in suitId)
			{
				list2.Add(new HonamiStoryWeaponSuitData
				{
					SuitId = item5,
					EquipData = EquipData
				});
			}
			SuitVerticalLayout?.RefreshByData(list2);
			TagLayout?.RefreshByData(weaponData.PluginTags);
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIItem? item4 = GetItem(17);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
	}

	private void RefreshPluginTips()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		List<HonamiStoryEquipItemData> list = ((EquipData != null) ? EquipData.GetPluginList() : new List<HonamiStoryEquipItemData>());
		bool flag = false;
		if (list != null && list.Count > 0)
		{
			foreach (HonamiStoryEquipItemData item4 in list)
			{
				if (item4 != null)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			Dictionary<int, IHonamiStoryTipsBuffInfo> dictionary = new Dictionary<int, IHonamiStoryTipsBuffInfo>();
			Dictionary<int, IHonamiStoryTipsPropertyData> dictionary2 = new Dictionary<int, IHonamiStoryTipsPropertyData>();
			Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
			foreach (HonamiStoryEquipItemData item5 in list)
			{
				if (item5 == null)
				{
					continue;
				}
				foreach (IHonamiStoryTipsBuffInfo buffTempId in item5.GetBuffTempIdList())
				{
					if (!buffTempId.RoleId.HasValue || HonamiStoryUtil.CheckRolePowerValid(buffTempId.RoleId.Value, EquipData.GetParentRoleId()))
					{
						dictionary[buffTempId.BuffId] = buffTempId;
					}
				}
				int[] mainPropList = item5.GetMainPropList();
				foreach (int num in mainPropList)
				{
					Nullable honamiStoryProp = HonamiStoryConfig.Instance.GetHonamiStoryProp(num);
					if (!honamiStoryProp.HasValue)
					{
						continue;
					}
					HonamiStoryProp value = honamiStoryProp.Value;
					int propId = value.PropId;
					if (!dictionary3.ContainsKey(propId))
					{
						dictionary3[propId] = num;
					}
					int num2 = dictionary3[propId];
					if (!dictionary2.ContainsKey(num2))
					{
						HonamiStoryTipsPropertyData honamiStoryTipsPropertyData = new HonamiStoryTipsPropertyData
						{
							PropId = num2
						};
						value = honamiStoryProp.Value;
						honamiStoryTipsPropertyData.PropertyNumber = value.StandardProperty;
						dictionary2[num2] = honamiStoryTipsPropertyData;
						continue;
					}
					IHonamiStoryTipsPropertyData honamiStoryTipsPropertyData3;
					IHonamiStoryTipsPropertyData honamiStoryTipsPropertyData2 = (honamiStoryTipsPropertyData3 = dictionary2[num2]);
					int? propertyNumber = honamiStoryTipsPropertyData3.PropertyNumber;
					int valueOrDefault = propertyNumber.GetValueOrDefault();
					if (!propertyNumber.HasValue)
					{
						valueOrDefault = 0;
						int? num3 = (honamiStoryTipsPropertyData3.PropertyNumber = valueOrDefault);
					}
					int value2 = honamiStoryTipsPropertyData2.PropertyNumber.Value;
					value = honamiStoryProp.Value;
					honamiStoryTipsPropertyData2.PropertyNumber = value2 + value.StandardProperty;
				}
			}
			List<IHonamiStoryTipsBuffInfo> data = new List<IHonamiStoryTipsBuffInfo>(dictionary.Values);
			SkillLayout?.RefreshByData(data);
			PropertyLayout?.RefreshByData(new List<IHonamiStoryTipsPropertyData>(dictionary2.Values));
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
	}

	public void RegisterCloseCallback(Action callback)
	{
		CloseCallback = callback;
	}

	public void ShowTips(bool isShow)
	{
		SetActive(isShow);
		if (LevelSequencePlayer.IsPlayingSequence("In"))
		{
			LevelSequencePlayer.StopSequenceByKey("In");
		}
		if (isShow)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("In");
		}
	}

	private void OnClickedButton(EToggleState toggleState)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryModel.Instance.GetBackpackLogic()?.CloseTips();
		UUIExtendToggle? extendToggle = GetExtendToggle(15);
		if (extendToggle != null)
		{
			((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
		}
	}

	private void OnClickedArrowButton()
	{
		CloseCallback?.Invoke();
		ShowTips(isShow: false);
	}

	private void OnSkillDescModeChange(bool _)
	{
		RefreshWeaponTips();
		RefreshPluginTips();
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "SuitDesc")
		{
			int index = int.Parse(configParams[1]);
			UUIItem itemByIndex = SuitVerticalLayout.GetItemByIndex(index);
			UUIItem item = GetItem(2);
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(16);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).StopMovement();
			}
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = GetScrollViewWithScrollbar(16);
			if (scrollViewWithScrollbar2 != null)
			{
				scrollViewWithScrollbar2.ScrollTo(item, true);
			}
			if (itemByIndex == null)
			{
				return null;
			}
			return new UUIItem[2] { itemByIndex, itemByIndex };
		}
		return null;
	}
}
