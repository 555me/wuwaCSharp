using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.LevelEvents.OpenSystem;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.LevelEvents.OpenSystem;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventOpenSystem : LevelEventBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteOpenView_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelEventOpenSystem _003C_003E4__this;

		public OpenSystemBoard @params;

		public GeneralContext context;

		private OpenSystemBase _003CopenSystem_003E5__2;

		private bool _003CisInteractWait_003E5__3;

		private Awaiter<object?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_033f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_038d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030a: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_057a: Unknown result type (might be due to invalid IL or missing references)
			//IL_057e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0583: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0326: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelEventOpenSystem levelEventOpenSystem = _003C_003E4__this;
			try
			{
				Awaiter<object> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0102;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_035b;
				}
				if (!levelEventOpenSystem.OpenSystemMap.TryGetValue(@params.SystemType, out _003CopenSystem_003E5__2))
				{
					Log.Instance.Error((ELogModule)40, (ELogAuthor)10, "系统类型对应的处理方法未注册", new ReadOnlySpan<(string, object)>(("OpenSystemType", (object)@params.SystemType)));
				}
				else
				{
					if (GameModeModel.Instance.WorldDoneAndLoadingClosed)
					{
						goto IL_016d;
					}
					if (@params.WaitLoading == true)
					{
						levelEventOpenSystem.CreateLoadingPromise();
						val = levelEventOpenSystem.LoadingPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CExecuteOpenView_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_0102;
					}
					Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem] 还未WorldDoneAndLoadingClosed算直接完成", new ReadOnlySpan<(string, object)>(("OpenSystemType", (object)@params.SystemType)));
					levelEventOpenSystem.FinishExecute(value: true);
				}
				goto end_IL_000e;
				IL_0102:
				val.GetResult();
				Log.Instance.Info((ELogModule)122, (ELogAuthor)88, "[LevelEventOpenSystem]Loading完成继续往下执行", default(ReadOnlySpan<(string, object)>));
				goto IL_016d;
				IL_016d:
				EUiViewName? eUiViewName = (levelEventOpenSystem.ViewName = _003CopenSystem_003E5__2.GetViewName(@params, context));
				_003CisInteractWait_003E5__3 = false;
				int? num2 = (context as EntityContext)?.EntityId ?? (context as DynamicInteractContext)?.EntityId;
				if (num2.HasValue && eUiViewName.HasValue)
				{
					PawnInteractNewComponent component = EntitySystem.Instance.GetComponent<PawnInteractNewComponent>(num2.Value);
					if (component == null || !component.CanInteraction)
					{
						TsInteractionUtils.RegisterWaitOpenViewName(eUiViewName.Value);
						_003CisInteractWait_003E5__3 = true;
					}
				}
				if (levelEventOpenSystem.IsAsync)
				{
					if (levelEventOpenSystem.ViewName != EUiViewName.PlotCaptionImageView)
					{
						EventSystem.Instance.Once<EUiViewName, int>(EEventName.OpenView, levelEventOpenSystem.TryCloseLevelLoading);
					}
					UniTaskExtensions.ContinueWith<bool>(_003CopenSystem_003E5__2.ExecuteOpenView(@params, context), (Action<bool>)((bool flag) =>
					{
						if (!flag)
						{
							LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "OpenSystem");
						}
					}));
					Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem]行为打开界面,异步", new ReadOnlySpan<(string, object)>(("SystemType", (object)@params.SystemType)));
					goto IL_043c;
				}
				val2 = _003CopenSystem_003E5__2.ExecuteOpenView(@params, context).GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteOpenView_003Ed__5>(ref val2, ref this);
					return;
				}
				goto IL_035b;
				IL_043c:
				if (!levelEventOpenSystem.ViewName.HasValue)
				{
					Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem] 没有对应界面名算直接完成", new ReadOnlySpan<(string, object)>(("OpenSystemType", (object)@params.SystemType)));
					if (_003CisInteractWait_003E5__3)
					{
						TsInteractionUtils.ClearCurrentOpenViewName();
					}
					LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "OpenSystem");
					levelEventOpenSystem.FinishExecute(value: true);
				}
				else
				{
					levelEventOpenSystem.ActivateNpcPerformance(@params, _003CopenSystem_003E5__2, context);
					if (levelEventOpenSystem.IsAsync)
					{
						Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem] 节点行为配置为异步算直接完成", new ReadOnlySpan<(string, object)>(("OpenSystemType", (object)@params.SystemType)));
						if (_003CisInteractWait_003E5__3)
						{
							TsInteractionUtils.ClearCurrentOpenViewName();
						}
						levelEventOpenSystem.FinishExecute(value: true);
					}
					else
					{
						if (levelEventOpenSystem.ViewName != EUiViewName.PlotCaptionImageView)
						{
							LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "OpenSystem");
						}
						if (@params.SyncOpenSystemBoardFinishTiming == (Nullable)0)
						{
							levelEventOpenSystem.FinishExecute(value: true);
						}
						else if (levelEventOpenSystem.ViewName == EUiViewName.PlotCaptionImageView)
						{
							EventSystem.Instance.Add<EUiViewName>(EEventName.ClosePlotCaptionImageView, levelEventOpenSystem.FinishPromptViewSync);
						}
						else
						{
							EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, levelEventOpenSystem.FinishExecuteSync);
						}
					}
				}
				goto end_IL_000e;
				IL_035b:
				bool result = val2.GetResult();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("SystemType", @params.SystemType);
				buffer[1] = ("IsSuccess", result);
				instance.Info((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem]行为打开界面,同步", (ReadOnlySpan<(string, object)>)buffer);
				if (result)
				{
					goto IL_043c;
				}
				Log.Instance.Info((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem] 执行打开界面失败算直接完成", new ReadOnlySpan<(string, object)>(("OpenSystemType", (object)@params.SystemType)));
				if (_003CisInteractWait_003E5__3)
				{
					TsInteractionUtils.ClearCurrentOpenViewName();
				}
				LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "OpenSystem");
				levelEventOpenSystem.FinishExecute(value: true);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopenSystem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopenSystem_003E5__2 = null;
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

	private EUiViewName? ViewName;

	private readonly Dictionary<ESystemType, OpenSystemBase> OpenSystemMap = new Dictionary<ESystemType, OpenSystemBase>();

	private CustomPromise<object?>? LoadingPromise;

	public LevelEventOpenSystem(int id)
		: base(id)
	{
		OpenSystemMap[(ESystemType)0] = new OpenSystemShopView(this);
		OpenSystemMap[(ESystemType)5] = new OpenSystemInformationView(this);
		OpenSystemMap[(ESystemType)123] = new OpenSystemInformationViewPopup(this);
		OpenSystemMap[(ESystemType)3] = new OpenSystemInstanceEntrance(this);
		OpenSystemMap[(ESystemType)4] = new OpenSystemMingSuTi(this);
		OpenSystemMap[(ESystemType)7] = new OpenSystemCook(this);
		OpenSystemMap[(ESystemType)8] = new OpenSystemFixCook(this);
		OpenSystemMap[(ESystemType)9] = new OpenSystemSynthetic(this);
		OpenSystemMap[(ESystemType)10] = new OpenSystemForging(this);
		OpenSystemMap[(ESystemType)11] = new OpenSystemExpostulation(this);
		OpenSystemMap[(ESystemType)12] = new OpenSystemRoleDescription(this);
		OpenSystemMap[(ESystemType)13] = new OpenSystemTrialRoleDescription(this);
		OpenSystemMap[(ESystemType)14] = new OpenSystemRogueAbilitySelect(this);
		OpenSystemMap[(ESystemType)21] = new OpenSystemTurntableControl(this);
		OpenSystemMap[(ESystemType)20] = new OpenSystemGameSysOpen(this);
		OpenSystemMap[(ESystemType)22] = new OpenSystemInstanceFailure(this);
		OpenSystemMap[(ESystemType)23] = new OpenSystemFeed(this);
		OpenSystemMap[(ESystemType)24] = new OpenSystemSoundAreaPlayInfo(this);
		OpenSystemMap[(ESystemType)15] = new OpenSystemRogueShop(this);
		OpenSystemMap[(ESystemType)54] = new OpenSystemRogueBattleAbilitySelect(this);
		OpenSystemMap[(ESystemType)55] = new OpenSystemRogueBattleShop(this);
		OpenSystemMap[(ESystemType)2] = new OpenSystemContributionLevel(this);
		OpenSystemMap[(ESystemType)1] = new OpenSystemRegionQuest(this);
		OpenSystemMap[(ESystemType)25] = new OpenSystemLordGym(this);
		OpenSystemMap[(ESystemType)44] = new OpenSystemLordGymLordEntranceSelectView(this);
		OpenSystemMap[(ESystemType)26] = new OpenSystemExploreLevel(this);
		OpenSystemMap[(ESystemType)17] = new OpenSystemRoguelikeActivity(this);
		OpenSystemMap[(ESystemType)16] = new OpenSystemRogueEventSelect(this);
		OpenSystemMap[(ESystemType)27] = new OpenSystemConfirmBox(this);
		OpenSystemMap[(ESystemType)28] = new OpenSystemConfirmBox(this);
		OpenSystemMap[(ESystemType)29] = new OpenSystemActivity(this);
		OpenSystemMap[(ESystemType)30] = new OpenSystemActivitySubView(this);
		OpenSystemMap[(ESystemType)31] = new OpenSystemPhotographView(this);
		OpenSystemMap[(ESystemType)18] = new OpenSystemRogueSettlement(this);
		OpenSystemMap[(ESystemType)19] = new OpenSystemRogueTowerTrial(this);
		OpenSystemMap[(ESystemType)32] = new OpenSystemDigitalScreen(this);
		OpenSystemMap[(ESystemType)33] = new OpenSystemChasingMoonMain(this);
		OpenSystemMap[(ESystemType)35] = new OpenSystemDreamLinkLevel(this);
		OpenSystemMap[(ESystemType)34] = new OpenSystemPhonograph(this);
		OpenSystemMap[(ESystemType)37] = new OpenSystemScratchTicketMain(this);
		OpenSystemMap[(ESystemType)36] = new OpenSystemMowBuffDistribute(this);
		OpenSystemMap[(ESystemType)38] = new OpenSystemVersionPreheat(this);
		OpenSystemMap[(ESystemType)39] = new OpenSystemMowingTower(this);
		OpenSystemMap[(ESystemType)45] = new OpenSystemPunishReportSettlement(this);
		OpenSystemMap[(ESystemType)43] = new OpenSystemFragmentMemory(this);
		OpenSystemMap[(ESystemType)46] = new OpenSystemHiddenBossWindow(this);
		OpenSystemMap[(ESystemType)47] = new OpenSystemFishingDock(this);
		OpenSystemMap[(ESystemType)48] = new OpenSystemFishingCage(this);
		OpenSystemMap[(ESystemType)51] = new OpenSystemShipTower(this);
		OpenSystemMap[(ESystemType)50] = new OpenSystemWeeklyRogueToken(this);
		OpenSystemMap[(ESystemType)59] = new OpenSystemRogueBattleAbilitySelect(this);
		OpenSystemMap[(ESystemType)52] = new OpenSystemBossRushBuff(this);
		OpenSystemMap[(ESystemType)60] = new OpenSystemCiacconaChapterEntry(this);
		OpenSystemMap[(ESystemType)61] = new OpenSystemCiacconaChapterView(this);
		OpenSystemMap[(ESystemType)62] = new OpenSystemDangoAbyssView(this);
		OpenSystemMap[(ESystemType)63] = new OpenSystemPhantomArenaChallengeView(this);
		OpenSystemMap[(ESystemType)64] = new OpenSystemShower(this);
		OpenSystemMap[(ESystemType)65] = new OpenSystemQuestReviewMainView(this);
		OpenSystemMap[(ESystemType)66] = new OpenSystemQuestReviewTipsView(this);
		OpenSystemMap[(ESystemType)67] = new OpenSystemMoraleAreaSum(this);
		OpenSystemMap[(ESystemType)68] = new OpenSystemLifePointDraw(this);
		OpenSystemMap[(ESystemType)69] = new OpenSystemGreatSwordSelectView(this);
		OpenSystemMap[(ESystemType)70] = new OpenSystemTrapDefenseMapChange(this);
		OpenSystemMap[(ESystemType)78] = new OpenSystemActivityFunPlay(this);
		OpenSystemMap[(ESystemType)75] = new OpenSystemHonamiShopView(this);
		OpenSystemMap[(ESystemType)72] = new OpenSystemHonamiMainView(this);
		OpenSystemMap[(ESystemType)77] = new OpenSystemHonamiInventoryView(this);
		OpenSystemMap[(ESystemType)73] = new OpenSystemHonamiMascotView(this);
		OpenSystemMap[(ESystemType)74] = new OpenSystemHonamiTalentTreeView(this);
		OpenSystemMap[(ESystemType)76] = new OpenSystemHonamiChooseLevelView(this);
		OpenSystemMap[(ESystemType)84] = new OpenSystemAdmissionStudentCard(this);
		OpenSystemMap[(ESystemType)82] = new OpenSystemTransitionPopupView(this);
		OpenSystemMap[(ESystemType)83] = new OpenSystemInfrBuildSuccessView(this);
		OpenSystemMap[(ESystemType)104] = new OpenVillageInfrMainView(this);
		OpenSystemMap[(ESystemType)105] = new OpenSystemVillageInfrDelivery(this);
		OpenSystemMap[(ESystemType)106] = new OpenSystemVillageInfrBuildSuccessView(this);
		OpenSystemMap[(ESystemType)87] = new OpenSystemWorldMap(this);
		OpenSystemMap[(ESystemType)88] = new OpenSystemRegionalTerminal(this);
		OpenSystemMap[(ESystemType)85] = new OpenSystemMotorcycleDevelop(this);
		OpenSystemMap[(ESystemType)86] = new OpenSystemMotorcycleDiy(this);
		OpenSystemMap[(ESystemType)89] = new OpenSystemGuessJokerGamePlayView(this);
		OpenSystemMap[(ESystemType)90] = new OpenSystemGuessJokerSelectRoleView(this);
		OpenSystemMap[(ESystemType)93] = new OpenSystemDrinksGamePlayView(this);
		OpenSystemMap[(ESystemType)94] = new OpenSystemDrinksSelectRoleView(this);
		OpenSystemMap[(ESystemType)95] = new OpenSystemFurnitureShopView(this);
		OpenSystemMap[(ESystemType)92] = new OpenSystemChangeWeaponExhibitView(this);
		OpenSystemMap[(ESystemType)91] = new OpenSystemChangePhantomExhibitView(this);
		OpenSystemMap[(ESystemType)96] = new OpenSystemTakePhotoView(this);
		OpenSystemMap[(ESystemType)97] = new OpenSystemSpringFestivalBrochureView(this);
		OpenSystemMap[(ESystemType)98] = new OpenSystemSpringFestivalPictureAlbumView(this);
		OpenSystemMap[(ESystemType)99] = new OpenSystemVideoPromptView(this);
		OpenSystemMap[(ESystemType)103] = new OpenSystemTetrisBoardGameEndlessLevel(this);
		OpenSystemMap[(ESystemType)101] = new OpenSystemShowerRhythmSpaceshipInMainStory(this);
		OpenSystemMap[(ESystemType)102] = new OpenSystemDropCatchInMainStory(this);
		OpenSystemMap[(ESystemType)107] = new OpenSystemInteractiveComic(this);
		OpenSystemMap[(ESystemType)108] = new OpenSystemCyberpunkCollaborationVehicleShare(this);
		OpenSystemMap[(ESystemType)109] = new OpenSystemCyberpunkCollaborationVehicleShareInProgress(this);
		OpenSystemMap[(ESystemType)110] = new OpenSystemQuestMultiLineView(this);
		OpenSystemMap[(ESystemType)111] = new OpenSystemQuestMultiLineTipsView(this);
		OpenSystemMap[(ESystemType)112] = new OpenSystemSheriffCriminalIdentityConfirmed(this);
		OpenSystemMap[(ESystemType)113] = new OpenSystemSheriffAnomaly(this);
		OpenSystemMap[(ESystemType)114] = new OpenSystemSheriffMainStoryError(this);
		OpenSystemMap[(ESystemType)115] = new OpenSystemDollShowcaseDelivery(this);
		OpenSystemMap[(ESystemType)117] = new OpenSystemMachineryFactoryTouch(this);
		OpenSystemMap[(ESystemType)116] = new OpenSystemWriteLetter(this);
		OpenSystemMap[(ESystemType)119] = new OpenSystemFoxFailureTips(this);
		OpenSystemMap[(ESystemType)121] = new OpenSystemDangoBrawlSettleVictory(this);
		OpenSystemMap[(ESystemType)122] = new OpenSystemDangoBrawlSettleFailure(this);
		OpenSystemMap[(ESystemType)124] = new OpenSystemDeliverItemProbeCollectibles(this);
		OpenSystemMap[(ESystemType)127] = new OpenSystemDiceNpcBattlePreparation(this);
		OpenSystemMap[(ESystemType)128] = new OpenSystemDiceBattle(this);
		OpenSystemMap[(ESystemType)129] = new OpenSystemPlotLibertyTip(this);
		OpenSystemMap[(ESystemType)134] = new OpenSystemMechaUpgrade(this);
	}

	protected override void OnReset()
	{
		if (EventSystem.Instance.Has(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(FinishExecuteSync)))
		{
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(FinishExecuteSync));
		}
		if (EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, OnWorldDoneAndCloseLoading))
		{
			EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		}
		LoadingPromise = null;
	}

	[AsyncStateMachine(typeof(_003CExecuteOpenView_003Ed__5))]
	private UniTask ExecuteOpenView(OpenSystemBoard @params, GeneralContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOpenView_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.@params = @params;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOpenView_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		OpenSystemBoard val = (OpenSystemBoard)(object)((inParams is OpenSystemBoard) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)37, "[LevelEventOpenSystem]参数类型出错", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ExecuteOpenView(val, context);
		}
	}

	private void CreateLoadingPromise()
	{
		Log.Instance.Info((ELogModule)122, (ELogAuthor)88, "[LevelEventOpenSystem]创建LoadingPromise", default(ReadOnlySpan<(string, object)>));
		LoadingPromise = new CustomPromise<object>();
		if (!EventSystem.Instance.Has(EEventName.WorldDoneAndCloseLoading, OnWorldDoneAndCloseLoading))
		{
			EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		}
	}

	private void OnWorldDoneAndCloseLoading()
	{
		Log.Instance.Info((ELogModule)122, (ELogAuthor)88, "[LevelEventOpenSystem]设置LoadingPromise结果", default(ReadOnlySpan<(string, object)>));
		LoadingPromise?.SetResult((object)null);
	}

	private void ActivateNpcPerformance(OpenSystemBoard @params, OpenSystemBase openSystem, GeneralContext context)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		EUiViewName? viewName = openSystem.GetViewName(@params, context);
		if (!viewName.HasValue)
		{
			return;
		}
		if ((int)@params.SystemType == 31)
		{
			TsInteractionUtils.RegisterOpenViewName(viewName.Value);
			return;
		}
		CommonNpcPerformComponent commonNpcPerformComponent = null;
		int? num = (context as EntityContext)?.EntityId ?? (context as DynamicInteractContext)?.EntityId;
		if (num.HasValue)
		{
			Entity val = EntitySystem.Instance.Get(num.Value);
			commonNpcPerformComponent = ((val != null) ? val.GetComponent<CommonNpcPerformComponent>() : null);
		}
		if (commonNpcPerformComponent != null)
		{
			TsInteractionUtils.RegisterOpenViewName(viewName.Value);
			commonNpcPerformComponent.SetUiOpenPerformance(viewName.Value, @params.BoardId);
		}
	}

	private void FinishExecuteSync(EUiViewName viewName, int viewId)
	{
		EUiViewName? viewName2 = ViewName;
		if (!(viewName != viewName2))
		{
			FinishExecute(value: true);
			EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(FinishExecuteSync));
		}
	}

	private void FinishPromptViewSync(EUiViewName viewName)
	{
		FinishExecute(value: true);
		EventSystem.Instance.Remove<EUiViewName>(EEventName.ClosePlotCaptionImageView, FinishPromptViewSync);
	}

	private void TryCloseLevelLoading(EUiViewName viewName, int viewId)
	{
		EUiViewName? viewName2 = ViewName;
		if (!(viewName != viewName2))
		{
			LevelLoadingController.Instance.CloseLoading(ELoadingReason.Common, "OpenSystem");
		}
	}
}
