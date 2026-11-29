using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TeamRoleSelectView : UiViewBase
{
	private enum EComponentType
	{
		ConfirmButtonInteractionGroup,
		RoleScroll,
		ConfirmText,
		ConfirmButton,
		CloseButton,
		FilterSortEntrance,
		TipsText,
		RoleItem,
		NoneRoleTips,
		DetailButton,
		RoleInfoContent,
		RoleNameText,
		SkillTypeNameText,
		SkillContent,
		SkillItem,
		SkillNameText,
		RoleTagContent,
		SkillTagItem,
		SkillInfoText,
		TeamGroup,
		TeamRoleOne,
		TeamRoleTwo,
		SkillModeToggle,
		SkillModeItem,
		TopItem,
		SkillModeText,
		HonamiStoryEffectNode,
		NormalPanelNode,
		HonamiStoryPanelNode,
		LockPanel,
		TrialRoleItem,
		SkillBranchRootItem,
		SkillBranchSwitchItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitHonamiStoryInfoAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamRoleSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<AActor?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamRoleSelectView teamRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter<AActor> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0105;
					}
					teamRoleSelectView.HonamiStoryPanel = new HonamiStoryRoleInfoPanel();
					UniTask val2 = teamRoleSelectView.HonamiStoryPanel.CreateThenShowByResourceIdAsync("PnlHonamiStorySVInfo", teamRoleSelectView.GetItem(28));
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitHonamiStoryInfoAsync_003Ed__24>(ref val3, ref this);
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
				val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_HonamiStoryBg1", teamRoleSelectView.GetItem(26), null, (EResourceLoadPriority)100).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CInitHonamiStoryInfoAsync_003Ed__24>(ref val, ref this);
					return;
				}
				goto IL_0105;
				IL_0105:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitTrialRoleExtension_003Ed__57 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamRoleSelectView _003C_003E4__this;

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
			TeamRoleSelectView teamRoleSelectView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					teamRoleSelectView.TrialLabelItem = new RoleTrialLabelItem();
					UniTask val = teamRoleSelectView.TrialLabelItem.CreateThenShowByActorAsync(((UActorComponent)teamRoleSelectView.GetItem(30)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitTrialRoleExtension_003Ed__57>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TeamRoleSelectView _003C_003E4__this;

		private bool _003CisForHonami_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TeamRoleSelectView teamRoleSelectView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				List<UniTask> list2;
				UUIItem item;
				switch (num)
				{
				default:
					teamRoleSelectView.Data = teamRoleSelectView.OpenParam as TeamRoleSelectViewData;
					if (teamRoleSelectView.Data?.RoleList != null)
					{
						List<int> list = new List<int>();
						List<RoleDataBase>.Enumerator enumerator = teamRoleSelectView.Data.RoleList.GetEnumerator();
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
						if (list.Count > 0)
						{
							val2 = RoleController.Instance.RobotRolePropRequest(list.ToArray());
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
								return;
							}
							goto IL_0117;
						}
						goto IL_011e;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0117;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0195;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0216;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0195:
					val.GetResult();
					goto IL_019c;
					IL_0117:
					val.GetResult();
					goto IL_011e;
					IL_0216:
					val.GetResult();
					teamRoleSelectView.GetItem(26).SetUIActive(_003CisForHonami_003E5__2);
					teamRoleSelectView.GetItem(27).SetUIActive(!_003CisForHonami_003E5__2);
					teamRoleSelectView.GetItem(28).SetUIActive(_003CisForHonami_003E5__2);
					list2 = new List<UniTask> { teamRoleSelectView.InitTrialRoleExtension() };
					teamRoleSelectView.SkillBranchSwitchItem = new TeamRoleSelectSkillBranchItem();
					teamRoleSelectView.SkillBranchSwitchItem.SwitchBranchHandler = teamRoleSelectView.SwitchSkillBranchHandler;
					item = teamRoleSelectView.GetItem(32);
					list2.Add(teamRoleSelectView.SkillBranchSwitchItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					break;
					IL_011e:
					_003CisForHonami_003E5__2 = teamRoleSelectView.Data.ForFunction == ETeamRoleUseFunction.HonamiStory;
					if (_003CisForHonami_003E5__2)
					{
						val2 = teamRoleSelectView.InitHonamiStoryInfoAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_0195;
					}
					goto IL_019c;
					IL_019c:
					teamRoleSelectView.PanelLock = new FunctionalPanelConditionLock();
					val2 = teamRoleSelectView.PanelLock.CreateThenShowByActorAsync(((UActorComponent)teamRoleSelectView.GetItem(29)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_0216;
				}
				val.GetResult();
				teamRoleSelectView.SkillBranchSwitchItem?.SetUiActive(visibility: false);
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

	private FilterSortEntrance<RoleDataBase>? FilterSortEntrance;

	protected RoleDataBase? CurSelectRole;

	private LoopScrollView<TeamRoleGridBase, RoleDataBase>? RoleScrollView;

	private List<RoleDataBase>? RoleList;

	private GenericLayout<TeamRoleSkillItem, TeamRoleSkillData>? SkillLayout;

	private List<TeamRoleSkillData>? SkillDataList;

	private GenericLayout<RoleTagMediumIconItem, int>? RoleTagLayout;

	private TeamPlayerSelectionComponent? TeamRoleOne;

	private TeamPlayerSelectionComponent? TeamRoleTwo;

	private LevelSequencePlayer? LevelSequencePlayer;

	private ERoleSkillDescType SkillDescType;

	public bool IsNeedRefreshTeamList;

	private HonamiStoryRoleInfoPanel? HonamiStoryPanel;

	private FunctionalPanelConditionLock? PanelLock;

	private RoleTrialLabelItem? TrialLabelItem;

	private TeamRoleSelectSkillBranchItem? SkillBranchSwitchItem;

	public TeamRoleSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIInteractionGroup)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(1, typeof(UUILoopScrollViewComponent)),
			(2, typeof(UUIText)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIHorizontalLayout)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIMultiTemplateLayout)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIText)),
			(22, typeof(UUIExtendToggle)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIText)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIItem)),
			(31, typeof(UUIItem)),
			(32, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(ConfirmClick)),
			(4, new Action(BackClick)),
			(9, new Action(OnDetailClick)),
			(22, new Action<EToggleState>(OnSkillModeToggleClick))
		};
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

	protected override void OnStart()
	{
		if (Data == null)
		{
			return;
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(7)).GetOwner();
		RoleScrollView = new LoopScrollView<TeamRoleGridBase, RoleDataBase>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
		UUIItem item = GetItem(20);
		TeamRoleOne = new TeamPlayerSelectionComponent(item);
		UUIItem item2 = GetItem(21);
		TeamRoleTwo = new TeamPlayerSelectionComponent(item2);
		RefreshSkillModeToggle();
		SkillLayout = new GenericLayout<TeamRoleSkillItem, TeamRoleSkillData>((UUILayoutBase)(object)GetHorizontalLayout(13), InitSkillItem);
		RoleTagLayout = new GenericLayout<RoleTagMediumIconItem, int>((UUILayoutBase)(object)GetMultiTemplateLayout(16), () => new RoleTagMediumIconItem());
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		RoleList = Data.RoleList;
		int? num = Data.CurrentRoleId;
		int[] formationRoleList = Data.FormationRoleList;
		RoleSelectModel.Instance.ClearData();
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		if (formationRoleList != null && RoleList != null)
		{
			for (int num2 = 1; num2 <= 3 && num2 <= formationRoleList.Length; num2++)
			{
				int num3 = formationRoleList[num2 - 1];
				foreach (RoleDataBase role in RoleList)
				{
					if (role.GetDataId() == num3)
					{
						roleIndexMap[num2] = role;
						break;
					}
				}
			}
		}
		UUIItem item3 = GetItem(5);
		FilterSortEntrance = new FilterSortEntrance<RoleDataBase>(item3, UpdateRoleList);
		if (RoleList != null)
		{
			foreach (RoleDataBase role2 in RoleList)
			{
				if (role2.GetDataId() == num)
				{
					CurSelectRole = role2;
					break;
				}
			}
		}
		RefreshTeamItem(Data.BattleRoleSlotDataList);
		if (RoleList != null)
		{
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
		}
		if (Data.UseWay.HasValue && RoleList != null)
		{
			FilterSortEntrance?.UpdateData(Data.UseWay.Value, RoleList);
		}
	}

	protected override void OnBeforeShow()
	{
		if (IsNeedRefreshTeamList)
		{
			RefreshRoleListAfterChangeRole();
			IsNeedRefreshTeamList = false;
		}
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
		UUIExtendToggle extendToggle = GetExtendToggle(22);
		if (extendToggle != null)
		{
			if (SkillDescType == ERoleSkillDescType.MultiDesc)
			{
				EToggleState val = (EToggleState)(RoleModel.Instance.IsShowMultiSkillDesc ? 1 : 0);
				extendToggle.SetToggleState(val, false, false, false);
				LguiUtil.Instance.SetLocalTextNew(GetText(25), "MultiplayerSkillDescription_text");
			}
			else
			{
				EToggleState val2 = (EToggleState)(RoleModel.Instance.IsShowSkillResume ? 1 : 0);
				extendToggle.SetToggleState(val2, false, false, false);
				LguiUtil.Instance.SetLocalTextNew(GetText(25), "SkillBriefDescription_text");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitHonamiStoryInfoAsync_003Ed__24))]
	private UniTask InitHonamiStoryInfoAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitHonamiStoryInfoAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitHonamiStoryInfoAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		Data?.OnHideFinishCallBack?.Invoke();
		FilterSortEntrance?.Destroy();
		Data = null;
		CurSelectRole = null;
		FilterSortEntrance?.Destroy();
		FilterSortEntrance = null;
		RoleScrollView?.ClearGridProxies();
		RoleScrollView = null;
		RoleList?.Clear();
		RoleList = null;
		TeamRoleOne?.Destroy();
		TeamRoleOne = null;
		TeamRoleTwo?.Destroy();
		TeamRoleTwo = null;
		SkillLayout?.ClearChildren();
		SkillLayout = null;
		SkillDataList?.Clear();
		SkillDataList = null;
		RoleTagLayout?.ClearChildren();
		RoleTagLayout = null;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshBattleRoleSlot, (Delegate)new Action<ERefreshRoleSlotReason>(OnRefreshBattleRoleSlotData));
		EventSystem.Instance.Add<IReadOnlyDictionary<int, int>, IReadOnlyDictionary<int, int>>(EEventName.RoleRefreshAttribute, OnRoleRefreshAttribute);
		EventSystem.Instance.Add<Entity>(EEventName.OnRevive, OnRevive);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, OnRoleSkillBranchChanged);
		EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, OnRoleSkillBranchChanged);
		float valueOrDefault = ConfigCommonParamById.GetFloatConfig("TermExplanationViewOffsetOnTeamView").GetValueOrDefault();
		TermExplanationController.Instance.RegisterTextHyperlink(GetText(18), ETermExplanationViewType.Side, ETermExplanationReportType.Team, ETermExplanationViewAttachDirection.Left, null, null, (valueOrDefault, 0f));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshBattleRoleSlot, (Delegate)new Action<ERefreshRoleSlotReason>(OnRefreshBattleRoleSlotData));
		EventSystem.Instance.Remove(EEventName.RoleRefreshAttribute, (Delegate)new Action<IReadOnlyDictionary<int, int>, IReadOnlyDictionary<int, int>>(OnRoleRefreshAttribute));
		EventSystem.Instance.Remove(EEventName.OnRevive, (Delegate)new Action<Entity>(OnRevive));
		EventSystem.Instance.Remove(EEventName.OnRoleSkillBranchChanged, (Delegate)new Action<int>(OnRoleSkillBranchChanged));
		EventSystem.Instance.Remove(EEventName.OnRoleSkillBranchInGamePlayChanged, (Delegate)new Action<int>(OnRoleSkillBranchChanged));
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(18));
	}

	private void UpdateRoleList(List<RoleDataBase> list, bool isOutSideChange, EFilterSortType type)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		RoleList = list;
		bool flag = RoleList.Count > 0;
		GetItem(8).SetUIActive(!flag);
		((ULGUIBehaviour)GetLoopScrollViewComponent(1)).RootUIComp.Get().SetUIActive(flag);
		GetItem(24).SetUIActive(flag);
		GetItem(10).SetUIActive(flag);
		if (!flag || RoleScrollView == null)
		{
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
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
			foreach (RoleDataBase role in RoleList)
			{
				RoleDataBase roleDataBase = (CurSelectRole = role);
				Func<int, bool>? canJoinTeam = Data.CanJoinTeam;
				if (canJoinTeam != null && canJoinTeam(roleDataBase.GetDataId()))
				{
					break;
				}
			}
			SelectCurrentRole();
			return;
		}
		if (type == EFilterSortType.Sort && !isOutSideChange)
		{
			CurSelectRole = RoleList[0];
			SelectCurrentRole();
			return;
		}
		bool flag2 = false;
		foreach (RoleDataBase role2 in RoleList)
		{
			if (role2.GetDataId() == CurSelectRole?.GetDataId())
			{
				flag2 = true;
				break;
			}
		}
		if (!flag2)
		{
			CurSelectRole = RoleList[0];
		}
		SelectCurrentRole();
	}

	private void SelectCurrentRole()
	{
		if (CurSelectRole != null && RoleList != null && RoleScrollView != null)
		{
			CheckCurRoleIsDead();
			int gridIndex = RoleList.IndexOf(CurSelectRole);
			RoleScrollView.SelectGridProxy(gridIndex);
			int dataId = CurSelectRole.GetDataId();
			RoleSelectModel.Instance.SelectedRoleSet.Add(dataId);
			RefreshConfirmText(dataId);
			RefreshConfirmButtonEnable(dataId);
			RefreshRoleInfo(dataId);
		}
	}

	private TeamRoleGridBase OnGridProxyCreate()
	{
		TeamRoleGridBase teamRoleGridBase = null;
		teamRoleGridBase = ((Data?.OverrideGridProxyCreate == null) ? new TeamRoleGrid() : Data.OverrideGridProxyCreate());
		teamRoleGridBase.IsHighlightIndex = IsHighlightIndex;
		teamRoleGridBase.IsShowGray = IsShowGray;
		teamRoleGridBase.BindOnExtendToggleStateChanged(ToggleFunction);
		teamRoleGridBase.BindOnCanExecuteChange(CanExecuteChangeFunction);
		return teamRoleGridBase;
	}

	protected bool IsHighlightIndex(int position)
	{
		return position == (Data?.Position ?? (-1));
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

	protected void ToggleFunction(MediumItemGridExtendCallback @params)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)@params.State != 1)
		{
			return;
		}
		int? num = CurSelectRole?.GetDataId();
		if (num.HasValue)
		{
			RoleSelectModel.Instance.SelectedRoleSet.Remove(num.Value);
		}
		if (@params.Data is RoleDataBase roleDataBase)
		{
			CurSelectRole = roleDataBase;
			CheckCurRoleIsDead();
			if (RoleList != null && RoleScrollView != null)
			{
				int gridIndex = RoleList.IndexOf(roleDataBase);
				RoleScrollView.SelectGridProxy(gridIndex);
				int dataId = CurSelectRole.GetDataId();
				RoleSelectModel.Instance.SelectedRoleSet.Add(dataId);
				RefreshConfirmText(dataId);
				RefreshConfirmButtonEnable(dataId);
				RefreshRoleInfo(dataId);
				Data?.OnRoleSelect?.Invoke(dataId);
			}
		}
	}

	protected bool CanExecuteChangeFunction(object data, bool isForceSelected, EToggleState state)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Invalid comparison between Unknown and I4
		TeamRoleSelectViewData? data2 = Data;
		if (data2 == null || !data2.CanUseSpecialTrialRole)
		{
			if (!(data is RoleDataBase roleDataBase))
			{
				return false;
			}
			int dataId = roleDataBase.GetDataId();
			if (RoleUtils.IsSpecialTrialRole(dataId))
			{
				int[] array = Data?.FormationRoleList;
				if (array == null || Array.IndexOf(array, dataId) < 0)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("PrefabTextItem_1024721374_Text");
					return false;
				}
			}
		}
		if ((int)state == 1 && data is RoleDataBase roleDataBase2)
		{
			return CurSelectRole != roleDataBase2;
		}
		return true;
	}

	public void RefreshTeamItem(List<BattleRoleSlotData>? dataList)
	{
		if (TeamRoleOne == null || TeamRoleTwo == null)
		{
			return;
		}
		if (dataList == null)
		{
			TeamRoleOne.SetActive(visibility: false);
			TeamRoleTwo.SetActive(visibility: false);
			return;
		}
		TeamRoleOne.SetActive(visibility: true);
		TeamRoleTwo.SetActive(visibility: true);
		TeamRoleOne.IsSet = false;
		TeamRoleTwo.IsSet = false;
		for (int i = 1; i <= 4; i++)
		{
			if (i > dataList.Count)
			{
				continue;
			}
			BattleRoleSlotData battleRoleSlotData = dataList[i - 1];
			if (battleRoleSlotData == null || !battleRoleSlotData.HasRole)
			{
				continue;
			}
			BattleRoleData? roleData = battleRoleSlotData.RoleData;
			if (roleData == null || !roleData.IsSelf)
			{
				if (!TeamRoleOne.IsSet)
				{
					TeamRoleOne.SetRoleId(battleRoleSlotData.RoleData.ConfigId);
					TeamRoleOne.SetTeamNumber(battleRoleSlotData.RoleData.OnlineIndex.GetValueOrDefault());
					TeamRoleOne.RefreshItem();
				}
				else if (!TeamRoleTwo.IsSet)
				{
					TeamRoleTwo.SetRoleId(battleRoleSlotData.RoleData.ConfigId);
					TeamRoleTwo.SetTeamNumber(battleRoleSlotData.RoleData.OnlineIndex.GetValueOrDefault());
					TeamRoleTwo.RefreshItem();
				}
			}
		}
		TeamRoleOne.SetActive(TeamRoleOne.IsSet);
		TeamRoleTwo.SetActive(TeamRoleTwo.IsSet);
	}

	private void RefreshConfirmText(int roleId)
	{
		string text = Data?.GetConfirmButtonTextCallBack?.Invoke(roleId);
		if (text != null && !string.IsNullOrEmpty(text))
		{
			string textContentIdById = TextConfig.Instance.GetTextContentIdById(text);
			if (textContentIdById != null)
			{
				GetText(2).ShowTextNew(textContentIdById);
			}
		}
	}

	private void RefreshConfirmButtonVisible()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		TeamRoleSelectViewData? data = Data;
		if (data != null && data.ForFunction == ETeamRoleUseFunction.HonamiStory)
		{
			bool flag = HonamiStoryUtil.CheckInHonamiStoryDungeon();
			bool flag2 = FunctionModel.Instance.IsOpen(10111);
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(!flag & flag2);
		}
		else
		{
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void RefreshDetailButtonVisible()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		TeamRoleSelectViewData? data = Data;
		if (data != null && data.ForFunction == ETeamRoleUseFunction.HonamiStory)
		{
			flag = true;
		}
		if (flag)
		{
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		int? num = CurSelectRole?.GetDataId();
		Func<int, bool> func = Data?.GetDetailButtonVisible;
		if (func != null)
		{
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(func(num.Value));
		}
		else
		{
			((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(true);
		}
	}

	private void RefreshLockPanel()
	{
		if (CurSelectRole != null && PanelLock != null)
		{
			bool valueOrDefault = Data?.ShowLockPanel?.Invoke(CurSelectRole.GetDataId()) == true;
			PanelLock.SetActive(valueOrDefault);
			if (valueOrDefault)
			{
				string textId = Data?.GetLockTextCallBack?.Invoke(CurSelectRole.GetDataId()) ?? "";
				PanelLock.SetTextByTextId(textId);
			}
		}
	}

	private void RefreshSkillBranch()
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (CurSelectRole == null)
		{
			return;
		}
		int dataId = CurSelectRole.GetDataId();
		if (!RoleModel.Instance.IsRoleHasBranch(dataId))
		{
			SkillBranchSwitchItem?.SetUiActive(visibility: false);
			GetItem(31).SetUIActive(false);
			return;
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.BattleTeam2DView) || UiManager.Instance.IsViewHide(EUiViewName.BattleTeam2DView))
		{
			Nullable dungeonConfig = BattleTeamModel.Instance.Context.GetDungeonConfig();
			int? num;
			if (!dungeonConfig.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = dungeonConfig.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
			int? num2 = num;
			if (num2.HasValue && RoleModel.Instance.IsInHideSkillBranchInstSubTypeList(num2.Value))
			{
				SkillBranchSwitchItem?.SetUiActive(visibility: false);
				GetItem(31).SetUIActive(false);
				return;
			}
		}
		SkillBranchSwitchItem?.SetUiActive(visibility: true);
		GetItem(31).SetUIActive(true);
		SkillBranchSwitchItem?.SetActiveBranchIndex(RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(dataId));
		SkillBranchSwitchItem?.RefreshIcon((int index) =>
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			int dataId2 = CurSelectRole.GetDataId();
			int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(dataId2, index);
			Nullable skillBranchConfigById = RoleConfig.Instance.GetSkillBranchConfigById(roleBranchIdByIndex);
			if (skillBranchConfigById.HasValue)
			{
				SkillBranch value = skillBranchConfigById.Value;
				return value.Icon;
			}
			return string.Empty;
		});
	}

	private void SwitchSkillBranchHandler(int skillBranch)
	{
		int roleBranchIdByIndex = RoleModel.Instance.GetRoleBranchIdByIndex(CurSelectRole.GetDataId(), skillBranch);
		if (RoleModel.Instance.IsInGamePlayRoleEdit)
		{
			RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(CurSelectRole.GetDataId(), roleBranchIdByIndex);
		}
		else
		{
			RoleController.Instance.RequestRoleSkillBranchModify(CurSelectRole.GetDataId(), roleBranchIdByIndex);
		}
	}

	private void OnRoleSkillBranchChanged(int roleId)
	{
		int num = RoleList.FindIndex((RoleDataBase role) => role.GetDataId() == roleId);
		if (num >= 0)
		{
			RoleScrollView.RefreshGridProxy(num);
		}
	}

	private void RefreshConfirmButtonEnable(int roleId)
	{
		if (Data?.GetConfirmButtonEnableCallBack != null)
		{
			bool interactable = Data.GetConfirmButtonEnableCallBack(roleId);
			UUIInteractionGroup? interactionGroup = GetInteractionGroup(0);
			if (interactionGroup != null)
			{
				interactionGroup.SetInteractable(interactable);
			}
		}
	}

	private void RefreshRoleInfo(int roleId)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		if (LevelSequencePlayer?.GetCurrentSequence() == "Switch")
		{
			LevelSequencePlayer.ReplaySequenceByKey("Switch");
		}
		else
		{
			LevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(roleId);
		if (roleSkinDataByRoleId != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(11), roleSkinDataByRoleId.GetName());
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return;
		}
		TeamRoleSelectViewData? data = Data;
		RoleInfo value;
		if (data != null && data.ForFunction == ETeamRoleUseFunction.HonamiStory && HonamiStoryPanel != null)
		{
			HonamiStoryRoleInfoPanel? honamiStoryPanel = HonamiStoryPanel;
			value = roleConfig.Value;
			honamiStoryPanel.SetData(value.Id);
		}
		if (CurSelectRole != null && CurSelectRole.IsTrialRole())
		{
			if (CurSelectRole is RoleRobotData roleRobotData)
			{
				int? num = roleRobotData.GetTrialRoleId();
				if (num.HasValue)
				{
					RefreshTrialRoleExtension(num.Value);
				}
			}
		}
		else
		{
			TrialLabelItem?.SetUiActive(visibility: false);
		}
		RoleSkillConfig instance = RoleSkillConfig.Instance;
		value = roleConfig.Value;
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
		if (Data?.GetCustomSkillShowData != null && CurSelectRole != null)
		{
			skillDataList.AddRange(Data.GetCustomSkillShowData(CurSelectRole.GetRoleId()));
		}
		else
		{
			IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("DisplaySkillTypes");
			if (intArrayConfig != null)
			{
				foreach (int item in intArrayConfig)
				{
					foreach (Skill item2 in readOnlyList)
					{
						Skill current2 = item2;
						if (current2.SkillType == item)
						{
							TeamRoleSkillData teamRoleSkillData = new TeamRoleSkillData();
							teamRoleSkillData.SkillIcon = current2.Icon;
							teamRoleSkillData.SkillType = item;
							teamRoleSkillData.SkillName = current2.SkillName;
							int[] array = current2.SkillTagList();
							if (array != null)
							{
								teamRoleSkillData.SkillTagList = (int[])array.Clone();
							}
							teamRoleSkillData.SkillDesc = current2.SkillDescribe;
							string[] array2 = current2.SkillDetailNum();
							if (array2 != null)
							{
								teamRoleSkillData.SkillDescNum = (string[])array2.Clone();
							}
							teamRoleSkillData.MultiSkillDesc = current2.MultiSkillDescribe;
							string[] array3 = current2.MultiSkillDetailNum();
							if (array3 != null)
							{
								teamRoleSkillData.MultiSkillDescNum = (string[])array3.Clone();
							}
							teamRoleSkillData.SkillResume = current2.SkillResume;
							string[] array4 = current2.SkillResumeNum();
							if (array4 != null)
							{
								teamRoleSkillData.SkillResumeNum = (string[])array4.Clone();
							}
							skillDataList.Add(teamRoleSkillData);
							break;
						}
					}
				}
			}
		}
		if (skillDataList.Count > 0 && SkillLayout != null)
		{
			SkillDataList = skillDataList;
			SkillLayout.DeselectCurrentGridProxy();
			SkillLayout.RefreshByData(skillDataList, () =>
			{
				SkillLayout.SelectGridProxy(0);
				OnSkillItemStateChanged((EToggleState)1, skillDataList[0]);
			});
			int[] roleTagByRoleInfo = RoleModel.Instance.GetRoleTagByRoleInfo(roleConfig.Value);
			bool flag = roleTagByRoleInfo != null && roleTagByRoleInfo.Length != 0;
			((ULGUIBehaviour)GetMultiTemplateLayout(16)).RootUIComp.Get().SetUIActive(flag);
			if (flag && roleTagByRoleInfo != null)
			{
				RoleTagLayout?.RefreshByData(roleTagByRoleInfo);
			}
			RefreshConfirmButtonVisible();
			RefreshDetailButtonVisible();
			RefreshLockPanel();
			RefreshSkillBranch();
		}
	}

	private TeamRoleSkillItem InitSkillItem()
	{
		TeamRoleSkillItem teamRoleSkillItem = new TeamRoleSkillItem();
		teamRoleSkillItem.BindOnSkillStateChange(OnSkillItemStateChanged);
		return teamRoleSkillItem;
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

	private void RefreshSkillInfo(TeamRoleSkillData data)
	{
		if (Data == null)
		{
			return;
		}
		string text = "";
		string[] array = new string[0];
		if (SkillDescType == ERoleSkillDescType.MultiDesc)
		{
			if (RoleModel.Instance.IsShowMultiSkillDesc && !StringUtils.IsEmpty(data.MultiSkillDesc))
			{
				text = data.MultiSkillDesc;
				array = data.MultiSkillDescNum ?? new string[0];
			}
			else
			{
				text = data.SkillDesc;
				array = data.SkillDescNum ?? new string[0];
			}
		}
		else if (RoleModel.Instance.IsShowSkillResume && !StringUtils.IsEmpty(data.SkillResume))
		{
			text = data.SkillResume;
			array = data.SkillResumeNum ?? new string[0];
		}
		else
		{
			text = data.SkillDesc;
			array = data.SkillDescNum ?? new string[0];
		}
		string text2 = "";
		if (StringUtils.IsEmpty(data.SkillTypeText))
		{
			string skillTypeNameLocalText = RoleSkillConfig.Instance.GetSkillTypeNameLocalText(data.SkillType);
			if (skillTypeNameLocalText != null && !string.IsNullOrEmpty(skillTypeNameLocalText))
			{
				text2 = skillTypeNameLocalText;
			}
		}
		else
		{
			text2 = data.SkillTypeText;
		}
		if (Data.ForFunction == ETeamRoleUseFunction.HonamiStory && HonamiStoryPanel != null)
		{
			HonamiStoryPanel.RefreshSkillInfo(data.SkillName, text, text2, array);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(15), data.SkillName);
		if (array.Length != 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(18), text, array);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(18), text);
		}
		GetText(12).SetText(text2, true);
	}

	private void CheckCurRoleIsDead()
	{
		UUIText text = GetText(6);
		if (TowerModel.Instance.IsOpenFloorFormation() || LordGymController.Instance.IsInLordGymDungeon())
		{
			((UUIItem)text).SetUIActive(false);
		}
		else if (CurSelectRole != null && RoleList != null && RoleScrollView != null)
		{
			int dataId = CurSelectRole.GetDataId();
			int gridIndex = RoleList.IndexOf(CurSelectRole);
			RoleScrollView.RefreshGridProxy(gridIndex);
			TeamRoleSelectViewData? data = Data;
			if (data != null && data.IsNeedRevive?.Invoke(dataId) == true)
			{
				((UUIItem)text).SetUIActive(true);
				LguiUtil.Instance.SetLocalText(text, "EditBattleTeamNeedRevive");
			}
			else
			{
				((UUIItem)text).SetUIActive(false);
			}
		}
	}

	private void OnRoleRefreshAttribute(IReadOnlyDictionary<int, int> baseAttr, IReadOnlyDictionary<int, int> addAttr)
	{
		OnRoleRefresh();
	}

	private void OnRevive(Entity _)
	{
		OnRoleRefresh();
	}

	private void OnRoleRefresh()
	{
		if (CurSelectRole != null)
		{
			CheckCurRoleIsDead();
			RefreshConfirmText(CurSelectRole.GetDataId());
		}
	}

	private void OnRoleChangeEnd()
	{
		IsNeedRefreshTeamList = true;
	}

	private void RefreshRoleListAfterChangeRole()
	{
		if (Data == null || RoleList == null)
		{
			return;
		}
		RoleSelectModel instance = RoleSelectModel.Instance;
		bool flag = false;
		foreach (RoleDataBase roleData in new List<RoleDataBase>(RoleList))
		{
			bool flag2 = CurSelectRole == roleData;
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleData.GetDataId());
			if (roleDataById != null && roleDataById != roleData)
			{
				flag = true;
				int num = Data.RoleList?.FindIndex((RoleDataBase data) => data == roleData) ?? (-1);
				if (num > -1 && Data.RoleList != null)
				{
					Data.RoleList[num] = roleDataById;
				}
				int roleIndex = instance.GetRoleIndex(roleData.GetDataId());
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
		if (flag && Data.RoleList != null)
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

	private void OnRefreshBattleRoleSlotData(ERefreshRoleSlotReason reason)
	{
		if (Data?.BattleRoleSlotDataList == null)
		{
			return;
		}
		BattleRoleSlotData slot = BattleTeamModel.Instance.GetSlot(Data.Position.GetValueOrDefault());
		if (slot == null || slot.RoleData?.PlayerId != PlayerInfoModel.Instance.GetId())
		{
			Data?.BackCallBack?.Invoke();
			UiManager.Instance.CloseView(ViewInfo.Name);
			return;
		}
		List<BattleRoleSlotData> allSlots = BattleTeamModel.Instance.GetAllSlots();
		if (allSlots != null)
		{
			Data.SetOtherTeamSlotData(allSlots);
		}
		RefreshTeamItem(Data?.BattleRoleSlotDataList);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (configParams.Length == 0)
		{
			return null;
		}
		string text = configParams[0];
		if (text == "Dream")
		{
			if (SkillLayout == null || SkillDataList == null)
			{
				return null;
			}
			UUIItem itemByIndex = SkillLayout.GetItemByIndex(SkillDataList.Count - 1);
			if (itemByIndex == null)
			{
				return null;
			}
			return new UUIItem[2] { itemByIndex, itemByIndex };
		}
		if (text == "Trial")
		{
			if (configParams.Length < 2)
			{
				return null;
			}
			if (!int.TryParse(configParams[1], out var result))
			{
				return null;
			}
			int? num = null;
			if (RoleList != null)
			{
				for (int i = 0; i < RoleList.Count; i++)
				{
					RoleDataBase roleDataBase = RoleList[i];
					if (!roleDataBase.IsTrialRole())
					{
						continue;
					}
					Nullable trialRoleConfig = TrialRoleConfig.Instance.GetTrialRoleConfig(roleDataBase.GetRoleId());
					if (trialRoleConfig.HasValue)
					{
						TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
						if (valueOrDefault.GroupId == result)
						{
							num = i;
							break;
						}
					}
				}
			}
			if (num.HasValue && num.Value >= 0)
			{
				UUIItem val = RoleScrollView?.GetGrid(num.Value);
				if (val == null)
				{
					return null;
				}
				return new UUIItem[2] { val, val };
			}
		}
		if (configParams.Length != 0 && int.TryParse(configParams[0], out var result2) && result2 != 0)
		{
			UUIItem scrollItemByRoleId = GetScrollItemByRoleId(result2);
			if (scrollItemByRoleId != null)
			{
				return new UUIItem[2] { scrollItemByRoleId, scrollItemByRoleId };
			}
		}
		Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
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

	[AsyncStateMachine(typeof(_003CInitTrialRoleExtension_003Ed__57))]
	private UniTask InitTrialRoleExtension()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitTrialRoleExtension_003Ed__57 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitTrialRoleExtension_003Ed__57>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshTrialRoleExtension(int roleId)
	{
		if (!RoleUtils.IsTrialRole(roleId))
		{
			TrialLabelItem?.SetUiActive(visibility: false);
			return;
		}
		if (RoleUtils.GetTrialRoleType(roleId) == ETrialRoleType.None)
		{
			TrialLabelItem?.SetUiActive(visibility: false);
			return;
		}
		TrialLabelItem?.SetUiActive(visibility: true);
		TrialLabelItem?.Refresh(roleId);
	}

	private void ConfirmClick()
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

	private void BackClick()
	{
		Data?.BackCallBack?.Invoke();
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnDetailClick()
	{
		if (CurSelectRole == null)
		{
			return;
		}
		if (Data?.DetailCallback != null)
		{
			Data.DetailCallback(CurSelectRole.GetDataId());
			return;
		}
		int dataId = CurSelectRole.GetDataId();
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
		RoleModel.Instance.StartRecordRoleSkillBranchChangeRequest();
		RoleController.Instance.OpenRoleMainView(ERoleAgentType.Normal, dataId, roleIdList);
		EventSystem.Instance.Add(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	private void OnCloseView(EUiViewName viewName, int i)
	{
		if (!(viewName == EUiViewName.RoleRootView))
		{
			return;
		}
		EventSystem.Instance.Remove(EEventName.OnRoleChangeEnd, (Action)OnRoleChangeEnd);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		List<int> list = RoleModel.Instance.StopRecordRoleSkillBranchChangeRequest();
		if (list.Count <= 0)
		{
			return;
		}
		RefreshSkillBranch();
		foreach (int item in list)
		{
			OnRoleSkillBranchChanged(item);
		}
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
}
