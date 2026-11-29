using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.MapRogue;

public class MapRogueGameInfo
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass114_0
	{
		public UniTaskCompletionSource focusTweenPromise;

		internal void _003CTeleportFlow_003Eb__0(float _)
		{
			focusTweenPromise.TrySetResult();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateGridPathAsync_003Ed__85 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGameInfo _003C_003E4__this;

		public List<int> path;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGameInfo mapRogueGameInfo = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapRogueGameInfo.CurSelectedIndex = path[path.Count - 1];
					mapRogueGameInfo.View?.MapModule?.SetMapGridMoveEnable(mapRogueGameInfo.CurSelectedIndex, bEnable: true);
					mapRogueGameInfo.View?.MapModule?.SetMapGridBgState(mapRogueGameInfo.CurSelectedIndex, bSelectOn: true);
					mapRogueGameInfo.View?.MapModule?.FocusOnGrid(mapRogueGameInfo.CurSelectedIndex);
					if (mapRogueGameInfo.View?.MapModule == null)
					{
						goto IL_0137;
					}
					UniTask val = mapRogueGameInfo.View.MapModule.CreateAllMapGridPathAsync(mapRogueGameInfo.Path, path);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateGridPathAsync_003Ed__85>(ref val2, ref this);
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
				goto IL_0137;
				IL_0137:
				mapRogueGameInfo.Path = path;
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
	private struct _003CTeleportFlow_003Ed__114 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRogueGameInfo _003C_003E4__this;

		public List<int> unlockGrids;

		public int playerGridIndex;

		private _003C_003Ec__DisplayClass114_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Expected Obj, but got Unknown
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Expected Obj, but got Unknown
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRogueGameInfo mapRogueGameInfo = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass114_0();
					mapRogueGameInfo.SetInteractAvailable(EMapForbiddenTag.Teleport, bAvailable: false);
					List<int>.Enumerator enumerator = unlockGrids.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							mapRogueGameInfo.SetGridVisionProxy(current, bHasVision: true);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					mapRogueGameInfo.View?.MapModule?.RolePanel.SetRolePosItemVisible(bVisible: false);
					val2 = mapRogueGameInfo.View.MapModule.PlaySequence("Disappear");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportFlow_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_00fa;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fa;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01f2;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00fa:
					val.GetResult();
					mapRogueGameInfo.View?.MapModule?.SetRolePos(playerGridIndex);
					mapRogueGameInfo.View?.MapModule?.FocusOnGrid(playerGridIndex);
					_003C_003E8__1.focusTweenPromise = new UniTaskCompletionSource();
					TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
					{
						_003C_003E8__1.focusTweenPromise.TrySetResult();
					}), (float)(int)mapRogueGameInfo.FocusTweenTime, (Stat)null, (string)null, true, 1f);
					val2 = _003C_003E8__1.focusTweenPromise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportFlow_003Ed__114>(ref val, ref this);
						return;
					}
					goto IL_01f2;
					IL_01f2:
					val.GetResult();
					mapRogueGameInfo.View?.MapModule?.RolePanel.SetRolePosItemVisible(bVisible: true);
					mapRogueGameInfo.RefreshPerspectiveModeGrid(playerGridIndex);
					val2 = mapRogueGameInfo.View.MapModule.PlaySequence("Appear");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportFlow_003Ed__114>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				mapRogueGameInfo.SetInteractAvailable(EMapForbiddenTag.Teleport, bAvailable: true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	public int InstanceId;

	public int RandomSeed;

	private MapRogueMainView? View;

	private GridPathFinder? PathFinder;

	private EMapRogueGameStage GameStageInternal;

	public int CurHoverIndex = -1;

	public int CurSelectedIndex = -1;

	private int PlayerGridIndexInternal;

	public List<MapGridData> MapGrids = new List<MapGridData>();

	public int MapWidth;

	public int MapHeight;

	public MapRogueMapPoint Center = new MapRogueMapPoint
	{
		X = 0,
		Y = 0
	};

	public float MoveTimeGap = ConfigCommonParamById.GetFloatConfig("MapRogueRoleMoveSpeed") ?? 100f;

	private readonly float FocusTweenTime;

	private int TeamLvInternal;

	private int TeamLvAnimInterval;

	private bool InBattleInternal;

	private readonly int LvItemId;

	private readonly HashSet<EMapForbiddenTag> MaskTagSet;

	public bool IsEnd;

	public bool EnterBattleFlag;

	private bool NotTipsRecommend;

	private bool NotTipsSkipBattle;

	public bool IsSkipBattle;

	public bool NotTipsInactiveLink;

	public double MapScale;

	public MapRogueActorPool? ActorPool;

	private TimerHandle? ActorPoolTimer;

	private HashSet<int> SurroundingsGrids;

	private HashSet<int> HoverSurroundingsGrids;

	public List<int> Path;

	public int MoodMin;

	public int MoodMax;

	private int MoodInternal;

	private int MoodRuleIdInternal;

	public readonly int MoodItemId;

	public MapRogueOp? CurOp;

	public CustomPromise? ViewOpenPromise;

	public CustomPromise? ViewShowPromise;

	public CustomPromise? ViewLoadPromise;

	private float TempPeriodTime;

	private int LastMoveGridIndex;

	private int CurMoveGridIndex;

	private readonly List<IRogueGetListItemData> GetItemDataList;

	public int TeamLv => TeamLvInternal;

	public int TeamLvAnim
	{
		get
		{
			int teamLvAnimInterval = TeamLvAnimInterval;
			TeamLvAnimInterval = TeamLvInternal;
			return teamLvAnimInterval;
		}
	}

	public bool InBattle
	{
		get
		{
			return InBattleInternal;
		}
		set
		{
			InBattleInternal = value;
		}
	}

	public int PlayerGridIndex
	{
		get
		{
			return PlayerGridIndexInternal;
		}
		set
		{
			PlayerGridIndexInternal = value;
			View?.MapModule?.SetRolePos(PlayerGridIndex);
			RefreshPerspectiveModeGrid(PlayerGridIndex);
		}
	}

	public int CenterIndex => MapRogueDefine.GridLocationToIndex(Center.X, Center.Y, MapWidth);

	public bool HasBindView => View != null;

	public EMapRogueGameStage GameStage
	{
		get
		{
			return GameStageInternal;
		}
		set
		{
			if (GameStage != value)
			{
				EMapRogueGameStage gameStage = GameStage;
				GameStageInternal = value;
				switch (value)
				{
				case EMapRogueGameStage.Norm:
					View?.MapModule?.ResetAllPath();
					View?.MapModule?.SetMapGridBgState(CurSelectedIndex, bSelectOn: false);
					CurSelectedIndex = -1;
					CurHoverIndex = -1;
					ResetHoverPerspectiveModeGrid();
					SetInteractAvailable(EMapForbiddenTag.StageLock, bAvailable: true);
					break;
				case EMapRogueGameStage.Wait:
					SetInteractAvailable(EMapForbiddenTag.StageLock, bAvailable: false);
					break;
				case EMapRogueGameStage.Move:
					View?.MapModule?.RolePanel.SetRoleAnim(EMapRogueSpineAnim.Move);
					View?.MapModule?.RolePanel.SetRolePosItemVisible(bVisible: false);
					break;
				}
				View?.ChangeGameStagePerformance(gameStage, GameStageInternal);
			}
		}
	}

	public bool IsStageAvailable => GameStage == EMapRogueGameStage.Norm;

	public bool CanInteract => MaskTagSet.Count == 0;

	public EMovePathType MoveState
	{
		get
		{
			if (CurSelectedIndex < 0)
			{
				return EMovePathType.UnSelect;
			}
			if (!MapGrids[CurSelectedIndex].Walkable)
			{
				return EMovePathType.CannotWalk;
			}
			if (!MapGrids[CurSelectedIndex].IsUnlock())
			{
				return EMovePathType.EventLock;
			}
			if (Path.Count == 0)
			{
				return EMovePathType.CannotAchieve;
			}
			if (InterruptPathCheck(Path))
			{
				return EMovePathType.EventInterrupt;
			}
			return EMovePathType.CanMove;
		}
	}

	public int Mood => MoodInternal;

	public int MoodRuleId
	{
		get
		{
			return MoodRuleIdInternal;
		}
		set
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			if (MoodRuleIdInternal == value)
			{
				return;
			}
			MoodRuleIdInternal = value;
			Nullable moodRuleById = MapRogueConfig.Instance.GetMoodRuleById(value);
			if (moodRuleById.HasValue)
			{
				View?.MoodBar?.SetMoodRuleId(value);
				View?.RefreshMoodMusicState();
				RogueResMoodRule value2 = moodRuleById.Value;
				switch (value2.Type)
				{
				case 1:
				{
					MapRogueController instance2 = MapRogueController.Instance;
					value2 = moodRuleById.Value;
					instance2.OpenRogueTipsView(ERogueTipsType.Normal, value2.FloatTips);
					break;
				}
				case 2:
				{
					MapRogueController instance = MapRogueController.Instance;
					value2 = moodRuleById.Value;
					instance.OpenRogueTipsView(ERogueTipsType.Red, value2.FloatTips);
					break;
				}
				}
			}
		}
	}

	public void SetTeamLv(int lv, int? eventType = null)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		int changeCount = lv - TeamLvInternal;
		TeamLvInternal = lv;
		View?.RefreshTeamLv();
		View?.MapModule?.RefreshAllEventLv();
		EventSystem.Instance.Emit(EEventName.RogueResTeamLvChange, lv);
		if (!eventType.HasValue)
		{
			return;
		}
		RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		int[] showLvChangeEventTypeArray = value.GetShowLvChangeEventTypeArray();
		for (int i = 0; i < showLvChangeEventTypeArray.Length; i++)
		{
			if (showLvChangeEventTypeArray[i] == eventType)
			{
				PushGetItemData(LvItemId, changeCount);
				break;
			}
		}
	}

	public MapRogueMapPoint GetGridPos(int gridId)
	{
		return MapRogueDefine.IndexToGridLocation(gridId, MapWidth);
	}

	public int GetGridIndex(int x, int y)
	{
		return MapRogueDefine.GridLocationToIndex(x, y, MapWidth);
	}

	public void Refresh(IGameInfoInitData gameInfo)
	{
		InstanceId = gameInfo.InstanceId;
		RandomSeed = gameInfo.RandomSeed;
		MapGrids = gameInfo.MapGrids;
		MapWidth = gameInfo.MapWidth;
		MapHeight = gameInfo.MapHeight;
		Center.X = (int)Math.Floor((double)MapWidth / 2.0);
		Center.Y = (int)Math.Floor((double)MapHeight / 2.0);
		PlayerGridIndexInternal = gameInfo.PlayerGridIndex;
		TeamLvInternal = gameInfo.TeamLv;
		TeamLvAnimInterval = gameInfo.TeamLv;
		InBattleInternal = gameInfo.InBattle;
		MoodRuleIdInternal = gameInfo.MoodRuleId;
		MoodMin = gameInfo.MoodMin;
		MoodMax = gameInfo.MoodMax;
		MoodInternal = gameInfo.InitMood;
		GridsConstructor gridConstructor = new GridsConstructor
		{
			Matrix = new List<IPathNode>(MapGrids),
			Width = MapWidth,
			Height = MapHeight
		};
		PathFinder = new GridPathFinder(gridConstructor);
		ActorPool = new MapRogueActorPool();
		IsEnd = false;
		ActivateTimer();
		ResetViewPromise();
		MapScale = GetCacheMapScale();
	}

	private float GetCacheMapScale()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable insGridConfigByInstId = MapRogueConfig.Instance.GetInsGridConfigByInstId(InstanceId);
		if (!insGridConfigByInstId.HasValue)
		{
			return 1f;
		}
		RogueResInstGrid value = insGridConfigByInstId.Value;
		int num = value.MapInitScale / 1000;
		Dictionary<int, float> player = LocalStorage.GetPlayer<Dictionary<int, float>>(ELocalStoragePlayerKey.RogueResMapScale);
		if (player == null)
		{
			return num;
		}
		if (player.TryGetValue(InstanceId, out var value2))
		{
			return value2;
		}
		return num;
	}

	private void SetCacheMapScale()
	{
		Dictionary<int, float> dictionary = LocalStorage.GetPlayer<Dictionary<int, float>>(ELocalStoragePlayerKey.RogueResMapScale) ?? new Dictionary<int, float>();
		dictionary[InstanceId] = (float)MapScale;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RogueResMapScale, dictionary);
	}

	public void Clear()
	{
		SetCacheMapScale();
		CurHoverIndex = -1;
		CurSelectedIndex = -1;
		MoodInternal = 0;
		MapGrids.Clear();
		Path.Clear();
		PathFinder = null;
		GetItemDataList.Clear();
		DeactivateTimer();
		if (ActorPool != null)
		{
			ActorPool.Clear();
			ActorPool = null;
		}
	}

	public void BindView(MapRogueMainView? view)
	{
		View = view;
		if (View != null)
		{
			RefreshPerspectiveModeGrid(PlayerGridIndex);
			return;
		}
		ResetViewPromise();
		SurroundingsGrids.Clear();
		HoverSurroundingsGrids.Clear();
	}

	public void SetInteractAvailable(EMapForbiddenTag tag, bool bAvailable)
	{
		if (bAvailable)
		{
			MaskTagSet.Remove(tag);
		}
		else
		{
			MaskTagSet.Add(tag);
		}
		View?.SetInteractAvailable(MaskTagSet.Count == 0);
	}

	public void SetTipsItemProxy(bool bVisible, string? textId = null)
	{
		View?.SetTipsItem(bVisible, textId);
	}

	private void ActivateTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		DeactivateTimer();
		ActorPoolTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			ActorPool?.Tick(100f);
		}), 100f, 1f, (Stat)null, (string)null, true);
	}

	private void DeactivateTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(ActorPoolTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(ActorPoolTimer);
			ActorPoolTimer = null;
		}
	}

	public void RefreshGrid(int index, bool exploreStateRefresh)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		MapGridData mapGridData = MapGrids[index];
		PathFinder?.UpdateGrid(mapGridData);
		View?.MapModule?.RefreshMapGrid(mapGridData);
		if (!exploreStateRefresh)
		{
			return;
		}
		View?.RefreshProgress();
		if (!mapGridData.IsExplore)
		{
			return;
		}
		RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		int[] array = value.GetGridTakeTipsEventTypeArray() ?? Array.Empty<int>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == mapGridData.EventType)
			{
				MapRogueController.Instance.OpenRogueTipsView(ERogueTipsType.Normal, "RogueRes_Event_Rewards_1");
				break;
			}
		}
		array = value.GetGridTakeSpineEventTypeArray() ?? Array.Empty<int>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == mapGridData.EventType)
			{
				View?.MapModule?.RolePanel.SetRoleAnim(EMapRogueSpineAnim.Cheer, loop: false);
				break;
			}
		}
	}

	public void SetGridData(int gridIndex, RogueResGridData gridInfo)
	{
		MapGridData mapGridData = new MapGridData();
		mapGridData.RefreshByServer(gridInfo);
		mapGridData.GridIndex = gridIndex;
		View?.MapModule?.RefreshMapGrid(mapGridData);
	}

	public void SetGridVisionProxy(int index, bool bHasVision)
	{
		View?.MapModule?.SetMapGridBgVision(index, bHasVision);
	}

	public void SetMapGridBgStateProxy(int gridIndex, bool bSelectOn, bool? bFireEvent = null)
	{
		View?.MapModule?.SetMapGridBgState(gridIndex, bSelectOn, bFireEvent);
	}

	public bool CanGridCheck(int gridIndex)
	{
		if (MapGrids[gridIndex].Walkable)
		{
			return gridIndex != PlayerGridIndex;
		}
		return false;
	}

	private bool IsOnTheGrid(MapRogueMapPoint position)
	{
		if (position.X >= 0 && position.X < MapWidth && position.Y >= 0)
		{
			return position.Y < MapHeight;
		}
		return false;
	}

	private HashSet<int> GetPerspectiveModeGridIdList(int centerGridId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		MapRogueMapPoint gridPos = GetGridPos(centerGridId);
		MapRogueMapPoint mapRogueMapPoint = new MapRogueMapPoint
		{
			X = gridPos.X - 1,
			Y = gridPos.Y
		};
		MapRogueMapPoint mapRogueMapPoint2 = new MapRogueMapPoint
		{
			X = gridPos.X - 1,
			Y = gridPos.Y + 1
		};
		MapRogueMapPoint mapRogueMapPoint3 = new MapRogueMapPoint
		{
			X = gridPos.X,
			Y = gridPos.Y + 1
		};
		MapRogueMapPoint[] array = new MapRogueMapPoint[3] { mapRogueMapPoint, mapRogueMapPoint2, mapRogueMapPoint3 };
		foreach (MapRogueMapPoint mapRogueMapPoint4 in array)
		{
			if (IsOnTheGrid(mapRogueMapPoint4))
			{
				hashSet.Add(GetGridIndex(mapRogueMapPoint4.X, mapRogueMapPoint4.Y));
			}
		}
		return hashSet;
	}

	private void ResetHoverPerspectiveModeGrid()
	{
		foreach (int hoverSurroundingsGrid in HoverSurroundingsGrids)
		{
			View?.MapModule?.SetPerspectiveMode(hoverSurroundingsGrid, bOn: false);
		}
		HoverSurroundingsGrids.Clear();
	}

	private void RefreshHoverPerspectiveModeGrid(int centerGridId)
	{
		HashSet<int> perspectiveModeGridIdList = GetPerspectiveModeGridIdList(centerGridId);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in perspectiveModeGridIdList)
		{
			if (HoverSurroundingsGrids.Contains(item))
			{
				hashSet.Add(item);
			}
		}
		foreach (int hoverSurroundingsGrid in HoverSurroundingsGrids)
		{
			if (!hashSet.Contains(hoverSurroundingsGrid))
			{
				View?.MapModule?.SetPerspectiveMode(hoverSurroundingsGrid, bOn: false);
			}
		}
		foreach (int item2 in perspectiveModeGridIdList)
		{
			if (!hashSet.Contains(item2))
			{
				View?.MapModule?.SetPerspectiveMode(item2, bOn: true);
			}
		}
		HoverSurroundingsGrids = perspectiveModeGridIdList;
	}

	private void RefreshPerspectiveModeGrid(int centerGridId)
	{
		HashSet<int> perspectiveModeGridIdList = GetPerspectiveModeGridIdList(centerGridId);
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in perspectiveModeGridIdList)
		{
			if (SurroundingsGrids.Contains(item))
			{
				hashSet.Add(item);
			}
		}
		foreach (int surroundingsGrid in SurroundingsGrids)
		{
			if (!hashSet.Contains(surroundingsGrid))
			{
				View?.MapModule?.SetPerspectiveMode(surroundingsGrid, bOn: false);
			}
		}
		foreach (int item2 in perspectiveModeGridIdList)
		{
			if (!hashSet.Contains(item2))
			{
				View?.MapModule?.SetPerspectiveMode(item2, bOn: true);
			}
		}
		SurroundingsGrids = perspectiveModeGridIdList;
	}

	public bool IsPosInGridRange(int screenPosX, int screenPosY, int gridIndex)
	{
		IGridRangeInfo gridRangeInfo = View?.MapModule?.GetGridRangeInfo(gridIndex);
		if (gridRangeInfo == null)
		{
			return false;
		}
		return MapRogueDefine.InAxisAlignedDiamond(screenPosX, screenPosY, gridRangeInfo);
	}

	public void FocusOnGrid(int gridId, bool needTween = true, Action? callback = null, float? focusTweenTime = null)
	{
		View?.MapModule?.FocusOnGrid(gridId, needTween, callback, focusTweenTime);
	}

	public bool IsOverEventRecommendLv(int gridIndex)
	{
		if (!MapGrids[gridIndex].HasEvent(true))
		{
			return true;
		}
		int lv = MapGrids[gridIndex].Lv;
		int toleranceLv = MapGrids[gridIndex].ToleranceLv;
		return TeamLv >= lv - toleranceLv;
	}

	public bool IsGridCanSkipBattle(int gridIndex)
	{
		MapGridData mapGridData = MapGrids[gridIndex];
		if (!mapGridData.HasEvent(true))
		{
			return false;
		}
		if (!mapGridData.CanSkipBattle)
		{
			return false;
		}
		int lv = MapGrids[gridIndex].Lv;
		int skipBattleLv = MapGrids[gridIndex].SkipBattleLv;
		return TeamLv >= lv + skipBattleLv;
	}

	private bool InterruptPathCheck(List<int> path)
	{
		for (int i = 0; i < path.Count - 1; i++)
		{
			if (MapGrids[path[i]].NeedTriggerEvent())
			{
				return true;
			}
		}
		return false;
	}

	public void HoverOnTarget(int targetGridId, bool updatePath = true)
	{
		if (!HasBindView)
		{
			return;
		}
		if (!CanGridCheck(targetGridId))
		{
			CurHoverIndex = -1;
			View?.MapModule?.SetInteractState(move: false, check: false);
			ResetAllPath();
			ResetHoverPerspectiveModeGrid();
			return;
		}
		if (updatePath)
		{
			CurHoverIndex = targetGridId;
			RefreshHoverPerspectiveModeGrid(CurHoverIndex);
		}
		GeneratePathToTarget(targetGridId, updatePath);
	}

	public void UnHoverOnTarget(int targetGridId)
	{
		if (IsStageAvailable && CurHoverIndex == targetGridId)
		{
			CurHoverIndex = -1;
		}
	}

	public void BlankPlaneEnter()
	{
		View?.MapModule?.SetInteractState(move: false, check: false);
		CurHoverIndex = -1;
		ResetAllPath();
		ResetHoverPerspectiveModeGrid();
	}

	private void GeneratePathToTarget(int targetGridId, bool updatePath, int? startGridId = null)
	{
		int gridId = startGridId ?? PlayerGridIndex;
		if (!MapGrids[targetGridId].IsUnlock())
		{
			ResetAllPath();
			View?.MapModule?.SetInteractState(move: false, check: true, targetGridId);
			View?.MapModule?.SetMapGridMoveEnable(targetGridId, bEnable: false);
			return;
		}
		MapRogueMapPoint gridPos = GetGridPos(gridId);
		MapRogueMapPoint gridPos2 = GetGridPos(targetGridId);
		List<int> list = PathFinder.FindPath(gridPos, gridPos2);
		if (list.Count == 0)
		{
			ResetAllPath();
			View?.MapModule?.SetInteractState(move: false, check: true, targetGridId);
			View?.MapModule?.SetMapGridMoveEnable(targetGridId, bEnable: false);
			return;
		}
		if (InterruptPathCheck(list))
		{
			ResetAllPath();
			Path = list;
			View?.MapModule?.SetInteractState(move: false, check: true, targetGridId);
			View?.MapModule?.SetMapGridMoveEnable(targetGridId, bEnable: false);
			return;
		}
		View?.MapModule?.SetInteractState(move: true, check: true, targetGridId);
		View?.MapModule?.SetMapGridMoveEnable(targetGridId, bEnable: true);
		if (updatePath)
		{
			CurSelectedIndex = list[list.Count - 1];
			View?.MapModule?.CreateAllMapGridPath(Path, list);
			Path = list;
		}
	}

	[AsyncStateMachine(typeof(_003CCreateGridPathAsync_003Ed__85))]
	public UniTask CreateGridPathAsync(List<int> path)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateGridPathAsync_003Ed__85 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.path = path;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateGridPathAsync_003Ed__85>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ResetAllPath()
	{
		foreach (int item in Path)
		{
			ResetPath(item);
		}
		Path.Clear();
		View?.MoodBar?.ClosePreviewValue();
	}

	private void ResetPath(int gridId)
	{
		View?.MapModule?.ResetPath(gridId);
	}

	public void SetMood(int mood, int? eventType = null, int? moodMin = null, int? moodMax = null, bool ignoreEvent = false)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		int changeCount = mood - MoodInternal;
		MoodInternal = mood;
		if (moodMin.HasValue && moodMax.HasValue)
		{
			MoodMin = moodMin.Value;
			MoodMax = moodMax.Value;
			View?.MoodBar?.SetLimit(MoodMin, MoodMax);
		}
		View?.MoodBar?.SetCurrentValue(mood);
		if (!ignoreEvent)
		{
			EventSystem.Instance.Emit(EEventName.RogueResMoodChange, mood, MoodMin, MoodMax);
		}
		if (!eventType.HasValue)
		{
			return;
		}
		RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		int[] showMoodChangeEventTypeArray = value.GetShowMoodChangeEventTypeArray();
		for (int i = 0; i < showMoodChangeEventTypeArray.Length; i++)
		{
			if (showMoodChangeEventTypeArray[i] == eventType)
			{
				PushGetItemData(MoodItemId, changeCount);
				break;
			}
		}
	}

	private void ResetViewPromise()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		if (ViewOpenPromise != null)
		{
			ViewOpenPromise.SetResult();
		}
		ViewOpenPromise = new CustomPromise();
		if (ViewLoadPromise != null)
		{
			ViewLoadPromise.SetResult();
		}
		ViewLoadPromise = new CustomPromise();
		if (ViewShowPromise != null)
		{
			ViewShowPromise.SetResult();
		}
		ViewShowPromise = new CustomPromise();
	}

	public void SetMoveTimeGap(int pathLength)
	{
		float value = ConfigCommonParamById.GetFloatConfig("MapRogueRoleMoveMaxDuration").Value;
		float value2 = ConfigCommonParamById.GetFloatConfig("MapRogueRoleMoveSpeed").Value;
		if ((float)pathLength * value2 > value)
		{
			MoveTimeGap = (int)Math.Floor(value / (float)pathLength);
		}
		else
		{
			MoveTimeGap = value2;
		}
	}

	public void OnTick(float delta)
	{
		if (GameStage == EMapRogueGameStage.Move)
		{
			TempPeriodTime += delta;
			if (TempPeriodTime < MoveTimeGap)
			{
				float progress = TempPeriodTime / MoveTimeGap;
				View?.MapModule?.SetRolePosByGrid(progress, LastMoveGridIndex, CurMoveGridIndex);
			}
			else
			{
				View?.MapModule?.SetRolePosByGrid(1f, LastMoveGridIndex, CurMoveGridIndex);
				CurOp?.Execute(this);
			}
		}
	}

	public void OnCheck(int gridIndex)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (IsStageAvailable)
		{
			CurSelectedIndex = gridIndex;
			EMovePathType moveState = MoveState;
			if (moveState == EMovePathType.UnSelect || moveState == EMovePathType.CannotWalk)
			{
				CurSelectedIndex = -1;
				return;
			}
			View?.MapModule?.FocusOnGrid(CurSelectedIndex);
			GameStage = EMapRogueGameStage.Wait;
			MapGridData gridData = MapGrids[CurSelectedIndex];
			View?.OpenPopupView(gridData);
		}
	}

	public void OnMove(int? gridIndex = null)
	{
		if (!IsStageAvailable)
		{
			return;
		}
		CurSelectedIndex = gridIndex ?? CurHoverIndex;
		if (MoveState != EMovePathType.CanMove)
		{
			CurSelectedIndex = -1;
			return;
		}
		View?.MapModule?.SetMapGridBgState(CurSelectedIndex, bSelectOn: true);
		Action<bool> callbackAfterConfirm = (bool confirm) =>
		{
			if (!confirm)
			{
				View?.MapModule?.SetMapGridBgState(CurSelectedIndex, bSelectOn: false);
			}
		};
		RequestMove(callbackAfterConfirm);
	}

	public void RequestMove(Action<bool>? callbackAfterConfirm = null)
	{
		if (!NotTipsRecommend && !IsOverEventRecommendLv(CurSelectedIndex))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MapRogueHighLvEventConfirm);
			confirmBoxDataNew.HasToggle = true;
			confirmBoxDataNew.ToggleTextKey = "RogueRes_LvlHint_Desc";
			confirmBoxDataNew.FunctionMap.Add(1, cancel);
			confirmBoxDataNew.FunctionMap.Add(2, moveRequest);
			confirmBoxDataNew.SetToggleFunction((bool isSelectOn) =>
			{
				NotTipsRecommend = isSelectOn;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else if (!NotTipsSkipBattle && IsGridCanSkipBattle(CurSelectedIndex))
		{
			ConfirmBoxDataNew confirmBoxDataNew2 = new ConfirmBoxDataNew(EConfirmBoxConfigId.RogueResSkipBattleConfirm);
			confirmBoxDataNew2.HasToggle = true;
			confirmBoxDataNew2.ToggleTextKey = "RogueRes_FightSweepConfirm_Hint";
			confirmBoxDataNew2.IsEscViewTriggerCallBack = false;
			confirmBoxDataNew2.FunctionMap.Add(0, cancel);
			confirmBoxDataNew2.FunctionMap.Add(1, noSkipBattle);
			confirmBoxDataNew2.FunctionMap.Add(2, skipBattle);
			confirmBoxDataNew2.SetToggleFunction((bool isSelectOn) =>
			{
				NotTipsSkipBattle = isSelectOn;
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew2);
		}
		else
		{
			moveRequest();
		}
		void cancel()
		{
			callbackAfterConfirm?.Invoke(obj: false);
		}
		void moveRequest()
		{
			callbackAfterConfirm?.Invoke(obj: true);
			GameStage = EMapRogueGameStage.Wait;
			MapRogueController.Instance.RequestMove(Path.GetRange(1, Path.Count - 1), (bool success) =>
			{
				if (!success)
				{
					GameStage = EMapRogueGameStage.Norm;
				}
			});
		}
		void noSkipBattle()
		{
			IsSkipBattle = false;
			moveRequest();
		}
		void skipBattle()
		{
			IsSkipBattle = true;
			moveRequest();
		}
	}

	public void MoveOneStep(int lastGridId, int gridId)
	{
		ResetPath(gridId);
		TempPeriodTime = 0f;
		LastMoveGridIndex = lastGridId;
		CurMoveGridIndex = gridId;
		View?.MapModule?.RolePanel.SetRoleDirection(gridId > lastGridId);
		RefreshPerspectiveModeGrid(gridId);
	}

	public void EndMove()
	{
		CurOp = null;
		Path.Clear();
		View?.MapModule?.RolePanel.SetRoleAnim(EMapRogueSpineAnim.Idle);
		View?.MapModule?.RolePanel.SetRolePosItemVisible(bVisible: true);
	}

	[AsyncStateMachine(typeof(_003CTeleportFlow_003Ed__114))]
	public UniTask TeleportFlow(int playerGridIndex, List<int> unlockGrids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportFlow_003Ed__114 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playerGridIndex = playerGridIndex;
		obj.unlockGrids = unlockGrids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportFlow_003Ed__114>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RoleAnimProxy(EMapRogueSpineAnim anim, bool loop = true)
	{
		View?.MapModule?.RolePanel.SetRoleAnim(anim, loop);
	}

	public void PushGetItemData(int itemId, int changeCount)
	{
		if (changeCount != 0)
		{
			IRogueGetListItemData item = new RogueGetListItemData
			{
				ItemId = itemId,
				ChangeCount = changeCount
			};
			GetItemDataList.Add(item);
		}
	}

	public IRogueGetListItemData? ShiftGetItemData()
	{
		if (GetItemDataList.Count == 0)
		{
			return null;
		}
		IRogueGetListItemData result = GetItemDataList[0];
		GetItemDataList.RemoveAt(0);
		return result;
	}

	public bool IsGetItemDataEmpty()
	{
		return GetItemDataList.Count == 0;
	}

	public int ExplorationCurrentProgress()
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreByInstId = MapRogueConfig.Instance.GetExploreByInstId(InstanceId);
		if (!exploreByInstId.HasValue)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (MapGridData mapGrid in MapGrids)
		{
			if (mapGrid.EventType > 0 && mapGrid.IsExplore)
			{
				dictionary.TryGetValue(mapGrid.EventType, out var value);
				dictionary[mapGrid.EventType] = value + 1;
			}
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			RogueResGridExplore value2 = exploreByInstId.Value;
			if (num4 >= value2.FinishCountTypeLength)
			{
				break;
			}
			value2 = exploreByInstId.Value;
			int[] array = MapRogueDefine.ParseNumbers(value2.FinishCountType(num3));
			if (array.Length >= 2)
			{
				int key = array[0];
				int num5 = array[1];
				dictionary.TryGetValue(key, out var value3);
				num += value3;
				num2 += num5;
			}
			num3++;
		}
		return (int)Math.Ceiling((double)num / (double)num2 * 100.0);
	}

	public List<IExploreData> GetAllExplorationData()
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		List<IExploreData> list = new List<IExploreData>();
		Nullable exploreByInstId = MapRogueConfig.Instance.GetExploreByInstId(InstanceId);
		if (!exploreByInstId.HasValue)
		{
			return list;
		}
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		RogueResGridExplore value2;
		foreach (MapGridData mapGrid in MapGrids)
		{
			if (mapGrid.EventType > 0)
			{
				if (mapGrid.IsExplore)
				{
					dictionary.TryGetValue(mapGrid.EventType, out var value);
					dictionary[mapGrid.EventType] = value + 1;
				}
				value2 = exploreByInstId.Value;
				if (value2.GetScoreMap(mapGrid.EventType).HasValue && mapGrid.IsExplore)
				{
					value2 = exploreByInstId.Value;
					int value3 = value2.GetScoreMap(mapGrid.EventType).Value;
					num += value3;
				}
			}
		}
		IExploreData item = new ExploreData
		{
			TitleId = "RogueResExplore_1",
			ValueTxt = num.ToString()
		};
		list.Add(item);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		while (true)
		{
			int num5 = num4;
			value2 = exploreByInstId.Value;
			if (num5 >= value2.FinishCountTypeLength)
			{
				break;
			}
			value2 = exploreByInstId.Value;
			int[] array = MapRogueDefine.ParseNumbers(value2.FinishCountType(num4));
			if (array.Length >= 2)
			{
				int key = array[0];
				int num6 = array[1];
				dictionary.TryGetValue(key, out var value4);
				num2 += value4;
				num3 += num6;
			}
			num4++;
		}
		int value5 = (int)Math.Ceiling((double)num2 / (double)num3 * 100.0);
		IExploreData item2 = new ExploreData
		{
			TitleId = "RogueResExplore_2",
			ValueTxt = $"{value5}%"
		};
		list.Add(item2);
		int num7 = 0;
		while (true)
		{
			int num8 = num7;
			value2 = exploreByInstId.Value;
			if (num8 >= value2.CountTypeALength)
			{
				break;
			}
			value2 = exploreByInstId.Value;
			int[] array2 = MapRogueDefine.ParseNumbers(value2.CountTypeA(num7));
			if (array2.Length >= 2)
			{
				int key2 = array2[0];
				int value6 = array2[1];
				dictionary.TryGetValue(key2, out var value7);
				ExploreData exploreData = new ExploreData();
				int num9 = num7;
				value2 = exploreByInstId.Value;
				string titleId;
				if (num9 >= value2.DescALength)
				{
					titleId = "";
				}
				else
				{
					value2 = exploreByInstId.Value;
					titleId = value2.DescA(num7);
				}
				exploreData.TitleId = titleId;
				exploreData.ValueTxt = $"{value7}/{value6}";
				IExploreData item3 = exploreData;
				list.Add(item3);
			}
			num7++;
		}
		int num10 = 0;
		while (true)
		{
			int num11 = num10;
			value2 = exploreByInstId.Value;
			if (num11 >= value2.CountTypeBLength)
			{
				break;
			}
			value2 = exploreByInstId.Value;
			int key3 = value2.CountTypeB(num10);
			dictionary.TryGetValue(key3, out var value8);
			ExploreData exploreData2 = new ExploreData();
			int num12 = num10;
			value2 = exploreByInstId.Value;
			string titleId2;
			if (num12 >= value2.DescBLength)
			{
				titleId2 = "";
			}
			else
			{
				value2 = exploreByInstId.Value;
				titleId2 = value2.DescB(num10);
			}
			exploreData2.TitleId = titleId2;
			exploreData2.ValueTxt = value8.ToString();
			IExploreData item4 = exploreData2;
			list.Add(item4);
			num10++;
		}
		return list;
	}

	public void TriggerGuideEventOnFocusStart()
	{
		EventSystem.Instance.Emit(EEventName.RogueMapMoveTweenStarOrEnd, p1: true);
	}

	public void TriggerGuideEventOnFocusEnd()
	{
		EventSystem.Instance.Emit(EEventName.RogueMapMoveTweenStarOrEnd, p1: false);
	}

	public MapRogueGameInfo()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		RogueResGlobalParam value = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
		FocusTweenTime = value.FocusTime;
		TeamLvInternal = 1;
		TeamLvAnimInterval = 1;
		LvItemId = ConfigCommonParamById.GetIntConfig("MapRogueLvItemId").GetValueOrDefault();
		MaskTagSet = new HashSet<EMapForbiddenTag>();
		MapScale = 1.0;
		SurroundingsGrids = new HashSet<int>();
		HoverSurroundingsGrids = new HashSet<int>();
		Path = new List<int>();
		MoodItemId = ConfigCommonParamById.GetIntConfig("MapRogueMoodItemId").GetValueOrDefault();
		GetItemDataList = new List<IRogueGetListItemData>();
		base._002Ector();
	}
}
