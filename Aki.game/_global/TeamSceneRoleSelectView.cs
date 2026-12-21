using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TeamSceneRoleSelectView : UiViewBase
{
	private enum EChildType
	{
		CaptionItem,
		ScrollRole,
		RoleItem,
		FilterSortEntrance,
		BtnDetail,
		BtnConfirm,
		ToggleType,
		ScrollType,
		TypeItemIcon,
		PanelTypeDetail,
		ScrollTypeDetail,
		TypeDetailItem,
		TrailItem,
		PanelElement,
		LevelArtTxt,
		NameTxt,
		ModeToggle,
		PanelEmpty,
		PanelRole,
		ConfirmTxt,
		BtnCloseType
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitCaption_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamSceneRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamSceneRoleSelectView teamSceneRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					teamSceneRoleSelectView.CaptionItem = new PopupCaptionItem();
					UniTask val = teamSceneRoleSelectView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)teamSceneRoleSelectView.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitCaption_003Ed__29>(ref val2, ref this);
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
				teamSceneRoleSelectView.CaptionItem.SetCloseCallBack(teamSceneRoleSelectView.OnClickClose);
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
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamSceneRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamSceneRoleSelectView teamSceneRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					teamSceneRoleSelectView.Data = teamSceneRoleSelectView.OpenParam as TeamRoleSelectViewData;
					List<UniTask> list = new List<UniTask>
					{
						teamSceneRoleSelectView.RequestRobotRoleProp(),
						teamSceneRoleSelectView.InitCaption()
					};
					teamSceneRoleSelectView.TrialLabelItem = new RoleTrialLabelItem();
					list.Add(teamSceneRoleSelectView.TrialLabelItem.CreateThenShowByActorAsync(((UActorComponent)teamSceneRoleSelectView.GetItem(12)).GetOwner()));
					teamSceneRoleSelectView.ModeToggleItem = new TeamRoleSelectSkillBranchItem();
					teamSceneRoleSelectView.ModeToggleItem.SwitchBranchHandler = teamSceneRoleSelectView.SwitchSkillBranchHandler;
					list.Add(teamSceneRoleSelectView.ModeToggleItem.CreateThenShowByActorAsync(((UActorComponent)teamSceneRoleSelectView.GetItem(16)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
				teamSceneRoleSelectView.CloseTypeDetailPanel();
				teamSceneRoleSelectView.TrialLabelItem?.SetUiActive(visibility: false);
				teamSceneRoleSelectView.ModeToggleItem?.SetUiActive(visibility: false);
				teamSceneRoleSelectView.ModeToggleItem?.SetToggleInteractive(interactive: false);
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
	private struct _003CRequestRobotRoleProp_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamSceneRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamSceneRoleSelectView teamSceneRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00da;
				}
				if (teamSceneRoleSelectView.Data?.RoleList != null)
				{
					int[] array = NoLinq.WhereSelectToArray<RoleDataBase, int>((IEnumerable<RoleDataBase>)teamSceneRoleSelectView.Data.RoleList, (Func<RoleDataBase, bool>)((RoleDataBase role) => role.GetDataId() > 100000), (Func<RoleDataBase, int>)((RoleDataBase role) => role.GetDataId()));
					if (array.Length != 0)
					{
						UniTask val2 = RoleController.Instance.RobotRolePropRequest(array);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestRobotRoleProp_003Ed__51>(ref val, ref this);
							return;
						}
						goto IL_00da;
					}
				}
				goto end_IL_000e;
				IL_00da:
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

	private TeamRoleSelectViewData? Data;

	private PopupCaptionItem CaptionItem;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private LoopScrollView<TeamRoleGridBase, RoleDataBase>? RoleScrollView;

	private List<RoleDataBase>? RoleList;

	private MiniElementItem? MiniElementItem;

	private RoleTrialLabelItem? TrialLabelItem;

	private TeamRoleSelectSkillBranchItem? ModeToggleItem;

	private SimpleGenericLayout? TypeIconLayout;

	private GenericScrollViewNew<RolePropertyDetailItem, int>? TypeDetailScrollView;

	protected RoleDataBase? CurSelectRole;

	private bool IsNeedRefreshTeamList;

	private bool HasAfterShow;

	private bool PendingDetailOpenNotify;

	private bool PendingDetailCloseNotify;

	public TeamSceneRoleSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 21;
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
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIArtText));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickDetail));
		num++;
		span2[num] = (5, new Action(OnClickConfirm));
		num++;
		span2[num] = (6, new Action<EToggleState>(OnTypeToggleStateChanged));
		num++;
		span2[num] = (20, new Action(OnClickCloseType));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RoleList = Data?.RoleList;
		CurSelectRole = RoleList?.Find((RoleDataBase role) => role.GetDataId() == Data?.CurrentRoleId);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		RoleScrollView = new LoopScrollView<TeamRoleGridBase, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		TypeIconLayout = new SimpleGenericLayout((UUILayoutBase)(object)GetHorizontalLayout(7));
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
		Func<RolePropertyDetailItem> gridProxyCreateFunction = InitTypeDetailItem;
		AActor owner2 = ((UActorComponent)GetItem(11)).GetOwner();
		TypeDetailScrollView = new GenericScrollViewNew<RolePropertyDetailItem, int>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
		InitRoleIndexMap();
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(GetItem(3), UpdateRoleList);
		RoleList?.Sort((RoleDataBase a, RoleDataBase b) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			RoleInfo roleConfig = b.GetRoleConfig();
			int priority = roleConfig.Priority;
			roleConfig = a.GetRoleConfig();
			return priority - roleConfig.Priority;
		});
		TeamRoleSelectViewData? data = Data;
		if (data != null && data.UseWay.HasValue && RoleList != null)
		{
			FilterSortEntrance.UpdateData(Data.UseWay.Value, RoleList);
		}
	}

	protected override void OnBeforeShow()
	{
		HasAfterShow = false;
		Data?.OnModelLoadingAnchorChanged?.Invoke(GetItem(17));
		if (PendingDetailCloseNotify)
		{
			PendingDetailCloseNotify = false;
			Data?.OnDetailClose?.Invoke();
		}
		if (IsNeedRefreshTeamList)
		{
			RefreshRoleListAfterChangeRole();
			IsNeedRefreshTeamList = false;
		}
		WeaponModel.Instance.SetCurSelectViewName(EWeaponViewName.RoleWeaponTabView);
	}

	protected override void OnAfterShow()
	{
		HasAfterShow = true;
		NotifyCurrentRoleSelect();
	}

	protected override void OnBeforeHide()
	{
		HasAfterShow = false;
		Data?.OnModelLoadingAnchorChanged?.Invoke(null);
		if (PendingDetailOpenNotify)
		{
			PendingDetailOpenNotify = false;
			Data?.OnDetailOpen?.Invoke();
		}
	}

	private void CloseTypeDetailPanel()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void NotifyCurrentRoleSelect()
	{
		int? num = CurSelectRole?.GetDataId();
		if (num.HasValue)
		{
			NotifyRoleSelect(num.Value);
		}
	}

	private void NotifyRoleSelect(int roleId)
	{
		if (HasAfterShow && GetActive())
		{
			Data?.OnRoleSelect?.Invoke(roleId);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
	}

	protected override void OnBeforeDestroy()
	{
		Data?.OnModelLoadingAnchorChanged?.Invoke(null);
		Data?.OnHideFinishCallBack?.Invoke();
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
		MiniElementItem?.Destroy();
		MiniElementItem = null;
		TrialLabelItem = null;
		ModeToggleItem = null;
		TypeIconLayout = null;
		TypeDetailScrollView = null;
		RoleScrollView?.ClearGridProxies();
		RoleScrollView = null;
		RoleList?.Clear();
		RoleList = null;
		CurSelectRole = null;
		Data = null;
	}

	[AsyncStateMachine(typeof(_003CInitCaption_003Ed__29))]
	private UniTask InitCaption()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitCaption_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitCaption_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickClose()
	{
		Data?.BackCallBack?.Invoke();
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private TeamRoleGridBase OnGridProxyCreate()
	{
		TeamRoleGridBase obj = ((Data?.OverrideGridProxyCreate != null) ? Data.OverrideGridProxyCreate() : new TeamRoleGrid());
		obj.IsHighlightIndex = IsHighlightIndex;
		obj.IsShowGray = IsShowGray;
		obj.BindOnExtendToggleStateChanged(ToggleFunction);
		obj.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return obj;
	}

	protected bool IsHighlightIndex(int position)
	{
		return position == Data?.Position;
	}

	protected bool IsShowGray(int roleId)
	{
		TeamRoleSelectViewData? data = Data;
		if (data != null && data.CanUseSpecialTrialRole)
		{
			return !RoleUtils.IsSpecialTrialRole(roleId);
		}
		return true;
	}

	protected bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		if (!(data is RoleDataBase roleDataBase))
		{
			return false;
		}
		int dataId = roleDataBase.GetDataId();
		TeamRoleSelectViewData? data2 = Data;
		if ((data2 == null || !data2.CanUseSpecialTrialRole) && RoleUtils.IsSpecialTrialRole(dataId) && Array.IndexOf(Data?.FormationRoleList ?? Array.Empty<int>(), dataId) < 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_1024721374_Text");
			return false;
		}
		if ((int)state == 1)
		{
			return CurSelectRole != roleDataBase;
		}
		return true;
	}

	protected void ToggleFunction(MediumItemGridExtendCallback @params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)@params.State == 1)
		{
			int? num = CurSelectRole?.GetDataId();
			if (num.HasValue)
			{
				RoleSelectModel.Instance.SelectedRoleSet.Remove(num.Value);
			}
			if (@params.Data is RoleDataBase curSelectRole)
			{
				CurSelectRole = curSelectRole;
				SelectCurrentRole();
				NotifyRoleSelect(CurSelectRole.GetDataId());
			}
		}
	}

	private void SelectCurrentRole(bool shouldNotifyRoleSelect = false)
	{
		if (RoleList != null && RoleScrollView != null && CurSelectRole != null)
		{
			int gridIndex = RoleList.IndexOf(CurSelectRole);
			RoleScrollView.SelectGridProxy(gridIndex);
			int dataId = CurSelectRole.GetDataId();
			RoleSelectModel.Instance.SelectedRoleSet.Add(dataId);
			CloseTypeDetailPanel();
			RefreshConfirmText(dataId);
			RefreshConfirmButtonEnable(dataId);
			RefreshRoleInfo();
			if (shouldNotifyRoleSelect)
			{
				NotifyRoleSelect(dataId);
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 0 && int.TryParse(configParams[0], out var result) && result != 0)
		{
			UUIItem scrollItemByRoleId = GetScrollItemByRoleId(result);
			if (scrollItemByRoleId != null)
			{
				return new UUIItem[2] { scrollItemByRoleId, scrollItemByRoleId };
			}
		}
		return null;
	}

	private UUIItem? GetScrollItemByRoleId(int roleId)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		int index = 0;
		UUIItem result = null;
		if (RoleList != null)
		{
			foreach (RoleDataBase role in RoleList)
			{
				if (role.GetRoleId() == roleId)
				{
					index = RoleList.IndexOf(role);
					result = RoleScrollView?.GetGrid(index);
					break;
				}
			}
		}
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			RoleScrollView?.ScrollToGridIndex(index, playGridAnim: false);
		}), (Stat)null, (string)null);
		return result;
	}

	private void RefreshRoleInfo()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectRole == null)
		{
			SetRoleInfoActive(isActive: false);
			return;
		}
		SetRoleInfoActive(isActive: true);
		RoleInfo roleConfig = CurSelectRole.GetRoleConfig();
		RefreshElement(roleConfig.ElementId);
		RefreshTypeIcon();
		UUIArtText? artText = GetArtText(14);
		if (artText != null)
		{
			artText.SetText(CurSelectRole.GetLevelData().GetLevel().ToString());
		}
		UUIText? text = GetText(15);
		if (text != null)
		{
			text.SetText(CurSelectRole.GetName(), true);
		}
		int dataId = CurSelectRole.GetDataId();
		RefreshTrialLabel(dataId);
		RefreshModeToggle(dataId);
	}

	private void SetRoleInfoActive(bool isActive)
	{
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(!isActive);
		}
		UUIItem? item2 = GetItem(18);
		if (item2 != null)
		{
			item2.SetUIActive(isActive);
		}
		UUIItem? item3 = GetItem(13);
		if (item3 != null)
		{
			item3.SetUIActive(isActive);
		}
		TypeIconLayout?.SetActive(isActive);
		UUIArtText? artText = GetArtText(14);
		if (artText != null)
		{
			((UUIItem)artText).SetUIActive(isActive);
		}
		UUIText? text = GetText(15);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(isActive);
		}
		if (!isActive)
		{
			Data?.OnRoleSelect?.Invoke(0);
			CloseTypeDetailPanel();
			TypeIconLayout?.RebuildLayout(0);
			TrialLabelItem?.SetUiActive(visibility: false);
			ModeToggleItem?.SetUiActive(visibility: false);
		}
	}

	private void RefreshConfirmText(int roleId)
	{
		string text = Data?.GetConfirmButtonTextCallBack?.Invoke(roleId);
		if (text != null && !string.IsNullOrEmpty(text))
		{
			string textContentIdById = TextConfig.Instance.GetTextContentIdById(text);
			if (textContentIdById != null)
			{
				GetText(19).ShowTextNew(textContentIdById);
			}
		}
	}

	private void RefreshConfirmButtonEnable(int roleId)
	{
		if (Data?.GetConfirmButtonEnableCallBack != null)
		{
			bool selfInteractive = Data.GetConfirmButtonEnableCallBack(roleId);
			((UUISelectableComponent)GetButton(5)).SetSelfInteractive(selfInteractive);
		}
	}

	private void RefreshElement(int elementId)
	{
		UUIItem item = GetItem(13);
		if (item != null)
		{
			if (MiniElementItem == null)
			{
				MiniElementItem = new MiniElementItem(elementId, item, ((UActorComponent)item).GetOwner());
			}
			MiniElementItem.RefreshMiniElement(elementId);
		}
	}

	private void RefreshTypeIcon()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectRole == null || TypeIconLayout == null)
		{
			return;
		}
		int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(CurSelectRole.GetRoleConfig());
		TypeIconLayout.RebuildLayout(roleTagByRoleInfo.Length);
		TypeDetailScrollView?.RefreshByData(roleTagByRoleInfo);
		List<UUIItem> itemList = TypeIconLayout.GetItemList();
		for (int i = 0; i < roleTagByRoleInfo.Length; i++)
		{
			UUIItem val = itemList?[i];
			object obj;
			if (val == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)val).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass())) : null);
			}
			UUISprite sprite = (UUISprite)((obj is UUISprite) ? obj : null);
			Nullable roleTagConfig = RoleConfig.Instance.GetRoleTagConfig(roleTagByRoleInfo[i]);
			if (val == null || sprite == null || !roleTagConfig.HasValue)
			{
				if (val != null)
				{
					val.SetUIActive(false);
				}
				continue;
			}
			((UUIItem)sprite).SetUIActive(false);
			RoleTag value = roleTagConfig.Value;
			SetSpriteByPath(value.TagIcon, sprite, setSize: false, null, (bool success) =>
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_001a: Unknown result type (might be due to invalid IL or missing references)
				if (success)
				{
					AActor owner2 = ((UActorComponent)sprite).GetOwner();
					UActorComponent obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIExtendToggleSpriteTransition.StaticClass())) : null);
					UActorComponent obj3 = ((obj2 is UUIExtendToggleSpriteTransition) ? obj2 : null);
					if (obj3 != null)
					{
						((UUIExtendToggleSpriteTransition)obj3).SetAllStateSprite(((UUISpriteBase)sprite).GetSprite());
					}
				}
				((UUIItem)sprite).SetUIActive(success);
			});
		}
	}

	private RolePropertyDetailItem InitTypeDetailItem()
	{
		return new RolePropertyDetailItem();
	}

	private void RefreshModeToggle(int roleId)
	{
		if (ModeToggleItem == null)
		{
			return;
		}
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(roleId);
		bool flag = roleSkillBranchIndexInCurrentGamePlay > -1;
		ModeToggleItem.SetUiActive(flag);
		if (flag)
		{
			ModeToggleItem.SetActiveBranchIndex(roleSkillBranchIndexInCurrentGamePlay);
			ModeToggleItem.SetToggleInteractive(interactive: true);
			ModeToggleItem.RefreshIcon((int index) => FormationConfig.Instance.GetSkillBranchIcon(roleId, index));
		}
	}

	private void SwitchSkillBranchHandler(int skillBranch)
	{
		int? num = CurSelectRole?.GetDataId();
		if (num.HasValue)
		{
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(num.Value, skillBranch);
			if (RoleModel.Instance.IsInGamePlayRoleEdit)
			{
				RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(num.Value, roleBranchIdByIndex);
			}
			else
			{
				RoleController.Instance.RequestRoleSkillBranchModify(num.Value, roleBranchIdByIndex);
			}
		}
	}

	private void OnRoleSkillBranchChanged(int roleId)
	{
		int num = RoleList?.FindIndex((RoleDataBase role) => role.GetDataId() == roleId) ?? (-1);
		if (num >= 0)
		{
			RoleScrollView?.RefreshGridProxy(num);
			RoleDataBase? curSelectRole = CurSelectRole;
			if (curSelectRole != null && curSelectRole.GetDataId() == roleId)
			{
				RefreshModeToggle(roleId);
			}
		}
	}

	private void RefreshTrialLabel(int roleId)
	{
		if (TrialLabelItem != null)
		{
			if (!RoleUtils.IsTrialRole(roleId) || RoleUtils.GetTrialRoleType(roleId) == ETrialRoleType.None)
			{
				TrialLabelItem.SetUiActive(visibility: false);
				return;
			}
			TrialLabelItem.SetUiActive(visibility: true);
			TrialLabelItem.Refresh(roleId);
		}
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType type)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		RoleList = list;
		bool flag = RoleList.Count > 0;
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(flag);
		if (!flag)
		{
			SetRoleInfoActive(isActive: false);
			return;
		}
		int? num = CurSelectRole?.GetDataId();
		if (num.HasValue)
		{
			RoleSelectModel.Instance.SelectedRoleSet.Remove(num.Value);
		}
		RoleScrollView.DeselectCurrentGridProxy();
		RoleScrollView.RefreshByData(RoleList);
		if (CurSelectRole == null)
		{
			SetRoleInfoActive(isActive: false);
			return;
		}
		if (type == EFilterSortType.Sort && !isOutSideChange)
		{
			CurSelectRole = RoleList[0];
			SelectCurrentRole(shouldNotifyRoleSelect: true);
			return;
		}
		if (!RoleList.Exists((RoleDataBase role) => role.GetDataId() == CurSelectRole?.GetDataId()))
		{
			CurSelectRole = RoleList[0];
		}
		SelectCurrentRole(shouldNotifyRoleSelect: true);
	}

	[AsyncStateMachine(typeof(_003CRequestRobotRoleProp_003Ed__51))]
	private UniTask RequestRobotRoleProp()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRobotRoleProp_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRobotRoleProp_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRoleIndexMap()
	{
		RoleSelectModel.Instance.ClearData();
		int[] array = Data?.FormationRoleList;
		if (array == null || RoleList == null)
		{
			return;
		}
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		int num = Math.Min(3, array.Length);
		for (int i = 1; i <= num; i++)
		{
			int targetRoleId = array[i - 1];
			RoleDataBase roleDataBase = RoleList.Find((RoleDataBase r) => r.GetDataId() == targetRoleId);
			if (roleDataBase != null)
			{
				roleIndexMap[i] = roleDataBase;
			}
		}
	}

	private void OnClickDetail()
	{
		if (CurSelectRole == null)
		{
			return;
		}
		int dataId = CurSelectRole.GetDataId();
		if (Data?.DetailCallback != null)
		{
			Data.DetailCallback(dataId);
			return;
		}
		List<int> list;
		if (dataId < 100000)
		{
			list = new List<int>();
		}
		else
		{
			int num = 1;
			list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = dataId;
		}
		List<int> roleIdList = list;
		PendingDetailOpenNotify = true;
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, dataId, roleIdList, null, (bool success, int _) =>
		{
			if (!success)
			{
				PendingDetailOpenNotify = false;
			}
		});
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnDetailViewClose);
		RoleModel.Instance.StartRecordRoleSkillBranchChangeRequest();
	}

	private void OnClickConfirm()
	{
		int? num = CurSelectRole?.GetDataId();
		if (num.HasValue)
		{
			Func<int, bool> func = Data?.CanConfirmFunc;
			if (func == null || func(num.Value))
			{
				Data?.ConfirmCallBack?.Invoke(num.Value);
				UiManager.Instance.CloseView(ViewInfo.Name);
			}
		}
	}

	private void OnTypeToggleStateChanged(EToggleState state)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive((int)state == 1);
		}
		RefreshUiBlurBehaviour();
	}

	private void OnClickCloseType()
	{
		CloseTypeDetailPanel();
	}

	private void OnRoleChangeEnd()
	{
		IsNeedRefreshTeamList = true;
	}

	private void OnDetailViewClose(EUiViewName viewName, int _)
	{
		if (!(viewName == EUiViewName.RoleRootView))
		{
			return;
		}
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnDetailViewClose);
		PendingDetailCloseNotify = true;
		foreach (int item in RoleModel.Instance.StopRecordRoleSkillBranchChangeRequest())
		{
			OnRoleSkillBranchChanged(item);
		}
	}

	private void RefreshRoleListAfterChangeRole()
	{
		if (RoleList == null || Data?.RoleList == null)
		{
			return;
		}
		RoleSelectModel instance = RoleSelectModel.Instance;
		bool flag = false;
		foreach (RoleDataBase item in new List<RoleDataBase>(RoleList))
		{
			bool flag2 = CurSelectRole == item;
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(item.GetDataId());
			if (roleDataById != null && roleDataById != item)
			{
				flag = true;
				int num = Data.RoleList.IndexOf(item);
				if (num > -1)
				{
					Data.RoleList[num] = roleDataById;
				}
				int roleIndex = instance.GetRoleIndex(item.GetDataId());
				if (roleIndex > 0)
				{
					instance.RoleIndexMap[roleIndex] = roleDataById;
				}
				if (flag2)
				{
					CurSelectRole = roleDataById;
				}
			}
		}
		if (flag)
		{
			RoleList = Data.RoleList;
			RoleList.Sort((RoleDataBase a, RoleDataBase b) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0014: Unknown result type (might be due to invalid IL or missing references)
				RoleInfo roleConfig = b.GetRoleConfig();
				int priority = roleConfig.Priority;
				roleConfig = a.GetRoleConfig();
				return priority - roleConfig.Priority;
			});
			if (Data.UseWay.HasValue)
			{
				FilterSortEntrance?.UpdateData(Data.UseWay.Value, RoleList);
			}
		}
	}
}
