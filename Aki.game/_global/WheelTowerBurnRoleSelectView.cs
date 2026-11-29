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

public class WheelTowerBurnRoleSelectView(UiViewInfo info) : UiViewBase(info)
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

		public WheelTowerBurnRoleSelectView _003C_003E4__this;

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
			WheelTowerBurnRoleSelectView wheelTowerBurnRoleSelectView = _003C_003E4__this;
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
				wheelTowerBurnRoleSelectView._levelSequencePlayer = new LevelSequencePlayer(wheelTowerBurnRoleSelectView.RootItem);
				wheelTowerBurnRoleSelectView._data = wheelTowerBurnRoleSelectView.OpenParam as WheelTowerBurnRoleSelectData;
				if (wheelTowerBurnRoleSelectView._data != null)
				{
					List<int> list = new List<int>();
					List<RoleDataBase>.Enumerator enumerator = wheelTowerBurnRoleSelectView._data.GetSourceRoleList().GetEnumerator();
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
					wheelTowerBurnRoleSelectView._roleLayout = new GenericLayout<WheelTowerBurnRoleGrid, WheelTowerBurnRoleGridContentData>((UUILayoutBase)(object)wheelTowerBurnRoleSelectView.GetVerticalLayout(1), wheelTowerBurnRoleSelectView.InitRoleGrid);
					wheelTowerBurnRoleSelectView._skillBranchSwitchItem = new TeamRoleSelectSkillBranchItem();
					wheelTowerBurnRoleSelectView._skillBranchSwitchItem.SwitchBranchHandler = wheelTowerBurnRoleSelectView.SwitchSkillBranchHandler;
					list2.Add(wheelTowerBurnRoleSelectView._skillBranchSwitchItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBurnRoleSelectView.GetItem(28)).GetOwner()));
					wheelTowerBurnRoleSelectView._confirmBtn = new ButtonItem();
					wheelTowerBurnRoleSelectView._confirmBtn.SetFunction(wheelTowerBurnRoleSelectView.ConfirmClick);
					list2.Add(wheelTowerBurnRoleSelectView._confirmBtn.CreateThenShowByActorAsync(((UActorComponent)wheelTowerBurnRoleSelectView.GetItem(14)).GetOwner()));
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
				wheelTowerBurnRoleSelectView.CaptionItem = new PopupCaptionItem(wheelTowerBurnRoleSelectView.GetItem(0));
				wheelTowerBurnRoleSelectView.CaptionItem.SetCloseCallBack(wheelTowerBurnRoleSelectView.BackClick);
				bool flag = RoleDefine.RoleViewSourceHideHomeInInstance[wheelTowerBurnRoleSelectView._data.RoleViewSource];
				wheelTowerBurnRoleSelectView.CaptionItem.SetHomeBtnShowState(!flag || !GameModeController.Instance.IsInInstance());
				wheelTowerBurnRoleSelectView._roleTagLayout = new GenericLayout<RoleTagMediumIconItem, int>((UUILayoutBase)(object)wheelTowerBurnRoleSelectView.GetMultiTemplateLayout(5), () => new RoleTagMediumIconItem());
				wheelTowerBurnRoleSelectView._skillLayout = new GenericLayout<TeamRoleSkillItem, TeamRoleSkillData>((UUILayoutBase)(object)wheelTowerBurnRoleSelectView.GetHorizontalLayout(7), wheelTowerBurnRoleSelectView.InitSkillItem);
				UUIItem item = wheelTowerBurnRoleSelectView.GetItem(13);
				wheelTowerBurnRoleSelectView._filterSortEntrance = new FilterSortEntrance<RoleDataBase>(item, wheelTowerBurnRoleSelectView.UpdateRoleList);
				wheelTowerBurnRoleSelectView.RefreshSkillModeToggle();
				if (wheelTowerBurnRoleSelectView._data.NeedShowTag)
				{
					RoleModel.Instance.StartGamePlayRoleEdit(wheelTowerBurnRoleSelectView._data.WheelTowerBurnRoleTagData.GamePlayType);
				}
				for (int num2 = 0; num2 < wheelTowerBurnRoleSelectView._data.TeamLength; num2++)
				{
					wheelTowerBurnRoleSelectView._currentSelectRoleList.Add(0);
					if (wheelTowerBurnRoleSelectView._data.InitSelectRoleList.Count > num2)
					{
						wheelTowerBurnRoleSelectView._currentSelectRoleList[num2] = wheelTowerBurnRoleSelectView._data.InitSelectRoleList[num2];
						if (wheelTowerBurnRoleSelectView._data.NeedShowTag && wheelTowerBurnRoleSelectView._data.WheelTowerBurnRoleTagData.InitSelectedTagList[num2] != 0)
						{
							wheelTowerBurnRoleSelectView._currentSelectTagMap.Add(wheelTowerBurnRoleSelectView._data.InitSelectRoleList[num2], wheelTowerBurnRoleSelectView._data.WheelTowerBurnRoleTagData.InitSelectedTagList[num2]);
						}
					}
				}
				UiModel.Instance.NormalStack.Peek()?.AddChild(wheelTowerBurnRoleSelectView);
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

	private IReadOnlyList<int>? _displaySkillTypes;

	private readonly Dictionary<int, int> _currentSelectTagMap = new Dictionary<int, int>();

	protected int CurrentSelectRoleId;

	private int _clickSelectRoleId;

	private readonly List<int> _currentSelectRoleList = new List<int>();

	private WheelTowerBurnRoleSelectData? _data;

	protected PopupCaptionItem? CaptionItem;

	private GenericLayout<RoleTagMediumIconItem, int>? _roleTagLayout;

	private GenericLayout<TeamRoleSkillItem, TeamRoleSkillData>? _skillLayout;

	private GenericLayout<WheelTowerBurnRoleGrid, WheelTowerBurnRoleGridContentData>? _roleLayout;

	private FilterSortEntrance<RoleDataBase>? _filterSortEntrance;

	private TeamRoleSelectSkillBranchItem? _skillBranchSwitchItem;

	private List<TeamRoleSkillData>? _skillDataList;

	private ERoleSkillDescType _skillDescType;

	private LevelSequencePlayer? _levelSequencePlayer;

	private List<RoleDataBase> _currentFilterRoleList = new List<RoleDataBase>();

	private bool _needGridAnimation;

	private ButtonItem? _confirmBtn;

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
		_displaySkillTypes = ConfigCommonParamById.GetIntArrayConfig("DisplaySkillTypes");
		if (_data?.Tips != null && !string.IsNullOrEmpty(_data.Tips))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(25), _data.Tips);
		}
		if (_data?.ConfirmBtnText != null && !string.IsNullOrEmpty(_data.ConfirmBtnText))
		{
			_confirmBtn.SetLocalTextNew(_data.ConfirmBtnText);
		}
	}

	private WheelTowerBurnRoleGrid InitRoleGrid()
	{
		return new WheelTowerBurnRoleGrid();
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
		if (_skillDescType == ERoleSkillDescType.MultiDesc)
		{
			RoleModel.Instance.IsShowMultiSkillDesc = (int)toggleState == 1;
		}
		else
		{
			RoleModel.Instance.IsShowSkillResume = (int)toggleState == 1;
		}
		if (_skillLayout != null && _skillDataList != null)
		{
			int selectedGridIndex = _skillLayout.GetSelectedGridIndex();
			if (selectedGridIndex >= 0 && selectedGridIndex < _skillDataList.Count)
			{
				RefreshSkillInfo(_skillDataList[selectedGridIndex]);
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
		_skillDescType = RoleModel.Instance.GetRoleSkillDescType();
		UUIExtendToggle extendToggle = GetExtendToggle(18);
		if (extendToggle != null)
		{
			if (_skillDescType == ERoleSkillDescType.MultiDesc)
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
		Func<int[], bool> func = _data?.CanConfirmFunc;
		if (func != null && !func(_currentSelectRoleList.ToArray()))
		{
			return;
		}
		List<int> list = new List<int>();
		int[] array = _currentSelectRoleList.ToArray();
		foreach (int num in array)
		{
			int? valueOrNull = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)_currentSelectTagMap, num);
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
		_data?.ConfirmCallBack?.Invoke(_currentSelectRoleList.ToArray(), list.ToArray());
		CloseMe();
	}

	protected void BackClick()
	{
		_data?.BackCallBack?.Invoke();
		CloseMe();
	}

	private void OnSkillItemStateChanged(EToggleState state, TeamRoleSkillData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && _skillDataList != null && _skillLayout != null)
		{
			int gridIndex = _skillDataList.IndexOf(data);
			_skillLayout.SelectGridProxy(gridIndex);
			RefreshSkillInfo(data);
		}
	}

	private void OnDetailClick()
	{
		int clickSelectRoleId = _clickSelectRoleId;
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
			Source = _data.RoleViewSource,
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
			RefreshTagSwitchItem(_clickSelectRoleId);
			RefreshRoleLayout();
		}
	}

	private void OnRoleChangeEnd()
	{
		CloseMe();
	}

	private void OnRoleSwitchTagChange(int roleId)
	{
		if (DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)_currentSelectTagMap, roleId).HasValue)
		{
			_currentSelectTagMap.Add(roleId, RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId));
		}
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType type)
	{
		if (_data == null)
		{
			return;
		}
		List<WheelTowerBurnRoleGroupData> wheelTowerBurnRoleGroupDataList = _data.GetWheelTowerBurnRoleGroupDataList();
		_currentFilterRoleList = list;
		foreach (WheelTowerBurnRoleGroupData item in wheelTowerBurnRoleGroupDataList)
		{
			item.SetSortedRoleList(_currentFilterRoleList);
		}
		RefreshNoneRoleTips();
		RefreshScrollViewItem();
		RefreshCurrentRoleInfo();
		RefreshRoleLayout();
	}

	private void RefreshRoleLayout()
	{
		if (_data == null || _roleLayout == null)
		{
			return;
		}
		List<WheelTowerBurnRoleGroupData> wheelTowerBurnRoleGroupDataList = _data.GetWheelTowerBurnRoleGroupDataList();
		List<WheelTowerBurnRoleGridContentData> list = new List<WheelTowerBurnRoleGridContentData>();
		foreach (WheelTowerBurnRoleGroupData item in wheelTowerBurnRoleGroupDataList)
		{
			if (item.GetShowWheelTowerBurnRoleGridDataList().Count != 0)
			{
				WheelTowerBurnRoleGridContentData wheelTowerBurnRoleGridContentData = new WheelTowerBurnRoleGridContentData();
				wheelTowerBurnRoleGridContentData.Data = item;
				wheelTowerBurnRoleGridContentData.CurrentSelectedRoleList = _currentSelectRoleList.ToArray();
				wheelTowerBurnRoleGridContentData.CurrentSelectTagMap = _currentSelectTagMap;
				wheelTowerBurnRoleGridContentData.OnToggleCallBack = OnRoleGridToggle;
				wheelTowerBurnRoleGridContentData.CanExecuteChangeCallBack = CanExecuteChangeCallBack;
				wheelTowerBurnRoleGridContentData.ShowGridAnimation = _needGridAnimation;
				list.Add(wheelTowerBurnRoleGridContentData);
			}
		}
		_roleLayout.RefreshByData(list);
		_needGridAnimation = false;
	}

	private void OnRoleGridToggle(MediumItemGridExtendCallback data)
	{
		if (!(data.Data is WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData) || wheelTowerBurnRoleGridData.GetRole() == null)
		{
			return;
		}
		int dataId = wheelTowerBurnRoleGridData.GetRole().GetDataId();
		int num = _currentSelectRoleList.IndexOf(dataId);
		_clickSelectRoleId = dataId;
		if (_currentSelectRoleList.Contains(dataId))
		{
			_currentSelectRoleList[num] = 0;
			if (num > 0)
			{
				CurrentSelectRoleId = _currentSelectRoleList[num - 1];
			}
			else
			{
				CurrentSelectRoleId = 0;
			}
		}
		else
		{
			for (int i = 0; i < _currentSelectRoleList.Count; i++)
			{
				if (_currentSelectRoleList[i] == 0)
				{
					_currentSelectRoleList[i] = dataId;
					break;
				}
			}
			CurrentSelectRoleId = dataId;
		}
		RefreshCurrentRoleInfo();
		RefreshRoleLayout();
	}

	private bool CanExecuteChangeCallBack(object data, bool isForceSelected, EToggleState state)
	{
		if (_data == null)
		{
			return false;
		}
		if (!(data is WheelTowerBurnRoleGridData wheelTowerBurnRoleGridData) || wheelTowerBurnRoleGridData.GetRole() == null)
		{
			return false;
		}
		int dataId = wheelTowerBurnRoleGridData.GetRole().GetDataId();
		Func<int, int[], bool> ifCanSelectCheck = _data.IfCanSelectCheck;
		if (ifCanSelectCheck != null && !ifCanSelectCheck(dataId, _currentSelectRoleList.ToArray()))
		{
			return false;
		}
		if (_currentSelectRoleList.Contains(dataId))
		{
			return true;
		}
		if (NoLinq.Count<int>((IEnumerable<int>)_currentSelectRoleList, (Func<int, bool>)((int value) => value != 0)) >= _data.TeamLength)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushMaxLength");
			return false;
		}
		return true;
	}

	protected override void OnBeforeShow()
	{
		if (_data != null && _filterSortEntrance != null)
		{
			_needGridAnimation = true;
			_filterSortEntrance.UpdateData(_data.UseWay.Value, _data.GetSourceRoleList());
		}
	}

	private void RefreshCurrentRoleInfo()
	{
		int roleId = 0;
		if (_currentFilterRoleList.Count != 0)
		{
			roleId = _clickSelectRoleId;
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = roleId != 0;
		((ULGUIBehaviour)GetButton(15)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void RefreshRoleInfoContent(int roleId)
	{
		bool uIActive = roleId != 0;
		GetItem(9).SetUIActive(uIActive);
	}

	private void RefreshNoneRoleTips()
	{
		bool uIActive = _currentFilterRoleList.Count == 0;
		GetItem(17).SetUIActive(uIActive);
	}

	private void RefreshScrollViewItem()
	{
		bool uIActive = _currentFilterRoleList.Count > 0;
		GetItem(20).SetUIActive(uIActive);
	}

	private void RefreshEmptySelectItem(int roleId)
	{
		bool uIActive = _currentFilterRoleList.Count > 0 && roleId == 0;
		GetItem(21).SetUIActive(uIActive);
	}

	private void RefreshTabItem(int roleId)
	{
		bool uIActive = roleId != 0;
		GetItem(22).SetUIActive(uIActive);
	}

	private void RefreshRoleInfo(int roleId)
	{
		if (_levelSequencePlayer?.GetCurrentSequence() == "Switch")
		{
			_levelSequencePlayer.ReplaySequenceByKey("Switch");
		}
		else
		{
			_levelSequencePlayer?.PlayLevelSequenceByName("Switch");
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
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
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
			if (skillData.HasAnySkillUpgrade())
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
		if (_displaySkillTypes != null)
		{
			foreach (int displaySkillType in _displaySkillTypes)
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
							teamRoleSkillData.SkillTagList = NoLinq.ToArray<int>((IEnumerable<int>)teamRoleSkillData.SkillTagList);
						}
						teamRoleSkillData.SkillDesc = current2.SkillDescribe;
						string[] array = current2.SkillDetailNum();
						teamRoleSkillData.SkillDescNum = NoLinq.ToArray<string>((IEnumerable<string>)array);
						teamRoleSkillData.MultiSkillDesc = current2.MultiSkillDescribe;
						string[] array2 = current2.MultiSkillDetailNum();
						teamRoleSkillData.MultiSkillDescNum = NoLinq.ToArray<string>((IEnumerable<string>)array2);
						teamRoleSkillData.SkillResume = current2.SkillResume;
						string[] array3 = current2.SkillResumeNum();
						teamRoleSkillData.SkillResumeNum = NoLinq.ToArray<string>((IEnumerable<string>)array3);
						skillDataList.Add(teamRoleSkillData);
						break;
					}
				}
			}
		}
		if (skillDataList.Count <= 0)
		{
			return;
		}
		_skillDataList = skillDataList;
		if (_skillLayout != null)
		{
			_skillLayout.DeselectCurrentGridProxy();
			_skillLayout.RefreshByData(skillDataList, () =>
			{
				_skillLayout.SelectGridProxy(0);
				OnSkillItemStateChanged((EToggleState)1, skillDataList[0]);
			});
		}
	}

	private void RefreshRoleTagLayout(int roleId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0 || _roleTagLayout == null)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleConfig.Value);
			bool flag = roleTagByRoleInfo.Length != 0;
			((ULGUIBehaviour)GetMultiTemplateLayout(5)).RootUIComp.Get().SetUIActive(flag);
			if (flag)
			{
				_roleTagLayout.RefreshByData(NoLinq.ToList<int>((IEnumerable<int>)roleTagByRoleInfo));
			}
		}
	}

	private void RefreshRoleUnRecommendLayout(int roleId)
	{
		if (roleId != 0 && _data != null)
		{
			GetItem(23).SetUIActive(_data.UnRecommendRole.Contains(roleId));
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
		WheelTowerBurnRoleSelectData? data = _data;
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
		if (_skillDescType == ERoleSkillDescType.MultiDesc)
		{
			if (RoleModel.Instance.IsShowMultiSkillDesc && !StringUtils.IsEmpty(data.MultiSkillDesc))
			{
				if (data.MultiSkillDescNum.Length != 0)
				{
					LguiUtil.Instance.SetLocalTextNew(text, data.MultiSkillDesc, data.MultiSkillDescNum);
				}
				else
				{
					LguiUtil.Instance.SetLocalTextNew(text, data.MultiSkillDesc);
				}
			}
			else if (data.SkillDescNum.Length != 0)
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
			if (data.SkillResumeNum.Length != 0)
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.SkillResume, data.SkillResumeNum);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(text, data.SkillResume);
			}
		}
		else if (data.SkillDescNum.Length != 0)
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
		if (roleId == 0 || !_data.NeedShowTag)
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
		int skillBranchId = ((!DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)_currentSelectTagMap, roleId).HasValue) ? RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId) : DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)_currentSelectTagMap, roleId).Value);
		_skillBranchSwitchItem?.SetActiveBranchIndex(RoleModel.Instance.GetRoleBranchIndexById(roleId, skillBranchId));
		_skillBranchSwitchItem?.RefreshIcon((int index) =>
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
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(_clickSelectRoleId, skillBranch);
		_currentSelectTagMap[_clickSelectRoleId] = roleBranchIdByIndex;
		RefreshRoleLayout();
		if (RoleModel.Instance.IsInGamePlayRoleEdit)
		{
			RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(_clickSelectRoleId, roleBranchIdByIndex);
		}
		else
		{
			RoleController.Instance.RequestRoleSkillBranchModify(_clickSelectRoleId, roleBranchIdByIndex);
		}
	}
}
