using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MultiTeamRoleSelectView(UiViewInfo info) : UiViewBase(info)
{
	private enum EComponents
	{
		CaptionItem,
		SelectRoleVerticalLayout,
		LayoutItem,
		TopItem,
		RoleNameText,
		RoleTagContent,
		SkillTagItem,
		SkillContent,
		SkillItem,
		RoleInfoContent,
		SkillNameText,
		SkillTypeNameText,
		SkillInfoText,
		FilterSortEntrance,
		ConfirmButton,
		DetailButton,
		TipsText,
		NoneRoleTips,
		SkillModeToggle,
		SkillModeText,
		ScrollViewItem,
		EmptySelectItem,
		TabItem,
		UnRecommendRoleItem,
		UnRecommendRoleBtn,
		UnRecommendRoleText,
		TrailRoleItem,
		PanelTagSwitchItem,
		TagSwitchItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MultiTeamRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MultiTeamRoleSelectView multiTeamRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cd;
				}
				multiTeamRoleSelectView.LevelSequencePlayer = new LevelSequencePlayer(multiTeamRoleSelectView.RootItem);
				multiTeamRoleSelectView.Data = multiTeamRoleSelectView.OpenParam as MultiTeamRoleSelectData;
				if (multiTeamRoleSelectView.Data != null)
				{
					List<int> list = new List<int>();
					List<RoleDataBase>.Enumerator enumerator = multiTeamRoleSelectView.Data.GetSourceRoleList().GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoleDataBase current = enumerator.Current;
							if (current.GetDataId() > 100000)
							{
								list.Add(current.GetDataId());
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					List<UniTask> list2 = new List<UniTask>();
					if (list.Count > 0)
					{
						list2.Add(RoleController.Instance.RobotRolePropRequest(list.ToArray()));
					}
					multiTeamRoleSelectView.RoleLayout = new GenericLayout<MultiTeamRoleGrid, MultiTeamRoleGridContentData>((UUILayoutBase)(object)multiTeamRoleSelectView.GetVerticalLayout(1), multiTeamRoleSelectView.InitRoleGrid);
					multiTeamRoleSelectView.SkillBranchSwitchItem = new TeamRoleSelectSkillBranchItem();
					multiTeamRoleSelectView.SkillBranchSwitchItem.SwitchBranchHandler = multiTeamRoleSelectView.SwitchSkillBranchHandler;
					list2.Add(multiTeamRoleSelectView.SkillBranchSwitchItem.CreateThenShowByActorAsync(((UActorComponent)multiTeamRoleSelectView.GetItem(28)).GetOwner()));
					multiTeamRoleSelectView.ConfirmBtn = new ButtonItem();
					multiTeamRoleSelectView.ConfirmBtn.SetFunction(multiTeamRoleSelectView.ConfirmClick);
					list2.Add(multiTeamRoleSelectView.ConfirmBtn.CreateThenShowByActorAsync(((UActorComponent)multiTeamRoleSelectView.GetItem(14)).GetOwner()));
					if (list2.Count > 0)
					{
						UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_01cd;
					}
					goto IL_01d4;
				}
				goto end_IL_000e;
				IL_01d4:
				multiTeamRoleSelectView.CaptionItem = new PopupCaptionItem(multiTeamRoleSelectView.GetItem(0));
				multiTeamRoleSelectView.CaptionItem.SetCloseCallBack(multiTeamRoleSelectView.BackClick);
				bool flag = RoleDefine.RoleViewSourceHideHomeInInstance[multiTeamRoleSelectView.Data.RoleViewSource];
				multiTeamRoleSelectView.CaptionItem.SetHomeBtnShowState(!flag || !GameModeController.Instance.IsInInstance());
				multiTeamRoleSelectView.RoleTagLayout = new GenericLayout<RoleTagMediumIconItem, int>((UUILayoutBase)(object)multiTeamRoleSelectView.GetMultiTemplateLayout(5), () => new RoleTagMediumIconItem());
				multiTeamRoleSelectView.SkillLayout = new GenericLayout<TeamRoleSkillItem, TeamRoleSkillData>((UUILayoutBase)(object)multiTeamRoleSelectView.GetHorizontalLayout(7), multiTeamRoleSelectView.InitSkillItem);
				UUIItem item = multiTeamRoleSelectView.GetItem(13);
				multiTeamRoleSelectView.FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(item, multiTeamRoleSelectView.UpdateRoleList);
				multiTeamRoleSelectView.RefreshSkillModeToggle();
				if (multiTeamRoleSelectView.Data.NeedShowTag)
				{
					RoleModel.Instance.StartGamePlayRoleEdit(multiTeamRoleSelectView.Data.MultiTeamTagData.GamePlayType);
				}
				for (int num2 = 0; num2 < multiTeamRoleSelectView.Data.TeamLength; num2++)
				{
					multiTeamRoleSelectView.CurrentSelectRoleList.Add(0);
					if (multiTeamRoleSelectView.Data.InitSelectRoleList.Count > num2)
					{
						multiTeamRoleSelectView.CurrentSelectRoleList[num2] = multiTeamRoleSelectView.Data.InitSelectRoleList[num2];
						if (multiTeamRoleSelectView.Data.NeedShowTag && multiTeamRoleSelectView.Data.MultiTeamTagData.InitSelectedTagList[num2] != 0)
						{
							multiTeamRoleSelectView.CurrentSelectTagMap.Add(multiTeamRoleSelectView.Data.InitSelectRoleList[num2], multiTeamRoleSelectView.Data.MultiTeamTagData.InitSelectedTagList[num2]);
						}
					}
				}
				if (multiTeamRoleSelectView.Data.ShowInitSelectRoleInfo)
				{
					List<int>.Enumerator enumerator2 = multiTeamRoleSelectView.CurrentSelectRoleList.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							int current2 = enumerator2.Current;
							if (current2 != 0)
							{
								multiTeamRoleSelectView.ClickSelectRoleId = current2;
								multiTeamRoleSelectView.CurrentSelectRoleId = current2;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				UiModel.Instance.NormalStack.Peek()?.AddChild(multiTeamRoleSelectView);
				goto end_IL_000e;
				IL_01cd:
				val.GetResult();
				goto IL_01d4;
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

	private IReadOnlyList<int> DisplaySkillTypes;

	private Dictionary<int, int> CurrentSelectTagMap = new Dictionary<int, int>();

	protected int CurrentSelectRoleId;

	private int ClickSelectRoleId;

	private readonly List<int> CurrentSelectRoleList = new List<int>();

	private MultiTeamRoleSelectData? Data;

	protected PopupCaptionItem? CaptionItem;

	private GenericLayout<RoleTagMediumIconItem, int>? RoleTagLayout;

	private GenericLayout<TeamRoleSkillItem, TeamRoleSkillData>? SkillLayout;

	private GenericLayout<MultiTeamRoleGrid, MultiTeamRoleGridContentData>? RoleLayout;

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	private TeamRoleSelectSkillBranchItem? SkillBranchSwitchItem;

	private List<TeamRoleSkillData>? SkillDataList;

	private ERoleSkillDescType SkillDescType;

	private LevelSequencePlayer? LevelSequencePlayer;

	private List<RoleDataBase> CurrentFilterRoleList = new List<RoleDataBase>();

	private bool NeedGridAnimation;

	private ButtonItem? ConfirmBtn;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIMultiTemplateLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIButtonComponent)),
			(16, typeof(UUIText)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIExtendToggle)),
			(19, typeof(UUIText)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIButtonComponent)),
			(25, typeof(UUIText)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(15, new Action(OnDetailClick)),
			(18, new Action<EToggleState>(OnSkillModeToggleClick)),
			(24, new Action(OnClickUnRecommendRoleBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__21))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		DisplaySkillTypes = ConfigCommonParamById.GetIntArrayConfig("DisplaySkillTypes");
		if (Data?.Tips != null && !string.IsNullOrEmpty(Data.Tips))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(25), Data.Tips);
		}
		UUIButtonComponent? button = GetButton(24);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(Data?.ShowUnRecommendBtn ?? true);
			}
		}
		if (Data?.ConfirmBtnText != null && !string.IsNullOrEmpty(Data.ConfirmBtnText))
		{
			ConfirmBtn.SetLocalTextNew(Data.ConfirmBtnText);
		}
	}

	private MultiTeamRoleGrid InitRoleGrid()
	{
		return new MultiTeamRoleGrid();
	}

	private TeamRoleSkillItem InitSkillItem()
	{
		TeamRoleSkillItem teamRoleSkillItem = new TeamRoleSkillItem();
		teamRoleSkillItem.BindOnSkillStateChange(OnSkillItemStateChanged);
		return teamRoleSkillItem;
	}

	private void OnSkillModeToggleClick(EToggleState toggleState)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if (SkillDescType == ERoleSkillDescType.MultiDesc)
		{
			RoleModel.Instance.IsShowMultiSkillDesc = (int)toggleState == 1;
		}
		else
		{
			RoleModel.Instance.IsShowSkillResume = (int)toggleState == 1;
		}
		if (SkillLayout != null && SkillDataList != null)
		{
			int selectedGridIndex = SkillLayout.GetSelectedGridIndex();
			if (selectedGridIndex >= 0 && selectedGridIndex < SkillDataList.Count)
			{
				RefreshSkillInfo(SkillDataList[selectedGridIndex]);
			}
		}
	}

	private void OnClickUnRecommendRoleBtn()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.BabelTowerTeamTipsConfirm);
		confirmBoxDataNew.FunctionMap.Add(0, () =>
		{
			ConfirmBoxController.Instance.CloseConfirmBoxView();
		});
		ConfirmBoxController.Instance.ShowNetWorkConfirmBoxView(confirmBoxDataNew);
	}

	private void RefreshSkillModeToggle()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		SkillDescType = RoleModel.Instance.GetRoleSkillDescType();
		UUIExtendToggle extendToggle = GetExtendToggle(18);
		if (extendToggle != null)
		{
			if (SkillDescType == ERoleSkillDescType.MultiDesc)
			{
				EToggleState val = (EToggleState)(RoleModel.Instance.IsShowMultiSkillDesc ? 1 : 0);
				extendToggle.SetToggleState(val, false, false, false);
				LguiUtil.Instance.SetLocalTextNew(GetText(19), "MultiplayerSkillDescription_text");
			}
			else
			{
				EToggleState val2 = (EToggleState)(RoleModel.Instance.IsShowSkillResume ? 1 : 0);
				extendToggle.SetToggleState(val2, false, false, false);
				LguiUtil.Instance.SetLocalTextNew(GetText(19), "SkillBriefDescription_text");
			}
		}
	}

	private void ConfirmClick(int data)
	{
		Func<int[], bool> func = Data?.CanConfirmFunc;
		if (func != null && !func(CurrentSelectRoleList.ToArray()))
		{
			return;
		}
		List<int> list = new List<int>();
		int[] array = CurrentSelectRoleList.ToArray();
		foreach (int num in array)
		{
			int? valueOrNull = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)CurrentSelectTagMap, num);
			if (valueOrNull.HasValue)
			{
				list.Add(valueOrNull.Value);
			}
			else if (RoleModel.Instance.IsRoleHasBranch(num))
			{
				list.Add(RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(num));
			}
			else
			{
				list.Add(0);
			}
		}
		Data?.ConfirmCallBack?.Invoke(CurrentSelectRoleList.ToArray(), list.ToArray());
		CloseMe();
	}

	protected void BackClick()
	{
		Data?.BackCallBack?.Invoke();
		CloseMe();
	}

	private void OnSkillItemStateChanged(EToggleState state, TeamRoleSkillData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && SkillDataList != null && SkillLayout != null)
		{
			int gridIndex = SkillDataList.IndexOf(data);
			SkillLayout.SelectGridProxy(gridIndex);
			RefreshSkillInfo(data);
		}
	}

	private void OnDetailClick()
	{
		int clickSelectRoleId = ClickSelectRoleId;
		List<int> list;
		if (clickSelectRoleId < 100000)
		{
			list = RoleModel.Instance.GetRoleIdList();
		}
		else
		{
			int num = 1;
			list = new List<int>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<int> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = clickSelectRoleId;
		}
		List<int> roleIdList = list;
		RoleController.Instance.OpenRoleMainViewByParam(new OpenRoleMainViewData
		{
			AgentType = ERoleAgentType.Normal,
			SelectRoleId = clickSelectRoleId,
			RoleIdList = roleIdList,
			TeamPositionType = ETeamPositionType.EditFormation,
			Source = Data.RoleViewSource,
			FinishCallback = (bool success, int _) =>
			{
				if (success)
				{
					EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
					EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
					EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSwitchTagChange);
				}
			}
		});
	}

	private void OnCloseView(EUiViewName viewName, int i)
	{
		if (viewName == EUiViewName.RoleRootView)
		{
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
			EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
			EventSystem.Instance.Remove(EEventName.OnRoleSkillBranchInGamePlayChanged, (Delegate)new Action<int>(OnRoleSwitchTagChange));
			RefreshTagSwitchItem(ClickSelectRoleId);
			RefreshRoleLayout();
		}
	}

	private void OnRoleChangeEnd()
	{
		CloseMe();
	}

	private void OnRoleSwitchTagChange(int roleId)
	{
		if (DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)CurrentSelectTagMap, roleId).HasValue)
		{
			CurrentSelectTagMap[roleId] = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId);
		}
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType type)
	{
		if (Data == null)
		{
			return;
		}
		List<MultiTeamRoleData> multiTeamRoleDataList = Data.GetMultiTeamRoleDataList();
		CurrentFilterRoleList = list;
		foreach (MultiTeamRoleData item in multiTeamRoleDataList)
		{
			item.SetSortedRoleList(CurrentFilterRoleList);
		}
		RefreshNoneRoleTips();
		RefreshScrollViewItem();
		RefreshCurrentRoleInfo();
		RefreshRoleLayout();
	}

	private void RefreshRoleLayout()
	{
		if (Data == null || RoleLayout == null)
		{
			return;
		}
		List<MultiTeamRoleData> multiTeamRoleDataList = Data.GetMultiTeamRoleDataList();
		List<MultiTeamRoleGridContentData> list = new List<MultiTeamRoleGridContentData>();
		foreach (MultiTeamRoleData item in multiTeamRoleDataList)
		{
			if (item.GetShowMultiTeamRoleGridDataList().Count != 0)
			{
				MultiTeamRoleGridContentData multiTeamRoleGridContentData = new MultiTeamRoleGridContentData();
				multiTeamRoleGridContentData.Data = item;
				multiTeamRoleGridContentData.CurrentSelectedRoleList = CurrentSelectRoleList.ToArray();
				multiTeamRoleGridContentData.CurrentSelectTagMap = CurrentSelectTagMap;
				multiTeamRoleGridContentData.OnToggleCallBack = OnRoleGridToggle;
				multiTeamRoleGridContentData.CanExecuteChangeCallBack = CanExecuteChangeCallBack;
				multiTeamRoleGridContentData.ShowGridAnimation = NeedGridAnimation;
				multiTeamRoleGridContentData.IsSingleSelect = IsSingleSelectMode();
				list.Add(multiTeamRoleGridContentData);
			}
		}
		RoleLayout.RefreshByData(list);
		NeedGridAnimation = false;
	}

	private void OnRoleGridToggle(MediumItemGridExtendCallback data)
	{
		if (!(data.Data is MultiTeamRoleGridData multiTeamRoleGridData) || multiTeamRoleGridData.GetRole() == null)
		{
			return;
		}
		int dataId = multiTeamRoleGridData.GetRole().GetDataId();
		int num = CurrentSelectRoleList.IndexOf(dataId);
		ClickSelectRoleId = dataId;
		if (CurrentSelectRoleList.Contains(dataId))
		{
			CurrentSelectRoleList[num] = 0;
			if (num > 0)
			{
				CurrentSelectRoleId = CurrentSelectRoleList[num - 1];
			}
			else
			{
				CurrentSelectRoleId = 0;
			}
		}
		else if (IsSingleSelectMode())
		{
			CurrentSelectRoleList[0] = dataId;
			CurrentSelectRoleId = dataId;
		}
		else
		{
			for (int i = 0; i < CurrentSelectRoleList.Count; i++)
			{
				if (CurrentSelectRoleList[i] == 0)
				{
					CurrentSelectRoleList[i] = dataId;
					break;
				}
			}
			CurrentSelectRoleId = dataId;
		}
		RefreshCurrentRoleInfo();
		RefreshRoleLayout();
	}

	private bool IsSingleSelectMode()
	{
		if (Data != null && Data.IsSingleSelect)
		{
			return Data.TeamLength == 1;
		}
		return false;
	}

	private bool CanExecuteChangeCallBack(object data, bool isForceSelected, EToggleState state)
	{
		if (Data == null)
		{
			return false;
		}
		if (!(data is MultiTeamRoleGridData multiTeamRoleGridData) || multiTeamRoleGridData.GetRole() == null)
		{
			return false;
		}
		int dataId = multiTeamRoleGridData.GetRole().GetDataId();
		Func<int, int[], bool> ifCanSelectCheck = Data.IfCanSelectCheck;
		if (ifCanSelectCheck != null && !ifCanSelectCheck(dataId, CurrentSelectRoleList.ToArray()))
		{
			return false;
		}
		if (CurrentSelectRoleList.Contains(dataId) || IsSingleSelectMode())
		{
			return true;
		}
		int num = 0;
		foreach (int currentSelectRole in CurrentSelectRoleList)
		{
			if (currentSelectRole != 0)
			{
				num++;
			}
		}
		if (num >= Data.TeamLength)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushMaxLength");
			return false;
		}
		return true;
	}

	protected override void OnBeforeShow()
	{
		if (Data != null && FilterSortEntrance != null)
		{
			NeedGridAnimation = true;
			FilterSortEntrance.UpdateData(Data.UseWay.Value, Data.GetSourceRoleList());
		}
	}

	private void RefreshCurrentRoleInfo()
	{
		int roleId = 0;
		if (CurrentFilterRoleList.Count != 0)
		{
			roleId = ClickSelectRoleId;
		}
		CheckCurRoleIsDead(roleId);
		RefreshRoleInfo(roleId);
		RefreshTopItem(roleId);
		RefreshRoleInfoContent(roleId);
		RefreshDetailButton(roleId);
		RefreshEmptySelectItem(roleId);
		RefreshTabItem(roleId);
		RefreshTagSwitchItem(roleId);
	}

	private void RefreshTopItem(int roleId)
	{
		bool uIActive = roleId != 0;
		GetItem(3).SetUIActive(uIActive);
	}

	private void RefreshDetailButton(int roleId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = roleId != 0 && (Data?.ShowDetailButton ?? true);
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshRoleInfoContent(int roleId)
	{
		bool uIActive = roleId != 0;
		GetItem(9).SetUIActive(uIActive);
	}

	private void RefreshNoneRoleTips()
	{
		bool uIActive = CurrentFilterRoleList.Count == 0;
		GetItem(17).SetUIActive(uIActive);
	}

	private void RefreshScrollViewItem()
	{
		bool uIActive = CurrentFilterRoleList.Count > 0;
		GetItem(20).SetUIActive(uIActive);
	}

	private void RefreshEmptySelectItem(int roleId)
	{
		bool uIActive = CurrentFilterRoleList.Count > 0 && roleId == 0;
		GetItem(21).SetUIActive(uIActive);
	}

	private void RefreshTabItem(int roleId)
	{
		bool uIActive = roleId != 0;
		GetItem(22).SetUIActive(uIActive);
	}

	private void RefreshRoleInfo(int roleId)
	{
		if (LevelSequencePlayer?.GetCurrentSequence() == "Switch")
		{
			LevelSequencePlayer.ReplaySequenceByKey("Switch");
		}
		else
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		RefreshRoleName(roleId);
		RefreshRoleSkillInfo(roleId);
		RefreshRoleTagLayout(roleId);
		RefreshRoleUnRecommendLayout(roleId);
	}

	private void RefreshRoleName(int roleId)
	{
		if (roleId != 0)
		{
			RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(roleId);
			if (roleSkinDataByRoleId != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(4), roleSkinDataByRoleId.GetName());
			}
		}
	}

	private void RefreshRoleSkillInfo(int roleId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		RoleInfo value = roleConfig.Value;
		IReadOnlyList<Skill> skillList = instance.GetSkillList(value.SkillId);
		if (skillList == null || skillList.Count == 0)
		{
			return;
		}
		IReadOnlyList<Skill> readOnlyList = null;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById != null)
		{
			RoleSkillData skillData = roleDataById.GetSkillData();
			if (skillData != null && skillData.HasAnySkillUpgrade())
			{
				readOnlyList = new List<Skill>(skillList);
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					Skill val = readOnlyList[i];
					int id = val.Id;
					int skillIdAfterUpgrade = skillData.GetSkillIdAfterUpgrade(id);
					if (skillIdAfterUpgrade > 0)
					{
						Nullable skillConfigById = RoleSkillConfig.Instance.GetSkillConfigById(skillIdAfterUpgrade);
						if (skillConfigById.HasValue)
						{
							((List<Skill>)readOnlyList)[i] = skillConfigById.Value;
						}
					}
				}
			}
		}
		if (readOnlyList == null)
		{
			readOnlyList = skillList;
		}
		List<TeamRoleSkillData> skillDataList = new List<TeamRoleSkillData>();
		foreach (int displaySkillType in DisplaySkillTypes)
		{
			foreach (Skill item in readOnlyList)
			{
				Skill current2 = item;
				if (current2.SkillType == displaySkillType)
				{
					TeamRoleSkillData teamRoleSkillData = new TeamRoleSkillData();
					teamRoleSkillData.SkillIcon = current2.Icon;
					teamRoleSkillData.SkillType = displaySkillType;
					teamRoleSkillData.SkillName = current2.SkillName;
					teamRoleSkillData.SkillTagList = current2.SkillTagList();
					if (teamRoleSkillData.SkillTagList != null)
					{
						teamRoleSkillData.SkillTagList = (int[])teamRoleSkillData.SkillTagList.Clone();
					}
					teamRoleSkillData.SkillDesc = current2.SkillDescribe;
					string[] array = current2.SkillDetailNum();
					if (array != null)
					{
						teamRoleSkillData.SkillDescNum = (string[])array.Clone();
					}
					teamRoleSkillData.MultiSkillDesc = current2.MultiSkillDescribe;
					string[] array2 = current2.MultiSkillDetailNum();
					if (array2 != null)
					{
						teamRoleSkillData.MultiSkillDescNum = (string[])array2.Clone();
					}
					teamRoleSkillData.SkillResume = current2.SkillResume;
					string[] array3 = current2.SkillResumeNum();
					if (array3 != null)
					{
						teamRoleSkillData.SkillResumeNum = (string[])array3.Clone();
					}
					skillDataList.Add(teamRoleSkillData);
					break;
				}
			}
		}
		if (skillDataList.Count <= 0)
		{
			return;
		}
		SkillDataList = skillDataList;
		if (SkillLayout != null)
		{
			SkillLayout.DeselectCurrentGridProxy();
			SkillLayout.RefreshByData(skillDataList, () =>
			{
				SkillLayout.SelectGridProxy(0);
				OnSkillItemStateChanged((EToggleState)1, skillDataList[0]);
			});
		}
	}

	private void RefreshRoleTagLayout(int roleId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0 || RoleTagLayout == null)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleConfig.Value);
			bool flag = roleTagByRoleInfo != null && roleTagByRoleInfo.Length != 0;
			((ULGUIBehaviour)GetMultiTemplateLayout(5)).RootUIComp.Get().SetUIActive(flag);
			if (flag && roleTagByRoleInfo != null)
			{
				RoleTagLayout.RefreshByData(roleTagByRoleInfo);
			}
		}
	}

	private void RefreshRoleUnRecommendLayout(int roleId)
	{
		if (roleId != 0 && Data != null)
		{
			GetItem(23).SetUIActive(Data.UnRecommendRole.Contains(roleId));
		}
	}

	private void CheckCurRoleIsDead(int roleId)
	{
		UUIText text = GetText(16);
		if (TowerModel.Instance.IsOpenFloorFormation())
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		MultiTeamRoleSelectData? data = Data;
		if (data != null && data.IsNeedRevive?.Invoke(roleId) == true)
		{
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(text, "EditBattleTeamNeedRevive");
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	private void RefreshSkillInfo(TeamRoleSkillData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(10), data.SkillName);
		UUIText text = GetText(12);
		if (text == null)
		{
			return;
		}
		if (SkillDescType == ERoleSkillDescType.MultiDesc)
		{
			if (RoleModel.Instance.IsShowMultiSkillDesc && !StringUtils.IsEmpty(data.MultiSkillDesc))
			{
				if (data.MultiSkillDescNum != null && data.MultiSkillDescNum.Length != 0)
				{
					LguiUtil.Instance.SetLocalTextNew(text, data.MultiSkillDesc, data.MultiSkillDescNum);
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(text, data.MultiSkillDesc);
				}
			}
			else if (data.SkillDescNum != null && data.SkillDescNum.Length != 0)
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.SkillDesc, data.SkillDescNum);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.SkillDesc);
			}
		}
		else if (RoleModel.Instance.IsShowSkillResume && !StringUtils.IsEmpty(data.SkillResume))
		{
			if (data.SkillResumeNum != null && data.SkillResumeNum.Length != 0)
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.SkillResume, data.SkillResumeNum);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.SkillResume);
			}
		}
		else if (data.SkillDescNum != null && data.SkillDescNum.Length != 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.SkillDesc, data.SkillDescNum);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text, data.SkillDesc);
		}
		if (StringUtils.IsEmpty(data.SkillTypeText))
		{
			string skillTypeNameLocalText = RoleSkillConfig.Instance.GetSkillTypeNameLocalText(data.SkillType);
			if (skillTypeNameLocalText != null && !string.IsNullOrEmpty(skillTypeNameLocalText))
			{
				GetText(11).SetText(skillTypeNameLocalText, true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(11), data.SkillTypeText);
		}
	}

	private void RefreshTagSwitchItem(int roleId)
	{
		if (roleId == 0 || !Data.NeedShowTag)
		{
			GetItem(27).SetUIActive(false);
			return;
		}
		if (!RoleModel.Instance.IsRoleHasBranch(roleId))
		{
			GetItem(27).SetUIActive(false);
			return;
		}
		GetItem(27).SetUIActive(true);
		int num = -1;
		num = ((!DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)CurrentSelectTagMap, roleId).HasValue) ? RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId) : DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)CurrentSelectTagMap, roleId).Value);
		SkillBranchSwitchItem?.SetActiveBranchIndex(RoleModel.Instance.GetRoleBranchIndexById(roleId, num));
		SkillBranchSwitchItem?.RefreshIcon((int index) =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(roleId, index);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
			if (skillBranchConfigById.HasValue)
			{
				SkillBranch value = skillBranchConfigById.Value;
				return value.Icon;
			}
			return "";
		});
	}

	private void SwitchSkillBranchHandler(int skillBranch)
	{
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(ClickSelectRoleId, skillBranch);
		CurrentSelectTagMap[ClickSelectRoleId] = roleBranchIdByIndex;
		RefreshRoleLayout();
		if (RoleModel.Instance.IsInGamePlayRoleEdit)
		{
			RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(ClickSelectRoleId, roleBranchIdByIndex);
		}
		else
		{
			RoleController.Instance.RequestRoleSkillBranchModify(ClickSelectRoleId, roleBranchIdByIndex);
		}
	}
}
