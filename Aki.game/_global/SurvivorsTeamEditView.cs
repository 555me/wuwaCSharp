using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SurvivorsTeamEditView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItemScroll_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTeamEditView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Expected Obj, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTeamEditView survivorsTeamEditView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bc;
				}
				survivorsTeamEditView.GetData();
				if (survivorsTeamEditView.RoleDataList.Count > 0)
				{
					survivorsTeamEditView.RoleScrollView = new LoopScrollView<SurvivorsTeamEditRoleItemGird, SurvivorsRoleData>(survivorsTeamEditView.GetLoopScrollViewComponent(0), (AUIBaseActor)((UActorComponent)survivorsTeamEditView.GetItem(2)).GetOwner(), survivorsTeamEditView.OnGridProxyCreate, isAsync: true);
					UniTask val2 = survivorsTeamEditView.RoleScrollView.RefreshByDataAsync(survivorsTeamEditView.RoleDataList, keepContentPosition: false, playGridAnim: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItemScroll_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00bc;
				}
				goto end_IL_000e;
				IL_00bc:
				val.GetResult();
				survivorsTeamEditView.RoleScrollView.SelectGridProxy(0);
				survivorsTeamEditView.CurSelectRoleData = survivorsTeamEditView.RoleDataList[0];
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
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTeamEditView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTeamEditView survivorsTeamEditView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsTeamEditView.CaptionItem = new PopupCaptionItem(survivorsTeamEditView.GetItem(8));
					survivorsTeamEditView.CaptionItem.SetCloseCallBack(survivorsTeamEditView.OnBackBtnClick);
					List<UniTask> list = new List<UniTask>();
					survivorsTeamEditView.RoleInfoPanel = new SurvivorsRoleTabDetail();
					list.Add(survivorsTeamEditView.RoleInfoPanel.CreateThenShowByActorAsync(((UActorComponent)survivorsTeamEditView.GetItem(3)).GetOwner()));
					survivorsTeamEditView.PnlRedTips = new FunctionalPanelConditionLock();
					list.Add(survivorsTeamEditView.PnlRedTips.CreateThenShowByActorAsync(((UActorComponent)survivorsTeamEditView.GetItem(11)).GetOwner()));
					survivorsTeamEditView.CardItem = new SurvivorsRogueCardBase();
					list.Add(survivorsTeamEditView.CardItem.CreateThenShowByActorAsync(((UActorComponent)survivorsTeamEditView.GetItem(4)).GetOwner()));
					list.Add(survivorsTeamEditView.InitItemScroll());
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				survivorsTeamEditView.PnlRedTips.SetButtonVisible(bVisible: false);
				survivorsTeamEditView.TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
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

	private TsUiSceneRoleActor? TsUiSceneRoleActor;

	private SurvivorsActivityDefine.SurvivorsLevelInfo? SurvivorsLevelInfo;

	private LoopScrollView<SurvivorsTeamEditRoleItemGird, SurvivorsRoleData>? RoleScrollView;

	private SurvivorsRoleData? CurSelectRoleData;

	private readonly List<SurvivorsRoleData> RoleDataList = new List<SurvivorsRoleData>();

	private PopupCaptionItem? CaptionItem;

	private SurvivorsRogueCardBase? CardItem;

	private SurvivorsRoleTabDetail? RoleInfoPanel;

	private FunctionalPanelConditionLock? PnlRedTips;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIInturnAnimController)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIExtendToggle)),
			(10, typeof(UUIButtonComponent)),
			(11, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnConfirmBtnClick)),
			(10, new Action(OnHandBookBtnClick))
		};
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

	protected override void OnBeforeShow()
	{
		SurvivorsActivityController.Instance.CheckIsActivityClose();
	}

	protected override void OnBeforeDestroy()
	{
		if (TsUiSceneRoleActor != null)
		{
			UiSceneManager.Instance.DestroyRoleSystemRoleActor(TsUiSceneRoleActor);
			TsUiSceneRoleActor = null;
		}
	}

	[AsyncStateMachine(typeof(_003CInitItemScroll_003Ed__14))]
	private UniTask InitItemScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItemScroll_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItemScroll_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void GetData()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsLevelInfo = SurvivorsRogueModel.Instance.SelectLevelInfo;
		SurvivorsActivityData activityData = SurvivorsRogueModel.Instance.ActivityData;
		if (activityData == null)
		{
			return;
		}
		SurvivorsLevel value = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(SurvivorsLevelInfo.LevelId).Value;
		foreach (int showRole in activityData.GetShowRoleList())
		{
			SurvivorsRole value2 = SurvivorsRogueConfig.Instance.GetSurvivorsRole(showRole).Value;
			int trialRoleId = value2.TrialRoleId;
			bool flag = activityData.RoleMap[showRole];
			bool flag2 = false;
			for (int i = 0; i < value.InitRolesLength; i++)
			{
				if (value.InitRoles(i) == showRole)
				{
					flag2 = true;
					break;
				}
			}
			SurvivorsRoleData survivorsRoleData = new SurvivorsRoleData(showRole, trialRoleId, flag | flag2);
			survivorsRoleData.IsSurvivorsTrial = flag2;
			RoleDataList.Add(survivorsRoleData);
		}
		RoleDataList.Sort((SurvivorsRoleData a, SurvivorsRoleData b) =>
		{
			if (a.IsSurvivorsTrial != b.IsSurvivorsTrial)
			{
				if (!a.IsSurvivorsTrial)
				{
					return 1;
				}
				return -1;
			}
			return (a.IsUnLock != b.IsUnLock) ? ((!a.IsUnLock) ? 1 : (-1)) : 0;
		});
	}

	private void RefreshView()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(CurSelectRoleData.IsUnLock);
		}
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(CurSelectRoleData.IsUnLock);
		}
		PnlRedTips.SetUiActive(!CurSelectRoleData.IsUnLock);
		if (!CurSelectRoleData.IsUnLock)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(CurSelectRoleData.UnlockConditionId);
			PnlRedTips.SetTextByTextId(conditionGroupHintText);
		}
		RoleInfoPanel.RefreshFourAttr(CurSelectRoleData.SurRoleId, playGridAnim: true);
		SurvivorsRogueWeaponCard survivorsRogueWeaponCard = SurvivorsRogueCardDataFactory.CreateGeneralWeapon(CurSelectRoleData.InitWeaponID);
		survivorsRogueWeaponCard.TagVisible = false;
		CardItem.Apply(survivorsRogueWeaponCard);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(CurSelectRoleData.TrialRoleId);
		if (roleDataById != null)
		{
			RoleController instance = RoleController.Instance;
			RoleInfo roleConfig = roleDataById.GetRoleConfig();
			instance.OnSelectedRoleChangeByConfig(roleConfig.Id, roleDataById.GetRoleSkinId());
		}
	}

	protected override void OnHandleLoadScene()
	{
		if (TsUiSceneRoleActor == null)
		{
			TsUiSceneRoleActor = UiSceneManager.Instance.InitRoleSystemRoleActor(EUiModelUseWay.RoleInRoleView);
		}
		(TsUiSceneRoleActor.Model?.CheckGetComponent<UiModelActorComponent>())?.SetTransformByTag("RoleCase");
		RoleController.Instance.PlayRoleMontage(EPerformanceRoleState.Attribute_Perform);
		RefreshView();
	}

	private SurvivorsTeamEditRoleItemGird OnGridProxyCreate()
	{
		SurvivorsTeamEditRoleItemGird survivorsTeamEditRoleItemGird = new SurvivorsTeamEditRoleItemGird();
		survivorsTeamEditRoleItemGird.BindOnExtendToggleStateChanged(ToggleFunction);
		survivorsTeamEditRoleItemGird.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return survivorsTeamEditRoleItemGird;
	}

	private void ToggleFunction(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		EToggleState state = callbackParameter.State;
		SurvivorsRoleData survivorsRoleData = (SurvivorsRoleData)callbackParameter.Data;
		if ((int)state == 1)
		{
			RoleScrollView.DeselectCurrentGridProxy();
			int gridIndex = RoleDataList.IndexOf(survivorsRoleData);
			RoleScrollView.SelectGridProxy(gridIndex);
			CurSelectRoleData = survivorsRoleData;
			RefreshView();
		}
	}

	private bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		return true;
	}

	private void OnConfirmBtnClick()
	{
		SurvivorsLevelInfo.RoleId = CurSelectRoleData.SurRoleId;
		SurvivorsRogueController.Instance.OpenEnterInstConfirm();
	}

	private void OnHandBookBtnClick()
	{
		SurvivorsHandbookViewOpenParams param = new SurvivorsHandbookViewOpenParams
		{
			SelectTabType = ESurvivorsRogueItemType.Weapon,
			SelectCfgId = CurSelectRoleData?.InitWeaponID
		};
		UiManager.Instance.OpenView(EUiViewName.SurvivorsHandbookView, param);
	}

	private void OnBackBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.SurvivorsTeamEditView);
	}
}
