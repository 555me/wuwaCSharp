using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FormationController : UiControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenRenameFormationInputView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<ErrorCode> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass25_0 _003C_003E4__this;

			public string input;

			private Awaiter<ErrorCode> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_0078: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass25_0 obj = _003C_003E4__this;
				ErrorCode result2;
				try
				{
					Awaiter<ErrorCode> val;
					if (num != 0)
					{
						val = FormationNetHandler.RenameFormationRequest(obj.formationId, input).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ErrorCode>, _003C_003COpenRenameFormationInputView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					ErrorCode result = val.GetResult();
					if ((int)result == 0)
					{
						obj.onRenameSuccess?.Invoke();
					}
					result2 = result;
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

		public int formationId;

		public Action onRenameSuccess;

		[AsyncStateMachine(typeof(_003C_003COpenRenameFormationInputView_003Eb__0_003Ed))]
		internal UniTask<ErrorCode> _003COpenRenameFormationInputView_003Eb__0(string input)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenRenameFormationInputView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = this;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenRenameFormationInputView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private const bool DEFAULT_USE_FORMATION_3D_VIEW = true;

	private long? FormationViewOpenStartTimeMs;

	private UPrefabAsset? PreloadedFormationUi;

	private string PreloadedFormationUiPath = string.Empty;

	private int FormationUiPreloadId = -1;

	private static FormationController? _Instance;

	public static FormationController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearPreloadedFormationUi();
		BattleTeamModel.Instance.ResetAllSlots();
		return true;
	}

	protected override void OnAddEvents()
	{
		FormationEventBridge.RegisterAll();
	}

	protected override void OnRemoveEvents()
	{
		FormationEventBridge.UnregisterAll();
	}

	protected override void OnRegisterNetEvent()
	{
		FormationNetHandler.RegisterNetEvent();
	}

	protected override void OnUnRegisterNetEvent()
	{
		FormationNetHandler.UnregisterNetEvent();
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.Formation2DView, CanOpenView, "FormationController");
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.Formation3DView, CanOpenView, "FormationController");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.Formation2DView, CanOpenView);
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.Formation3DView, CanOpenView);
	}

	public bool CanOpenView(EUiViewName viewName, object param)
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.Formation2DView) || UiManager.Instance.IsViewOpen(EUiViewName.Formation3DView))
		{
			return true;
		}
		EOpenViewBlockReason eOpenViewBlockReason = FormationValidators.CanOpenFormationViewChain.Run();
		if (eOpenViewBlockReason == EOpenViewBlockReason.None)
		{
			return true;
		}
		FormationValidators.ApplyOpenViewBlockReason(eOpenViewBlockReason);
		return false;
	}

	public void OpenBattleTeamView(int instanceDungeonId, bool isMulti = false, bool isNeedEntrance = true, bool isHideTitle = false, bool? canUseSpecialTrailRole = null)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (!isMulti)
		{
			instance.NeedEntrance = isNeedEntrance;
		}
		bool? flag = canUseSpecialTrailRole;
		if (!flag.HasValue)
		{
			flag = RoleModel.Instance.CanUseSpecialTrialRole(instanceDungeonId);
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId);
		if (!config.HasValue)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam]找不到副本数据，不能打开战前编队", default(ReadOnlySpan<(string, object)>));
			return;
		}
		instance.Context.SetInstanceDungeonId(instanceDungeonId);
		if (instance.Context.IsMultiInstanceDungeon && InstanceDungeonModel.Instance.MatchingPlayerCount() <= 0)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "打开战前编队时，数据已经被清理，操作中止", default(ReadOnlySpan<(string, object)>));
			instance.Context.SetInstanceDungeonId(null);
		}
		else
		{
			InstanceDungeon value = config.Value;
			RealOpenBattleTeamView((EDungeonSubType)value.InstSubType, isHideTitle, flag == true);
		}
	}

	private void RealOpenBattleTeamView(EDungeonSubType instSubType, bool isHideTitle, bool canUseSpecialTrailRole)
	{
		if (instSubType == EDungeonSubType.DarkTide)
		{
			UiManager.Instance.OpenView(EUiViewName.DarkTideBattleTeamView);
			return;
		}
		IEditBattleTeamViewParam param = new IEditBattleTeamViewParam
		{
			IsHideTitle = isHideTitle,
			CanUseSpecialTrailRole = canUseSpecialTrailRole
		};
		UiManager.Instance.OpenView(EUiViewName.BattleTeam2DView, param);
	}

	public void CloseBattleTeamView()
	{
		BattleTeamModel.Instance.ResetAllSlots();
		UiManager.Instance.CloseView(EUiViewName.BattleTeam2DView);
		if (UiManager.Instance.IsViewShow(EUiViewName.BattleTeam2DView))
		{
			UiManager.Instance.CloseView(EUiViewName.BattleTeam2DView);
		}
		UiManager.Instance.CloseView(EUiViewName.DarkTideBattleTeamView);
	}

	public void ExitBattleTeam(bool bRequest = true)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		if (instance.Context.IsMultiInstanceDungeon & bRequest)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam]离开{DungeonId} 副本的战前编队", new ReadOnlySpan<(string, object)>(("{DungeonId}", (object)instance.Context.InstanceDungeonId)));
			InstanceDungeonEntranceController.Instance.LeaveMatchTeamRequest();
		}
		instance.Context.SetInstanceDungeonId(null);
		instance.SetLeaderPlayerId(null);
		if (UiManager.Instance.IsViewShow(EUiViewName.ChatView))
		{
			UiManager.Instance.CloseView(EUiViewName.ChatView, (bool _) =>
			{
				CloseBattleTeamView();
			});
		}
		else if (UiManager.Instance.IsViewShow(EUiViewName.TeamRoleSelectView))
		{
			UiManager.Instance.CloseView(EUiViewName.TeamRoleSelectView, (bool _) =>
			{
				CloseBattleTeamView();
			});
		}
		else if (UiManager.Instance.IsViewShow(EUiViewName.DarkTideBattleSelectRoleView))
		{
			UiManager.Instance.CloseView(EUiViewName.DarkTideBattleSelectRoleView, (bool _) =>
			{
				CloseBattleTeamView();
			});
		}
		else
		{
			CloseBattleTeamView();
		}
	}

	public void SetBattleTeam(int[] roleIdArray)
	{
		BattleTeamModel.Instance.ApplyRoleIdList(roleIdArray, reset: true);
	}

	public void RefreshMainRoleInfo()
	{
		BattleTeamModel.Instance.ChangeMainRoleData();
		FormationModel.Instance.ChangeEditedMainRole();
	}

	public void PreloadFormationUi()
	{
		if (!GetUseFormation3DView())
		{
			ClearPreloadedFormationUi();
			return;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("UiView_TeamB");
		if (string.IsNullOrEmpty(resourcePath))
		{
			return;
		}
		if (PreloadedFormationUiPath == resourcePath)
		{
			UPrefabAsset? preloadedFormationUi = PreloadedFormationUi;
			if ((preloadedFormationUi != null && ((UnrealObject)preloadedFormationUi).IsValid()) || FormationUiPreloadId != -1)
			{
				return;
			}
		}
		ClearPreloadedFormationUi();
		PreloadedFormationUiPath = resourcePath;
		bool isCompleted = false;
		int formationUiPreloadId = ResourceSystem.Instance.LoadAsync<UPrefabAsset>(resourcePath, (Action<UPrefabAsset, string>)((UPrefabAsset? asset, string _) =>
		{
			isCompleted = true;
			FormationUiPreloadId = -1;
			PreloadedFormationUi = asset;
		}), (EResourceLoadPriority)101, "Ui.FormationUi");
		if (!isCompleted)
		{
			FormationUiPreloadId = formationUiPreloadId;
		}
	}

	private void ClearPreloadedFormationUi()
	{
		if (FormationUiPreloadId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(FormationUiPreloadId);
			FormationUiPreloadId = -1;
		}
		PreloadedFormationUi = null;
		PreloadedFormationUiPath = string.Empty;
	}

	public bool GetUseFormation3DView()
	{
		if (Info.Instance.IsLowMemoryDevice)
		{
			return false;
		}
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.UseFormation3DViewV2, defaultValue: true);
	}

	public void SetUseFormation3DView(bool use3dView)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.UseFormation3DViewV2, use3dView);
	}

	public void OpenFormationView(object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		EUiViewName eUiViewName = (GetUseFormation3DView() ? EUiViewName.Formation3DView : EUiViewName.Formation2DView);
		long startTimeMs = DateTimeOffset.Now.ToUnixTimeMilliseconds();
		if (!UiManager.Instance.IsViewOpen(eUiViewName))
		{
			FormationViewOpenStartTimeMs = startTimeMs;
		}
		UiManager.Instance.OpenView(eUiViewName, param, (bool success, int viewId) =>
		{
			if (FormationViewOpenStartTimeMs == startTimeMs)
			{
				FormationViewOpenStartTimeMs = null;
			}
			finishCallback?.Invoke(success, viewId);
		});
	}

	public long? TakeFormationViewOpenStartTimeMs()
	{
		long? formationViewOpenStartTimeMs = FormationViewOpenStartTimeMs;
		FormationViewOpenStartTimeMs = null;
		return formationViewOpenStartTimeMs;
	}

	public void OpenRenameFormationInputView(int formationId, Action? onRenameSuccess = null)
	{
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals4.formationId = formationId;
		CS_0024_003C_003E8__locals4.onRenameSuccess = onRenameSuccess;
		string text = FormationModel.Instance.GetFormationData(CS_0024_003C_003E8__locals4.formationId)?.Name ?? string.Empty;
		string currentDisplayName = (StringUtils.IsEmpty(text) ? (ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_3608949261_Text", (string)null) ?? string.Empty) : text);
		CommonInputViewController.Instance.OpenRenameFormationInputView([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass25_0._003C_003COpenRenameFormationInputView_003Eb__0_003Ed))] (string input) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass25_0._003C_003COpenRenameFormationInputView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ErrorCode>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj.input = input;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass25_0._003C_003COpenRenameFormationInputView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, text, currentDisplayName);
	}

	public static FormationController GetOrCreateInstance()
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
		_Instance = new FormationController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FormationController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
