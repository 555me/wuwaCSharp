using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.View;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class NewSoundAreaView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CFocusJumpGridAsync_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewSoundAreaView _003C_003E4__this;

		public int gridIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewSoundAreaView newSoundAreaView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFocusJumpGridAsync_003Ed__50>(ref val2, ref this);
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
				if (newSoundAreaView.SoundAreaScroll != null && newSoundAreaView.IsUiActiveInHierarchy())
				{
					UUIItem navigationItemInChildren = GetNavigationItemInChildren(newSoundAreaView.SoundAreaScroll.ScrollView.GetGridItem(gridIndex));
					if (navigationItemInChildren != null)
					{
						UiNavigationNewController.Instance.SetNavigationFocusForView(navigationItemInChildren, checkDirty: true, waitListenerActive: true, suppressDefaultFind: true);
					}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewSoundAreaView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewSoundAreaView newSoundAreaView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b6;
				}
				if (!newSoundAreaView.IsLordGymContentOnly)
				{
					List<UniTask> list = new List<UniTask>();
					newSoundAreaView.LevelDropDown = new CommonDropDown<TableTextArgNew, int>(newSoundAreaView.GetItem(15), newSoundAreaView.CreateLevelDropDownItem, newSoundAreaView.CreateLevelTitleItem);
					list.Add(newSoundAreaView.LevelDropDown.Init());
					newSoundAreaView.SuitDropDown = new CommonDropDown<int, int>(newSoundAreaView.GetItem(27), newSoundAreaView.CreateSuitDropDownItem, newSoundAreaView.CreateSuitTitleItem);
					list.Add(newSoundAreaView.SuitDropDown.Init());
					newSoundAreaView.WeaponDropDown = new CommonDropDown<int, int>(newSoundAreaView.GetItem(32), newSoundAreaView.CreateWeaponDropDownItem, newSoundAreaView.CreateWeaponTitleItem);
					list.Add(newSoundAreaView.WeaponDropDown.Init());
					newSoundAreaView.RegressPanel = new RegressPanel();
					list.Add(newSoundAreaView.RegressPanel.CreateByActorAsync(((UActorComponent)newSoundAreaView.GetItem(29)).GetOwner()));
					newSoundAreaView.RoleDevelopPanel = new RoleDevelopOverviewPanel();
					list.Add(newSoundAreaView.RoleDevelopPanel.CreateByActorAsync(((UActorComponent)newSoundAreaView.GetItem(31)).GetOwner()));
					List<EAdventurePreOpenPlayType> playerType = AdventureGuideController.Instance.GetPlayerType();
					if (playerType.Contains(EAdventurePreOpenPlayType.Regress) || playerType.Contains(EAdventurePreOpenPlayType.Beginner))
					{
						list.Add(ActivityRegressController.Instance.NewTrialRoleGetNightmarePhantomInstInfoRequest());
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__44>(ref val, ref this);
						return;
					}
					goto IL_01b6;
				}
				goto end_IL_000e;
				IL_01b6:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSelectToggleAfterRefreshAsync_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NewSoundAreaView _003C_003E4__this;

		public int selectIndex;

		public bool isSelectingRoleDev;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			NewSoundAreaView newSoundAreaView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					YieldAwaitable val = UniTask.Yield();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSelectToggleAfterRefreshAsync_003Ed__70>(ref val2, ref this);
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
				ISyncGridProxy proxyByGridIndex = newSoundAreaView.TypeScroll.GetProxyByGridIndex(selectIndex);
				if (isSelectingRoleDev)
				{
					(proxyByGridIndex as RoleDevelopTabItem)?.SetSelectToggle((EToggleState)1);
				}
				else
				{
					(proxyByGridIndex as NewSoundTypeItem)?.SetSelectToggle((EToggleState)1);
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

	private const int ROLE_DEVELOP_TYPE = -1;

	private const int PRE_OPEN_TAB_AREA = -1;

	private const int PRE_OPEN_TAB_SORT = 9999;

	private bool IsLordGymContentOnly;

	private AdventureGuideViewOpenData? CurrentData;

	private MultiTemplateScrollView? TypeScroll;

	private MultiTemplateScrollView? SoundAreaScroll;

	private List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	private IReadOnlyList<int> TypeList = Array.Empty<int>();

	private EDungeonType CurrentType = EDungeonType.Mat;

	private UUIExtendToggle? CurrentSelectedToggle;

	private CommonDropDown<TableTextArgNew, int>? LevelDropDown;

	private CommonDropDown<int, int>? SuitDropDown;

	private CommonDropDown<int, int>? WeaponDropDown;

	private EDetectionDropDownType CurrentDropDownType;

	private int CurrentSelectWeaponIndex;

	private readonly List<int> WeaponFilterArray = new List<int>();

	private LevelSequencePlayer? StartLevelSequencePlayer;

	private LevelSequencePlayer? SwitchLevelSequencePlayer;

	private int DefaultDropDownSelectIndex;

	private int HelpId;

	private readonly List<int> FetterSuitFilterArray = new List<int>();

	private bool IsNavigationJumpToGrid;

	private int? JumpToGridId;

	private bool HasRoleDevTab;

	private bool HasUserSelectedType;

	private Action<int, UUIExtendToggle>? TypeToggleFunc;

	private Func<int, bool>? TypeCanToggleChange;

	private RegressPanel? RegressPanel;

	private RoleDevelopOverviewPanel? RoleDevelopPanel;

	private bool HaveRefreshTypeScroll;

	public void SetAsLordGymContent()
	{
		IsLordGymContentOnly = true;
		CurrentType = EDungeonType.LordGym;
	}

	public void RefreshLordGymContent(AdventureGuideViewOpenData? openData)
	{
		CurrentData = openData;
		JumpToGridId = openData?.JumpToGridId;
		IsNavigationJumpToGrid = JumpToGridId.HasValue;
		RefreshDungeonType();
		BuildDungeonList();
		IsNavigationJumpToGrid = false;
		StartLevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	protected override void OnRegisterComponent()
	{
		int num = 33;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIText));
		num2++;
		span[num2] = (22, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIText));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (30, typeof(UUIItem));
		num2++;
		span[num2] = (31, typeof(UUIItem));
		num2++;
		span[num2] = (32, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnClickLordGymBtn));
		BtnBindInfo = list2;
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RedDotAdventureSecondaryUpdate, (Delegate)new Action<int>(OnRedDotAdventureSecondaryUpdate));
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RedDotAdventureSecondaryUpdate, (Delegate)new Action<int>(OnRedDotAdventureSecondaryUpdate));
	}

	private void OnRedDotAdventureSecondaryUpdate(int secondary)
	{
		if (TypeList == null)
		{
			return;
		}
		for (int i = 0; i < TypeList.Count; i++)
		{
			if (TypeList[i] == secondary)
			{
				(TypeScroll?.GetProxyByGridIndex(i) as NewSoundTypeItem)?.RefreshRedDotState();
			}
		}
	}

	private void OnRoleDevTargetRoleIdChange()
	{
		if (HasRoleDevTab)
		{
			TypeScroll?.RefreshProxyDirectly(0);
		}
		RoleDevelopPanel?.RefreshView(forceRefresh: true);
		if (CurrentType != (EDungeonType)(-1))
		{
			BuildDungeonList();
		}
	}

	protected override void OnBeforeDestroy()
	{
		StartLevelSequencePlayer?.Clear();
		StartLevelSequencePlayer = null;
		SwitchLevelSequencePlayer?.Clear();
		SwitchLevelSequencePlayer = null;
		SuitDropDown?.Destroy();
		WeaponDropDown?.Destroy();
		LevelDropDown?.Destroy();
		EventSystem.Instance.Remove(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
	}

	private OneTextTitleItem CreateLevelTitleItem(UUIItem uiItem)
	{
		return new OneTextTitleItem(uiItem);
	}

	private OneTextDropDownItem CreateLevelDropDownItem(UUIItem uiItem, int data)
	{
		return new OneTextDropDownItem(uiItem);
	}

	private NewSoundSuitDropDownTitle CreateSuitTitleItem(UUIItem uiItem)
	{
		return new NewSoundSuitDropDownTitle(uiItem);
	}

	private NewSoundSuitDropDownItem CreateSuitDropDownItem(UUIItem uiItem, int data)
	{
		return new NewSoundSuitDropDownItem(uiItem);
	}

	private WeaponTitleItem CreateWeaponTitleItem(UUIItem uiItem)
	{
		return new WeaponTitleItem(uiItem);
	}

	private NewSoundWeaponDropDownItem CreateWeaponDropDownItem(UUIItem uiItem, int data)
	{
		return new NewSoundWeaponDropDownItem(uiItem);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__44))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		if (IsLordGymContentOnly)
		{
			InitLordGymContent();
			return;
		}
		Action<int, UUIExtendToggle> typeToggleFunc = (int currentType, UUIExtendToggle toggle) =>
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			if (CurrentType == EDungeonType.Tutorial || CurrentType == EDungeonType.SkillTeach)
			{
				foreach (SoundAreaDetectionRecord item5 in AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType).Item2)
				{
					AdventureGuideModel.Instance.SetRoleTutorialNew(item5.Id);
				}
			}
			else if (CurrentType == EDungeonType.LordGym)
			{
				foreach (SoundAreaDetectionRecord item6 in AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType).Item2)
				{
					if (!AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(item6) && AdventureGuideModel.Instance.IsDetectionNewContentOpen(item6))
					{
						AdventureGuideModel.Instance.SetAdventureItemNew(item6.Id);
					}
				}
			}
			CurrentType = (EDungeonType)currentType;
			HasUserSelectedType = true;
			if (currentType == -1)
			{
				RegressPanel?.SetUiActive(visibility: false);
				CurrentDropDownType = EDetectionDropDownType.None;
				RefreshCommonDropDown();
				UUIExtendToggle? currentSelectedToggle = CurrentSelectedToggle;
				if (currentSelectedToggle != null)
				{
					currentSelectedToggle.SetToggleState((EToggleState)0, false, false, false);
				}
				CurrentSelectedToggle = toggle;
				RefreshDungeonType();
				UUIItem? item = GetItem(26);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIItem? item2 = GetItem(31);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
				RoleDevelopPanel?.RefreshView();
				UUIItem? item3 = GetItem(16);
				if (item3 != null)
				{
					item3.SetUIActive(false);
				}
				if (SwitchLevelSequencePlayer?.GetCurrentSequence() == null)
				{
					SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Switch");
				}
				else
				{
					SwitchLevelSequencePlayer?.ReplaySequenceByKey("Switch");
				}
				return;
			}
			UUIItem? item4 = GetItem(31);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			List<EAdventurePreOpenPlayType> playerType = AdventureGuideController.Instance.GetPlayerType();
			int num2;
			if (!playerType.Contains(EAdventurePreOpenPlayType.Regress) && !playerType.Contains(EAdventurePreOpenPlayType.Beginner))
			{
				RegressPanel? regressPanel = RegressPanel;
				if (regressPanel == null || !regressPanel.CanShowV2Activity())
				{
					num2 = 0;
					goto IL_0237;
				}
			}
			num2 = ((CurrentType == EDungeonType.NoSoundArea) ? 1 : 0);
			goto IL_0237;
			IL_0237:
			bool uiActive = (byte)num2 != 0;
			RegressPanel?.SetUiActive(uiActive);
			SecondaryGuideData value = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf(currentType).Value;
			CurrentDropDownType = (EDetectionDropDownType)value.DropDownTypeId;
			RefreshCommonDropDown();
			UUIExtendToggle? currentSelectedToggle2 = CurrentSelectedToggle;
			if (currentSelectedToggle2 != null)
			{
				currentSelectedToggle2.SetToggleState((EToggleState)0, false, false, false);
			}
			CurrentSelectedToggle = toggle;
			EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, value.HelpGroupId);
			HelpId = value.HelpGroupId;
			RefreshDungeonType();
			if (CurrentDropDownType != EDetectionDropDownType.Suit && CurrentDropDownType != EDetectionDropDownType.Weapon)
			{
				BuildDungeonList();
			}
			if (CurrentDropDownType == EDetectionDropDownType.Level)
			{
				LevelDropDownCall(AdventureGuideModel.Instance.CurrentShowLevel);
			}
			else if (CurrentDropDownType == EDetectionDropDownType.Suit)
			{
				if (AdventureGuideModel.Instance.HandleShowNightMareParam != 0 || IsNavigationJumpToGrid)
				{
					AdventureGuideModel.Instance.CurrentSelectSuitIndex = 0;
					SuitDropDown?.SetSelectedIndex(0);
				}
				SuitDropDownCall(AdventureGuideModel.Instance.CurrentSelectSuitIndex);
			}
			else if (CurrentDropDownType == EDetectionDropDownType.Weapon)
			{
				WeaponDropDownCall(CurrentSelectWeaponIndex);
			}
			IsNavigationJumpToGrid = false;
			if (SwitchLevelSequencePlayer?.GetCurrentSequence() == null)
			{
				SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Switch");
			}
			else
			{
				SwitchLevelSequencePlayer?.ReplaySequenceByKey("Switch");
			}
			ActivityDoubleRewardData adventureUpActivity = ActivityDoubleRewardController.Instance.GetAdventureUpActivity(CurrentType);
			if (adventureUpActivity != null)
			{
				GetItem(16).SetUIActive(true);
				(string, int, int) numTxtAndParam = adventureUpActivity.GetNumTxtAndParam();
				LguiUtil.Instance.SetLocalTextNew(GetText(23), (numTxtAndParam.Item2 > 0) ? "Reward_doubling_tips" : "Reward_doubling_end_tips", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { numTxtAndParam.Item2, numTxtAndParam.Item3 }));
				((UUIItem)GetText(17)).SetUIActive(false);
			}
			else
			{
				var (flag, num3, num4, textStringId, textStringId2) = ActivityRegressModel.Instance.GetDetectionDoubleDropTuple(CurrentType);
				if (flag)
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(17), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, num4 }));
					LguiUtil.Instance.SetLocalTextNew(GetText(23), textStringId2);
					((UUIItem)GetText(17)).SetUIActive(true);
				}
				GetItem(16).SetUIActive(flag);
			}
		};
		Func<int, bool> typeCanToggleChange = (int currentType) => CurrentType != (EDungeonType)currentType;
		TypeToggleFunc = typeToggleFunc;
		TypeCanToggleChange = typeCanToggleChange;
		TypeScroll = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(1));
		SoundAreaScroll = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(24));
		foreach (PhantomFetterGroup item7 in PhantomBattleConfig.Instance.GetFetterGroupArray())
		{
			PhantomFetterGroup current = item7;
			FetterSuitFilterArray.Add(current.Id);
		}
		FetterSuitFilterArray.Sort((int a, int b) => a - b);
		FetterSuitFilterArray.Insert(0, 0);
		SuitDropDown.SetOnSelectCall(OnSuitDropDownSelectCall);
		SuitDropDown.SetShowType(ECommonDropDownShowType.Down);
		SuitDropDown.InitScroll(FetterSuitFilterArray, GetSuitDropDownTextId, FetterSuitFilterArray.IndexOf(AdventureGuideModel.Instance.CurrentSelectSuitIndex), triggerSelectCall: false);
		IReadOnlyList<Mapping> weaponConfList = MappingConfig.Instance.GetWeaponConfList();
		if (weaponConfList != null)
		{
			foreach (Mapping item8 in weaponConfList)
			{
				Mapping current2 = item8;
				WeaponFilterArray.Add(current2.Value);
			}
		}
		WeaponFilterArray.Sort((int a, int b) => a - b);
		WeaponFilterArray.Insert(0, 0);
		WeaponDropDown.SetOnSelectCall(OnWeaponDropDownSelectCall);
		WeaponDropDown.SetShowType(ECommonDropDownShowType.Down);
		WeaponDropDown.InitScroll(WeaponFilterArray, GetWeaponDropDownTextId, 0, triggerSelectCall: false);
		DefaultDropDownSelectIndex = WorldLevelModel.Instance.CurWorldLevel - 1;
		List<int> list = new List<int>();
		for (int num = 1; num <= 8; num++)
		{
			list.Add(num);
		}
		LevelDropDown.SetOnSelectCall(OnLevelDropDownSelectCall);
		LevelDropDown.SetShowType(ECommonDropDownShowType.Down);
		LevelDropDown.InitScroll(list, GetLevelDropDownTextId, DefaultDropDownSelectIndex, triggerSelectCall: false);
		AdventureGuideModel.Instance.CurrentShowLevel = WorldLevelModel.Instance.CurWorldLevel;
		TypeList = AdventureGuideModel.Instance.GetAllCanShowDungeonTypeList((EUiTabViewName)GetViewName());
		StartLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		SwitchLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		InitNavigationParam();
		EventSystem.Instance.Add(EEventName.RoleDevTargetRoleIdChange, (Action)OnRoleDevTargetRoleIdChange);
	}

	private void InitLordGymContent()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetMultiTemplateScrollViewComponent(1)).RootUIComp.Get().GetParentAsUIItem().SetUIActive(false);
		ENodeDefine[] array = new ENodeDefine[5]
		{
			ENodeDefine.PowerItemViewer,
			ENodeDefine.DropDownParentItem,
			ENodeDefine.DoubleActivity,
			ENodeDefine.RegressPanel,
			ENodeDefine.RoleDevelopItem
		};
		foreach (ENodeDefine name in array)
		{
			GetItem((int)name).SetUIActive(false);
		}
		SoundAreaScroll = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(24));
		StartLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		RefreshDungeonType();
	}

	private void InitNavigationParam()
	{
		AdventureGuideViewOpenData adventureGuideViewOpenData = ExtraParams as AdventureGuideViewOpenData;
		bool flag = adventureGuideViewOpenData?.OpenTabViewName == EUiTabViewName.NewSoundAreaView;
		int? num = (flag ? adventureGuideViewOpenData.OpenParam : new int?(0));
		JumpToGridId = (flag ? adventureGuideViewOpenData.JumpToGridId : ((int?)null));
		if (num > 0 || JumpToGridId.HasValue)
		{
			IsNavigationJumpToGrid = true;
		}
	}

	private void RefreshSoundAreaScroll(List<IMultiTemplateGridData> dataList)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		int num = FindJumpGridIndex(dataList);
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(dataList);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = ((num >= 0) ? num : 0);
		SoundAreaScroll?.RefreshByData(multiTemplateScrollViewRefreshContext);
		if (num >= 0 && Info.Instance.IsInGamepad())
		{
			UniTaskExtensions.Forget(FocusJumpGridAsync(num));
		}
	}

	private int FindJumpGridIndex(List<IMultiTemplateGridData> dataList)
	{
		if (!IsNavigationJumpToGrid || !JumpToGridId.HasValue)
		{
			return -1;
		}
		return dataList.FindIndex((IMultiTemplateGridData d) => (d.Data as NewSoundDetectTabItemData)?.Dungeon?.DetectRecordData?.Id == JumpToGridId.Value);
	}

	[AsyncStateMachine(typeof(_003CFocusJumpGridAsync_003Ed__50))]
	private UniTask FocusJumpGridAsync(int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CFocusJumpGridAsync_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFocusJumpGridAsync_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static UUIItem? GetNavigationItemInChildren(UUIItem? rootItem)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (rootItem == null || !((UnrealObject)rootItem).IsValid())
		{
			return null;
		}
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(((UActorComponent)rootItem).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildren == null)
		{
			return null;
		}
		int i = 0;
		for (int num = componentsInChildren.Num(); i < num; i++)
		{
			if (componentsInChildren.Get(i) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener && !StringUtils.IsBlank(tsUiNavigationBehaviorListener.GroupName))
			{
				NavigationGroup navigationGroup = tsUiNavigationBehaviorListener.GetNavigationGroup();
				if (navigationGroup != null && navigationGroup.GroupType != 2)
				{
					return ((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp.Get();
				}
			}
		}
		return null;
	}

	private void LevelDropDownCall(int index)
	{
		AdventureGuideModel.Instance.CurrentShowLevel = index;
		EventSystem.Instance.Emit(EEventName.NewSoundAreaRefreshReward, index);
		if (SwitchLevelSequencePlayer?.GetCurrentSequence() == null)
		{
			SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		else
		{
			SwitchLevelSequencePlayer?.ReplaySequenceByKey("Switch");
		}
	}

	private void SuitDropDownCall(int index)
	{
		AdventureGuideModel.Instance.CurrentSelectSuitIndex = index;
		BuildListBySuitData();
		if (SwitchLevelSequencePlayer?.GetCurrentSequence() == null)
		{
			SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		else
		{
			SwitchLevelSequencePlayer?.ReplaySequenceByKey("Switch");
		}
	}

	private void OnLevelDropDownSelectCall(int index, int data)
	{
		LevelDropDownCall(data);
	}

	private void OnSuitDropDownSelectCall(int index, int data)
	{
		SuitDropDownCall(data);
	}

	private TableTextArgNew GetLevelDropDownTextId(int data)
	{
		return new TableTextArgNew((data == WorldLevelModel.Instance.CurWorldLevel) ? "Text_WorldCurrentLevelTag_Text" : "Text_WorldLevelTag_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(data));
	}

	private int GetSuitDropDownTextId(int data)
	{
		return data;
	}

	private void WeaponDropDownCall(int weaponId)
	{
		CurrentSelectWeaponIndex = weaponId;
		BuildListByWeaponData();
		if (SwitchLevelSequencePlayer?.GetCurrentSequence() == null)
		{
			SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		else
		{
			SwitchLevelSequencePlayer?.ReplaySequenceByKey("Switch");
		}
	}

	private void OnWeaponDropDownSelectCall(int index, int data)
	{
		WeaponDropDownCall(data);
	}

	private int GetWeaponDropDownTextId(int data)
	{
		return data;
	}

	private void BuildDungeonList()
	{
		var (flag, collection) = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType);
		if (!flag)
		{
			BuildDungeonNormalList(new List<SoundAreaDetectionRecord>(collection));
		}
		else
		{
			BuildDungeonTabList(new List<SoundAreaDetectionRecord>(collection));
		}
		CurrentData = null;
	}

	private void BuildDungeonNormalList(List<SoundAreaDetectionRecord> records)
	{
		int count = records.Count;
		GetItem(26).SetUIActive(true);
		if (count == 0)
		{
			MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(new List<IMultiTemplateGridData>());
			SoundAreaScroll?.RefreshByData(context);
			return;
		}
		int[] array = CurrentData?.NewSoundDetectTracingIdList;
		List<SoundAreaDetectionRecord> list = new List<SoundAreaDetectionRecord>(records.Count);
		for (int i = 0; i < records.Count; i++)
		{
			if (array != null && Array.IndexOf(array, records[i].Id) >= 0)
			{
				list.Add(records[i]);
			}
		}
		for (int j = 0; j < records.Count; j++)
		{
			if (array == null || Array.IndexOf(array, records[j].Id) < 0)
			{
				list.Add(records[j]);
			}
		}
		List<IMultiTemplateGridData> list2 = new List<IMultiTemplateGridData>();
		int cycleId = WeeklyRogueModel.Instance.CycleId;
		for (int k = 0; k < count; k++)
		{
			SoundAreaDetectionRecord soundAreaDetectionRecord = list[k];
			if (soundAreaDetectionRecord == null || soundAreaDetectionRecord.Secondary != 29 || cycleId != 0)
			{
				NewSoundDetectItemData newSoundDetectItemData = new NewSoundDetectItemData();
				newSoundDetectItemData.DetectRecordData = list[k];
				newSoundDetectItemData.TracingList = ((array == null) ? null : new List<int>(array));
				newSoundDetectItemData.JumpToGridId = (IsNavigationJumpToGrid ? JumpToGridId : new int?(0));
				newSoundDetectItemData.JumpToGridSquenceStartTimeSecond = 0.0;
				NewSoundDetectTabItemData newSoundDetectTabItemData = new NewSoundDetectTabItemData();
				newSoundDetectTabItemData.Dungeon = newSoundDetectItemData;
				list2.Add(new NewSoundDetectTabItemDungeonData(newSoundDetectTabItemData));
			}
		}
		ScrollDataList = list2;
		RefreshSoundAreaScroll(list2);
	}

	private void BuildDungeonTabList(List<SoundAreaDetectionRecord> records)
	{
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		GetItem(26).SetUIActive(true);
		Dictionary<int, IMultiTemplateGridData> dictionary = new Dictionary<int, IMultiTemplateGridData>();
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		int[] array = CurrentData?.NewSoundDetectTracingIdList;
		int handleShowNightMareParam = AdventureGuideModel.Instance.HandleShowNightMareParam;
		AdventureGuideModel.Instance.HandleShowNightMareParam = 0;
		List<SoundAreaDetectionRecord> list2 = new List<SoundAreaDetectionRecord>(records.Count);
		for (int i = 0; i < records.Count; i++)
		{
			if (array != null && Array.IndexOf(array, records[i].Id) >= 0)
			{
				list2.Add(records[i]);
			}
		}
		for (int j = 0; j < records.Count; j++)
		{
			if (array == null || Array.IndexOf(array, records[j].Id) < 0)
			{
				list2.Add(records[j]);
			}
		}
		List<SoundAreaDetectionRecord> list3 = new List<SoundAreaDetectionRecord>();
		List<SoundAreaDetectionRecord> list4 = new List<SoundAreaDetectionRecord>();
		foreach (SoundAreaDetectionRecord item in list2)
		{
			if (AdventureGuideModel.Instance.GetIsDetectionPreOpenByData(item))
			{
				list3.Add(item);
			}
			else
			{
				list4.Add(item);
			}
		}
		if (list3.Count > 0)
		{
			NewSoundDetectPreOpenTitleData newSoundDetectPreOpenTitleData = new NewSoundDetectPreOpenTitleData(new NewSoundDetectTabItemData
			{
				Area = -1,
				TabTextId = "AdventurePreOpenTab",
				IconPath = "",
				Sort = 9999,
				IsVisible = true
			});
			newSoundDetectPreOpenTitleData.OnClickCallBack = OnClickNewSoundDetectTabItemTitleItemCallBack;
			dictionary[-1] = newSoundDetectPreOpenTitleData;
			list.Add(newSoundDetectPreOpenTitleData);
			foreach (SoundAreaDetectionRecord item2 in list3)
			{
				NewSoundDetectItemData newSoundDetectItemData = new NewSoundDetectItemData();
				newSoundDetectItemData.DetectRecordData = item2;
				newSoundDetectItemData.TracingList = ((array == null) ? null : new List<int>(array));
				newSoundDetectItemData.NightMareParam = handleShowNightMareParam;
				newSoundDetectItemData.JumpToGridId = (IsNavigationJumpToGrid ? JumpToGridId : new int?(0));
				newSoundDetectItemData.JumpToGridSquenceStartTimeSecond = 0.0;
				NewSoundDetectTabItemData newSoundDetectTabItemData = new NewSoundDetectTabItemData();
				newSoundDetectTabItemData.Area = -1;
				newSoundDetectTabItemData.Dungeon = newSoundDetectItemData;
				newSoundDetectTabItemData.Sort = 9999;
				newSoundDetectTabItemData.IsVisible = true;
				dictionary[item2.Id] = new NewSoundDetectTabItemDungeonData(newSoundDetectTabItemData);
				list.Add(dictionary[item2.Id]);
			}
		}
		foreach (SoundAreaDetectionRecord item3 in list4)
		{
			int num;
			SilentAreaDetection conf;
			DungeonDetection conf2;
			if (item3.DungeonDetectionRecord == null)
			{
				SilentAreaDetectionRecord? silentAreaDetectionRecord = item3.SilentAreaDetectionRecord;
				if (silentAreaDetectionRecord == null)
				{
					num = 0;
				}
				else
				{
					conf = silentAreaDetectionRecord.Conf;
					num = conf.DetectionTabType;
				}
			}
			else
			{
				conf2 = item3.DungeonDetectionRecord.Conf;
				num = conf2.DetectionTabType;
			}
			int num2 = num;
			if (num2 == 0)
			{
				continue;
			}
			if (!dictionary.ContainsKey(num2))
			{
				Nullable config = ConfigDetectionTabTypeById.GetConfig(num2, true);
				if (!config.HasValue)
				{
					continue;
				}
				NewSoundDetectTabItemData newSoundDetectTabItemData2 = new NewSoundDetectTabItemData
				{
					Area = num2
				};
				DetectionTabType value = config.Value;
				newSoundDetectTabItemData2.TabTextId = value.Text;
				value = config.Value;
				newSoundDetectTabItemData2.IconPath = value.Icon;
				value = config.Value;
				newSoundDetectTabItemData2.Sort = value.Order;
				newSoundDetectTabItemData2.IsVisible = true;
				NewSoundDetectTabItemTitleData newSoundDetectTabItemTitleData = new NewSoundDetectTabItemTitleData(newSoundDetectTabItemData2);
				newSoundDetectTabItemTitleData.OnClickCallBack = OnClickNewSoundDetectTabItemTitleItemCallBack;
				dictionary[num2] = newSoundDetectTabItemTitleData;
				list.Add(newSoundDetectTabItemTitleData);
			}
			int sort = ((NewSoundDetectTabItemData)dictionary[num2].Data).Sort;
			NewSoundDetectItemData newSoundDetectItemData2 = new NewSoundDetectItemData();
			newSoundDetectItemData2.DetectRecordData = item3;
			newSoundDetectItemData2.TracingList = ((array == null) ? null : new List<int>(array));
			newSoundDetectItemData2.NightMareParam = handleShowNightMareParam;
			newSoundDetectItemData2.JumpToGridId = (IsNavigationJumpToGrid ? JumpToGridId : new int?(0));
			newSoundDetectItemData2.JumpToGridSquenceStartTimeSecond = 0.0;
			NewSoundDetectTabItemDungeonData newSoundDetectTabItemDungeonData = new NewSoundDetectTabItemDungeonData(new NewSoundDetectTabItemData
			{
				Area = num2,
				Dungeon = newSoundDetectItemData2,
				Sort = sort,
				IsVisible = true
			});
			int id;
			if (item3.DungeonDetectionRecord == null)
			{
				conf = item3.SilentAreaDetectionRecord.Conf;
				id = conf.Id;
			}
			else
			{
				conf2 = item3.DungeonDetectionRecord.Conf;
				id = conf2.Id;
			}
			dictionary[id] = newSoundDetectTabItemDungeonData;
			list.Add(newSoundDetectTabItemDungeonData);
		}
		List<IMultiTemplateGridData> list5 = new List<IMultiTemplateGridData>(list.Count);
		for (int k = 0; k < list.Count; k++)
		{
			IMultiTemplateGridData multiTemplateGridData = list[k];
			int sort2 = ((NewSoundDetectTabItemData)multiTemplateGridData.Data).Sort;
			int num3 = list5.Count;
			while (num3 > 0 && ((NewSoundDetectTabItemData)list5[num3 - 1].Data).Sort < sort2)
			{
				num3--;
			}
			list5.Insert(num3, multiTemplateGridData);
		}
		ScrollDataList = list5;
		RefreshSoundAreaScroll(ScrollDataList);
	}

	private void OnClickNewSoundDetectTabItemTitleItemCallBack(int area, bool isVisible)
	{
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (IMultiTemplateGridData scrollData in ScrollDataList)
		{
			NewSoundDetectTabItemData newSoundDetectTabItemData = scrollData.Data as NewSoundDetectTabItemData;
			if (newSoundDetectTabItemData.Area != area)
			{
				if (newSoundDetectTabItemData.IsVisible || newSoundDetectTabItemData.TabTextId != "")
				{
					list.Add(scrollData);
				}
				continue;
			}
			newSoundDetectTabItemData.IsVisible = isVisible;
			if (isVisible)
			{
				list.Add(scrollData);
			}
			else if (newSoundDetectTabItemData.TabTextId != "")
			{
				list.Add(scrollData);
			}
		}
		MultiTemplateScrollViewRefreshContext context = new MultiTemplateScrollViewRefreshContext(list);
		SoundAreaScroll?.RefreshByData(context);
	}

	protected override void OnBeforeShow()
	{
		if (!HaveRefreshTypeScroll || HasNavigationParam())
		{
			InitNavigationParam();
			RefreshType();
			HaveRefreshTypeScroll = true;
		}
		StartLevelSequencePlayer?.PlayLevelSequenceByName("Start");
		EventSystem.Instance.Emit(EEventName.AdventureHelpBtn, HelpId);
	}

	private bool HasNavigationParam()
	{
		AdventureGuideViewOpenData adventureGuideViewOpenData = ExtraParams as AdventureGuideViewOpenData;
		if (adventureGuideViewOpenData?.OpenTabViewName == EUiTabViewName.NewSoundAreaView || adventureGuideViewOpenData?.OpenTabViewName == EUiTabViewName.DisposableChallengeView)
		{
			return (adventureGuideViewOpenData?.OpenParam).GetValueOrDefault() > 0;
		}
		return false;
	}

	private void RefreshType()
	{
		CurrentData = ExtraParams as AdventureGuideViewOpenData;
		AdventureGuideViewOpenData currentData = CurrentData;
		bool num = currentData?.OpenTabViewName == EUiTabViewName.NewSoundAreaView || currentData?.OpenTabViewName == EUiTabViewName.DisposableChallengeView;
		string viewName = GetViewName();
		bool flag = viewName == EUiTabViewName.NewSoundAreaView && FunctionModel.Instance.IsOpen(10097);
		int? num2;
		if (!num)
		{
			if (HasUserSelectedType)
			{
				num2 = (int)CurrentType;
			}
			else
			{
				num2 = ((!flag) ? new int?(4) : new int?(-1));
			}
		}
		else
		{
			num2 = currentData?.OpenParam;
			if (currentData != null)
			{
				currentData.OpenParam = null;
			}
		}
		int dungeonIndex = 0;
		bool flag2 = num2 == -1;
		if (!flag2 && num2.HasValue && num2 != 0)
		{
			int num3 = ListExtensions.IndexOf<int>(TypeList, num2.Value);
			if (num3 >= 0)
			{
				dungeonIndex = num3;
			}
		}
		int count = TypeList.Count;
		List<INewSoundTypeItemData> list = new List<INewSoundTypeItemData>();
		for (int i = 0; i < count; i++)
		{
			int cycleId = WeeklyRogueModel.Instance.CycleId;
			if (TypeList[i] != 29 || cycleId != 0)
			{
				NewSoundTypeItemData item = new NewSoundTypeItemData
				{
					FromTabViewName = (EUiTabViewName)viewName,
					TypeId = (EDungeonType)TypeList[i]
				};
				list.Add(item);
			}
		}
		RefreshTypeScroll(list, dungeonIndex, flag2);
		if (viewName == EUiTabViewName.NewSoundAreaView)
		{
			RedDotBase redDot = RedDotModel.Instance.GetRedDot(ERedDotName.AdventureNewSoundAreaTab);
			if (redDot != null && redDot.IsRedDotActive())
			{
				AdventureGuideController.Instance.RecordAdventureNewSoundAreaTabClick();
			}
		}
	}

	private void RefreshTypeScroll(List<INewSoundTypeItemData> dataList, int dungeonIndex, bool isSelectingRoleDev)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		int num = dungeonIndex;
		string viewName = GetViewName();
		HasRoleDevTab = viewName == EUiTabViewName.NewSoundAreaView && FunctionModel.Instance.IsOpen(10097);
		if (HasRoleDevTab)
		{
			RoleDevelopTabItemCellData data = new RoleDevelopTabItemCellData
			{
				TypeId = -1
			};
			list.Add(new RoleDevelopTabItemData(data, TypeToggleFunc, TypeCanToggleChange));
			if (!isSelectingRoleDev)
			{
				num++;
			}
		}
		foreach (INewSoundTypeItemData data2 in dataList)
		{
			list.Add(new NewSoundTypeItemGridData(data2, TypeToggleFunc, TypeCanToggleChange));
		}
		MultiTemplateScrollViewRefreshContext multiTemplateScrollViewRefreshContext = new MultiTemplateScrollViewRefreshContext(list);
		multiTemplateScrollViewRefreshContext.ScrollToGridIndex = num;
		TypeScroll.RefreshByData(multiTemplateScrollViewRefreshContext);
		int selectIndex = num;
		UniTaskExtensions.Forget(SelectToggleAfterRefreshAsync(selectIndex, isSelectingRoleDev));
	}

	[AsyncStateMachine(typeof(_003CSelectToggleAfterRefreshAsync_003Ed__70))]
	private UniTask SelectToggleAfterRefreshAsync(int selectIndex, bool isSelectingRoleDev)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CSelectToggleAfterRefreshAsync_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.selectIndex = selectIndex;
		obj.isSelectingRoleDev = isSelectingRoleDev;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSelectToggleAfterRefreshAsync_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void RefreshDungeonType()
	{
		GetItem(3).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		GetItem(14).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(18).SetUIActive(false);
		GetItem(20).SetUIActive(false);
		switch (CurrentType)
		{
		case EDungeonType.Rouge:
			ShowRoguePart();
			break;
		case EDungeonType.Tower:
			ShowTimeAndCountPart();
			ShowTowerPart();
			break;
		case EDungeonType.ShipTower:
			ShowTimeAndCountPart();
			ShowShipTowerPart();
			break;
		case EDungeonType.Weekly:
			ShowTimeAndCountPart();
			break;
		case EDungeonType.LordGym:
			ShowLordGymPart();
			break;
		case EDungeonType.SkillTeach:
			ShowTeachSkillPart();
			break;
		case EDungeonType.Tutorial:
			ShowTeachPart();
			break;
		case EDungeonType.WeeklyRogue:
			ShowTimeAndCountPart();
			ShowWeeklyRoguePart();
			break;
		}
	}

	private void ShowWeeklyRoguePart()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		GetItem(9).SetUIActive(true);
		GetItem(20).SetUIActive(true);
		Nullable val = WeeklyRogueModel.Instance.ActivityData?.GetCycleConfig();
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(21);
		RogueWeeklyCycle value = val.Value;
		instance.SetLocalTextNew(text, value.CycleName);
	}

	private void ShowRoguePart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		GetItem(3).SetUIActive(true);
		Nullable paramConfigBySeasonId = RoguelikeModel.Instance.GetParamConfigBySeasonId();
		InventoryModel instance = InventoryModel.Instance;
		RogueParam value = paramConfigBySeasonId.Value;
		int itemCountByConfigId = instance.GetItemCountByConfigId(value.TokenItem);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(4);
		object[] array = new object[2] { itemCountByConfigId, null };
		value = paramConfigBySeasonId.Value;
		array[1] = value.WeekTokenMaxCount;
		instance2.SetLocalTextNew(text, "Roguelike_ActivityMain_Score", new _003C_003Ez__ReadOnlyArray<object>(array));
	}

	private void ShowTowerPart()
	{
		GetItem(9).SetUIActive(true);
		GetItem(10).SetUIActive(true);
		int maxDifficulty = TowerModel.Instance.GetMaxDifficulty();
		string newTowerDifficultTitle = TowerClimbConfig.Instance.GetNewTowerDifficultTitle(maxDifficulty);
		UUIText? text = GetText(11);
		if (text != null)
		{
			text.SetText(newTowerDifficultTitle, true);
		}
		SetTowerBg("T_DevelopmentFrame7");
	}

	private void ShowShipTowerPart()
	{
		GetItem(9).SetUIActive(true);
		GetItem(10).SetUIActive(true);
		string currentStageSeasonName = ShipTowerModel.Instance.GetCurrentStageSeasonName2();
		UUIText? text = GetText(11);
		if (text != null)
		{
			text.SetText(currentStageSeasonName, true);
		}
		SetTowerBg("T_DevelopmentTitle6");
	}

	public void SetTowerBg(string res)
	{
		UUITexture texture = GetTexture(22);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(res);
		SetTextureShowUntilLoaded(resourcePath, texture);
	}

	private void ShowLordGymPart()
	{
		GetItem(9).SetUIActive(true);
		GetItem(12).SetUIActive(true);
	}

	private void ShowTeachSkillPart()
	{
		GetItem(9).SetUIActive(true);
		GetItem(18).SetUIActive(true);
	}

	private void ShowTeachPart()
	{
		GetItem(9).SetUIActive(true);
		GetItem(14).SetUIActive(true);
	}

	private void ShowTimeAndCountPart()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIText text = GetText(8);
		UUIText text2 = GetText(7);
		if (CurrentType == EDungeonType.Weekly)
		{
			((UUIItem)text2).SetUIActive(false);
			List<SoundAreaDetectionRecord> item2 = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType).Item2;
			int? num = 0;
			if (item2[0].Type == ESoundAreaDataType.SilentArea)
			{
				SilentAreaDetection val = (SilentAreaDetection)item2[0].Conf.Value;
				int markId = val.MarkId;
				if (markId == 0)
				{
					item.SetUIActive(false);
					return;
				}
				Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
				int? num2;
				if (!configMark.HasValue)
				{
					num2 = null;
				}
				else
				{
					MapMark valueOrDefault = configMark.GetValueOrDefault();
					num2 = valueOrDefault.Reward;
				}
				num = num2;
			}
			else
			{
				DungeonDetection val2 = (DungeonDetection)item2[0].Conf.Value;
				if (val2.DungeonId == 0)
				{
					item.SetUIActive(false);
					return;
				}
				InstanceDungeonConfig instance = InstanceDungeonConfig.Instance;
				val2 = (DungeonDetection)item2[0].Conf.Value;
				Nullable config = instance.GetConfig(val2.SubDungeonId);
				int? num3;
				if (!config.HasValue)
				{
					num3 = null;
				}
				else
				{
					InstanceDungeon valueOrDefault2 = config.GetValueOrDefault();
					num3 = valueOrDefault2.RewardId;
				}
				num = num3;
			}
			((UUIItem)text).SetUIActive(true);
			Nullable exchangeRewardConfig = ExchangeRewardConfig.Instance.GetExchangeRewardConfig(num.GetValueOrDefault());
			int? num4;
			if (!exchangeRewardConfig.HasValue)
			{
				num4 = null;
			}
			else
			{
				ExchangeReward valueOrDefault3 = exchangeRewardConfig.GetValueOrDefault();
				num4 = valueOrDefault3.SharedId;
			}
			int? num5 = num4;
			if (num5.HasValue && num5 > 0)
			{
				ExchangeShared value = ExchangeRewardConfig.Instance.GetExchangeShareConfig(num5.Value).Value;
				int exchangeRewardShareCount = ExchangeRewardModel.Instance.GetExchangeRewardShareCount(num5.Value);
				int maxCount = value.MaxCount;
				int value2 = maxCount - exchangeRewardShareCount;
				LguiUtil.Instance.SetLocalText(text, "ReceivedCount", new _003C_003Ez__ReadOnlySingleElementList<object>($"{value2}/{maxCount}"));
			}
			else
			{
				item.SetUIActive(false);
			}
		}
		else if (CurrentType == EDungeonType.Tower)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			((UUIItem)text2).SetUIActive(true);
			string countDownText = TowerModel.Instance.GetSeasonCountDownData().CountDownText;
			text2.SetText(countDownText, true);
		}
		else if (CurrentType == EDungeonType.ShipTower)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			((UUIItem)text2).SetUIActive(true);
			string countDownText2 = ShipTowerModel.Instance.GetSeasonCountDownData().CountDownText;
			text2.SetText(countDownText2, true);
		}
		else if (CurrentType == EDungeonType.WeeklyRogue)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			((UUIItem)text2).SetUIActive(true);
			string countDownText3 = WeeklyRogueModel.Instance.ActivityData.GetCycleCountDownData().CountDownText;
			text2.SetText(countDownText3, true);
		}
	}

	protected override void OnBeforeHide()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.PowerView))
		{
			UiManager.Instance.CloseView(EUiViewName.PowerView);
		}
		SetExtraParams(null);
	}

	private void OnClickLordGymBtn()
	{
		UiManager.Instance.OpenView(EUiViewName.LordGymChallengeRecordView);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams.Length != 1 || !int.TryParse(configParams[0], out var result))
		{
			Log.Instance.Error((ELogModule)52, (ELogAuthor)54, "聚焦引导extraParam项配置有误", new ReadOnlySpan<(string, object)>(("configParams", (object)configParams)));
			return null;
		}
		if (result == 0)
		{
			if (SoundAreaScroll?.GetProxyByGridIndex(0) is NewSoundDetectTabItemDungeonItem newSoundDetectTabItemDungeonItem)
			{
				UUIItem rootItem = newSoundDetectTabItemDungeonItem.GetRootItem();
				if (rootItem == null)
				{
					return null;
				}
				return new UUIItem[2] { rootItem, rootItem };
			}
			return null;
		}
		int num = ListExtensions.IndexOf<int>(TypeList, result);
		if (num >= 0 && TypeScroll?.GetProxyByGridIndex(num) is NewSoundTypeItem newSoundTypeItem)
		{
			UUIItem buttonItem = newSoundTypeItem.GetButtonItem();
			if (buttonItem != null)
			{
				MultiTemplateScrollView? typeScroll = TypeScroll;
				if (typeScroll != null)
				{
					typeScroll.ScrollView.ScrollToGridIndex(num, true);
				}
				return new UUIItem[2] { buttonItem, buttonItem };
			}
		}
		return null;
	}

	private void RefreshCommonDropDown()
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentDropDownType == EDetectionDropDownType.None)
		{
			GetItem(19).SetUIActive(false);
			return;
		}
		GetItem(19).SetUIActive(true);
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(CurrentDropDownType == EDetectionDropDownType.Level);
		}
		bool flag = CurrentDropDownType == EDetectionDropDownType.Suit;
		bool uIActive = CurrentDropDownType == EDetectionDropDownType.Weapon;
		if (flag)
		{
			RefreshSuitDropDownItems();
		}
		CommonDropDown<int, int>? suitDropDown = SuitDropDown;
		if (suitDropDown != null)
		{
			suitDropDown.GetRootItem().SetUIActive(flag);
		}
		CommonDropDown<int, int>? weaponDropDown = WeaponDropDown;
		if (weaponDropDown != null)
		{
			weaponDropDown.GetRootItem().SetUIActive(uIActive);
		}
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(28);
		Nullable dropDownConfig = AdventureGuideConfig.Instance.GetDropDownConfig((int)CurrentDropDownType);
		object obj;
		if (!dropDownConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			DetectionDropDownType valueOrDefault = dropDownConfig.GetValueOrDefault();
			obj = valueOrDefault.Text;
		}
		if (obj == null)
		{
			obj = "";
		}
		instance.SetLocalTextNew(text, (string?)obj);
	}

	private void RefreshSuitDropDownItems()
	{
		List<SoundAreaDetectionRecord> item = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType).Item2;
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SoundAreaDetectionRecord item3 in item)
		{
			int[] phantomFetterGroup = item3.PhantomFetterGroup;
			foreach (int item2 in phantomFetterGroup)
			{
				hashSet.Add(item2);
			}
		}
		List<int> list = new List<int> { 0 };
		foreach (int item4 in FetterSuitFilterArray)
		{
			if (item4 != 0 && hashSet.Contains(item4))
			{
				list.Add(item4);
			}
		}
		int currentSelectSuitIndex = AdventureGuideModel.Instance.CurrentSelectSuitIndex;
		if (currentSelectSuitIndex != 0 && !hashSet.Contains(currentSelectSuitIndex))
		{
			AdventureGuideModel.Instance.CurrentSelectSuitIndex = 0;
		}
		int num = list.IndexOf(AdventureGuideModel.Instance.CurrentSelectSuitIndex);
		SuitDropDown.InitScroll(list, GetSuitDropDownTextId, (num >= 0) ? num : 0, triggerSelectCall: false);
	}

	private void BuildListBySuitData()
	{
		(bool, List<SoundAreaDetectionRecord>) canShowDungeonRecordsByType = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType);
		bool item = canShowDungeonRecordsByType.Item1;
		List<SoundAreaDetectionRecord> item2 = canShowDungeonRecordsByType.Item2;
		List<SoundAreaDetectionRecord> list = new List<SoundAreaDetectionRecord>();
		if (AdventureGuideModel.Instance.CurrentSelectSuitIndex != 0)
		{
			foreach (SoundAreaDetectionRecord item3 in item2)
			{
				if (Array.IndexOf(item3.PhantomFetterGroup, AdventureGuideModel.Instance.CurrentSelectSuitIndex) >= 0)
				{
					list.Add(item3);
				}
			}
		}
		else
		{
			list = new List<SoundAreaDetectionRecord>(item2);
		}
		if (!item)
		{
			BuildDungeonNormalList(list);
		}
		else
		{
			BuildDungeonTabList(list);
		}
		CurrentData = null;
	}

	private void BuildListByWeaponData()
	{
		(bool, List<SoundAreaDetectionRecord>) canShowDungeonRecordsByType = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType);
		bool item = canShowDungeonRecordsByType.Item1;
		List<SoundAreaDetectionRecord> item2 = canShowDungeonRecordsByType.Item2;
		List<SoundAreaDetectionRecord> list = new List<SoundAreaDetectionRecord>();
		if (CurrentSelectWeaponIndex != 0)
		{
			foreach (SoundAreaDetectionRecord item3 in item2)
			{
				if (Array.IndexOf(item3.WeaponFetterGroup, CurrentSelectWeaponIndex) >= 0)
				{
					list.Add(item3);
				}
			}
		}
		else
		{
			list = new List<SoundAreaDetectionRecord>(item2);
		}
		if (!item)
		{
			BuildDungeonNormalList(list);
		}
		else
		{
			BuildDungeonTabList(list);
		}
		CurrentData = null;
	}
}
