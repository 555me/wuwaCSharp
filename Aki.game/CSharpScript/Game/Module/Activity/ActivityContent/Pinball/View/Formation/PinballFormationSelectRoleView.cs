using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;

public class PinballFormationSelectRoleView : UiViewBase
{
	private enum EComponent
	{
		CaptionItem,
		RoleLoopScrollView,
		RoleItem,
		SortFilterItem,
		NumberSprite,
		RoleTagLayout,
		RoleTagItem,
		RoleDesScrollView,
		RoleDesItem,
		LeftBtn,
		RightBtn,
		CloseBtn,
		RoleNameText,
		EmptyItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballFormationSelectRoleView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballFormationSelectRoleView CS_0024_003C_003E8__locals17 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = CS_0024_003C_003E8__locals17.GetItem(0);
					CS_0024_003C_003E8__locals17.CaptionItem = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals17.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals17.CaptionItem.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals17.CloseMe();
				});
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals17.GetLoopScrollViewComponent(1);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals17.GetItem(2)).GetOwner();
				CS_0024_003C_003E8__locals17.RoleScrollView = new LoopScrollView<PinballFormationSelectRoleItem, IPinballItemDataRole>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CS_0024_003C_003E8__locals17.OnGridProxyCreate);
				CS_0024_003C_003E8__locals17.InitFilterSortEntrance();
				CS_0024_003C_003E8__locals17.RoleTagLayout = new GenericLayout<RoleTagItem, IRoleTagItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals17.GetMultiTemplateLayout(5), CS_0024_003C_003E8__locals17.CreateTagItem);
				CS_0024_003C_003E8__locals17.RoleSkillScrollView = new GenericScrollViewNew<RoleSkillItem, IRoleSkillItemData>(CS_0024_003C_003E8__locals17.GetScrollViewWithScrollbar(7), CS_0024_003C_003E8__locals17.CreateSkillItem);
				((ULGUIBehaviour)CS_0024_003C_003E8__locals17.GetScrollViewWithScrollbar(7)).RootUIComp.Get().SetUIActive(false);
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

	private PopupCaptionItem? CaptionItem;

	private List<int> RoleList;

	private List<int> RecommendRoleList;

	protected LoopScrollView<PinballFormationSelectRoleItem, IPinballItemDataRole>? RoleScrollView;

	private Action<List<int>>? OnConfirm;

	private GenericLayout<RoleTagItem, IRoleTagItemData>? RoleTagLayout;

	private GenericScrollViewNew<RoleSkillItem, IRoleSkillItemData>? RoleSkillScrollView;

	private FilterSortEntrance<int>? FilterSortComponent;

	private int CurrentShowRoleId;

	public PinballFormationSelectRoleView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIMultiTemplateLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickLeftBtn));
		num++;
		span2[num] = (10, new Action(OnClickRightBtn));
		num++;
		span2[num] = (11, new Action(OnClickCloseBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RoleTagItem CreateTagItem()
	{
		return new RoleTagItem();
	}

	private RoleSkillItem CreateSkillItem()
	{
		return new RoleSkillItem();
	}

	private void InitFilterSortEntrance()
	{
		UUIItem item = GetItem(3);
		if (item != null)
		{
			FilterSortComponent = new FilterSortEntrance<int>(item, (List<int> list, bool isOutSideChange, EFilterSortType operationType) =>
			{
				OnFilterSortRefresh(list, isOutSideChange, operationType);
			});
		}
	}

	protected override void OnBeforeDestroy()
	{
		PinballModel.Instance.SelectRoleHandleList = new List<int>();
	}

	protected override void OnStart()
	{
		IPinballFormationSelectRoleViewData pinballFormationSelectRoleViewData = OpenParam as IPinballFormationSelectRoleViewData;
		OnConfirm = pinballFormationSelectRoleViewData.OnConfirm;
		RefreshRoleInfo(pinballFormationSelectRoleViewData.OpenRole.GetValueOrDefault());
		FilterSortComponent?.UpdateData(EFilterSortGroupId.PinballFormation, pinballFormationSelectRoleViewData.RoleList);
	}

	protected override void OnBeforeShow()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(PinballModel.Instance.IsRoleFunctionOpen());
		RefreshRoleScrollView();
	}

	private void OnFilterSortRefresh(List<int> list, bool isOutSideChange, EFilterSortType operationType)
	{
		RefreshRoleList(new List<int>(list));
	}

	private PinballFormationSelectRoleItem OnGridProxyCreate()
	{
		PinballFormationSelectRoleItem pinballFormationSelectRoleItem = new PinballFormationSelectRoleItem();
		pinballFormationSelectRoleItem.BindOnStateChangeCallback(OnClickRoleItem);
		pinballFormationSelectRoleItem.BindOnCanExecuteChangeCallback(CanExecuteChange);
		return pinballFormationSelectRoleItem;
	}

	private void RefreshRoleList(List<int> roleIdList)
	{
		RoleList = roleIdList;
		RecommendRoleList = (OpenParam as IPinballFormationSelectRoleViewData).RecommendRoleList;
		RefreshRoleScrollView();
	}

	private void RefreshRoleScrollView()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		List<IPinballItemDataRole> list = new List<IPinballItemDataRole>();
		foreach (int role in RoleList)
		{
			Nullable pinballRoleConfigById = PinballConfig.Instance.GetPinballRoleConfigById(role);
			PinballItemDataRole pinballItemDataRole = new PinballItemDataRole
			{
				Type = EPinballItemType.Role,
				Id = role,
				IsRecommend = RecommendRoleList.Contains(role)
			};
			PinballRoleConfig value = pinballRoleConfigById.Value;
			pinballItemDataRole.BdId = value.Bd;
			pinballItemDataRole.BottomPlainText = "Lv." + PinballModel.Instance.GetRoleLevel(role);
			value = pinballRoleConfigById.Value;
			pinballItemDataRole.ClassId = value.PinballClass(0);
			PinballItemDataRole item = pinballItemDataRole;
			list.Add(item);
		}
		LoopScrollView<PinballFormationSelectRoleItem, IPinballItemDataRole>? roleScrollView = RoleScrollView;
		if (roleScrollView != null)
		{
			UniTaskExtensions.Forget(roleScrollView.RefreshByDataAsync(list, keepContentPosition: false, playGridAnim: true));
		}
	}

	private void RefreshRoleInfo(int roleId)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		CurrentShowRoleId = roleId;
		if (roleId == 0)
		{
			((UUIItem)GetText(12)).SetUIActive(false);
			((UUIItem)GetSprite(4)).SetUIActive(false);
			GetItem(13).SetUIActive(true);
			return;
		}
		GetItem(13).SetUIActive(false);
		Nullable val = PinballConfig.Instance?.GetPinballRoleConfigById(roleId);
		if (!val.HasValue)
		{
			return;
		}
		RoleConfig instance = RoleConfig.Instance;
		PinballRoleConfig value = val.Value;
		Nullable roleConfig = instance.GetRoleConfig(value.RoleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		((UUIItem)GetText(12)).SetUIActive(true);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(12);
		RoleInfo value2 = roleConfig.Value;
		instance2.SetLocalTextNew(text, value2.Name);
		int selectRoleFormationNumber = PinballModel.Instance.GetSelectRoleFormationNumber(roleId);
		if (selectRoleFormationNumber == 0)
		{
			((UUIItem)GetSprite(4)).SetUIActive(false);
		}
		else
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_ComItemNum0" + selectRoleFormationNumber);
			SetSpriteByPath(resourcePath, GetSprite(4), setSize: true, null, (bool _) =>
			{
				((UUIItem)GetSprite(4)).SetUIActive(true);
			});
		}
		List<IRoleTagItemData> list = new List<IRoleTagItemData>();
		RoleTagItemData roleTagItemData = new RoleTagItemData
		{
			Type = ETagType.BD
		};
		value = val.Value;
		roleTagItemData.ConfigId = value.Bd;
		list.Add(roleTagItemData);
		value = val.Value;
		int pinballClassLength = value.PinballClassLength;
		for (int num = 0; num < pinballClassLength; num++)
		{
			value = val.Value;
			int configId = value.PinballClass(num);
			list.Add(new RoleTagItemData
			{
				Type = ETagType.Class,
				ConfigId = configId
			});
		}
		RoleTagLayout?.RefreshByData(list);
		List<IRoleSkillItemData> list2 = new List<IRoleSkillItemData>();
		bool flag = true;
		value = val.Value;
		int skillDisplayListLength = value.SkillDisplayListLength;
		for (int num2 = 0; num2 < skillDisplayListLength; num2++)
		{
			value = val.Value;
			int configId2 = value.SkillDisplayList(num2);
			list2.Add(new RoleSkillItemData
			{
				IsLeader = ((selectRoleFormationNumber == 1) & flag),
				ConfigId = configId2
			});
			flag = false;
		}
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).RootUIComp.Get().SetUIActive(true);
		RoleSkillScrollView?.RefreshByData(list2);
	}

	private void OnClickLeftBtn()
	{
		PinballRoleViewOpenParam param = new PinballRoleViewOpenParam
		{
			RoleId = ((CurrentShowRoleId > 0) ? new int?(CurrentShowRoleId) : ((int?)null)),
			FormationRoleIds = PinballModel.Instance.SelectRoleHandleList.ToArray()
		};
		UiManager.Instance.OpenView(EUiViewName.PinballRoleView, param);
	}

	private void OnClickRightBtn()
	{
		OnConfirm?.Invoke(PinballModel.Instance.SelectRoleHandleList);
		CloseMe();
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}

	private void OnClickRoleItem(IPinballItemToggleCallback @params)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		int id = (@params.Data as IPinballItemDataRole).Id;
		if ((int)@params.State == 0)
		{
			PinballModel.Instance.UnSelectRoleInHandleList(id);
			int gridIndex = RoleList.IndexOf(id);
			RoleScrollView.RefreshGridProxy(gridIndex);
		}
		else if ((int)@params.State == 1)
		{
			PinballModel.Instance.SelectRoleInHandleList(id);
		}
		RefreshRoleInfo(id);
		UiViewSequence?.PlaySequence("Switch");
		foreach (int selectRoleHandle in PinballModel.Instance.SelectRoleHandleList)
		{
			int gridIndex2 = RoleList.IndexOf(selectRoleHandle);
			RoleScrollView.RefreshGridProxy(gridIndex2);
		}
		RefreshConfirmBtn();
	}

	protected bool CanExecuteChange(IPinballItemToggleCallback @params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if ((int)@params.State != 0)
		{
			return true;
		}
		if (PinballModel.Instance.SelectRoleHandleList.Count >= 3)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			return false;
		}
		return true;
	}

	private void RefreshConfirmBtn()
	{
		List<int> selectRoleHandleList = PinballModel.Instance.SelectRoleHandleList;
		((UUISelectableComponent)GetButton(10)).SetSelfInteractive(selectRoleHandleList.Count > 0 && selectRoleHandleList.Count <= 3);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length < 2 || configParams[0] != "Role")
		{
			return null;
		}
		int num = int.Parse(configParams[1]);
		if (num < 0 || num >= RoleList.Count)
		{
			return null;
		}
		RoleScrollView?.ScrollToGridIndex(num, playGridAnim: false);
		UUIItem val = (RoleScrollView?.UnsafeGetGridProxy(num))?.GetRoleItemToggleRootUiItem();
		if (val == null)
		{
			return null;
		}
		return new UUIItem[2] { val, val };
	}
}
