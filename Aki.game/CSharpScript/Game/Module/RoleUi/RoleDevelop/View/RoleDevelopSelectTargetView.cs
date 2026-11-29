using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.RoleDevelop.View;

public class RoleDevelopSelectTargetView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponentType
	{
		CaptionItem,
		HotRoleGrid,
		HotRoleItem,
		RoleGrid,
		FilterSortItem,
		RoleTexture,
		ElementBgTexture,
		ElementIconTexture,
		NameText,
		DevelopTag,
		ElementText,
		ConditionVerticalLayout,
		ConditionItem,
		ConfirmButton,
		ScrollView
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleDevelopSelectTargetView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleDevelopSelectTargetView roleDevelopSelectTargetView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					roleDevelopSelectTargetView.InitData();
					roleDevelopSelectTargetView.CaptionItem = new PopupCaptionItem();
					val2 = roleDevelopSelectTargetView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)roleDevelopSelectTargetView.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_009c;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_017e:
					val.GetResult();
					roleDevelopSelectTargetView.ConfirmButton = new ButtonItem();
					val2 = roleDevelopSelectTargetView.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)roleDevelopSelectTargetView.GetItem(13)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_009c:
					val.GetResult();
					roleDevelopSelectTargetView.CaptionItem.SetHelpBtnActive(state: false);
					roleDevelopSelectTargetView.CaptionItem.SetCloseCallBack(roleDevelopSelectTargetView.OnCloseButtonClick);
					roleDevelopSelectTargetView.HotRoleLayout = new GenericLayout<RoleDevelopHotRoleGridItem, RoleDevelopData>((UUILayoutBase)(object)roleDevelopSelectTargetView.GetGridLayout(1), roleDevelopSelectTargetView.CreateHotRoleGridItem);
					roleDevelopSelectTargetView.RoleLayout = new GenericLayout<RoleDevelopGridItem, RoleDevelopData>((UUILayoutBase)(object)roleDevelopSelectTargetView.GetGridLayout(3), roleDevelopSelectTargetView.CreateRoleGridItem);
					roleDevelopSelectTargetView.RoleDevelopTagItem = new RoleDevelopTagItem();
					val2 = roleDevelopSelectTargetView.RoleDevelopTagItem.CreateByActorAsync(((UActorComponent)roleDevelopSelectTargetView.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_017e;
				}
				val.GetResult();
				roleDevelopSelectTargetView.ConfirmButton.SetFunction(roleDevelopSelectTargetView.OnClickConfirmButton);
				roleDevelopSelectTargetView.FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(roleDevelopSelectTargetView.GetItem(4), roleDevelopSelectTargetView.OnUpdateSortList);
				roleDevelopSelectTargetView.ConditionLayout = new GenericLayout<RoleDevelopSelectTargetHintItem, RoleDevelopSelectTargetHintItemData>((UUILayoutBase)(object)roleDevelopSelectTargetView.GetVerticalLayout(11), roleDevelopSelectTargetView.CreateConditionItem);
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

	private PopupCaptionItem CaptionItem;

	private GenericLayout<RoleDevelopHotRoleGridItem, RoleDevelopData> HotRoleLayout;

	private GenericLayout<RoleDevelopGridItem, RoleDevelopData> RoleLayout;

	private FilterSortEntrance<RoleDataBase> FilterSortEntrance;

	private RoleDevelopTagItem RoleDevelopTagItem;

	private List<RoleDataBase> RoleDataList = new List<RoleDataBase>();

	private List<RoleDevelopData> RoleDevelopDataList = new List<RoleDevelopData>();

	private RoleDevelopData? CurSelectRoleDevelopData;

	private bool IsSelectedFromHotRole;

	private ButtonItem ConfirmButton;

	private GenericLayout<RoleDevelopSelectTargetHintItem, RoleDevelopSelectTargetHintItemData> ConditionLayout;

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIGridLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIScrollViewWithScrollbarComponent));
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

	protected override void OnStart()
	{
		RefreshRoleGridLayout();
		RefreshHotRoleGridLayout();
		EventSystem.Instance.Add(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
	}

	private void InitData()
	{
		RoleDevelopDataList = RoleDevelopModel.Instance.GetNormalRoleDevelopData();
		List<RoleDevelopData> allHotRoleDevelopData = RoleDevelopModel.Instance.GetAllHotRoleDevelopData();
		int? roleId = (OpenParam as RoleDevelopSelectTargetViewData)?.RoleId;
		if (roleId.HasValue && roleId.GetValueOrDefault() != 0)
		{
			CurSelectRoleDevelopData = RoleDevelopDataList.Find((RoleDevelopData d) => d.GetId() == roleId.Value) ?? allHotRoleDevelopData.Find((RoleDevelopData d) => d.GetId() == roleId.Value);
		}
	}

	private void RefreshRoleGridLayout()
	{
		List<RoleDevelopData> roleDevelopDataList = RoleDevelopDataList;
		if (RoleDataList.Count <= 0)
		{
			foreach (RoleDevelopData item in roleDevelopDataList)
			{
				int id = item.GetId();
				RoleInstance roleInstance = RoleModel.Instance.GetRoleInstanceById(id);
				if (roleInstance == null)
				{
					roleInstance = new RoleInstance(id);
				}
				RoleDataList.Add(roleInstance);
			}
			FilterSortEntrance.UpdateData(EFilterSortGroupId.RoleDev, RoleDataList);
		}
		else
		{
			RoleLayout.RefreshByData(RoleDevelopDataList, OnRoleGridLayoutRefresh, playGridAnim: true);
		}
	}

	private void OnUpdateSortList(List<RoleDataBase> dataList, bool isOutSideChange, EFilterSortType operationType)
	{
		RoleDataList = dataList;
		Dictionary<int, int> orderMap = new Dictionary<int, int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			orderMap[dataList[i].GetRoleId()] = i;
		}
		int targetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		RoleDevelopDataList.Sort((RoleDevelopData a, RoleDevelopData b) =>
		{
			int id = a.GetId();
			int id2 = b.GetId();
			if (targetRoleId > 0)
			{
				if (id == targetRoleId)
				{
					return -1;
				}
				if (id2 == targetRoleId)
				{
					return 1;
				}
			}
			int num = (orderMap.ContainsKey(id) ? orderMap[id] : int.MaxValue);
			int num2 = (orderMap.ContainsKey(id2) ? orderMap[id2] : int.MaxValue);
			return num - num2;
		});
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(14)).SetScrollProgress(0f);
		RoleLayout.RefreshByData(RoleDevelopDataList, OnRoleGridLayoutRefresh, playGridAnim: true);
	}

	private void RefreshHotRoleGridLayout()
	{
		List<RoleDevelopData> allHotRoleDevelopData = RoleDevelopModel.Instance.GetAllHotRoleDevelopData(sort: true);
		if (allHotRoleDevelopData.Count <= 0)
		{
			HotRoleLayout.SetActive(bActive: false);
			return;
		}
		HotRoleLayout.SetActive(bActive: true);
		HotRoleLayout.RefreshByData(allHotRoleDevelopData, OnHotRoleGridLayoutRefresh, playGridAnim: true);
	}

	private void RefreshRoleView()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		RoleDevelopRoleBaseData developRoleData = CurSelectRoleDevelopData.GetDevelopRoleData();
		SetTextureShowUntilLoaded(developRoleData.GetRoleIllustrationPath(), GetTexture(5));
		GetText(8).SetText(developRoleData.GetName(), true);
		ERoleDevelopHotRoleTag hotRoleTag = CurSelectRoleDevelopData.GetHotRoleTag();
		RoleDevelopTagItem.RefreshByData(hotRoleTag);
		int elementId = developRoleData.GetElementId();
		Nullable elementConfig = CommonConfig.Instance.GetElementConfig(elementId);
		UUITexture texture = GetTexture(7);
		UUITexture texture2 = GetTexture(6);
		UUIText text = GetText(10);
		if (elementConfig.HasValue)
		{
			ElementInfo value = elementConfig.Value;
			SetElementIcon(value.Icon2, texture, elementId);
			value = elementConfig.Value;
			SetElementIcon(value.Icon2, texture2, elementId);
			value = elementConfig.Value;
			((UUIItem)texture).SetColor(FColor.FromHex(value.ElementColor));
			((UUIItem)texture).SetUIActive(true);
			((UUIItem)texture2).SetUIActive(true);
			LguiUtil instance = LguiUtil.Instance;
			value = elementConfig.Value;
			instance.SetLocalTextNew(text, value.Name);
			((UUIItem)text).SetUIActive(true);
		}
		else
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)texture2).SetUIActive(false);
			((UUIItem)text).SetUIActive(false);
		}
		ConditionLayout.RefreshByData(GetConditionItemDataList());
		string textId = ((RoleDevelopModel.Instance.DevTargetRoleId == CurSelectRoleDevelopData.GetId()) ? "RoleProject_CancelRoleButton" : "RoleProject_ConfirmRoleButton");
		ConfirmButton.SetLocalTextNew(textId);
	}

	private List<RoleDevelopSelectTargetHintItemData> GetConditionItemDataList()
	{
		RoleDevelopData curSelectRoleDevelopData = CurSelectRoleDevelopData;
		if (curSelectRoleDevelopData == null)
		{
			return new List<RoleDevelopSelectTargetHintItemData>();
		}
		int id = curSelectRoleDevelopData.GetId();
		bool flag = RoleModel.Instance.IsRoleOwned(id);
		bool flag2 = RoleDevelopUtil.IsAnyProspectRole(id);
		if (!flag | flag2)
		{
			return new List<RoleDevelopSelectTargetHintItemData> { BuildItemHint(id) };
		}
		List<RoleDevelopSelectTargetHintItemData> list = new List<RoleDevelopSelectTargetHintItemData>();
		AddHint(list, GetRoleHint(RoleDevelopUtil.GetRoleState(id)));
		AddHint(list, GetWeaponHint(RoleDevelopUtil.GetWeaponState(id)));
		AddHint(list, GetPhantomHint(RoleDevelopUtil.GetPhantomState(id)));
		AddHint(list, GetSkillHint(RoleDevelopUtil.GetSkillState(id)));
		if (list.Count == 0)
		{
			return new List<RoleDevelopSelectTargetHintItemData>
			{
				new RoleDevelopSelectTargetHintItemData
				{
					IconKey = "T_RoleDevelopTag1",
					DescKey = "RoleProject_ChoseRole_FinishTips"
				}
			};
		}
		list.Add(BuildItemHint(id));
		return list;
	}

	private static void AddHint(List<RoleDevelopSelectTargetHintItemData> result, RoleDevelopSelectTargetHintItemData? hint)
	{
		if (hint != null)
		{
			result.Add(hint);
		}
	}

	private static RoleDevelopSelectTargetHintItemData? GetRoleHint(ERoleDevelopRoleState state)
	{
		if (state == ERoleDevelopRoleState.LevelNotEnough)
		{
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag3",
				DescKey = "RoleProject_ChoseRole_RoleTips01"
			};
		}
		return null;
	}

	private static RoleDevelopSelectTargetHintItemData? GetWeaponHint(ERoleDevelopWeaponState state)
	{
		switch (state)
		{
		case ERoleDevelopWeaponState.NotEquipped:
		case ERoleDevelopWeaponState.QualityLow:
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag2",
				DescKey = "RoleProject_ChoseRole_WeaponTips01"
			};
		case ERoleDevelopWeaponState.LevelNotEnough:
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag3",
				DescKey = "RoleProject_ChoseRole_WeaponTips02"
			};
		default:
			return null;
		}
	}

	private static RoleDevelopSelectTargetHintItemData? GetPhantomHint(ERoleDevelopPhantomState state)
	{
		switch (state)
		{
		case ERoleDevelopPhantomState.CountNotEnough:
		case ERoleDevelopPhantomState.FetterNotTriggered:
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag2",
				DescKey = "RoleProject_ChoseRole_PhantomTips01"
			};
		case ERoleDevelopPhantomState.QualityLow:
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag2",
				DescKey = "RoleProject_ChoseRole_PhantomTips02"
			};
		case ERoleDevelopPhantomState.LevelNotEnough:
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag2",
				DescKey = "RoleProject_ChoseRole_PhantomTips03"
			};
		case ERoleDevelopPhantomState.SubPropLocked:
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag2",
				DescKey = "RoleProject_ChoseRole_PhantomTips04"
			};
		default:
			return null;
		}
	}

	private static RoleDevelopSelectTargetHintItemData? GetSkillHint(ERoleDevelopSkillState state)
	{
		if (state == ERoleDevelopSkillState.PlanNotFinished)
		{
			return new RoleDevelopSelectTargetHintItemData
			{
				IconKey = "T_RoleDevelopTag3",
				DescKey = "RoleProject_ChoseRole_SkillTips01"
			};
		}
		return null;
	}

	private static RoleDevelopSelectTargetHintItemData BuildItemHint(int roleId)
	{
		bool flag = RoleDevelopUtil.GetItemState(roleId) == ERoleDevelopItemState.Enough;
		return new RoleDevelopSelectTargetHintItemData
		{
			IconKey = (flag ? "T_RoleDevelopTag1" : "T_RoleDevelopTag2"),
			DescKey = (flag ? "RoleProject_ChoseRole_ItemTips02" : "RoleProject_ChoseRole_ItemTips01")
		};
	}

	private void OnHotRoleGridItemSelected(RoleDevelopData data)
	{
		RoleLayout.DeselectCurrentGridProxy();
		HotRoleLayout.DeselectCurrentGridProxy();
		HotRoleLayout.SelectGridProxyByKey(data.GetId());
		CurSelectRoleDevelopData = data;
		IsSelectedFromHotRole = true;
		RefreshRoleView();
	}

	private void OnRoleGridItemSelected(RoleDevelopData data)
	{
		RoleLayout.DeselectCurrentGridProxy();
		HotRoleLayout.DeselectCurrentGridProxy();
		RoleLayout.SelectGridProxyByKey(data.GetId());
		CurSelectRoleDevelopData = data;
		IsSelectedFromHotRole = false;
		RefreshRoleView();
	}

	private void OnClickConfirmButton(int value)
	{
		int id = CurSelectRoleDevelopData.GetId();
		int num = ((RoleDevelopModel.Instance.DevTargetRoleId != id) ? id : 0);
		ERoleDevelopUpdateTargetSource source = (OpenParam as RoleDevelopSelectTargetViewData)?.Source ?? ERoleDevelopUpdateTargetSource.Detection;
		RoleController.Instance.RequestUpdateDevelopTarget(num, source);
		if (num != 0)
		{
			CloseMe();
		}
	}

	private void OnCloseButtonClick()
	{
		CloseMe();
	}

	private RoleDevelopHotRoleGridItem CreateHotRoleGridItem()
	{
		RoleDevelopHotRoleGridItem roleDevelopHotRoleGridItem = new RoleDevelopHotRoleGridItem();
		roleDevelopHotRoleGridItem.BindOnExtendToggleStateChanged(OnHotRoleGridItemToggleChanged);
		roleDevelopHotRoleGridItem.BindOnCanExecuteChange(OnHotRoleGridItemCanExecuteChange);
		return roleDevelopHotRoleGridItem;
	}

	private RoleDevelopGridItem CreateRoleGridItem()
	{
		RoleDevelopGridItem roleDevelopGridItem = new RoleDevelopGridItem();
		roleDevelopGridItem.BindOnExtendToggleStateChanged(OnRoleGridItemToggleChanged);
		roleDevelopGridItem.BindOnCanExecuteChange(OnRoleGridItemCanExecuteChange);
		return roleDevelopGridItem;
	}

	private RoleDevelopSelectTargetHintItem CreateConditionItem()
	{
		return new RoleDevelopSelectTargetHintItem();
	}

	private bool IsNormalRole(int roleId)
	{
		return !RoleDevelopUtil.IsAnyProspectRole(roleId);
	}

	private void OnRoleGridLayoutRefresh()
	{
		if (CurSelectRoleDevelopData == null)
		{
			CurSelectRoleDevelopData = RoleDevelopDataList[0];
		}
		int id = CurSelectRoleDevelopData.GetId();
		if (IsNormalRole(id))
		{
			RoleLayout.SelectGridProxyByKey(id);
			OnRoleGridItemSelected(CurSelectRoleDevelopData);
		}
	}

	private void OnHotRoleGridLayoutRefresh()
	{
		int id = CurSelectRoleDevelopData.GetId();
		if (!IsNormalRole(id))
		{
			HotRoleLayout.SelectGridProxyByKey(id);
			OnHotRoleGridItemSelected(CurSelectRoleDevelopData);
		}
	}

	private void OnHotRoleGridItemToggleChanged(MediumItemGridExtendCallback callbackParameter)
	{
		OnHotRoleGridItemSelected((RoleDevelopData)callbackParameter.Data);
		PlayOrReplaySequence("Switch");
	}

	private bool OnHotRoleGridItemCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		if (!IsSelectedFromHotRole)
		{
			return true;
		}
		return ((RoleDevelopData)data).GetId() != CurSelectRoleDevelopData?.GetId();
	}

	private void OnRoleGridItemToggleChanged(MediumItemGridExtendCallback callbackParameter)
	{
		OnRoleGridItemSelected((RoleDevelopData)callbackParameter.Data);
		PlayOrReplaySequence("Switch");
	}

	private bool OnRoleGridItemCanExecuteChange(object data, bool isForceSelected, EToggleState state)
	{
		if (IsSelectedFromHotRole)
		{
			return true;
		}
		return ((RoleDevelopData)data).GetId() != CurSelectRoleDevelopData?.GetId();
	}

	private void OnRoleDevTargetRoleIdChange()
	{
		if (RoleDevelopModel.Instance.DevTargetRoleId == 0)
		{
			HotRoleLayout.RefreshWithoutDataSync();
			RoleLayout.RefreshWithoutDataSync();
			RefreshRoleView();
		}
	}
}
