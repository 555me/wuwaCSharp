using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Input.BattleInputData;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

[Controller(0)]
public class BattleUiControl : UiControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckOpenDungeonMainView_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiControl _003C_003E4__this;

		private Awaiter<int?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiControl battleUiControl = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				}
				EUiViewName? dungeonToViewName = battleUiControl.GetDungeonToViewName();
				if (dungeonToViewName.HasValue)
				{
					val = UiManager.Instance.OpenViewAsync(dungeonToViewName.Value).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CCheckOpenDungeonMainView_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_008f;
				}
				result = false;
				goto end_IL_000e;
				IL_008f:
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003COpenBattleViewFromLoading_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiControl _003C_003E4__this;

		private EUiViewName _003CmainViewName_003E5__2;

		private GameMainViewProxy _003CmainViewProxy_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0207: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiControl battleUiControl = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<int?> val2;
				Awaiter<bool> val;
				bool flag;
				int? result2;
				switch (num)
				{
				default:
				{
					_003CmainViewName_003E5__2 = battleUiControl.GetMainViewName();
					if (!battleUiControl.OpenedMainViewId.HasValue)
					{
						goto IL_0089;
					}
					UiViewBase view = UiManager.Instance.GetView(battleUiControl.OpenedMainViewId.Value);
					if (view == null || view.IsDestroyOrDestroying || !(view.ViewInfo.Name == _003CmainViewName_003E5__2))
					{
						battleUiControl.OpenedMainViewId = null;
						goto IL_0089;
					}
					result = true;
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a6;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0089:
					_003CmainViewProxy_003E5__3 = battleUiControl.GetMainViewProxy();
					flag = false;
					if (battleUiControl.PreOpenBattleViewId.HasValue)
					{
						val = UiManager.Instance.OpenViewAfterPreOpenedAsync(battleUiControl.PreOpenBattleViewId.Value, _003CmainViewProxy_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenBattleViewFromLoading_003Ed__41>(ref val, ref this);
							return;
						}
						goto IL_0115;
					}
					goto IL_011d;
					IL_01a6:
					result2 = val2.GetResult();
					if (result2.HasValue)
					{
						battleUiControl.OpenedMainViewId = result2;
						goto IL_01f8;
					}
					Log.Instance.Error((ELogModule)35, (ELogAuthor)59, "game main view failed to open", new ReadOnlySpan<(string, object)>(("ViewName", (object)_003CmainViewName_003E5__2)));
					result = false;
					goto end_IL_000e;
					IL_0115:
					flag = val.GetResult();
					goto IL_011d;
					IL_011d:
					if (flag)
					{
						battleUiControl.OpenedMainViewId = battleUiControl.PreOpenBattleViewId;
						goto IL_01f8;
					}
					val2 = UiManager.Instance.OpenViewAsync(_003CmainViewName_003E5__2, _003CmainViewProxy_003E5__3).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenBattleViewFromLoading_003Ed__41>(ref val2, ref this);
						return;
					}
					goto IL_01a6;
					IL_01f8:
					val = battleUiControl.CheckOpenDungeonMainView().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenBattleViewFromLoading_003Ed__41>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmainViewName_003E5__2 = default;
				_003CmainViewProxy_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmainViewName_003E5__2 = default;
			_003CmainViewProxy_003E5__3 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CPreloadBattleViewFromLoading_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BattleUiControl _003C_003E4__this;

		public bool isSeamlessTravel;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BattleUiControl battleUiControl = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<bool> val2;
				Awaiter<int?> val;
				EUiViewName mainViewName;
				int? result;
				switch (num)
				{
				default:
					battleUiControl.OpenedMainViewId = null;
					val2 = battleUiControl.Pool.Init().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadBattleViewFromLoading_003Ed__40>(ref val2, ref this);
						return;
					}
					goto IL_0089;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ed;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0164;
					}
					IL_00ed:
					val2.GetResult();
					if (isSeamlessTravel)
					{
						break;
					}
					mainViewName = battleUiControl.GetMainViewName();
					val = UiManager.Instance.PreOpenViewAsync(mainViewName).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CPreloadBattleViewFromLoading_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_0164;
					IL_0089:
					val2.GetResult();
					val2 = BattleUiModel.Instance.Preload().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadBattleViewFromLoading_003Ed__40>(ref val2, ref this);
						return;
					}
					goto IL_00ed;
					IL_0164:
					result = val.GetResult();
					battleUiControl.PreOpenBattleViewId = result;
					break;
				}
				DamageUiManager.Instance.PreloadDamageView();
				result2 = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	[StaticVariableRuleIgnore]
	private static readonly Stat ChangeRoleStat;

	protected BattleUiModel Model;

	public BattleUiPool Pool = new BattleUiPool();

	private int DisableId;

	private readonly HashSet<int> DisableIdSet = new HashSet<int>();

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EBattleUiHandleType, Func<BattleUiHandleBase>> BattleUiHandleClassMap;

	private readonly Dictionary<EBattleUiHandleType, BattleUiHandleBase> BattleUiHandleMap = new Dictionary<EBattleUiHandleType, BattleUiHandleBase>();

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EDungeonSubType, EUiViewName> DungeonToBattleView;

	private int? PreOpenBattleViewId;

	private int? OpenedMainViewId;

	private static BattleUiControl? _Instance;

	public static BattleUiControl Instance => _Instance;

	protected override bool OnClear()
	{
		OpenedMainViewId = null;
		PreOpenBattleViewId = null;
		Pool.Clear();
		foreach (BattleUiHandleBase value in BattleUiHandleMap.Values)
		{
			value.Clear();
		}
		BattleUiHandleMap.Clear();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		OpenedMainViewId = null;
		PreOpenBattleViewId = null;
		Pool.Clear();
		foreach (BattleUiHandleBase value in BattleUiHandleMap.Values)
		{
			value.Clear();
		}
		BattleUiHandleMap.Clear();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add<int, int, int>(EEventName.RoleLevelUp, OnRoleLevelUp);
		EventSystem.Instance.Add<EOperationType, EOperationType>(EEventName.ShowTypeChange, ShowTypeChange);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenSet, OnFunctionOpenSet);
		EventSystem.Instance.Add<EFunctionType, bool>(EEventName.OnFunctionOpenUpdate, OnFunctionOpenUpdate);
		EventSystem.Instance.Add<Entity>(EEventName.OnRevive, OnRevive);
		EventSystem.Instance.Add<int, GameplayCue, bool, int>(EEventName.CharOnBuffAddUIPrefab, OnAddOrRemoveBuff);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Add(EEventName.OnRefreshOnlineTeamList, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Add(EEventName.OnChangeWalkOrRun, (Delegate)new Action<bool, bool, bool>(OnChangeWalkRun));
		EventSystem.Instance.Add(EEventName.SetImageQuality, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Add(EEventName.SetResolution, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Add(EEventName.SetDisplayMode, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Add(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnFollowShooterPossessed));
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerConfigChanged, (Delegate)new Action<EntityHandle>(OnPlayerFollowerConfigChanged));
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerUnPossessed, (Action)OnFollowShooterUnPossessed);
		EventSystem.Instance.Add(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(OnPlayerFollowerEnableChange));
		EventSystem.Instance.Add<int, bool>(EEventName.GuideGroupOpening, OnGuideGroupOpening);
		EventSystem.Instance.Add(EEventName.DriveFishingShipStateChanged, (Delegate)new Action<bool>(OnDriveFishingShipStateChanged));
		EventSystem.Instance.Add<int, int, bool>(EEventName.BattleUiSpecialSkillEnableChanged, OnSpecialSkillEnableChanged);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Add<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		IReadOnlyList<string> actionNames = BattleUiModel.Instance.ExploreModeData.GetActionNames();
		InputDistributeController.Instance.BindActions(actionNames, OnInputAction);
		BattleUiFormationPanelData formationPanelData = BattleUiModel.Instance.FormationPanelData;
		formationPanelData.RegisterInputHandler(EFormationInputType.Cooperate, CooperationController.Instance.FormationInputHandler);
		formationPanelData.RegisterInputHandler(EFormationInputType.FishActivity, FishingController.Instance.FishingInputHandler);
		formationPanelData.RegisterInputHandler(EFormationInputType.SpringManor, SpringManorController.Instance.SpringManorInputHandler);
		formationPanelData.RegisterInputHandler(EFormationInputType.RoleTower, RoleTowerController.Instance.RoleTowerFormationInputHandler);
		formationPanelData.SetInputType(EFormationInputType.Cooperate);
		InputDistributeController.Instance.BindActions(formationPanelData.GetActionNames(), OnInputChangeRole);
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.Common, OnCommonVisibleChanged);
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.BattleFloat, OnBattleFloatVisibleChanged);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnAddEntity));
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.RoleLevelUp, (Delegate)new Action<int, int, int>(OnRoleLevelUp));
		EventSystem.Instance.Remove(EEventName.ShowTypeChange, (Delegate)new Action<EOperationType, EOperationType>(ShowTypeChange));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenSet, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenSet));
		EventSystem.Instance.Remove(EEventName.OnFunctionOpenUpdate, (Delegate)new Action<EFunctionType, bool>(OnFunctionOpenUpdate));
		EventSystem.Instance.Remove(EEventName.OnRevive, (Delegate)new Action<Entity>(OnRevive));
		EventSystem.Instance.Remove(EEventName.CharOnBuffAddUIPrefab, (Delegate)new Action<int, GameplayCue, bool, int>(OnAddOrRemoveBuff));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Remove(EEventName.OnRefreshOnlineTeamList, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Remove(EEventName.OnChangeWalkOrRun, (Delegate)new Action<bool, bool, bool>(OnChangeWalkRun));
		EventSystem.Instance.Remove(EEventName.SetImageQuality, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Remove(EEventName.SetResolution, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Remove(EEventName.SetDisplayMode, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Remove(EEventName.UIViewPortSizeChanged, (Action)OnViewPortSizeChange);
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerPossessed, (Delegate)new Action<EntityHandle>(OnFollowShooterPossessed));
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerUnPossessed, (Action)OnFollowShooterUnPossessed);
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerEnableChange, (Delegate)new Action<bool>(OnPlayerFollowerEnableChange));
		EventSystem.Instance.Remove(EEventName.OnPlayerFollowerConfigChanged, (Delegate)new Action<EntityHandle>(OnPlayerFollowerConfigChanged));
		EventSystem.Instance.Remove(EEventName.GuideGroupOpening, (Delegate)new Action<int, bool>(OnGuideGroupOpening));
		EventSystem.Instance.Remove(EEventName.DriveFishingShipStateChanged, (Delegate)new Action<bool>(OnDriveFishingShipStateChanged));
		EventSystem.Instance.Remove(EEventName.BattleUiSpecialSkillEnableChanged, (Delegate)new Action<int, int, bool>(OnSpecialSkillEnableChanged));
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnEnterVehicle, OnEnterVehicle);
		EventSystem.Instance.Remove<VehiclePassengerInfo, bool>(EEventName.OnLeaveVehicle, OnLeaveVehicle);
		IReadOnlyList<string> actionNames = BattleUiModel.Instance.ExploreModeData.GetActionNames();
		InputDistributeController.Instance.UnBindActions(actionNames, OnInputAction);
		InputDistributeController.Instance.UnBindActions(BattleUiModel.Instance.FormationPanelData.GetActionNames(), OnInputChangeRole);
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.Common, OnCommonVisibleChanged);
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.BattleFloat, OnBattleFloatVisibleChanged);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)18991, (Action<IMessage, CallbackStatus>)OnAddGuestNotify);
		Net.Instance.Register((ENotifyMessageId)22845, (Action<IMessage, CallbackStatus>)OnRemoveGuestNotify);
		Net.Instance.Register((ENotifyMessageId)17624, (Action<IMessage, CallbackStatus>)OnNewTowerMonsterHpInfoNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)18991);
		Net.Instance.UnRegister((ENotifyMessageId)22845);
		Net.Instance.UnRegister((ENotifyMessageId)17624);
	}

	private static void OnWorldDone()
	{
		BattleUiModel.Instance.OnWorldDone();
		RefreshWorldFormationInputType();
	}

	public static void RefreshWorldFormationInputType()
	{
		BattleUiFormationPanelData formationPanelData = BattleUiModel.Instance.FormationPanelData;
		if (formationPanelData != null)
		{
			if (RoleTowerModel.Instance.InBattle)
			{
				formationPanelData.SetInputType(EFormationInputType.RoleTower);
			}
			else if (FishingModel.Instance.GetShipData().IsShipDriving())
			{
				formationPanelData.SetInputType(EFormationInputType.FishActivity);
			}
			else if (SpringManorModel.Instance.CheckInInstance())
			{
				formationPanelData.SetInputType(EFormationInputType.SpringManor);
			}
			else
			{
				formationPanelData.SetInputType(EFormationInputType.Cooperate);
			}
		}
	}

	private static void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		BattleUiModel.Instance.OnChangeRole(newEntityHandle, oldEntityHandle);
	}

	private static void OnAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		BattleUiModel.Instance.OnAddEntity(handle);
	}

	private static void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		BattleUiModel.Instance.OnRemoveEntity(handle);
	}

	private static void OnRevive(Entity entity)
	{
		if (ObjectSystem.Instance.IsValid((ObjectBase)(object)entity))
		{
			BattleUiModel.Instance.TryBroadcastRevive(((ObjectBase)entity).Id);
		}
	}

	private static void OnRoleLevelUp(int configId, int exp, int level)
	{
		BattleUiModel.Instance.TryBroadcastRoleLevelUpData(configId, exp, level);
	}

	private static void ShowTypeChange(EOperationType last, EOperationType now)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.IsViewOpen(EUiViewName.BattleView) && !Info.Instance.IsMobilePlatform())
		{
			UiManager.Instance.CloseView(EUiViewName.BattleView, (bool _) =>
			{
				UiManager.Instance.OpenView(EUiViewName.BattleView);
			});
		}
		BattleUiModel.Instance.ShowTypeChange(last, now);
	}

	private static void OnFunctionOpenSet(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.RecruitmentDivision || isOpen)
		{
			EventSystem.Instance.Emit(EEventName.OnFirstOpenShopChanged);
		}
	}

	private static void OnFunctionOpenUpdate(EFunctionType functionType, bool isOpen)
	{
		if (functionType == EFunctionType.RecruitmentDivision || isOpen)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.FirstOpenShop, value: true);
			EventSystem.Instance.Emit(EEventName.OnFirstOpenShopChanged);
		}
	}

	private static void OnAddOrRemoveBuff(int entityId, GameplayCue cue, bool isAdd, int handleId)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid && getCurrentEntity.Id == entityId)
		{
			long id = cue.Id;
			if (isAdd)
			{
				FullScreenEffectHandle fullScreenEffectHandle = Instance.AddFullScreenEffect(cue.Path, id);
				UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
				fullScreenEffectHandle.SetFloatParameter("Sprite_X", uiRootItem.Width);
				fullScreenEffectHandle.SetFloatParameter("Sprite_Y", uiRootItem.Height);
			}
			else
			{
				Instance.RemoveFullScreenEffectByUniqueId(id);
			}
		}
	}

	private static void OnFormationLoadCompleted()
	{
		BattleUiModel.Instance.OnFormationLoaded();
	}

	private static void OnChangeWalkRun(bool lastIsWalk, bool isWalk, bool showUi)
	{
		if (!showUi)
		{
			return;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid || !Info.Instance.IsInKeyBoard() || lastIsWalk == isWalk)
		{
			return;
		}
		BattleInputData currentInputData = InputModel.Instance.GetCurrentInputData();
		if (currentInputData == null)
		{
			return;
		}
		string actionNameByInputAction = currentInputData.GetActionNameByInputAction(EInputAction.走跑切换);
		if (actionNameByInputAction != null)
		{
			string text = InputSettingsManager.Instance.GetActionBinding(actionNameByInputAction)?.GetCurrentPlatformKey()?.GetKeyIconPath();
			if (isWalk)
			{
				GenericPromptController.Instance.ShowPromptByCode("ChangeWalk", "<texture=" + text + "/>");
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("ChangeRun", "<texture=" + text + "/>");
			}
		}
	}

	private static void OnViewPortSizeChange()
	{
		BattleUiModel.Instance.UpdateViewPortSize();
	}

	private static void OnPlayerFollowerConfigChanged(EntityHandle follower)
	{
		BattleUiModel.Instance.FormationData.RefreshFollowerConfig(follower);
	}

	private static void OnFollowShooterPossessed(EntityHandle follower)
	{
		BattleUiModel.Instance.FormationData.AddFollower(follower);
	}

	private static void OnFollowShooterUnPossessed()
	{
		BattleUiModel.Instance.FormationData.RemoveFollower();
	}

	private static void OnPlayerFollowerEnableChange(bool isEnable)
	{
		BattleUiModel.Instance.FormationData.ChangePlayerFollowerEnable(isEnable);
	}

	private static void OnGuideGroupOpening(int groupId, bool b)
	{
		if (groupId != BattleUiModel.Instance.PureModeData?.GuideId)
		{
			Instance.TryClosePureMode();
		}
	}

	private static void OnDriveFishingShipStateChanged(bool isDriving)
	{
		BattleUiFormationPanelData formationPanelData = BattleUiModel.Instance.FormationPanelData;
		if (formationPanelData != null)
		{
			if (isDriving)
			{
				formationPanelData.SetInputType(EFormationInputType.FishActivity);
			}
			else
			{
				formationPanelData.SetInputType(EFormationInputType.Cooperate);
			}
		}
	}

	private static void OnSpecialSkillEnableChanged(int entityId, int roleId, bool enable)
	{
		if (roleId == 1407 && enable)
		{
			UiManager.Instance.OpenView(EUiViewName.XiaKongQteView, entityId);
		}
	}

	private static void OnInputAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		BattleUiModel.Instance.ExploreModeData.InputAction(actionName, actionType == InputDistributeDefine.EActionType.Press);
	}

	public void SetFormationActionInputEnabled(bool enabled)
	{
		BattleUiFormationPanelData formationPanelData = BattleUiModel.Instance.FormationPanelData;
		if (formationPanelData != null)
		{
			formationPanelData.ActionInputEnabled = enabled;
		}
	}

	private static void OnInputChangeRole(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		BattleUiFormationPanelData formationPanelData = BattleUiModel.Instance.FormationPanelData;
		if (actionType == InputDistributeDefine.EActionType.Press && formationPanelData != null && formationPanelData.ActionInputEnabled)
		{
			formationPanelData.GetInputHandler()?.Invoke(actionName);
		}
	}

	[AsyncStateMachine(typeof(_003CPreloadBattleViewFromLoading_003Ed__40))]
	public UniTask<bool> PreloadBattleViewFromLoading(bool isSeamlessTravel)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadBattleViewFromLoading_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.isSeamlessTravel = isSeamlessTravel;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadBattleViewFromLoading_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBattleViewFromLoading_003Ed__41))]
	public UniTask<bool> OpenBattleViewFromLoading()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBattleViewFromLoading_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBattleViewFromLoading_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckOpenDungeonMainView_003Ed__42))]
	public UniTask<bool> CheckOpenDungeonMainView()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckOpenDungeonMainView_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckOpenDungeonMainView_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public EUiViewName? GetDungeonToViewName()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeController.Instance.IsInInstance())
		{
			return null;
		}
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType != 0)
			{
				IReadOnlyDictionary<EDungeonSubType, EUiViewName> dungeonToBattleView = DungeonToBattleView;
				value = config.Value;
				if (!dungeonToBattleView.TryGetValue((EDungeonSubType)value.InstSubType, out var value2))
				{
					return null;
				}
				return value2;
			}
		}
		return null;
	}

	public EUiViewName GetMainViewName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType != 0)
			{
				InstanceDungeon value2 = config.Value;
				if (value2.InstSubType != 12 && !GameModeController.Instance.IsInInstance())
				{
					UiModel.Instance.MainViewName = EUiViewName.BattleView;
					return UiModel.Instance.MainViewName;
				}
				EUiViewName mainViewName = GameMainViewStorage.GetMainViewName((EDungeonSubType)value2.InstSubType, (EWorldDungeonSubType)value2.WorldDungeonSubType);
				UiModel.Instance.MainViewName = mainViewName;
				return UiModel.Instance.MainViewName;
			}
		}
		UiModel.Instance.MainViewName = EUiViewName.BattleView;
		return UiModel.Instance.MainViewName;
	}

	public GameMainViewProxy? GetMainViewProxy()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType != 0)
			{
				InstanceDungeon value2 = config.Value;
				if (value2.InstSubType != 12 && !GameModeController.Instance.IsInInstance())
				{
					return null;
				}
				Type mainViewInfo = GameMainViewStorage.GetMainViewInfo((EDungeonSubType)value2.InstSubType, (EWorldDungeonSubType)value2.WorldDungeonSubType);
				if (mainViewInfo == null)
				{
					return null;
				}
				return (GameMainViewProxy)Activator.CreateInstance(mainViewInfo);
			}
		}
		return null;
	}

	public void OpenMainView()
	{
		GameMainViewProxy mainViewProxy = GetMainViewProxy();
		EUiViewName mainViewName = GetMainViewName();
		UiManager.Instance.OpenView(mainViewName, mainViewProxy);
	}

	private static void OnCommonVisibleChanged()
	{
		if (BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.Common))
		{
			ShowHud();
		}
		else
		{
			HideHud();
		}
	}

	private static void ShowHud()
	{
		EventSystem.Instance.Emit(EEventName.ShowHUD);
	}

	private static void HideHud()
	{
		EventSystem.Instance.Emit(EEventName.HideHUD);
	}

	private static void OnBattleFloatVisibleChanged()
	{
		bool childVisible = BattleUiModel.Instance.ChildViewData.GetChildVisible(EBattleUiChild.BattleFloat);
		ULGUIBPLibrary.SetUIRenderable(UiLayer.Instance.GetFloatUnit(ELayerType.BattleFloat, 0), childVisible);
		ULGUIBPLibrary.SetUIRenderable(UiLayer.Instance.GetFloatUnit(ELayerType.BattleFloat, 1), childVisible);
	}

	public FullScreenEffectHandle AddFullScreenEffect(string niagaraPath, long? uniqueId = null)
	{
		return BattleUiModel.Instance.AddFullScreenEffect(niagaraPath, uniqueId);
	}

	public void RemoveFullScreenEffect(FullScreenEffectHandle fullScreenEffectHandle)
	{
		BattleUiModel.Instance.RemoveFullScreenEffect(fullScreenEffectHandle);
	}

	public void RemoveFullScreenEffectByUniqueId(long uniqueId)
	{
		BattleUiModel.Instance.RemoveFullScreenEffectByUniqueId(uniqueId);
	}

	public void SetBattleViewVisible(int disableId)
	{
		if (DisableIdSet.Remove(disableId) && DisableIdSet.Count <= 0)
		{
			BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.UiControl);
		}
	}

	public int SetBattleViewInvisible()
	{
		BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.UiControl);
		DisableId++;
		DisableIdSet.Add(DisableId);
		return DisableId;
	}

	public void FocusToTargetLocation(Vector targetLocation)
	{
		Vector actorLocationProxy = ((Entity)SceneTeamModel.Instance.GetCurrentEntity.Entity).GetComponent<CharacterActorComponent>().ActorLocationProxy;
		BattleUiModel instance = BattleUiModel.Instance;
		CameraController.Instance.MainModel.FightCamera.LogicComponent.PlayCameraRotatorWithCurve(actorLocationProxy, targetLocation, instance.CursorCameraRotatorOffset, instance.CursorCameraRotationTime);
	}

	public void ResetFocus()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			((Entity)getCurrentEntity.Entity).GetComponent<CharacterLockOnComponent>().ResetFocus();
		}
	}

	public void TryOpenPureMode()
	{
		BattleUiPureModeData pureModeData = BattleUiModel.Instance.PureModeData;
		if (pureModeData == null || pureModeData.IsOpen)
		{
			return;
		}
		if (pureModeData.IsSkipConfirmBox)
		{
			pureModeData.IsOpen = true;
			return;
		}
		pureModeData.IsSkipConfirmBoxTmp = false;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.EnterPureMode);
		confirmBoxDataNew.HasToggle = true;
		confirmBoxDataNew.ToggleText = TextConfig.Instance.GetTextById("PlotSkipConfirmToggle");
		confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
		{
			pureModeData.IsSkipConfirmBoxTmp = isSelectOn;
		});
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			pureModeData.IsSkipConfirmBox = pureModeData.IsSkipConfirmBoxTmp;
			pureModeData.IsOpen = true;
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public bool TryClosePureMode()
	{
		BattleUiPureModeData pureModeData = BattleUiModel.Instance.PureModeData;
		if (pureModeData == null)
		{
			return false;
		}
		if (!pureModeData.IsOpen)
		{
			return false;
		}
		pureModeData.IsOpen = false;
		return true;
	}

	private static void OnAddGuestNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AddGuestNotify val = (AddGuestNotify)msg;
		BattleUiModel.Instance.AddGuest(val.GuestId);
	}

	private static void OnRemoveGuestNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		RemoveGuestNotify val = (RemoveGuestNotify)msg;
		BattleUiModel.Instance.RemoveGuest(val.GuestId);
	}

	private static void OnNewTowerMonsterHpInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewTowerMonsterHpInfoNotify notify = (NewTowerMonsterHpInfoNotify)msg;
		BattleUiModel.Instance.TowerMergeHeadStateData?.UpdateTowerMonsterHpInfo(notify);
	}

	public void UpdateTimeDilationSkillButtonState()
	{
		(UiManager.Instance.GetViewByName(EUiViewName.BattleView) as BattleView)?.UpdateTimeDilationButton();
	}

	public void SetFormationKeyHintsVisible(object owner, bool visible)
	{
		BattleUiFormationPanelData? formationPanelData = BattleUiModel.Instance.FormationPanelData;
		if (formationPanelData != null && formationPanelData.SetKeyHintsVisible(owner, visible))
		{
			(UiManager.Instance.GetViewByName(EUiViewName.BattleView) as BattleView)?.RefreshFormationKeyHints();
		}
	}

	public static void OffsetMissionAnchor(float y)
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.BattleView) is BattleView battleView)
		{
			battleView.OffsetMissionAnchor(y);
		}
	}

	public void PlayConcertoExtraEffect(ESkillButtonExtraEffect effectType, float duration = 0f)
	{
		EventSystem.Instance.Emit(EEventName.BattleUiConcertoExtraEffectRefresh, effectType, duration);
	}

	private static void OnEnterVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if (info.IsRolePassenger(control: true))
		{
			if ((int)info.VehicleType == 5)
			{
				BattleUiModel.Instance.MotorcycleData.EnterVehicle(info);
			}
			BattleUiModel.Instance.JoystickData.EnterVehicle(info);
		}
	}

	private static void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (info.IsRolePassenger(control: true))
		{
			BattleUiModel.Instance.MotorcycleData.LeaveVehicle(info);
			BattleUiModel.Instance.JoystickData.LeaveVehicle(info);
		}
	}

	public void TryCreateBattleUiHandle(EBattleUiHandleType handleType)
	{
		if (!BattleUiHandleMap.ContainsKey(handleType) && BattleUiHandleClassMap.TryGetValue(handleType, out Func<BattleUiHandleBase> value))
		{
			BattleUiHandleBase battleUiHandleBase = value();
			battleUiHandleBase.Init();
			BattleUiHandleMap[handleType] = battleUiHandleBase;
		}
	}

	public void TryDestroyBattleUiHandle(EBattleUiHandleType handleType)
	{
		if (BattleUiHandleMap.TryGetValue(handleType, out BattleUiHandleBase value))
		{
			value.Clear();
			BattleUiHandleMap.Remove(handleType);
		}
	}

	public BattleUiHandleBase? GetBattleUiHandle(EBattleUiHandleType handleType)
	{
		if (!BattleUiHandleMap.TryGetValue(handleType, out BattleUiHandleBase value))
		{
			return null;
		}
		return value;
	}

	public static BattleUiControl GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new BattleUiControl();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleUiControl()
	{
		ChangeRoleStat = Stat.Create("[ChangeRole]BattleUiControl", "", "");
		BattleUiHandleClassMap = new Dictionary<EBattleUiHandleType, Func<BattleUiHandleBase>>();
		DungeonToBattleView = new Dictionary<EDungeonSubType, EUiViewName>
		{
			{
				EDungeonSubType.DangoMonopoly,
				EUiViewName.DangoMonopolyMainView
			},
			{
				EDungeonSubType.RogueRes,
				EUiViewName.MapRogueMainView
			},
			{
				EDungeonSubType.RacingBets,
				EUiViewName.RacingBetsMainView
			},
			{
				EDungeonSubType.PhantomArena,
				EUiViewName.PhantomArenaBattleView
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
