using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using Aki.Protocol;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using CSharpScript.Game.Utils.Command;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

internal class PlayerFollowerChairHandler : PlayerFollowerSwallowHandler, IPlayerFollowerChairHandler, IPlayerFollowerHandler, IChairPresentationHost
{
	private const string WAIT_REASON = "PlayerFollowerChairHandler.AddFollower";

	private const string SUMMON_FAIL_TIP_TEXT_ID = "Flying_Tip_002";

	private const int CHAIR_SIT_DOWN_TYPE = 1;

	private const int CHAIR_ITEM_ID = 70360001;

	private const int SUMMON_CHAIR_SKILL_ID = 210062;

	private const int SIT_DOWN_COMPLETE_TIMEOUT_MS = 3000;

	private const int CHAIR_CONVERGE_MAX_RETRY_COUNT = 2;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EChairPerformanceState, EKuroSceneInteractionState> ChairPerformanceStateToSceneState = new Dictionary<EChairPerformanceState, EKuroSceneInteractionState>
	{
		{
			EChairPerformanceState.Init,
			(EKuroSceneInteractionState)2
		},
		{
			EChairPerformanceState.Seated,
			(EKuroSceneInteractionState)1
		},
		{
			EChairPerformanceState.StoodUp,
			(EKuroSceneInteractionState)0
		}
	};

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EKuroSceneInteractionState, EChairPerformanceState> SceneStateToChairPerformanceState = new Dictionary<EKuroSceneInteractionState, EChairPerformanceState>
	{
		{
			(EKuroSceneInteractionState)2,
			EChairPerformanceState.Init
		},
		{
			(EKuroSceneInteractionState)1,
			EChairPerformanceState.Seated
		},
		{
			(EKuroSceneInteractionState)0,
			EChairPerformanceState.StoodUp
		}
	};

	private readonly Dictionary<long, WaitEntityTask> WaitEntityTasks = new Dictionary<long, WaitEntityTask>();

	private ChairMonitor? ChairRuntimeMonitor;

	private bool ChairSpaceOccupied;

	private SimpleLevelSequenceActor? ChairOccupiedSequenceActor;

	private AActor? ChairOccupiedSequenceTargetActor;

	private bool OccupiedSequenceKeepStateApplied;

	private ChairRemotePresenter RemotePresenter;

	private int SummonTransactionVersion;

	private readonly ChairSummonEvaluator SummonEvaluator = new ChairSummonEvaluator();

	private EChairPerformanceState? CurChairPerformanceState;

	private EChairPerformanceState? RealChairPerformanceState;

	private Entity? StateReachedListenEntity;

	private int ChairConvergeRetryCount;

	private EChairPerformanceState? PendingChairConvergeState;

	private TimerHandle? ChairConvergeTimer;

	private PD_CharacterControllerDataGroup_C? GoBattleMaterial;

	private int PendingRoleDisableHandle;

	private CharacterActorComponent? PendingRoleActorComp;

	private ITagTask? SitDownCompleteTagTask;

	private ITagTask? SitDownLeaveTagTask;

	private Entity? SitDownLeaveListenEntity;

	private int SitDownLeaveTransactionVersion;

	private TimerHandle? SitDownTimeoutTimer;

	private bool SummonSkillEndListening;

	private Entity? PendingChairEntity;

	private Entity? PendingSitDownPlayerEntity;

	private int PendingSummonTransactionVersion;

	private Action<int, int>? SummonSkillEndCallback;

	private bool IsChairSummonBlockedByPlot;

	private ConditionPassCallback? RestrictConditionCallback;

	private int RestrictConditionGroupId;

	private bool IsLocalEventListening;

	public int OwnerPlayerId { get; private set; }

	public long ChairCreatureDataId { get; set; }

	public bool IsChairShown { get; set; }

	Func<bool> IChairPresentationHost.IsLocalOwner
	{
		get
		{
			return IsLocalOwner;
		}
		set
		{
		}
	}

	Action<Entity, EChairPerformanceState> IChairPresentationHost.ChangeChairPerformanceState
	{
		get
		{
			return ChangeChairPerformanceState;
		}
		set
		{
		}
	}

	Action<Entity, bool> IChairPresentationHost.SetChairPerformanceControlledExternally
	{
		get
		{
			return SetChairPerformanceControlledExternally;
		}
		set
		{
		}
	}

	Action IChairPresentationHost.CleanupCurrentChair
	{
		get
		{
			return CleanupCurrentChair;
		}
		set
		{
		}
	}

	public static PlayerFollowerChairHandler Create(int ownerPlayerId)
	{
		PlayerFollowerChairHandler handler = new PlayerFollowerChairHandler
		{
			OwnerPlayerId = ownerPlayerId
		};
		handler.RemotePresenter = new ChairRemotePresenter(handler);
		PlotModel instance = PlotModel.Instance;
		handler.IsChairSummonBlockedByPlot = instance != null && instance.IsInPlot && instance.PlotConfig.PlotLevel != EPlotLevel.LevelD;
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, handler.OnChairEntityRemoved);
		if (handler.IsLocalOwner())
		{
			EventSystem.Instance.Add<Entity, Vector, bool>(EEventName.AnyCharGravityDirectChanged, handler.OnAnyCharGravityDirectChanged);
			EventSystem.Instance.Add<PlotInfo>(EEventName.PlotNetworkStart, handler.OnPlotNetworkStart);
			EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, handler.OnPlotNetworkEnd);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, handler.OnChangeRole);
			EventSystem.Instance.Add(EEventName.ScenePlayerChanged, (Action)handler.OnObserverChanged);
			EventSystem.Instance.Add(EEventName.ReConnectSuccess, (Action)handler.OnReconnectSuccess);
			handler.IsLocalEventListening = true;
			handler.RegisterRestrictCondition();
			string effectPath = EffectUtil.GetEffectPath("GoBattleMaterial");
			ResourceSystem.Instance.LoadAsync<PD_CharacterControllerDataGroup_C>(effectPath, (Action<PD_CharacterControllerDataGroup_C, string>)((PD_CharacterControllerDataGroup_C? effect, string path) =>
			{
				if (effect != null)
				{
					handler.GoBattleMaterial = effect;
				}
			}), 100, "js_undefined");
		}
		return handler;
	}

	private PlayerFollowerChairHandler()
	{
	}

	public bool IsLocalOwner()
	{
		int num = CreatureModel.Instance?.GetPlayerId() ?? 0;
		if (num <= 0)
		{
			return true;
		}
		return OwnerPlayerId == num;
	}

	private bool IsPlayerInAbnormalGravity()
	{
		WorldEntity? worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		CharacterMoveComponent characterMoveComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterMoveComponent>() : null);
		if (characterMoveComponent == null)
		{
			return false;
		}
		return !characterMoveComponent.IsStandardGravity;
	}

	private bool CanSummonChair()
	{
		string text = null;
		if (IsPlayerInAbnormalGravity())
		{
			text = "当前处于非常规重力";
		}
		else if (IsChairSummonBlockedByPlot)
		{
			text = "当前处于非 D 级剧情";
		}
		if (text == null)
		{
			return true;
		}
		Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] " + text + ", 禁止召唤椅子", default(ReadOnlySpan<(string, object)>));
		ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
		return false;
	}

	private void OnAnyCharGravityDirectChanged(Entity entity, Vector newGravityDirect, bool isStandardGravity)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		if (worldEntity != null && (object)worldEntity == entity && !isStandardGravity)
		{
			RecallChair("PlayerFollowerChairHandler.GravityChanged");
		}
	}

	private void OnPlotNetworkStart(PlotInfo plotInfo)
	{
		IsChairSummonBlockedByPlot = plotInfo.PlotLevel != EPlotLevel.LevelD;
		if (IsChairSummonBlockedByPlot)
		{
			RecallChair("PlayerFollowerChairHandler.EnterPlot");
		}
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		IsChairSummonBlockedByPlot = false;
	}

	private void RegisterRestrictCondition()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(70360001).Value;
		int restrictConditionGroupId = value.RestrictConditionGroupId;
		if (restrictConditionGroupId > 0)
		{
			ConditionPassCallback conditionPassCallback = new ConditionPassCallback(OnRestrictConditionCallback);
			if (LevelConditionRegistry.Instance.RegisterConditionGroup(restrictConditionGroupId, conditionPassCallback))
			{
				RestrictConditionGroupId = restrictConditionGroupId;
				RestrictConditionCallback = conditionPassCallback;
			}
		}
	}

	private void UnregisterRestrictCondition()
	{
		if (RestrictConditionGroupId > 0 && RestrictConditionCallback != null)
		{
			LevelConditionRegistry.Instance.UnRegisterConditionGroup(RestrictConditionGroupId, RestrictConditionCallback);
			RestrictConditionGroupId = 0;
			RestrictConditionCallback = null;
		}
	}

	private void OnRestrictConditionCallback(object[]? parameters)
	{
		RecallChair("PlayerFollowerChairHandler.RestrictCondition");
	}

	private void RecallChair(string reason)
	{
		if (ChairCreatureDataId > 0)
		{
			HideChair(reason);
		}
	}

	public override bool HasFollower(long creatureDataId)
	{
		return ChairCreatureDataId == creatureDataId;
	}

	public long GetChairCreatureDataId()
	{
		return ChairCreatureDataId;
	}

	private bool IsMySummonedChair(Entity chairEntity)
	{
		if (ChairCreatureDataId <= 0)
		{
			return false;
		}
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
		if (worldEntity != null)
		{
			return (object)worldEntity == chairEntity;
		}
		return false;
	}

	public bool IsSummonedChairSitDownNotSettled(Entity chairEntity)
	{
		if (!IsMySummonedChair(chairEntity))
		{
			return false;
		}
		return RealChairPerformanceState != EChairPerformanceState.Seated;
	}

	public bool IsSummonedChairManualSitBlocked(Entity chairEntity)
	{
		if (!IsMySummonedChair(chairEntity))
		{
			return false;
		}
		if (IsChairShown)
		{
			return RealChairPerformanceState != EChairPerformanceState.StoodUp;
		}
		return false;
	}

	public bool IsChairSpaceOccupied(Entity chairEntity)
	{
		if (!IsMySummonedChair(chairEntity))
		{
			return false;
		}
		return ChairSpaceOccupied;
	}

	public void SetChairSpaceOccupied(Entity chairEntity, bool occupied, AActor? triggerActor = null, AActor? currentOccupantActor = null)
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		if (IsMySummonedChair(chairEntity))
		{
			bool chairSpaceOccupied = ChairSpaceOccupied;
			ChairSpaceOccupied = occupied;
			if (chairSpaceOccupied != occupied)
			{
				UpdateChairOccupiedSequence(chairEntity, occupied);
			}
			AActor val = ((triggerActor != null && ((UnrealObject)triggerActor).IsValid()) ? triggerActor : null);
			AActor val2 = ((currentOccupantActor != null && ((UnrealObject)currentOccupantActor).IsValid()) ? currentOccupantActor : null);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray10<(string, object)> buffer = default;
			buffer[0] = ("ChairId", ((ObjectBase)chairEntity).Id);
			buffer[1] = ("ChairCreatureDataId", ChairCreatureDataId);
			buffer[2] = ("Occupied", occupied);
			buffer[3] = ("Previous", chairSpaceOccupied);
			buffer[4] = ("TriggerActor", val);
			buffer[5] = ("TriggerActorName", (val != null) ? ((UnrealUObject)val).GetName() : null);
			ref(string, object) reference = ref buffer[6];
			object item;
			UClassStackOnlyPtr val3;
			if (val == null)
			{
				item = null;
			}
			else
			{
				val3 = ((UnrealUObject)val).GetClass();
				item = val3.GetName();
			}
			reference = ("TriggerActorClass", item);
			buffer[7] = ("CurrentOccupantActor", val2);
			buffer[8] = ("CurrentOccupantActorName", (val2 != null) ? ((UnrealUObject)val2).GetName() : null);
			ref(string, object) reference2 = ref buffer[9];
			object item2;
			if (val2 == null)
			{
				item2 = null;
			}
			else
			{
				val3 = ((UnrealUObject)val2).GetClass();
				item2 = val3.GetName();
			}
			reference2 = ("CurrentOccupantActorClass", item2);
			instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.SetChairSpaceOccupied] 椅子空间占用状态", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void UpdateChairOccupiedSequence(Entity chairEntity, bool occupied)
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected Obj, but got Unknown
		if (!IsLocalOwner() || !IsChairShown || !((ObjectBase)chairEntity).Valid || !IsMySummonedChair(chairEntity) || (RealChairPerformanceState ?? CurChairPerformanceState) != EChairPerformanceState.StoodUp)
		{
			return;
		}
		ULevelSequence val = GetChairConfig(chairEntity)?.OccupiedSequence;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子占用表现 Sequence 不可用", new ReadOnlySpan<(string, object)>(("ChairId", (object)((ObjectBase)chairEntity).Id)));
			return;
		}
		if (!OccupiedSequenceKeepStateApplied)
		{
			OccupiedSequenceKeepStateApplied = true;
			ForceSequenceKeepState(val);
		}
		AActor val2 = chairEntity.GetComponent<SceneItemActorComponent>()?.GetInteractionMainActor();
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子占用表现 Sequence 目标预制体 Actor 不可用", new ReadOnlySpan<(string, object)>(("ChairId", (object)((ObjectBase)chairEntity).Id)));
			return;
		}
		bool flag = ChairOccupiedSequenceActor == null || !ChairOccupiedSequenceActor.IsDirectorValid() || ChairOccupiedSequenceTargetActor != val2;
		if (flag)
		{
			ClearChairOccupiedSequence();
			ChairOccupiedSequenceActor = new SimpleLevelSequenceActor(val);
		}
		ALevelSequenceActor val3 = ChairOccupiedSequenceActor?.GetSequenceActor();
		if (val3 == null || !((UnrealObject)val3).IsValid())
		{
			return;
		}
		UMovieSceneSequencePlayer val4 = ChairOccupiedSequenceActor?.GetPlayer();
		if (val4 == null || !((UnrealObject)val4).IsValid())
		{
			return;
		}
		UMovieScene movieScene = val.GetMovieScene();
		if (movieScene == null)
		{
			return;
		}
		if (flag)
		{
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroSceneInteractionActorSystem.StaticClass()));
			UKuroSceneInteractionActorSystem val5 = (UKuroSceneInteractionActorSystem)(object)((subsystem is UKuroSceneInteractionActorSystem) ? subsystem : null);
			if (val5 == null || !((UnrealObject)val5).IsValid())
			{
				ClearChairOccupiedSequence();
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子占用表现 Sequence 初始化失败, 场景交互子系统不可用", new ReadOnlySpan<(string, object)>(("ChairId", (object)((ObjectBase)chairEntity).Id)));
				return;
			}
			if (val4.IsPlaying())
			{
				val4.Pause();
			}
			val3.ResetBindings();
			val5.SetSequenceWithTargetLevelActor(val3, val, val2);
			ChairOccupiedSequenceTargetActor = val2;
			int occupiedSequenceResolvedBindings = GetOccupiedSequenceResolvedBindings(val, val4, includeDetails: false, out var _);
			int num = movieScene.ObjectBindings.Num();
			if (occupiedSequenceResolvedBindings <= 0 || occupiedSequenceResolvedBindings != num)
			{
				GetOccupiedSequenceResolvedBindings(val, val4, includeDetails: true, out var bindingDetails2);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("ChairId", ((ObjectBase)chairEntity).Id);
				buffer[1] = ("Sequence", UKismetSystemLibrary.GetPathName((UObject)(object)val));
				buffer[2] = ("TargetLevel", UKismetSystemLibrary.GetPathName((UObject)(object)val2.GetLevel()));
				buffer[3] = ("ResolvedBindingCount", occupiedSequenceResolvedBindings);
				buffer[4] = ("TotalBindingCount", num);
				buffer[5] = ("Bindings", bindingDetails2);
				instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子占用表现 Sequence 播放前绑定未完整解析", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (val4.IsPlaying())
		{
			val4.Pause();
		}
		if (!occupied && val4.GetCurrentTime().Time.FrameNumber.Value == 0)
		{
			val4.SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
			{
				Frame = val4.GetEndTime().Time,
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)1
			});
		}
		if (occupied)
		{
			val4.Play();
		}
		else
		{
			val4.PlayReverse();
		}
	}

	private void ClearChairOccupiedSequence()
	{
		ChairOccupiedSequenceActor?.Clear();
		ChairOccupiedSequenceActor = null;
		ChairOccupiedSequenceTargetActor = null;
	}

	private void ResetChairOccupiedSequence()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		UMovieSceneSequencePlayer val = ChairOccupiedSequenceActor?.GetPlayer();
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
			{
				Frame = val.GetStartTime().Time,
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)1
			});
			val.StopAtCurrentTime();
		}
		ClearChairOccupiedSequence();
	}

	private void FinishChairOccupiedSequence()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		UMovieSceneSequencePlayer val = ChairOccupiedSequenceActor?.GetPlayer();
		if (val != null && ((UnrealObject)val).IsValid() && val.IsPlaying())
		{
			FFrameTime frame = (ChairSpaceOccupied ? val.GetEndTime().Time : val.GetStartTime().Time);
			val.SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
			{
				Frame = frame,
				PositionType = (EMovieScenePositionType)0,
				UpdateMethod = (EUpdatePositionMethod)1
			});
			val.StopAtCurrentTime();
			Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子状态切换, 占用半透渐变已推进至终态并停止", new ReadOnlySpan<(string, object)>(("Occupied", (object)ChairSpaceOccupied)));
		}
	}

	private static bool IsSitStandStateSwitch(EChairPerformanceState? from, EChairPerformanceState to)
	{
		bool num = from == EChairPerformanceState.Seated || from == EChairPerformanceState.StoodUp;
		bool flag = to == EChairPerformanceState.Seated || to == EChairPerformanceState.StoodUp;
		return num & flag;
	}

	private static void ForceSequenceKeepState(ULevelSequence sequence)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		((UMovieSceneSequence)sequence).DefaultCompletionMode = (EMovieSceneCompletionMode)0;
		UMovieScene movieScene = sequence.GetMovieScene();
		if (movieScene == null)
		{
			return;
		}
		ApplyKeepStateToTracks(UKuroSequenceRuntimeFunctionLibrary.GetMasterTracks((UMovieSceneSequence)(object)sequence));
		TArray<FMovieSceneBinding> objectBindings = movieScene.ObjectBindings;
		for (int i = 0; i < objectBindings.Num(); i++)
		{
			FMovieSceneBinding val = objectBindings.Get(i);
			if (!((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null))
			{
				FSequencerBindingRuntimeProxy val2 = UKuroSequenceRuntimeFunctionLibrary.FindBindingById((UMovieSceneSequence)(object)sequence, val.ObjectGuid);
				if (!((UnrealScriptStructProxy)(object)val2 == (UnrealScriptStructProxy)null))
				{
					ApplyKeepStateToTracks(UKuroSequenceRuntimeFunctionLibrary.GetTracks(ref val2));
				}
			}
		}
		UKuroSequenceRuntimeFunctionLibrary.ResetMovieSceneCompiledData((UMovieSceneSequence)(object)sequence);
	}

	private static void ApplyKeepStateToTracks(TArray<UMovieSceneTrack>? tracks)
	{
		if (tracks == null)
		{
			return;
		}
		for (int i = 0; i < tracks.Num(); i++)
		{
			TArray<UMovieSceneSection> sections = UKuroSequenceRuntimeFunctionLibrary.GetSections(tracks.Get(i));
			if (sections != null)
			{
				for (int j = 0; j < sections.Num(); j++)
				{
					sections.Get(j).SetCompletionMode((EMovieSceneCompletionMode)0);
				}
			}
		}
	}

	private static int GetOccupiedSequenceResolvedBindings(ULevelSequence sequence, UMovieSceneSequencePlayer player, bool includeDetails, out string bindingDetails)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		bindingDetails = string.Empty;
		UMovieScene movieScene = sequence.GetMovieScene();
		if (movieScene == null)
		{
			return 0;
		}
		List<string> list = (includeDetails ? new List<string>() : null);
		int num = 0;
		TArray<FMovieSceneBinding> objectBindings = movieScene.ObjectBindings;
		for (int i = 0; i < objectBindings.Num(); i++)
		{
			FMovieSceneBinding val = objectBindings.Get(i);
			if ((UnrealScriptStructProxy)(object)val == (UnrealScriptStructProxy)null)
			{
				continue;
			}
			FMovieSceneObjectBindingID val2 = new FMovieSceneObjectBindingID
			{
				SequenceID = 0,
				Guid = val.ObjectGuid
			};
			TArray<UObject> boundObjects = player.GetBoundObjects(val2);
			List<string> list2 = (includeDetails ? new List<string>() : null);
			bool flag = false;
			if (boundObjects != null)
			{
				Enumerator<UObject> enumerator = boundObjects.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						UObject current = enumerator.Current;
						if (current != null && ((UnrealObject)current).IsValid())
						{
							flag = true;
							if (!includeDetails)
							{
								break;
							}
							list2?.Add(UKismetSystemLibrary.GetPathName(current));
						}
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
				}
			}
			if (flag)
			{
				num++;
			}
			if (list != null && list2 != null)
			{
				string text = (flag ? string.Join(",", list2) : "Unresolved");
				list.Add(val.BindingName + ":[" + text + "]");
			}
		}
		bindingDetails = ((list != null) ? string.Join(";", list) : string.Empty);
		return num;
	}

	public override IReceiver<ICommandTypeAddFollower> AddFollowerReceiver()
	{
		return new Receiver<ICommandTypeAddFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeAddFollower> param) =>
			{
				PlayerFollowerInfo playerFollowerInfo = ((TCommandHandleParamsAddFollower)param).PlayerFollowerInfo;
				WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(playerFollowerInfo.CreatureDataId)?.Entity;
				if ((ChairCreatureDataId != playerFollowerInfo.CreatureDataId || (object)StateReachedListenEntity != worldEntity || worldEntity == null || !((ObjectBase)worldEntity).Valid) && !WaitEntityTasks.ContainsKey(playerFollowerInfo.CreatureDataId))
				{
					WaitEntityTask waitEntityTask = WaitEntityTask.Create("PlayerFollowerChairHandler.AddFollower", playerFollowerInfo.CreatureDataId, (bool? result) =>
					{
						WaitEntityTasks.Remove(playerFollowerInfo.CreatureDataId);
						if (result == true)
						{
							WorldEntity worldEntity2 = CreatureModel.Instance?.GetEntity(playerFollowerInfo.CreatureDataId)?.Entity;
							if (worldEntity2 != null)
							{
								DecorationFollowerComponent component = ((Entity)worldEntity2).GetComponent<DecorationFollowerComponent>();
								if (component != null && component.IsChair)
								{
									if (ChairCreatureDataId > 0 && ChairCreatureDataId != playerFollowerInfo.CreatureDataId)
									{
										CleanupCurrentChair();
									}
									ChairCreatureDataId = playerFollowerInfo.CreatureDataId;
									SetChairPerformanceControlledExternally((Entity)(object)worldEntity2, controlled: true);
									ChangeChairPerformanceState((Entity)(object)worldEntity2, EChairPerformanceState.Init);
									CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity2, enable: false, "PlayerFollowerChairHandler.InitHide");
								}
							}
						}
					}, 90000, checkExist: false, waitUntil: true);
					if (waitEntityTask != null)
					{
						WaitEntityTasks[playerFollowerInfo.CreatureDataId] = waitEntityTask;
					}
				}
			}
		};
	}

	public void TryStartRemoteVisibilityByChairEntity(Entity chairEntity)
	{
		RemotePresenter.TryStartRemoteVisibilityByChairEntity(chairEntity);
		if (!ChairPresentationNet.ApplyCachedPresentation(OwnerPlayerId, ChairCreatureDataId, this))
		{
			RemotePresenter.TryRestoreFromEntityState(chairEntity);
		}
	}

	public void TryRebindLocalChairEntity(Entity chairEntity)
	{
		if (ChairCreatureDataId > 0 && chairEntity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() == ChairCreatureDataId && StateReachedListenEntity != chairEntity)
		{
			StopMonitor();
			IsChairShown = false;
			SetChairPerformanceControlledExternally(chairEntity, controlled: true);
			ChangeChairPerformanceState(chairEntity, EChairPerformanceState.Init);
			CreatureController.Instance.SetEntityEnable(chairEntity, enable: false, "PlayerFollowerChairHandler.RebindLocalChair");
		}
	}

	public void OnRemoteChairPresentationNotify(long chairCreatureDataId, bool isShow, Vector? location, Rotator? rotation)
	{
		RemotePresenter.OnRemotePresentationNotify(chairCreatureDataId, isShow, location, rotation);
	}

	public override IReceiver<ICommandTypeRemoveFollower> RemoveFollowerReceiver()
	{
		return new Receiver<ICommandTypeRemoveFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeRemoveFollower> param) =>
			{
				long creatureDataId = ((TCommandHandleParamsRemoveFollower)param).CreatureDataId;
				if (ChairCreatureDataId == creatureDataId)
				{
					if (IsChairShown)
					{
						ReportChairPresentation(isShow: false, "PlayerFollowerChairHandler.RemoveFollower");
					}
					InvalidateSummonTransaction();
					ClearSitDownWaiters();
					StopListenSummonSkillEnd();
					StopListenSitDownLeave();
					RemotePresenter.StopRemoteVisibility();
					RestorePendingRole();
					SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.RemoveFollower");
					ExitSitDown();
					StopMonitor();
					WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(creatureDataId)?.Entity;
					if (worldEntity != null)
					{
						ChangeChairPerformanceState((Entity)(object)worldEntity, EChairPerformanceState.Init);
						SetChairPerformanceControlledExternally((Entity)(object)worldEntity, controlled: false);
					}
					StopListenStateReached();
					ClearChairOccupiedSequence();
					IsChairShown = false;
					ChairCreatureDataId = 0L;
					CurChairPerformanceState = null;
					RealChairPerformanceState = null;
				}
				if (WaitEntityTasks.TryGetValue(creatureDataId, out var value))
				{
					value.Cancel();
					WaitEntityTasks.Remove(creatureDataId);
				}
			}
		};
	}

	private void ExitSitDown(Entity? removingChairEntity = null, Entity? playerEntity = null)
	{
		if (playerEntity == null)
		{
			playerEntity = (Entity?)(object)SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		}
		CharacterActionComponent characterActionComponent = ((playerEntity != null) ? playerEntity.GetComponent<CharacterActionComponent>() : null);
		characterActionComponent?.ReleaseSummonSitDownLock("PlayerFollowerChairHandler.ExitSitDown");
		if (characterActionComponent == null || !characterActionComponent.IsSitDown)
		{
			return;
		}
		if (characterActionComponent.Chair != null)
		{
			if (!IsMySummonedChair(characterActionComponent.Chair))
			{
				return;
			}
		}
		else if (removingChairEntity == null || !IsMySummonedChair(removingChairEntity))
		{
			return;
		}
		characterActionComponent.PreLeaveSitDownAction("PlayerFollowerChairHandler.RemoveFollower");
	}

	public void ExitSitDownDueToOverlap()
	{
		ExitSitDown();
	}

	public void ExitSitDownDueToPlayerMove()
	{
		ExitSitDown();
	}

	public void RecallChairDueToTickGroundCheck()
	{
		RecallChair("PlayerFollowerChairHandler.TickGroundCheck");
	}

	public void HideChairDueToLeaveRange(Entity chairEntity, int transactionVersion)
	{
		if (transactionVersion == SummonTransactionVersion && IsChairShown && IsMySummonedChair(chairEntity))
		{
			HideChair("PlayerFollowerChairHandler.AutoHide");
		}
	}

	public void CleanupCurrentChair()
	{
		if (ChairCreatureDataId > 0)
		{
			long chairCreatureDataId = ChairCreatureDataId;
			if (IsChairShown)
			{
				ReportChairPresentation(isShow: false, "PlayerFollowerChairHandler.CleanupCurrentChair");
			}
			RemotePresenter.StopRemoteVisibility();
			if (IsLocalOwner())
			{
				InvalidateSummonTransaction();
				ClearSitDownWaiters();
				StopListenSummonSkillEnd();
				StopListenSitDownLeave();
				RestorePendingRole();
				SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.CleanupCurrentChair");
				ExitSitDown();
				StopMonitor();
			}
			WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
			if (worldEntity != null)
			{
				ChangeChairPerformanceState((Entity)(object)worldEntity, EChairPerformanceState.Init);
				SetChairPerformanceControlledExternally((Entity)(object)worldEntity, controlled: false);
				CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: false, "PlayerFollowerChairHandler.ReplaceHide");
			}
			StopListenStateReached();
			ClearChairOccupiedSequence();
			IsChairShown = false;
			ChairCreatureDataId = 0L;
			CurChairPerformanceState = null;
			RealChairPerformanceState = null;
			ChairPresentationNet.RemoveSnapshot(OwnerPlayerId, chairCreatureDataId);
		}
	}

	private void OnChairEntityRemoved(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Entity stateReachedListenEntity = StateReachedListenEntity;
		if (stateReachedListenEntity == null || (object)handle.Entity != stateReachedListenEntity || !IsMySummonedChair(stateReachedListenEntity))
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", ChairCreatureDataId);
		buffer[1] = ("RemoveType", removeType);
		instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子实体被直接移除, 清理坐下与召唤状态", (ReadOnlySpan<(string, object)>)buffer);
		if (IsLocalOwner())
		{
			if (IsChairShown)
			{
				ReportChairPresentation(isShow: false, "PlayerFollowerChairHandler.ChairEntityRemoved");
			}
			InvalidateSummonTransaction();
			ClearSitDownWaiters();
			StopListenSummonSkillEnd();
			StopListenSitDownLeave();
			RestorePendingRole();
			SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.ChairEntityRemoved");
			ExitSitDown(stateReachedListenEntity);
			StopMonitor();
		}
		RemotePresenter.StopRemoteVisibility();
		StopListenStateReached();
		ClearChairOccupiedSequence();
		IsChairShown = false;
		CurChairPerformanceState = null;
		RealChairPerformanceState = null;
	}

	public override void OnClear()
	{
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnChairEntityRemoved);
		if (IsLocalEventListening)
		{
			EventSystem.Instance.Remove<Entity, Vector, bool>(EEventName.AnyCharGravityDirectChanged, OnAnyCharGravityDirectChanged);
			EventSystem.Instance.Remove<PlotInfo>(EEventName.PlotNetworkStart, OnPlotNetworkStart);
			EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Remove(EEventName.ScenePlayerChanged, (Action)OnObserverChanged);
			EventSystem.Instance.Remove(EEventName.ReConnectSuccess, (Action)OnReconnectSuccess);
			IsLocalEventListening = false;
		}
		UnregisterRestrictCondition();
		RemotePresenter.StopRemoteVisibility();
		if (IsLocalOwner())
		{
			InvalidateSummonTransaction();
			ClearSitDownWaiters();
			StopListenSummonSkillEnd();
			StopListenSitDownLeave();
			RestorePendingRole();
			SceneTeamModel instance = SceneTeamModel.Instance;
			if (instance != null)
			{
				EntityHandle? getCurrentEntity = instance.GetCurrentEntity;
				if (getCurrentEntity != null)
				{
					WorldEntity? entity = getCurrentEntity.Entity;
					if (entity != null)
					{
						((Entity)entity).GetComponent<CharacterActionComponent>()?.ReleaseSummonSitDownLock("PlayerFollowerChairHandler.OnClear");
					}
				}
			}
			ExitSitDown();
			SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.OnClear");
			StopMonitor();
		}
		SummonEvaluator.Dispose();
		ResetChairOccupiedSequence();
		ChairCreatureDataId = 0L;
		IsChairShown = false;
		CurChairPerformanceState = null;
		RealChairPerformanceState = null;
		IsChairSummonBlockedByPlot = false;
		StopListenStateReached();
		foreach (WaitEntityTask value in WaitEntityTasks.Values)
		{
			value.Cancel();
		}
		WaitEntityTasks.Clear();
	}

	public void SummonChair()
	{
		if (!ChairSummonEvaluator.DebugDraw)
		{
			SummonEvaluator.StopDebugDraw();
		}
		if (!CanSummonChair())
		{
			return;
		}
		if (ChairCreatureDataId <= 0)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子实体尚未就绪, 无法召唤", default(ReadOnlySpan<(string, object)>));
			return;
		}
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
		if (worldEntity == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 召唤时找不到椅子实体", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)ChairCreatureDataId)));
			return;
		}
		ChairFollowerConfig chairConfig = GetChairConfig((Entity)(object)worldEntity);
		if (chairConfig == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子实体缺少配置组件或类型非椅子, 无法召唤", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (!chairConfig.IsLoaded)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子配置尚未加载完成, 跳过本次召唤", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (IsBlockedByExistingChair((Entity)(object)worldEntity, chairConfig))
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 范围内已存在椅子, 本次召唤直接失败", default(ReadOnlySpan<(string, object)>));
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
			return;
		}
		IChairSummonResult chairSummonResult = EvaluateSummonLocation((Entity)(object)worldEntity, chairConfig);
		if (chairSummonResult != null)
		{
			if (IsChairShown)
			{
				Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子已召唤, 先立刻隐藏再重新召唤", default(ReadOnlySpan<(string, object)>));
				HideChair("PlayerFollowerChairHandler.ReSummonHide");
			}
			InvalidateSummonTransaction();
			ClearSitDownWaiters();
			StopListenSummonSkillEnd();
			StopListenSitDownLeave();
			RestorePendingRole();
			WorldEntity worldEntity2 = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
			CharacterActorComponent characterActorComponent = ((worldEntity2 != null) ? ((Entity)worldEntity2).GetComponent<CharacterActorComponent>() : null);
			if (worldEntity2 == null || characterActorComponent == null)
			{
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 缺少玩家组件, 无法召唤自动坐下", default(ReadOnlySpan<(string, object)>));
				ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
				return;
			}
			int num = ++SummonTransactionVersion;
			PendingRoleActorComp = characterActorComponent;
			PendingRoleDisableHandle = characterActorComponent.DisableActor("PlayerFollowerChairHandler.SummonChairHideRole");
			PlaceChair((Entity)(object)worldEntity, chairSummonResult);
			PendingChairEntity = (Entity?)(object)worldEntity;
			PendingSitDownPlayerEntity = (Entity?)(object)worldEntity2;
			PendingSummonTransactionVersion = num;
			StartListenSummonSkillEnd((Entity)(object)worldEntity2, num);
		}
	}

	private void StartListenSummonSkillEnd(Entity playerEntity, int transactionVersion)
	{
		if (!SummonSkillEndListening)
		{
			SummonSkillEndCallback = (int entityId, int skillId) =>
			{
				OnSummonSkillEnd(entityId, skillId, transactionVersion);
			};
			EventSystem.Instance.AddWithTarget(playerEntity, EEventName.OnSkillEnd, SummonSkillEndCallback);
			SummonSkillEndListening = true;
		}
	}

	private void StopListenSummonSkillEnd()
	{
		if (SummonSkillEndListening)
		{
			Entity? pendingSitDownPlayerEntity = PendingSitDownPlayerEntity;
			if (pendingSitDownPlayerEntity != null && ((ObjectBase)pendingSitDownPlayerEntity).Valid && SummonSkillEndCallback != null)
			{
				EventSystem.Instance.RemoveWithTarget(PendingSitDownPlayerEntity, EEventName.OnSkillEnd, SummonSkillEndCallback);
			}
			SummonSkillEndListening = false;
			SummonSkillEndCallback = null;
			PendingChairEntity = null;
			PendingSitDownPlayerEntity = null;
			PendingSummonTransactionVersion = 0;
		}
	}

	private void OnSummonSkillEnd(int entityId, int skillId, int transactionVersion)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (skillId != 210062 || transactionVersion != SummonTransactionVersion || transactionVersion != PendingSummonTransactionVersion)
		{
			return;
		}
		Entity pendingSitDownPlayerEntity = PendingSitDownPlayerEntity;
		Entity pendingChairEntity = PendingChairEntity;
		StopListenSummonSkillEnd();
		bool flag = pendingChairEntity != null && ((ObjectBase)pendingChairEntity).Valid && IsMySummonedChair(pendingChairEntity);
		if (pendingSitDownPlayerEntity == null || !((ObjectBase)pendingSitDownPlayerEntity).Valid || pendingChairEntity == null || !((ObjectBase)pendingChairEntity).Valid || !flag)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 召唤技能结束时玩家或椅子实体已失效或椅子已不归当前事务, 放弃坐下并回滚", default(ReadOnlySpan<(string, object)>));
			if ((pendingChairEntity != null && ((ObjectBase)pendingChairEntity).Valid) & flag)
			{
				RollbackSummon(pendingChairEntity);
				return;
			}
			InvalidateSummonTransaction();
			RestorePendingRole();
		}
		else
		{
			Nullable val = pendingSitDownPlayerEntity.GetComponent<CharacterSkillComponent>()?.GetSkill(210062)?.EndSkillInfo?.Reason;
			if (val.HasValue && val != (Nullable)0)
			{
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 召唤技能被打断, 放弃坐下并回滚重显角色", new ReadOnlySpan<(string, object)>(("EndReason", (object)val)));
				RollbackSummon(pendingChairEntity);
			}
			else
			{
				EnterSitDownAfterSummonSkill(pendingChairEntity, pendingSitDownPlayerEntity, transactionVersion);
			}
		}
	}

	private void EnterSitDownAfterSummonSkill(Entity chairEntity, Entity playerEntity, int transactionVersion)
	{
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		if (transactionVersion != SummonTransactionVersion)
		{
			return;
		}
		CharacterActorComponent component = playerEntity.GetComponent<CharacterActorComponent>();
		CharacterActionComponent component2 = playerEntity.GetComponent<CharacterActionComponent>();
		BaseTagComponent component3 = playerEntity.GetComponent<BaseTagComponent>();
		if (component == null || component2 == null || component3 == null)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 召唤技能结束后缺少玩家组件, 无法发起坐下, 回滚重显角色", default(ReadOnlySpan<(string, object)>));
			RollbackSummon(chairEntity);
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
			return;
		}
		bool flag = component2.EnterSitDownAction(chairEntity, 1);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("ChairId", ((ObjectBase)chairEntity).Id);
		buffer[1] = ("ChairActive", chairEntity.Active);
		buffer[2] = ("SitSuccess", flag);
		instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.EnterSitDownAfterSummonSkill] 召唤技能结束, 发起自动坐下", (ReadOnlySpan<(string, object)>)buffer);
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 自动坐下发起失败, 回滚重显角色", default(ReadOnlySpan<(string, object)>));
			RollbackSummon(chairEntity);
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
			return;
		}
		component2.ApplySummonSitDownLock("PlayerFollowerChairHandler.EnterSitDownAfterSummonSkill");
		SetCameraFollowing(follow: false, "PlayerFollowerChairHandler.EnterSitDownAfterSummonSkill");
		if (((EntityComponent)component).Valid)
		{
			component.EnableActor(PendingRoleDisableHandle);
			PlayGoBattleMaterialOnRole(component);
		}
		PendingRoleDisableHandle = 0;
		PendingRoleActorComp = null;
		ShowChair(chairEntity, transactionVersion);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("ChairId", ((ObjectBase)chairEntity).Id);
		buffer2[1] = ("TimeoutMs", 3000);
		instance2.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.EnterSitDownAfterSummonSkill] 已注册坐下.持续 tag 监听, 等待服务器下发", (ReadOnlySpan<(string, object)>)buffer2);
		ITagTask sitDownCompleteTagTask = null;
		sitDownCompleteTagTask = component3.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下.持续"], (int tagId, bool tagExist) =>
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("tagId", tagId);
			buffer3[1] = ("tagExist", tagExist);
			instance3.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 坐下.持续 tag 变更回调", (ReadOnlySpan<(string, object)>)buffer3);
			if (transactionVersion == SummonTransactionVersion && SitDownCompleteTagTask == sitDownCompleteTagTask && tagExist && IsValidSitDownCompletion(chairEntity, playerEntity))
			{
				OnSitDownComplete(chairEntity, playerEntity, transactionVersion, sitDownCompleteTagTask);
			}
		});
		SitDownCompleteTagTask = sitDownCompleteTagTask;
		TimerHandle sitDownTimeoutTimer = null;
		sitDownTimeoutTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (SitDownTimeoutTimer == sitDownTimeoutTimer)
			{
				SitDownTimeoutTimer = null;
			}
			if (transactionVersion == SummonTransactionVersion && ((ObjectBase)chairEntity).Valid && IsMySummonedChair(chairEntity))
			{
				Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 坐下完成超时, 回滚重显角色", default(ReadOnlySpan<(string, object)>));
				ClearSitDownWaiters();
				RollbackSummon(chairEntity);
			}
		}), 3000f, (Stat)null, (string)null, true, 1f);
		SitDownTimeoutTimer = sitDownTimeoutTimer;
	}

	private bool IsValidSitDownCompletion(Entity chairEntity, Entity playerEntity)
	{
		if (!((ObjectBase)playerEntity).Valid || !((ObjectBase)chairEntity).Valid || !IsMySummonedChair(chairEntity))
		{
			return false;
		}
		CharacterActionComponent component = playerEntity.GetComponent<CharacterActionComponent>();
		if (component != null && component.IsSitDown)
		{
			return component.Chair == chairEntity;
		}
		return false;
	}

	private void OnSitDownComplete(Entity chairEntity, Entity playerEntity, int transactionVersion, ITagTask? sitDownCompleteTagTask)
	{
		if (transactionVersion == SummonTransactionVersion && SitDownCompleteTagTask == sitDownCompleteTagTask && IsValidSitDownCompletion(chairEntity, playerEntity))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ChairId", ((ObjectBase)chairEntity).Id);
			buffer[1] = ("ChairValid", ((ObjectBase)chairEntity).Valid);
			instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.OnSitDownComplete] 坐下落位完成, 落位收尾", (ReadOnlySpan<(string, object)>)buffer);
			ClearSitDownWaiters();
			playerEntity.GetComponent<CharacterActionComponent>()?.ReleaseSummonSitDownLock("PlayerFollowerChairHandler.OnSitDownComplete");
			StartListenSitDownLeave(chairEntity, playerEntity, transactionVersion);
			SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.OnSitDownComplete");
			ReportChairPresentation(isShow: true, "PlayerFollowerChairHandler.OnSitDownComplete");
			StartMonitor();
		}
	}

	private void StartListenSitDownLeave(Entity chairEntity, Entity? playerEntity, int transactionVersion)
	{
		BaseTagComponent baseTagComponent = ((playerEntity != null) ? playerEntity.GetComponent<BaseTagComponent>() : null);
		CharacterActionComponent actionComp = ((playerEntity != null) ? playerEntity.GetComponent<CharacterActionComponent>() : null);
		if (playerEntity == null || baseTagComponent == null || actionComp == null || (SitDownLeaveListenEntity == playerEntity && SitDownLeaveTransactionVersion == transactionVersion && SitDownLeaveTagTask != null))
		{
			return;
		}
		StopListenSitDownLeave();
		ITagTask sitDownLeaveTagTask = null;
		sitDownLeaveTagTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下.持续"], (int tagId, bool tagExist) =>
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("TagId", tagId);
			buffer[1] = ("TagExist", tagExist);
			buffer[2] = ("ChairValid", ((ObjectBase)chairEntity).Valid);
			instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.StartListenSitDownLeave] 坐下.持续 tag 回调", (ReadOnlySpan<(string, object)>)buffer);
			bool flag = transactionVersion != SummonTransactionVersion;
			bool flag2 = SitDownLeaveTagTask != sitDownLeaveTagTask;
			bool flag3 = actionComp.Chair != chairEntity;
			if (!(((flag | flag2) || !((ObjectBase)chairEntity).Valid) | flag3))
			{
				ChangeChairPerformanceState(chairEntity, tagExist ? EChairPerformanceState.Seated : EChairPerformanceState.StoodUp);
				if (tagExist)
				{
					ReportChairPresentation(isShow: true, "PlayerFollowerChairHandler.SitDownLeaveReSit");
				}
			}
		});
		SitDownLeaveTagTask = sitDownLeaveTagTask;
		SitDownLeaveListenEntity = playerEntity;
		SitDownLeaveTransactionVersion = transactionVersion;
		if (actionComp.Chair == chairEntity && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.动作.坐下.持续"]))
		{
			ChangeChairPerformanceState(chairEntity, EChairPerformanceState.Seated);
			ReportChairPresentation(isShow: true, "PlayerFollowerChairHandler.SitDownLeaveRebind");
		}
	}

	private void StopListenSitDownLeave()
	{
		ITagTask? sitDownLeaveTagTask = SitDownLeaveTagTask;
		SitDownLeaveTagTask = null;
		SitDownLeaveListenEntity = null;
		SitDownLeaveTransactionVersion = 0;
		sitDownLeaveTagTask?.EndTask();
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		Entity val = (Entity)(((object)oldEntity?.Entity) ?? ((object)SitDownLeaveListenEntity));
		CharacterActionComponent characterActionComponent = ((val != null) ? val.GetComponent<CharacterActionComponent>() : null);
		bool flag = characterActionComponent?.Chair != null && IsMySummonedChair(characterActionComponent.Chair);
		if (SummonSkillEndListening || PendingRoleActorComp != null || SitDownCompleteTagTask != null || (flag && characterActionComponent != null && characterActionComponent.IsSitDown))
		{
			ExitSitDown(null, val);
			RecallChair("PlayerFollowerChairHandler.ChangeRole");
		}
		else if (SitDownLeaveTagTask != null && ChairCreatureDataId > 0)
		{
			WorldEntity worldEntity = newEntity?.Entity;
			WorldEntity worldEntity2 = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
			if (worldEntity != null && ((ObjectBase)worldEntity).Valid && worldEntity2 != null && ((ObjectBase)worldEntity2).Valid)
			{
				StartListenSitDownLeave((Entity)(object)worldEntity2, (Entity?)(object)worldEntity, SummonTransactionVersion);
			}
		}
	}

	private void ShowChair(Entity chairEntity, int transactionVersion)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		ResetChairOccupiedSequence();
		Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.ShowChair] 显示椅子", new ReadOnlySpan<(string, object)>(("ChairId", (object)((ObjectBase)chairEntity).Id)));
		ChangeChairPerformanceState(chairEntity, EChairPerformanceState.Init);
		CreatureController.Instance.SetEntityEnable(chairEntity, enable: true, "PlayerFollowerChairHandler.SummonChair");
		IsChairShown = true;
		ReportChairPresentation(isShow: true, "PlayerFollowerChairHandler.ShowChair");
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			if (transactionVersion == SummonTransactionVersion && ((ObjectBase)chairEntity).Valid && IsChairShown && IsMySummonedChair(chairEntity))
			{
				ChangeChairPerformanceState(chairEntity, EChairPerformanceState.Seated);
			}
		}), (Stat)null, (string)null);
	}

	public void ChangeChairPerformanceState(Entity chairEntity, EChairPerformanceState chairState)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = chairEntity.GetComponent<BaseActorComponent>();
		Log.Instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.ChangeChairPerformanceState] 切换椅子表现状态", new ReadOnlySpan<(string, object)>(("ChairState", (object)chairState)));
		if (!(component is SceneItemActorComponent sceneItemActorComponent))
		{
			return;
		}
		StartListenStateReached(chairEntity);
		EKuroSceneInteractionState val = ChairPerformanceStateToSceneState[chairState];
		if (sceneItemActorComponent.GetSceneInteractionLevelHandleId() == -1)
		{
			sceneItemActorComponent.LoadSceneInteractionLevel(val);
			CurChairPerformanceState = chairState;
			RealChairPerformanceState = chairState;
		}
		else if (CurChairPerformanceState != chairState)
		{
			if (IsSitStandStateSwitch(CurChairPerformanceState, chairState))
			{
				FinishChairOccupiedSequence();
			}
			CurChairPerformanceState = chairState;
			ChairConvergeRetryCount = 0;
			sceneItemActorComponent.SwitchToState(val, needTransition: true, jumpToEnd: false);
		}
	}

	private void StartListenStateReached(Entity chairEntity)
	{
		if (StateReachedListenEntity != chairEntity)
		{
			StopListenStateReached();
			CurChairPerformanceState = null;
			RealChairPerformanceState = null;
			EventSystem.Instance.AddWithTarget<int, EKuroSceneInteractionState>(chairEntity, EEventName.OnSceneInteractionStateReached, OnChairStateReached);
			StateReachedListenEntity = chairEntity;
		}
	}

	private void StopListenStateReached()
	{
		if (ChairConvergeTimer != null)
		{
			TimerSystem.Instance.Remove(ChairConvergeTimer);
			ChairConvergeTimer = null;
		}
		PendingChairConvergeState = null;
		ChairConvergeRetryCount = 0;
		if (StateReachedListenEntity != null)
		{
			EventSystem.Instance.RemoveWithTarget<int, EKuroSceneInteractionState>(StateReachedListenEntity, EEventName.OnSceneInteractionStateReached, OnChairStateReached);
			StateReachedListenEntity = null;
		}
	}

	private void OnChairStateReached(int handle, EKuroSceneInteractionState state)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Entity? stateReachedListenEntity = StateReachedListenEntity;
		if (!(((stateReachedListenEntity != null) ? stateReachedListenEntity.GetComponent<BaseActorComponent>() : null) is SceneItemActorComponent sceneItemActorComponent) || sceneItemActorComponent.GetSceneInteractionLevelHandleId() != handle)
		{
			return;
		}
		EChairPerformanceState? eChairPerformanceState = (SceneStateToChairPerformanceState.TryGetValue(state, out var value) ? new EChairPerformanceState?(value) : ((EChairPerformanceState?)null));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("handle", handle);
		buffer[1] = ("sceneState", state);
		buffer[2] = ("realPerformanceState", eChairPerformanceState);
		instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.OnChairStateReached] 椅子状态机到达目标态", (ReadOnlySpan<(string, object)>)buffer);
		if (eChairPerformanceState.HasValue)
		{
			RealChairPerformanceState = eChairPerformanceState.Value;
			if (eChairPerformanceState.Value == EChairPerformanceState.StoodUp && ChairSpaceOccupied && StateReachedListenEntity != null)
			{
				UpdateChairOccupiedSequence(StateReachedListenEntity, occupied: true);
			}
			if (!CurChairPerformanceState.HasValue || eChairPerformanceState.Value == CurChairPerformanceState)
			{
				ChairConvergeRetryCount = 0;
			}
			else
			{
				ScheduleChairConverge();
			}
		}
	}

	private void ScheduleChairConverge()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		PendingChairConvergeState = CurChairPerformanceState;
		if (ChairConvergeTimer == null)
		{
			ChairConvergeTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ChairConvergeTimer = null;
				ExecuteChairConverge();
			}), (Stat)null, (string)null);
		}
	}

	private void ExecuteChairConverge()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		EChairPerformanceState? pendingChairConvergeState = PendingChairConvergeState;
		PendingChairConvergeState = null;
		if (!pendingChairConvergeState.HasValue || pendingChairConvergeState.Value != CurChairPerformanceState)
		{
			return;
		}
		Entity? stateReachedListenEntity = StateReachedListenEntity;
		if (((stateReachedListenEntity != null) ? stateReachedListenEntity.GetComponent<BaseActorComponent>() : null) is SceneItemActorComponent sceneItemActorComponent)
		{
			int sceneInteractionLevelHandleId = sceneItemActorComponent.GetSceneInteractionLevelHandleId();
			if (sceneInteractionLevelHandleId == -1 || RealChairPerformanceState == pendingChairConvergeState)
			{
				ChairConvergeRetryCount = 0;
			}
			else if (ChairConvergeRetryCount >= 2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("handle", sceneInteractionLevelHandleId);
				buffer[1] = ("reached", RealChairPerformanceState);
				buffer[2] = ("targetPerformanceState", pendingChairConvergeState);
				buffer[3] = ("retryCount", ChairConvergeRetryCount);
				instance.Error((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler.ExecuteChairConverge] 检测到状态反复切换疑似死循环, 中断本次切换; 请排查椅子状态资产 IsForceSetState / TransitionMap 配置", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				ChairConvergeRetryCount++;
				SceneInteractionManager.Get().SwitchSceneInteractionToState(sceneInteractionLevelHandleId, ChairPerformanceStateToSceneState[pendingChairConvergeState.Value], needTransition: true, force: true);
			}
		}
	}

	public void SetChairPerformanceControlledExternally(Entity chairEntity, bool controlled)
	{
		chairEntity.GetComponent<SceneItemStateComponent>()?.SetPerformanceStateControlledExternally(controlled);
	}

	private void RollbackSummon(Entity chairEntity)
	{
		InvalidateSummonTransaction();
		ClearSitDownWaiters();
		StopListenSummonSkillEnd();
		RestorePendingRole();
		SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.RollbackSummon");
		ExitSitDown();
		CreatureController.Instance.SetEntityEnable(chairEntity, enable: false, "PlayerFollowerChairHandler.RollbackSummon");
		ReportChairPresentation(isShow: false, "PlayerFollowerChairHandler.RollbackSummon");
		IsChairShown = false;
	}

	private void RestorePendingRole()
	{
		CharacterActorComponent? pendingRoleActorComp = PendingRoleActorComp;
		if (pendingRoleActorComp != null && ((EntityComponent)pendingRoleActorComp).Valid)
		{
			PendingRoleActorComp.EnableActor(PendingRoleDisableHandle);
		}
		PendingRoleDisableHandle = 0;
		PendingRoleActorComp = null;
	}

	private void ClearSitDownWaiters()
	{
		SitDownCompleteTagTask?.EndTask();
		SitDownCompleteTagTask = null;
		if (SitDownTimeoutTimer != null)
		{
			TimerSystem.Instance.Remove(SitDownTimeoutTimer);
			SitDownTimeoutTimer = null;
		}
	}

	private void InvalidateSummonTransaction()
	{
		SummonTransactionVersion++;
		PendingSummonTransactionVersion = 0;
	}

	public ChairFollowerConfig? GetChairConfig(Entity chairEntity)
	{
		return chairEntity.GetComponent<DecorationFollowerComponent>()?.ChairConfig;
	}

	private bool IsBlockedByExistingChair(Entity chairEntity, ChairFollowerConfig chairConfig)
	{
		float reSummonBlockDistanceSquared = chairConfig.ReSummonBlockDistanceSquared;
		if (reSummonBlockDistanceSquared <= 0f)
		{
			return false;
		}
		if (!IsChairShown)
		{
			return false;
		}
		BaseActorComponent component = chairEntity.GetComponent<BaseActorComponent>();
		WorldEntity? worldEntity = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
		BaseActorComponent baseActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseActorComponent>() : null);
		if (component == null || baseActorComponent == null)
		{
			return false;
		}
		return Vector.DistSquared(component.ActorLocationProxy, baseActorComponent.ActorLocationProxy) <= (double)reSummonBlockDistanceSquared;
	}

	private IChairSummonResult? EvaluateSummonLocation(Entity chairEntity, ChairFollowerConfig chairConfig)
	{
		IChairSummonResult chairSummonResult = SummonEvaluator.Evaluate(chairEntity, chairConfig);
		if (!chairSummonResult.Success)
		{
			Log.Instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 召唤选点失败: " + chairSummonResult.FailReason, default(ReadOnlySpan<(string, object)>));
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
			return null;
		}
		ChairPresentationNet.ChairPresentationSnapshot chairPresentationSnapshot = ChairPresentationNet.FindNearbyShownChair(ChairCreatureDataId, chairSummonResult.FinalLocation, chairConfig.MinDistanceToOtherChairSquared);
		if (chairPresentationSnapshot != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MinDistanceToOtherChair", (float)Math.Sqrt(chairConfig.MinDistanceToOtherChairSquared));
			buffer[1] = ("NearbyPlayerId", chairPresentationSnapshot.PlayerId);
			buffer[2] = ("NearbyChairCreatureDataId", chairPresentationSnapshot.ChairCreatureDataId);
			instance.Warn((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 椅子召唤距离过近", (ReadOnlySpan<(string, object)>)buffer);
			ScrollingTipsController.Instance.ShowTipsByTextId("Flying_Tip_002");
			return null;
		}
		return chairSummonResult;
	}

	private void PlaceChair(Entity chairEntity, IChairSummonResult result)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		chairEntity.GetComponent<BaseActorComponent>()?.SetActorLocationAndRotation(result.FinalLocation.ToUeVector(false), Rotator.Create(0f, result.Yaw, 0f).ToUeRotator(), "ChairSummonRelocate");
	}

	private void ReportChairPresentation(bool isShow, string reason)
	{
		if (!IsLocalOwner() || OwnerPlayerId <= 0 || ChairCreatureDataId <= 0)
		{
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("IsShow", isShow);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] 上报椅子表现", (ReadOnlySpan<(string, object)>)buffer);
		if (!isShow)
		{
			ChairPresentationNet.SendChairPresentationPush(ChairCreatureDataId, isShow: false);
			return;
		}
		WorldEntity? worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
		BaseActorComponent baseActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent != null)
		{
			ChairPresentationNet.SendChairPresentationPush(ChairCreatureDataId, isShow, baseActorComponent.ActorLocationProxy, baseActorComponent.ActorRotationProxy);
		}
	}

	private void OnObserverChanged()
	{
		ReportChairPresentation(IsChairShown, "PlayerFollowerChairHandler.ScenePlayerChanged");
	}

	private void OnReconnectSuccess()
	{
		ReportChairPresentation(IsChairShown, "PlayerFollowerChairHandler.ReConnectSuccess");
		MigrateSitDownLeaveToCurrentPlayer();
	}

	private void MigrateSitDownLeaveToCurrentPlayer()
	{
		if (SitDownLeaveTagTask != null && ChairCreatureDataId > 0)
		{
			WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
			WorldEntity worldEntity2 = SceneTeamModel.Instance?.GetCurrentEntity?.Entity;
			if (worldEntity != null && ((ObjectBase)worldEntity).Valid && worldEntity2 != null && ((ObjectBase)worldEntity2).Valid)
			{
				StartListenSitDownLeave((Entity)(object)worldEntity, (Entity?)(object)worldEntity2, SummonTransactionVersion);
			}
		}
	}

	private void HideChair(string reason)
	{
		InvalidateSummonTransaction();
		ClearSitDownWaiters();
		StopListenSummonSkillEnd();
		StopListenSitDownLeave();
		RestorePendingRole();
		SetCameraFollowing(follow: true, "PlayerFollowerChairHandler.HideChair: " + reason);
		ExitSitDown();
		StopMonitor();
		ResetChairOccupiedSequence();
		WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
		if (worldEntity != null)
		{
			ChangeChairPerformanceState((Entity)(object)worldEntity, EChairPerformanceState.Init);
			CreatureController.Instance.SetEntityEnable((Entity?)(object)worldEntity, enable: false, reason);
		}
		ReportChairPresentation(isShow: false, reason);
		IsChairShown = false;
	}

	private void PlayGoBattleMaterialOnRole(CharacterActorComponent? playerActorComp)
	{
		if (GoBattleMaterial != null && playerActorComp != null && ((EntityComponent)playerActorComp).Valid)
		{
			playerActorComp.Actor.CharRenderingComponent?.AddMaterialControllerDataGroup((UObject?)(object)GoBattleMaterial);
		}
	}

	private void SetCameraFollowing(bool follow, string reason)
	{
		FightCameraLogicComponent fightCameraLogicComponent = CameraController.Instance.MainModel.FightCamera?.LogicComponent;
		if (fightCameraLogicComponent != null && fightCameraLogicComponent.IsFollowing != follow)
		{
			fightCameraLogicComponent.IsFollowing = follow;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Follow", follow);
			buffer[1] = ("Reason", reason);
			instance.Info((ELogModule)74, (ELogAuthor)80, "[PlayerFollowerChairHandler] SetCameraFollowing", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void StartMonitor()
	{
		EnsureChairRuntimeMonitor();
	}

	private void StopMonitor()
	{
		StopChairRuntimeMonitor();
	}

	private void EnsureChairRuntimeMonitor()
	{
		if (ChairRuntimeMonitor == null)
		{
			WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(ChairCreatureDataId)?.Entity;
			ChairFollowerConfig chairFollowerConfig = ((worldEntity == null) ? null : GetChairConfig((Entity)(object)worldEntity));
			if (worldEntity != null && chairFollowerConfig != null)
			{
				ChairRuntimeMonitor = new ChairMonitor((Entity)(object)worldEntity, chairFollowerConfig, this, SummonTransactionVersion);
			}
		}
	}

	private void StopChairRuntimeMonitor()
	{
		ChairRuntimeMonitor?.Dispose();
		ChairRuntimeMonitor = null;
		ChairSpaceOccupied = false;
	}
}
