using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.AIGearStrategy;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Chess.TicTacToe;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Manipulate;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.Jigsaw;

public class SceneItemJigsawBaseComponent : EntityComponent
{
	private class JigsawState
	{
		public EJigsawSocketState State;

		public bool Occupancy;

		public int ActivatedNum;

		public JigsawState(EJigsawSocketState? state = null, bool? occupancy = null, int? activatedNum = null)
		{
			State = state.GetValueOrDefault();
			Occupancy = occupancy == true;
			ActivatedNum = activatedNum.GetValueOrDefault();
		}
	}

	private class BoxTraceCheckData
	{
		public Vector Location = Vector.Create();

		public int TagId;

		public JigsawIndex? CurIndex;

		public BoxTraceCheckData(Vector location, int tagId, JigsawIndex curIndex)
		{
			Location = location;
			TagId = tagId;
			CurIndex = curIndex;
		}
	}

	private struct Direction
	{
		public Vector Vector;

		public int Tag;

		public int RowDelta;

		public int ColDelta;
	}

	private static readonly float COS_45 = (float)Math.Cos(Math.PI / 4.0);

	private const int TIMER_PERIOD = 500;

	public JigsawFoundation? Config;

	private CreatureDataComponent? CreatureDataComp;

	private SceneItemActorComponent? ActorComp;

	private SceneItemMultiInteractionActorComponent? MultiActorComp;

	private readonly Dictionary<string, JigsawState> AllSockets = new Dictionary<string, JigsawState>();

	private readonly Dictionary<string, Vector> CacheIndexLocation = new Dictionary<string, Vector>();

	private readonly Dictionary<string, SceneItemJigsawItemComponent> ItemOnBase = new Dictionary<string, SceneItemJigsawItemComponent>();

	private JigsawIndex? CurrentAimIndex;

	private SceneItemJigsawItemComponent? CurrentAimItem;

	private int CurrentAimRotation;

	private bool IsShowing;

	private readonly HashSet<int> WaitAddingEntity = new HashSet<int>();

	private readonly Dictionary<Entity, List<BoxTraceCheckData>> BoxTraceMap = new Dictionary<Entity, List<BoxTraceCheckData>>();

	private TimerHandle? BoxTraceTimer;

	private TicTacToeGame? TicTacToeGame;

	private bool TicTacToeGameOverFailed;

	private bool IsRequestingMove;

	private JigsawIndex? RequestMoveSourceIndex;

	private bool IsBoardCanMovePiece = true;

	private Vector? PieceMovePoint0;

	private Vector? PieceMovePoint1;

	private Vector? PieceMovePoint2;

	private Vector? OldPieceOffset;

	private Vector? NewPieceOffset;

	private bool IsTicTacToeRoundRunning;

	private bool IsTicTacToePieceMovingInternal;

	private List<Vector>? TicTacToeSelectLocations;

	private JigsawIndex? TempJigsawIndex;

	private readonly Dictionary<AActor, SceneItemPickInteractComponent> PickPieceMap = new Dictionary<AActor, SceneItemPickInteractComponent>();

	private readonly Dictionary<AActor, JigsawIndex> PickGridMap = new Dictionary<AActor, JigsawIndex>();

	private SceneItemPickInteractComponent? ChessSelectItem;

	private readonly HashSet<SceneItemChessmanComponent> PlayerPieceChessmans = new HashSet<SceneItemChessmanComponent>();

	private readonly HashSet<int> WaitInitPieces = new HashSet<int>();

	private readonly HashSet<int> ChildPiecePbdataIds = new HashSet<int>();

	private SceneItemPickInteractComponent? LastSelectPickPiece;

	private Action<AActor>? RefreshPickBoundsEvent;

	private Action<bool>? TicTacToeGameOverEvent;

	private Action? OnWaitInitPiecesComplete;

	private Action? OnPiecePostMoveEventStart;

	private Action? OnPiecePostMoveEventEnd;

	private bool IsInPickInteraction;

	public bool IsTicTacToe => TicTacToeGame != null;

	private bool IsTicTacToePieceMoving
	{
		get
		{
			return IsTicTacToePieceMovingInternal;
		}
		set
		{
			if (IsTicTacToePieceMovingInternal == value)
			{
				return;
			}
			IsTicTacToePieceMovingInternal = value;
			foreach (SceneItemChessmanComponent playerPieceChessman in PlayerPieceChessmans)
			{
				playerPieceChessman.OnTicTacToePieceMovingChange(value);
			}
		}
	}

	public bool WaitingInitPiecesComplete => WaitInitPieces.Count == 0;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected I4, but got Unknown
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemJigsawBaseComponent>();
		JigsawFoundation config = (JigsawFoundation)((param is JigsawFoundation) ? param : null);
		Config = config;
		foreach (IJigsawPiece piece in Config.JigsawConfig.Pieces)
		{
			JigsawIndex jigsawIndex = new JigsawIndex(((IPieceBase)piece).Index.RowIndex, ((IPieceBase)piece).Index.ColumnIndex);
			EJigsawPieceState initState = piece.InitState;
			switch ((int)initState)
			{
			case 0:
				AllSockets[jigsawIndex.GetKey()] = new JigsawState();
				break;
			case 1:
				AllSockets[jigsawIndex.GetKey()] = new JigsawState(EJigsawSocketState.Correct);
				break;
			case 2:
				AllSockets[jigsawIndex.GetKey()] = new JigsawState(EJigsawSocketState.Active);
				break;
			}
		}
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		MultiActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMultiInteractionActorComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Invalid comparison between Unknown and I4
		GenDynamicBlock();
		if (CreatureDataComp.OccupiedGridInfo.Count > 0)
		{
			EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, MatchItemAfterAddEntity);
			WaitAddingEntity.Clear();
			foreach (KeyValuePair<int, OccupiedBoardGridInfo> item in CreatureDataComp.OccupiedGridInfo)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item.Key);
				WaitAddingEntity.Add(item.Key);
				if (entityByPbDataId != null && entityByPbDataId.IsInit)
				{
					MatchItem(entityByPbDataId);
				}
			}
		}
		if ((int)Config.CompleteCondition.Type == 3)
		{
			InitTicTacToeGame();
		}
		if (CreatureDataComp.DynamicGridInfo.Count > 0)
		{
			foreach (BoardGridDynamicConfig item2 in CreatureDataComp.DynamicGridInfo)
			{
				JigsawIndex index = new JigsawIndex(item2.RowIndex, item2.ColumnIndex);
				EJigsawSocketState newState = (EJigsawSocketState)item2.Flags;
				DynamicModifySocketState(index, newState);
			}
		}
		IsBoardCanMovePiece = CreatureDataComp.BoardCanMove;
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.Has<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, MatchItemAfterAddEntity))
		{
			EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, MatchItemAfterAddEntity);
		}
		if (BoxTraceTimer != null)
		{
			TimerSystem.Instance.Remove(BoxTraceTimer);
			BoxTraceTimer = null;
		}
		return true;
	}

	public void DeleteItem(SceneItemJigsawItemComponent item)
	{
		string key = item.PutDownIndex.GetKey();
		ItemOnBase.Remove(key);
	}

	private void MatchItemAfterAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		int pbDataId = component.GetPbDataId();
		if (WaitAddingEntity.Contains(pbDataId))
		{
			MatchItem(handle);
		}
		if (TicTacToeGame != null)
		{
			WorldEntity? entity = handle.Entity;
			SceneItemChessmanComponent obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemChessmanComponent>() : null);
			if (obj == null || !obj.RegisterOnSceneInteractionLoadCompleted(() =>
			{
				OnPieceAdd(pbDataId);
			}))
			{
				OnPieceAdd(pbDataId);
			}
		}
	}

	private void MatchItem(EntityHandle handle)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		SceneItemJigsawItemComponent component = ((Entity)handle.Entity).GetComponent<SceneItemJigsawItemComponent>();
		CreatureDataComponent component2 = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		BoardGridPositionInfo pos = CreatureDataComp.OccupiedGridInfo[component2.GetPbDataId()].Pos;
		JigsawIndex jigsawIndex = new JigsawIndex(pos.Row, pos.Column);
		component.Rotation = Number.op_Implicit(pos.RotAngle);
		Vector blockLocationByIndex = GetBlockLocationByIndex(jigsawIndex);
		Quat val = Rotator.Create(0f, (float)(-Number.op_Implicit(component.Rotation)), 0f).Quaternion((Quat)null);
		SceneItemActorComponent? actorComp = ActorComp;
		Nullable val2;
		if (actorComp == null)
		{
			val2 = null;
		}
		else
		{
			FTransformDouble actorTransform = actorComp.ActorTransform;
			FQuat val3 = val.ToUeQuat();
			FQuat val4 = actorTransform.TransformRotation(ref val3);
			val2 = val4.Rotator();
		}
		Nullable val5 = val2;
		((Entity)handle.Entity).GetComponent<SceneItemActorComponent>()?.SetActorLocationAndRotation(blockLocationByIndex.ToUeVector(false), val5.Value);
		SceneItemOutletComponent component3 = ((EntityComponent)this).Entity.GetComponent<SceneItemOutletComponent>();
		EItemFoundation type = (EItemFoundation)((component3 == null) ? 1 : ((int)component3.Config.Config.Type));
		SceneItemManipulatableComponent component4 = ((Entity)handle.Entity).GetComponent<SceneItemManipulatableComponent>();
		if (component4 != null)
		{
			component4.ActivatedOutlet = component3;
			component2.RelationId = CreatureDataComp.GetPbDataId();
		}
		PutDownItem(component, jigsawIndex, type);
		component4?.TryEnterMatchOutletState();
	}

	private void GenDynamicBlock()
	{
		int? modelId = Config.ModelId;
		if (modelId.HasValue && modelId.GetValueOrDefault() != 0)
		{
			List<JigsawIndex> list = new List<JigsawIndex>();
			Dictionary<string, List<int>> dictionary = new Dictionary<string, List<int>>();
			for (int i = 0; i < Config.JigsawConfig.Row; i++)
			{
				for (int j = 0; j < Config.JigsawConfig.Column; j++)
				{
					JigsawIndex jigsawIndex = new JigsawIndex(i, j);
					List<int> list2 = new List<int>();
					if (((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>().IsInState(SceneItemStateComponent.ESceneItemState.Completed))
					{
						switch (GetBlockStateByIndex(jigsawIndex))
						{
						case EJigsawSocketState.Active:
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位"]);
							list.Add(jigsawIndex);
							break;
						case EJigsawSocketState.Correct:
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位"]);
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.完成"]);
							list.Add(jigsawIndex);
							break;
						}
					}
					else
					{
						switch (GetBlockStateByIndex(jigsawIndex))
						{
						case EJigsawSocketState.Active:
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位"]);
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位.未完成"]);
							list.Add(jigsawIndex);
							break;
						case EJigsawSocketState.Correct:
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位"]);
							list2.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位.未完成"]);
							list.Add(jigsawIndex);
							break;
						}
					}
					dictionary[jigsawIndex.GetKey()] = list2;
				}
			}
			MultiActorComp.InitGenerateInfo(Config.ModelId.Value.ToString(), list, (JigsawIndex idx) => GetBlockLocationByIndex(idx, addOffset: false), dictionary, OnMultiInteractionActorsFinish);
		}
		else
		{
			MultiActorComp.SetIsFinish(value: true);
		}
	}

	public Vector? GetBlockLocationByIndex(JigsawIndex index, bool addOffset = true)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		if (index.Row >= Config.JigsawConfig.Row || index.Col >= Config.JigsawConfig.Column)
		{
			return null;
		}
		JigsawFoundation? config = Config;
		Nullable val = ((config != null) ? config.JigsawConfig.Shape : ((Nullable)null));
		CacheIndexLocation.TryGetValue(index.GetKey(), out Vector value);
		if ((value != null) & addOffset)
		{
			return value;
		}
		int row = Config.JigsawConfig.Row;
		int column = Config.JigsawConfig.Column;
		float num = (float)row / 2f - 0.5f;
		float num2 = (float)column / 2f - 0.5f;
		float num3 = num - (float)index.Row;
		float num4 = num2 - (float)index.Col;
		int size = Config.JigsawConfig.Size;
		Vector2D val2 = Vector2D.Create((double)num3, (double)num4);
		if (val == (Nullable)0)
		{
			val2 = Vector2D.Create((double)(0f - num4), (double)num3);
			float num5 = Math.Max(Math.Abs(num3), Math.Abs(num4));
			if (val2.Size() > 0.0)
			{
				float num6 = (float)((double)num5 / val2.Size());
				val2 = Vector2D.Create((double)num6, (double)num6).MultiplyEqual(val2);
			}
		}
		val2 = Vector2D.Create((double)size, (double)size).MultiplyEqual(val2);
		Vector val3 = Vector.ZeroVectorProxy;
		if (addOffset)
		{
			val3 = Vector.Create((double)Config.PlaceOffset.X.GetValueOrDefault(), (double)Config.PlaceOffset.Y.GetValueOrDefault(), (double)Config.PlaceOffset.Z.GetValueOrDefault());
		}
		FVectorDouble val4 = new FVectorDouble(val2.X + val3.X, 0.0 - val2.Y + val3.Y, val3.Z);
		Vector val5 = Vector.Create(0.0, 0.0, 0.0);
		FTransformDouble actorTransform = ActorComp.ActorTransform;
		FVectorDouble val6 = actorTransform.TransformPosition(ref val4);
		val5.FromUeVector(ref val6);
		if (addOffset)
		{
			CacheIndexLocation[index.GetKey()] = val5;
		}
		return val5;
	}

	public (Vector?, JigsawIndex?) CalcJigsawSocketLocation(bool ignoreOccupancy = false)
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)CameraController.Instance.MainModel.CameraLocation);
		Vector val2 = Vector.Create(0.0, 0.0, 0.0);
		CameraController.Instance.MainModel.CameraRotator.Vector(val2);
		val2.Normalize(9.99999993922529E-09);
		double num = 3.402823466E+38;
		JigsawIndex jigsawIndex = null;
		foreach (KeyValuePair<string, JigsawState> allSocket in AllSockets)
		{
			string key = allSocket.Key;
			JigsawState value = allSocket.Value;
			if (value.State != EJigsawSocketState.Block && (!value.Occupancy || ignoreOccupancy))
			{
				JigsawIndex jigsawIndex2 = JigsawIndex.GenObjFromKey(key);
				Vector? blockLocationByIndex = GetBlockLocationByIndex(jigsawIndex2);
				Vector val3 = Vector.Create((IVector)(object)val);
				blockLocationByIndex.Subtraction(val, val3);
				Vector val4 = Vector.Create((IVector)(object)val3);
				val3.Normalize(9.99999993922529E-09);
				double num2 = (double)(float)(Math.Acos(val3.DotProduct(val2)) * (180.0 / Math.PI)) * val4.Size();
				if (num2 < num)
				{
					num = num2;
					jigsawIndex = jigsawIndex2;
				}
			}
		}
		if (jigsawIndex == null)
		{
			return (null, null);
		}
		Vector val5 = Vector.Create((IVector)(object)GetBlockLocationByIndex(jigsawIndex));
		FTransformDouble actorTransform = ActorComp.ActorTransform;
		FVectorDouble val6 = val5.ToUeVector(false);
		FVectorDouble val7 = actorTransform.InverseTransformPosition(ref val6);
		val5.FromUeVector(ref val7);
		return (val5, jigsawIndex);
	}

	public bool CheckJigsawBlockIllegal(SceneItemJigsawItemComponent item, JigsawIndex socketIndex)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		if ((int)item.Config.FillCfg.Type == 1)
		{
			return false;
		}
		foreach (JigsawIndex item2 in item.GetActiveBlockOffset())
		{
			JigsawIndex jigsawIndex = new JigsawIndex(socketIndex.Row + item2.Row, socketIndex.Col + item2.Col);
			AllSockets.TryGetValue(jigsawIndex.GetKey(), out JigsawState value);
			if (value == null || value.State == EJigsawSocketState.Block || value.Occupancy)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckJigsawBlockCorrect(SceneItemJigsawItemComponent item, JigsawIndex socketIndex)
	{
		foreach (JigsawIndex item2 in item.GetActiveBlockOffset())
		{
			JigsawIndex jigsawIndex = new JigsawIndex(socketIndex.Row + item2.Row, socketIndex.Col + item2.Col);
			if (AllSockets[jigsawIndex.GetKey()].State != EJigsawSocketState.Correct)
			{
				return false;
			}
		}
		return true;
	}

	public void PutDownItem(SceneItemJigsawItemComponent item, JigsawIndex socketIndex, EItemFoundation type, bool needCheck = true)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Invalid comparison between Unknown and I4
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected Obj, but got Unknown
		((EntityComponent)item).Entity.GetComponent<SceneItemLevitateMagnetComponent>()?.UpdateBoxTrace(this, socketIndex);
		item.PutDownIndex = socketIndex;
		item.OnPutDownToBase(this);
		JigsawState jigsawState = AllSockets[socketIndex.GetKey()];
		if (jigsawState.State == EJigsawSocketState.Block || (jigsawState.Occupancy && (int)type != 2))
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)32, "[SceneItemJigsawBaseComponent.OnputDownItem] 目标位置不可用", default(ReadOnlySpan<(string, object)>));
			return;
		}
		List<JigsawIndex> list = new List<JigsawIndex>();
		EFillType type2 = item.Config.FillCfg.Type;
		if ((int)type2 != 0)
		{
			if ((int)type2 == 1)
			{
				list = GetNeedActivatedIndexByDirection(socketIndex, item.Direction, Number.op_Implicit(item.Rotation));
			}
		}
		else
		{
			list = item.GetActiveBlockOffset();
		}
		foreach (JigsawIndex item2 in list)
		{
			JigsawIndex jigsawIndex = new JigsawIndex(socketIndex.Row + item2.Row, socketIndex.Col + item2.Col);
			string key = jigsawIndex.GetKey();
			JigsawState jigsawState2 = AllSockets[key];
			if ((int)type == 1 && jigsawState2.State != EJigsawSocketState.Block)
			{
				jigsawState2.Occupancy = true;
			}
			int? num = null;
			if (jigsawState2.ActivatedNum == 0)
			{
				if (jigsawState2.State == EJigsawSocketState.Active)
				{
					num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位放置"];
				}
				else if (jigsawState2.State == EJigsawSocketState.Correct)
				{
					num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位放置"];
				}
			}
			jigsawState2.ActivatedNum++;
			if (jigsawState2.ActivatedNum > 0)
			{
				jigsawState2.Occupancy = true;
			}
			if (num.HasValue)
			{
				MultiActorComp.AddTagsByIndex(jigsawIndex, num.Value);
			}
			if ((int)type == 2 && key != socketIndex.GetKey() && !ItemOnBase.ContainsKey(key))
			{
				jigsawState2.Occupancy = false;
			}
		}
		ItemOnBase[socketIndex.GetKey()] = item;
		foreach (KeyValuePair<string, SceneItemJigsawItemComponent> item3 in ItemOnBase)
		{
			string key2 = item3.Key;
			SceneItemJigsawItemComponent value = item3.Value;
			JigsawIndex index = JigsawIndex.GenObjFromKey(key2);
			if (!BoxTraceMap.ContainsKey(((EntityComponent)value).Entity))
			{
				BoxTraceMap[((EntityComponent)value).Entity] = new List<BoxTraceCheckData>();
				if (BoxTraceTimer == null)
				{
					BoxTraceTimer = TimerSystem.Instance.Forever((TTimerAction)BoxTraceCheck, 500f, 1f, (Stat)null, (string)null, true);
				}
			}
			CheckMagnetTipsTag(index, value);
		}
		if (needCheck)
		{
			CheckFinish();
		}
	}

	public void CheckFinish()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		EJigsawCompleteCondition type = Config.CompleteCondition.Type;
		switch ((int)type)
		{
		default:
			return;
		case 0:
			foreach (KeyValuePair<string, JigsawState> allSocket in AllSockets)
			{
				JigsawState value2 = allSocket.Value;
				if (value2.State == EJigsawSocketState.Correct && value2.ActivatedNum <= 0)
				{
					return;
				}
			}
			break;
		case 2:
		{
			IJigsawCompleteCondition completeCondition = Config.CompleteCondition;
			foreach (IJigsawPieceMatch match in ((IPutInTheSpecifiedPiece)((completeCondition is IPutInTheSpecifiedPiece) ? completeCondition : null)).MatchList)
			{
				string key = JigsawIndex.GenKey(match.Index.RowIndex, match.Index.ColumnIndex);
				ItemOnBase.TryGetValue(key, out SceneItemJigsawItemComponent value);
				if (value == null || !((EntityComponent)value).Valid || value.CreatureDataComp.GetPbDataId() != match.EntityId)
				{
					return;
				}
			}
			break;
		}
		case 1:
		case 3:
			return;
		}
		RequestFinish();
	}

	public void PickUpItem(SceneItemJigsawItemComponent item, JigsawIndex socketIndex, EItemFoundation type, bool needCheck = true)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Invalid comparison between Unknown and I4
		item.OnPickUpFormBase(this);
		List<JigsawIndex> list = new List<JigsawIndex>();
		EFillType type2 = item.Config.FillCfg.Type;
		if ((int)type2 != 0)
		{
			if ((int)type2 == 1)
			{
				list = GetNeedActivatedIndexByDirection(socketIndex, item.Direction, Number.op_Implicit(item.Rotation));
			}
		}
		else
		{
			list = item.GetActiveBlockOffset();
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ((EntityComponent)item).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId());
		buffer[1] = ("SocketIndex", socketIndex.GetKey());
		buffer[2] = ("Direction", Convert.ToString(item.Direction, 2));
		buffer[3] = ("Rotation", item.Rotation);
		buffer[4] = ("offset", list);
		instance.Info((ELogModule)74, (ELogAuthor)32, "[SceneItemJigsawBaseComp] OnPickUpItem", (ReadOnlySpan<(string, object)>)buffer);
		foreach (JigsawIndex item2 in list)
		{
			JigsawIndex jigsawIndex = new JigsawIndex(socketIndex.Row + item2.Row, socketIndex.Col + item2.Col);
			string key = jigsawIndex.GetKey();
			JigsawState jigsawState = AllSockets[key];
			if ((int)type == 1 && jigsawState.State != EJigsawSocketState.Block)
			{
				jigsawState.Occupancy = false;
			}
			int? num = null;
			jigsawState.ActivatedNum--;
			if (jigsawState.ActivatedNum == 0)
			{
				if (jigsawState.State == EJigsawSocketState.Active)
				{
					num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位放置"];
				}
				else if (jigsawState.State == EJigsawSocketState.Correct)
				{
					num = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位放置"];
				}
				jigsawState.Occupancy = false;
			}
			if (num.HasValue)
			{
				MultiActorComp.RemoveTagsByIndex(jigsawIndex, num.Value);
			}
		}
		string text = "";
		foreach (KeyValuePair<string, SceneItemJigsawItemComponent> item3 in ItemOnBase)
		{
			if (item3.Value == item)
			{
				text = item3.Key;
				break;
			}
		}
		if (text != "")
		{
			ItemOnBase.Remove(text);
		}
		RemoveMagnetTipsTag(socketIndex);
		BoxTraceMap.Remove(((EntityComponent)item).Entity);
		if (needCheck)
		{
			CheckFinish();
		}
	}

	public EJigsawSocketState GetBlockStateByIndex(JigsawIndex index)
	{
		string key = index.GetKey();
		return AllSockets[key].State;
	}

	public void AimBlockByIndex(JigsawIndex index, SceneItemJigsawItemComponent item)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		if (index.GetKey() == CurrentAimIndex?.GetKey() && item.Rotation == Number.op_Implicit(CurrentAimRotation) && item == CurrentAimItem)
		{
			return;
		}
		SceneItemManipulatableComponent component = ((EntityComponent)item).Entity.GetComponent<SceneItemManipulatableComponent>();
		component?.TryRemoveTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.被控物.锁定底座"]);
		component?.TryAddTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.被控物.锁定底座"]);
		TryAddHideHintEvent();
		HideExistingHint();
		CurrentAimIndex = index;
		CurrentAimItem = item;
		CurrentAimRotation = Number.op_Implicit(item.Rotation);
		ResourceSystem.Instance.LoadAsync<ItemMaterialControllerActorData>(ManipulateConfig.Instance.MatControllerDaPath, (Action<ItemMaterialControllerActorData, string>)((ItemMaterialControllerActorData? data, string _) =>
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			if (data != null && ((UnrealObject)data).IsValid())
			{
				SceneItemActorComponent component2 = ((EntityComponent)CurrentAimItem).Entity.GetComponent<SceneItemActorComponent>();
				FTransformDouble transform = new FTransformDouble();
				FVectorDouble val2 = GetBlockLocationByIndex(CurrentAimIndex).ToUeVector(false);
				transform.SetLocation(ref val2);
				Quat val3 = Rotator.Create(0f, (float)(-Number.op_Implicit(item.Rotation)), 0f).Quaternion((Quat)null);
				SceneItemActorComponent? actorComp = ActorComp;
				Nullable val4;
				FQuat val5;
				if (actorComp == null)
				{
					val4 = null;
				}
				else
				{
					FTransformDouble actorTransform = actorComp.ActorTransform;
					val5 = val3.ToUeQuat();
					val4 = actorTransform.TransformRotation(ref val5);
				}
				Nullable val6 = val4;
				val5 = val6.Value;
				transform.SetRotation(ref val5);
				(component2.GetInteractionMainActor() as SceneInteractionActor).MakeActorProjection(transform, data);
			}
		}), 100, "js_undefined");
		bool flag = CheckJigsawBlockIllegal(item, index);
		foreach (JigsawIndex item2 in GetNeedShowAimBlock(index, item))
		{
			JigsawIndex index2 = new JigsawIndex(index.Row + item2.Row, index.Col + item2.Col);
			SceneInteractionActor interactionActorByIndex = MultiActorComp.GetInteractionActorByIndex(index2);
			if (interactionActorByIndex == null)
			{
				continue;
			}
			TArray<AActor> refActorsByTag = interactionActorByIndex.GetRefActorsByTag(GameplayTagUtils.GetGameplayTagById(flag ? GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.提示.错误"] : GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.提示.正确"]).Value);
			for (int num = 0; num < refActorsByTag.Num(); num++)
			{
				AActor val = refActorsByTag.Get(num);
				if (val != null)
				{
					val.SetActorHiddenInGame(false);
				}
			}
		}
	}

	private List<JigsawIndex> GetNeedShowAimBlock(JigsawIndex index, SceneItemJigsawItemComponent item, int? rotation = null)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		EFillType type = item.Config.FillCfg.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				return GetNeedActivatedIndexByDirection(index, item.Direction, rotation ?? Number.op_Implicit(item.Rotation));
			}
			return new List<JigsawIndex>();
		}
		return item.GetActiveBlockOffset(rotation);
	}

	private void TryAddHideHintEvent()
	{
		if (!IsShowing)
		{
			EventSystem.Instance.Add(EEventName.HideJigsawBaseHint, (Action)OnHideHint);
			IsShowing = true;
		}
	}

	private void TryRemoveHideHintEvent()
	{
		if (IsShowing)
		{
			EventSystem.Instance.Remove(EEventName.HideJigsawBaseHint, (Action)OnHideHint);
			IsShowing = false;
		}
	}

	private void OnHideHint()
	{
		HideExistingHint();
		TryRemoveHideHintEvent();
	}

	private void HideExistingHint()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentAimIndex != null && CurrentAimItem != null)
		{
			(((EntityComponent)CurrentAimItem).Entity.GetComponent<SceneItemActorComponent>().GetInteractionMainActor() as SceneInteractionActor).RemoveActorProjection();
			foreach (JigsawIndex item in GetNeedShowAimBlock(CurrentAimIndex, CurrentAimItem, CurrentAimRotation))
			{
				JigsawIndex index = new JigsawIndex(CurrentAimIndex.Row + item.Row, CurrentAimIndex.Col + item.Col);
				SceneInteractionActor interactionActorByIndex = MultiActorComp.GetInteractionActorByIndex(index);
				if (interactionActorByIndex == null)
				{
					continue;
				}
				TArray<AActor> refActorsByTag = interactionActorByIndex.GetRefActorsByTag(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.提示.错误"]).Value);
				for (int i = 0; i < refActorsByTag.Num(); i++)
				{
					AActor val = refActorsByTag.Get(i);
					if (val != null)
					{
						val.SetActorHiddenInGame(true);
					}
				}
				refActorsByTag = interactionActorByIndex.GetRefActorsByTag(GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.提示.正确"]).Value);
				for (int j = 0; j < refActorsByTag.Num(); j++)
				{
					AActor val2 = refActorsByTag.Get(j);
					if (val2 != null)
					{
						val2.SetActorHiddenInGame(true);
					}
				}
			}
		}
		CurrentAimIndex = null;
		CurrentAimItem = null;
	}

	public void RequestPutDownOrPickUpItem(SceneItemJigsawItemComponent item, JigsawIndex index, bool isPutDown)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		PlaceItemOnBoardRequest val = PlaceItemOnBoardRequest.Create();
		BoardGridPositionInfo val2 = BoardGridPositionInfo.Create();
		PositionAndRotate val3 = PositionAndRotate.Create();
		Vector val4 = Vector.Create();
		Rotator val5 = Rotator.Create();
		Entity entity = ((EntityComponent)item).Entity;
		SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
		Vector actorLocationProxy = component.ActorLocationProxy;
		Rotator actorRotationProxy = component.ActorRotationProxy;
		val2.Row = index.Row;
		val2.Column = index.Col;
		val2.RotAngle = Number.op_Implicit(item.Rotation);
		val4.X = (float)actorLocationProxy.X;
		val4.Y = (float)actorLocationProxy.Y;
		val4.Z = (float)actorLocationProxy.Z;
		val5.Pitch = actorRotationProxy.Pitch;
		val5.Roll = actorRotationProxy.Roll;
		val5.Yaw = actorRotationProxy.Yaw;
		val3.Pos = val4;
		val3.Rot = val5;
		val.TargetBoardEntityId = CreatureDataComp.GetCreatureDataId();
		val.PlacementEntityId = entity.GetComponent<CreatureDataComponent>().GetCreatureDataId();
		val.ToPlace = (isPutDown ? 1 : 0);
		val.PosOnBoard = val2;
		val.PosRot = val3;
		Net.Instance.Call((ERequestMessageId)23598, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			PlaceItemOnBoardResponse val6 = (PlaceItemOnBoardResponse)msg;
			ErrorCode errCode = val6.ErrCode;
			if ((int)errCode != 0 && (int)errCode != 1500026)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val6.ErrCode, (EResponseMessageId)22601);
			}
		}), 0);
	}

	private void RequestFinish()
	{
		CommitBoardRequest val = CommitBoardRequest.Create();
		val.BoardEntityId = CreatureDataComp.GetCreatureDataId();
		Net.Instance.Call((ERequestMessageId)22677, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			CommitBoardResponse val2 = (CommitBoardResponse)msg;
			if ((int)val2.ErrCode == 0)
			{
				OnFinish();
			}
			else if ((int)val2.ErrCode == 1500024)
			{
				TicTacToeGameOverFailed = true;
			}
			if ((int)Config.CompleteCondition.Type == 3)
			{
				OnTicTacToeGameOver();
			}
		}), 0);
	}

	public void OnFinish()
	{
		foreach (var (key, jigsawState2) in AllSockets)
		{
			if (jigsawState2.State == EJigsawSocketState.Correct)
			{
				MultiActorComp.AddTagsByIndex(JigsawIndex.GenObjFromKey(key), GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.完成"]);
			}
			if (jigsawState2.State != EJigsawSocketState.Block)
			{
				MultiActorComp.RemoveTagsByIndex(JigsawIndex.GenObjFromKey(key), GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位放置"]);
				MultiActorComp.RemoveTagsByIndex(JigsawIndex.GenObjFromKey(key), GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位.未完成"]);
				MultiActorComp.RemoveTagsByIndex(JigsawIndex.GenObjFromKey(key), GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位放置"]);
				MultiActorComp.RemoveTagsByIndex(JigsawIndex.GenObjFromKey(key), GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位.未完成"]);
			}
		}
		foreach (KeyValuePair<string, SceneItemJigsawItemComponent> item in ItemOnBase)
		{
			item.Value.OnFinish();
		}
	}

	private List<JigsawIndex> GetNeedActivatedIndexByDirection(JigsawIndex baseIndex, int direction, int angle)
	{
		List<JigsawIndex> list = new List<JigsawIndex>
		{
			new JigsawIndex(0, 0)
		};
		if (HasDirectionMarking(direction, EJigsawItemDirectionBit.W))
		{
			list.AddRange(GetNeedActivatedIndexByAngle(baseIndex, angle));
		}
		if (HasDirectionMarking(direction, EJigsawItemDirectionBit.S))
		{
			list.AddRange(GetNeedActivatedIndexByAngle(baseIndex, angle + 180));
		}
		if (HasDirectionMarking(direction, EJigsawItemDirectionBit.A))
		{
			list.AddRange(GetNeedActivatedIndexByAngle(baseIndex, angle + 90));
		}
		if (HasDirectionMarking(direction, EJigsawItemDirectionBit.D))
		{
			list.AddRange(GetNeedActivatedIndexByAngle(baseIndex, angle + 270));
		}
		return list;
	}

	private bool HasDirectionMarking(int direction, EJigsawItemDirectionBit directionBit)
	{
		return ((direction >> (int)directionBit) & 1) == 1;
	}

	private List<JigsawIndex> GetNeedActivatedIndexByAngle(JigsawIndex baseIndex, int angle)
	{
		List<JigsawIndex> list = new List<JigsawIndex>();
		_003C_003Ey__InlineArray4<Direction> buffer = default;
		buffer[0] = new Direction
		{
			RowDelta = -1,
			ColDelta = 0
		};
		buffer[1] = new Direction
		{
			RowDelta = 0,
			ColDelta = -1
		};
		buffer[2] = new Direction
		{
			RowDelta = 1,
			ColDelta = 0
		};
		buffer[3] = new Direction
		{
			RowDelta = 0,
			ColDelta = 1
		};
		Span<Direction> span = buffer;
		int index = ((int)Math.Floor((float)angle / 90f) % 4 + 4) % 4;
		for (int i = 0; i < Config.JigsawConfig.Row * Config.JigsawConfig.Column; i++)
		{
			int num = baseIndex.Row + span[index].RowDelta * i;
			int num2 = baseIndex.Col + span[index].ColDelta * i;
			if (num < 0 || num >= Config.JigsawConfig.Row || num2 < 0 || num2 >= Config.JigsawConfig.Column)
			{
				break;
			}
			AllSockets.TryGetValue(JigsawIndex.GenKey(num, num2), out JigsawState value);
			if (value != null && value.State == EJigsawSocketState.Block)
			{
				break;
			}
			list.Add(new JigsawIndex(num - baseIndex.Row, num2 - baseIndex.Col));
		}
		return list;
	}

	public JigsawIndex GetNextPosByDirection(JigsawIndex index, Vector direction, Entity item)
	{
		JigsawIndex jigsawIndex = new JigsawIndex(index.Row, index.Col);
		Vector val = Vector.Create((IVector)(object)direction);
		Vector val2 = Vector.Create((IVector)(object)ActorComp.ActorUpProxy);
		val2.Normalize(9.99999993922529E-09);
		Vector val3 = Vector.Create();
		double num = direction.DotProduct(val2);
		val2.Multiply(num, val3);
		val.SubtractionEqual(val3);
		val.Normalize(9.99999993922529E-09);
		Vector val4 = Vector.Create(0.0, 0.0, 0.0);
		ActorComp.ActorQuatProxy.RotateVector(Vector.BackwardVectorProxy, val4);
		Vector val5 = Vector.Create(0.0, 0.0, 0.0);
		ActorComp.ActorQuatProxy.RotateVector(Vector.LeftVectorProxy, val5);
		SceneItemLevitateMagnetComponent component = item.GetComponent<SceneItemLevitateMagnetComponent>();
		_003C_003Ey__InlineArray4<Direction> buffer = default;
		buffer[0] = new Direction
		{
			Vector = ActorComp.ActorForwardProxy,
			RowDelta = -1,
			ColDelta = 0
		};
		buffer[1] = new Direction
		{
			Vector = ActorComp.ActorRightProxy,
			RowDelta = 0,
			ColDelta = 1
		};
		buffer[2] = new Direction
		{
			Vector = val4,
			RowDelta = 1,
			ColDelta = 0
		};
		buffer[3] = new Direction
		{
			Vector = val5,
			RowDelta = 0,
			ColDelta = -1
		};
		Span<Direction> span = buffer;
		for (int i = 0; i < span.Length; i++)
		{
			Direction direction2 = span[i];
			if (!(MathUtils.Instance.DotProduct((IVector)(object)val, (IVector)(object)direction2.Vector) > (double)COS_45))
			{
				continue;
			}
			while (jigsawIndex.Row >= 0 && jigsawIndex.Row < Config.JigsawConfig.Row && jigsawIndex.Col >= 0 && jigsawIndex.Col < Config.JigsawConfig.Column)
			{
				jigsawIndex.Row += direction2.RowDelta;
				jigsawIndex.Col += direction2.ColDelta;
				if (!AllSockets.ContainsKey(jigsawIndex.GetKey()))
				{
					continue;
				}
				JigsawState jigsawState = AllSockets[jigsawIndex.GetKey()];
				if (jigsawState.State != EJigsawSocketState.Block)
				{
					Vector blockLocationByIndex = GetBlockLocationByIndex(jigsawIndex);
					if ((component == null || !component.StartBoxTrace(blockLocationByIndex)) && jigsawState.ActivatedNum == 0)
					{
						return jigsawIndex;
					}
					return index;
				}
			}
			return index;
		}
		return jigsawIndex;
	}

	public void OnItemMove(SceneItemJigsawItemComponent item, JigsawIndex targetIndex)
	{
		PickUpItem(item, item.PutDownIndex, (EItemFoundation)1, needCheck: false);
		PutDownItem(item, targetIndex, (EItemFoundation)1, needCheck: false);
		RequestMoveItem(item, targetIndex);
		CheckFinish();
	}

	public void RequestMoveItem(SceneItemJigsawItemComponent item, JigsawIndex index, JigsawIndex? sourceIndex = null)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		MovePlacementRequest val = MovePlacementRequest.Create();
		BoardGridPositionInfo val2 = BoardGridPositionInfo.Create();
		PositionAndRotate val3 = PositionAndRotate.Create();
		Vector val4 = Vector.Create();
		Rotator val5 = Rotator.Create();
		Entity entity = ((EntityComponent)item).Entity;
		SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
		Vector actorLocationProxy = component.ActorLocationProxy;
		Rotator actorRotationProxy = component.ActorRotationProxy;
		val2.Row = index.Row;
		val2.Column = index.Col;
		val2.RotAngle = Number.op_Implicit(item.Rotation);
		val4.X = (float)actorLocationProxy.X;
		val4.Y = (float)actorLocationProxy.Y;
		val4.Z = (float)actorLocationProxy.Z;
		val5.Pitch = actorRotationProxy.Pitch;
		val5.Roll = actorRotationProxy.Roll;
		val5.Yaw = actorRotationProxy.Yaw;
		val3.Pos = val4;
		val3.Rot = val5;
		val.TargetBoardEntityId = MathUtils.Instance.NumberToLong(CreatureDataComp.GetCreatureDataId());
		val.PlacementEntityId = MathUtils.Instance.NumberToLong(entity.GetComponent<CreatureDataComponent>().GetCreatureDataId());
		val.PosOnBoard = val2;
		val.PosRot = val3;
		JigsawFoundation? config = Config;
		if (config != null && (int)config.CompleteCondition.Type == 3)
		{
			RequestMoveSourceIndex = sourceIndex;
			IsRequestingMove = true;
		}
		Net.Instance.Call((ERequestMessageId)26801, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Invalid comparison between Unknown and I4
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Invalid comparison between Unknown and I4
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			MovePlacementResponse val6 = (MovePlacementResponse)msg;
			ErrorCode errCode = val6.ErrCode;
			if ((int)errCode != 0 && (int)errCode != 1500031 && (int)errCode != 1500033)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val6.ErrCode, (EResponseMessageId)29380);
			}
			JigsawFoundation? config2 = Config;
			if (config2 != null && (int)config2.CompleteCondition.Type == 3)
			{
				if ((int)val6.ErrCode == 0)
				{
					if (IsBoardCanMovePiece)
					{
						AfterTicTacToePieceMoveEventFinish();
					}
				}
				else if (RequestMoveSourceIndex != null)
				{
					MoveTicTacTocItem(item, RequestMoveSourceIndex, checkFinish: false, requestMove: false);
					((EntityComponent)item).Entity.GetComponent<SceneItemChessmanComponent>()?.SetTicTacToePieceLocation(RequestMoveSourceIndex, RefreshPickBoundsEvent);
				}
				RequestMoveSourceIndex = null;
			}
		}), 0);
	}

	public void OnBoardCanMovePlacementNotify(bool canMove)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		JigsawFoundation? config = Config;
		if (config != null && (int)config.CompleteCondition.Type == 3)
		{
			IsBoardCanMovePiece = canMove;
			if (canMove)
			{
				OnPiecePostMoveEventEnd?.Invoke();
				AfterTicTacToePieceMoveEventFinish();
			}
			else
			{
				OnPiecePostMoveEventStart?.Invoke();
			}
		}
	}

	public void RemoveMagnetTipsTag(JigsawIndex index)
	{
		MultiActorComp.RemoveTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.前"]);
		MultiActorComp.RemoveTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.后"]);
		MultiActorComp.RemoveTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.左"]);
		MultiActorComp.RemoveTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.右"]);
	}

	private void CheckMagnetTipsTag(JigsawIndex index, SceneItemJigsawItemComponent itemComp)
	{
		if (AllSockets[index.GetKey()].State == EJigsawSocketState.Correct)
		{
			return;
		}
		SceneItemLevitateMagnetComponent component = ((EntityComponent)itemComp).Entity.GetComponent<SceneItemLevitateMagnetComponent>();
		List<BoxTraceCheckData> list = new List<BoxTraceCheckData>();
		_003C_003Ey__InlineArray4<Direction> buffer = default;
		buffer[0] = new Direction
		{
			Tag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.前"],
			RowDelta = -1,
			ColDelta = 0
		};
		buffer[1] = new Direction
		{
			Tag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.后"],
			RowDelta = 1,
			ColDelta = 0
		};
		buffer[2] = new Direction
		{
			Tag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.左"],
			RowDelta = 0,
			ColDelta = -1
		};
		buffer[3] = new Direction
		{
			Tag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.悬浮磁石.底座.提示.右"],
			RowDelta = 0,
			ColDelta = 1
		};
		Span<Direction> span = buffer;
		for (int i = 0; i < span.Length; i++)
		{
			Direction direction = span[i];
			bool flag = false;
			JigsawIndex jigsawIndex = new JigsawIndex(index.Row, index.Col);
			while (jigsawIndex.Row >= 0 && jigsawIndex.Row < Config.JigsawConfig.Row && jigsawIndex.Col >= 0 && jigsawIndex.Col < Config.JigsawConfig.Column)
			{
				jigsawIndex.Row += direction.RowDelta;
				jigsawIndex.Col += direction.ColDelta;
				if (!AllSockets.ContainsKey(jigsawIndex.GetKey()))
				{
					continue;
				}
				JigsawState jigsawState = AllSockets[jigsawIndex.GetKey()];
				if (jigsawState.State == EJigsawSocketState.Block)
				{
					continue;
				}
				if (jigsawState.ActivatedNum != 0)
				{
					break;
				}
				Vector blockLocationByIndex = GetBlockLocationByIndex(jigsawIndex);
				list.Add(new BoxTraceCheckData(blockLocationByIndex, direction.Tag, index));
				if (component == null || !component.StartBoxTrace(blockLocationByIndex))
				{
					flag = true;
					if (!MultiActorComp.HasTagByIndex(index, direction.Tag))
					{
						MultiActorComp.AddTagsByIndex(index, direction.Tag);
					}
				}
				break;
			}
			if (!flag)
			{
				MultiActorComp.RemoveTagsByIndex(index, direction.Tag);
			}
		}
		BoxTraceMap[((EntityComponent)itemComp).Entity] = list;
	}

	public bool HasEmptySocket()
	{
		foreach (JigsawState value in AllSockets.Values)
		{
			if (value.State != EJigsawSocketState.Block && !value.Occupancy)
			{
				return true;
			}
		}
		return false;
	}

	public void DynamicModifySocketState(JigsawIndex index, EJigsawSocketState newState)
	{
		JigsawState jigsawState = AllSockets[index.GetKey()];
		if (jigsawState.State == newState)
		{
			return;
		}
		List<int> list = new List<int>();
		if (jigsawState.State == EJigsawSocketState.Block)
		{
			if (newState == EJigsawSocketState.Correct)
			{
				list.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位"]);
			}
			else
			{
				list.Add(GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位"]);
			}
			MultiActorComp.DynamicAddActorByIndex(index, list);
		}
		else if (newState != EJigsawSocketState.Block)
		{
			if (jigsawState.State == EJigsawSocketState.Correct)
			{
				MultiActorComp.RemoveTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位"]);
			}
			else if (jigsawState.State == EJigsawSocketState.Active)
			{
				MultiActorComp.RemoveTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位"]);
			}
			if (newState == EJigsawSocketState.Correct)
			{
				MultiActorComp.AddTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.正确位"]);
			}
			else
			{
				MultiActorComp.AddTagsByIndex(index, GameplayTagDefine.EGameplayTagId["关卡.Common.表现.拼图.底座.错误位"]);
			}
		}
		else
		{
			MultiActorComp.DynamicRemoveActorByIndex(index);
		}
		jigsawState.State = newState;
		foreach (var (key, itemComp) in ItemOnBase)
		{
			CheckMagnetTipsTag(JigsawIndex.GenObjFromKey(key), itemComp);
		}
	}

	private void BoxTraceCheck(float _)
	{
		if (BoxTraceMap.Count == 0 && BoxTraceTimer != null)
		{
			TimerSystem.Instance.Remove(BoxTraceTimer);
			BoxTraceTimer = null;
		}
		foreach (var (val2, list2) in BoxTraceMap)
		{
			SceneItemLevitateMagnetComponent component = val2.GetComponent<SceneItemLevitateMagnetComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				continue;
			}
			foreach (BoxTraceCheckData item in list2)
			{
				if (component.StartBoxTrace(item.Location))
				{
					if (MultiActorComp.HasTagByIndex(item.CurIndex, item.TagId))
					{
						MultiActorComp.RemoveTagsByIndex(item.CurIndex, item.TagId);
					}
				}
				else if (!MultiActorComp.HasTagByIndex(item.CurIndex, item.TagId))
				{
					MultiActorComp.AddTagsByIndex(item.CurIndex, item.TagId);
				}
			}
		}
	}

	public List<SceneItemJigsawItemComponent> GetAllItemOnBase()
	{
		List<SceneItemJigsawItemComponent> list = new List<SceneItemJigsawItemComponent>();
		foreach (SceneItemJigsawItemComponent value in ItemOnBase.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public JigsawIndex? GetPutItemIndex(SceneItemJigsawItemComponent inItem)
	{
		string text = "";
		foreach (var (text3, sceneItemJigsawItemComponent2) in ItemOnBase)
		{
			if (sceneItemJigsawItemComponent2 == inItem)
			{
				text = text3;
			}
		}
		if (text == "")
		{
			return null;
		}
		return JigsawIndex.GenObjFromKey(text);
	}

	private void RefreshPieceCircleMovePoints(int oldIndex, int newIndex)
	{
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		if (PieceMovePoint0 == null)
		{
			PieceMovePoint0 = Vector.Create();
			PieceMovePoint1 = Vector.Create();
			PieceMovePoint2 = Vector.Create();
			OldPieceOffset = Vector.Create();
			NewPieceOffset = Vector.Create();
		}
		int row = Config.JigsawConfig.Row;
		int column = Config.JigsawConfig.Column;
		OldPieceOffset.X = oldIndex % column;
		OldPieceOffset.Y = Math.Floor((double)oldIndex / (double)column);
		OldPieceOffset.Z = 0.0;
		NewPieceOffset.X = newIndex % column;
		NewPieceOffset.Y = Math.Floor((double)newIndex / (double)column);
		NewPieceOffset.Z = 0.0;
		float num = (float)row / 2f - 0.5f;
		float num2 = (float)column / 2f - 0.5f;
		Vector? oldPieceOffset = OldPieceOffset;
		oldPieceOffset.X -= (double)num2;
		Vector? oldPieceOffset2 = OldPieceOffset;
		oldPieceOffset2.Y -= (double)num;
		Vector? newPieceOffset = NewPieceOffset;
		newPieceOffset.X -= (double)num2;
		Vector? newPieceOffset2 = NewPieceOffset;
		newPieceOffset2.Y -= (double)num;
		double num3 = Math.Max(Math.Abs(OldPieceOffset.X), Math.Abs(OldPieceOffset.Y));
		double num4 = MathUtils.Instance.GetAngleByVector2D((IVector)(object)OldPieceOffset);
		double num5 = MathUtils.Instance.GetAngleByVector2D((IVector)(object)NewPieceOffset);
		if (num4 > 0.0 && num5 < 0.0)
		{
			num5 += 360.0;
		}
		else if (num4 < 0.0 && num5 > 0.0)
		{
			num4 += 360.0;
		}
		double num6 = num4 + (num5 - num4) * 1.0 / 4.0;
		double num7 = num4 + (num5 - num4) * 2.0 / 4.0;
		double num8 = num4 + (num5 - num4) * 3.0 / 4.0;
		MathUtils.Instance.GetVector2dByAngle(num6, PieceMovePoint0);
		MathUtils.Instance.GetVector2dByAngle(num7, PieceMovePoint1);
		MathUtils.Instance.GetVector2dByAngle(num8, PieceMovePoint2);
		int size = Config.JigsawConfig.Size;
		PieceMovePoint0.MultiplyEqual((double)size * num3);
		PieceMovePoint1.MultiplyEqual((double)size * num3);
		PieceMovePoint2.MultiplyEqual((double)size * num3);
		Vector? pieceMovePoint = PieceMovePoint0;
		pieceMovePoint.X += (double)Config.PlaceOffset.X.GetValueOrDefault();
		Vector? pieceMovePoint2 = PieceMovePoint0;
		pieceMovePoint2.Y += (double)Config.PlaceOffset.Y.GetValueOrDefault();
		PieceMovePoint0.Z = Config.PlaceOffset.Z.GetValueOrDefault();
		Vector? pieceMovePoint3 = PieceMovePoint1;
		pieceMovePoint3.X += (double)Config.PlaceOffset.X.GetValueOrDefault();
		Vector? pieceMovePoint4 = PieceMovePoint1;
		pieceMovePoint4.Y += (double)Config.PlaceOffset.Y.GetValueOrDefault();
		PieceMovePoint1.Z = Config.PlaceOffset.Z.GetValueOrDefault();
		Vector? pieceMovePoint5 = PieceMovePoint2;
		pieceMovePoint5.X += (double)Config.PlaceOffset.X.GetValueOrDefault();
		Vector? pieceMovePoint6 = PieceMovePoint2;
		pieceMovePoint6.Y += (double)Config.PlaceOffset.Y.GetValueOrDefault();
		PieceMovePoint2.Z = Config.PlaceOffset.Z.GetValueOrDefault();
		Vector? pieceMovePoint7 = PieceMovePoint0;
		FTransformDouble actorTransform = ActorComp.ActorTransform;
		FVectorDouble val = PieceMovePoint0.ToUeVector(false);
		FVectorDouble val2 = actorTransform.TransformPosition(ref val);
		pieceMovePoint7.FromUeVector(ref val2);
		Vector? pieceMovePoint8 = PieceMovePoint1;
		actorTransform = ActorComp.ActorTransform;
		val = PieceMovePoint1.ToUeVector(false);
		val2 = actorTransform.TransformPosition(ref val);
		pieceMovePoint8.FromUeVector(ref val2);
		Vector? pieceMovePoint9 = PieceMovePoint2;
		actorTransform = ActorComp.ActorTransform;
		val = PieceMovePoint2.ToUeVector(false);
		val2 = actorTransform.TransformPosition(ref val);
		pieceMovePoint9.FromUeVector(ref val2);
	}

	private void OnTicTacToePieceMove(int oldIndex, int newIndex)
	{
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		int column = Config.JigsawConfig.Column;
		int col = oldIndex % column;
		int row = (int)Math.Floor((double)oldIndex / (double)column);
		JigsawIndex? tempJigsawIndex = TempJigsawIndex;
		tempJigsawIndex.SetValue(row, col);
		string key = tempJigsawIndex.GetKey();
		if (!ItemOnBase.TryGetValue(key, out SceneItemJigsawItemComponent value) || value == null)
		{
			return;
		}
		int col2 = newIndex % column;
		int row2 = (int)Math.Floor((double)newIndex / (double)column);
		JigsawIndex tempJigsawIndex2 = TempJigsawIndex;
		tempJigsawIndex2.SetValue(row2, col2);
		string key2 = tempJigsawIndex2.GetKey();
		if (ItemOnBase.ContainsKey(key2))
		{
			return;
		}
		IsTicTacToePieceMoving = true;
		IsTicTacToeRoundRunning = true;
		ItemOnBase.Remove(value.PutDownIndex.GetKey());
		ItemOnBase.Add(tempJigsawIndex2.GetKey(), value);
		SceneItemChessmanComponent component = ((EntityComponent)value).Entity.GetComponent<SceneItemChessmanComponent>();
		JigsawFoundation? config = Config;
		bool flag = config != null && config.JigsawConfig.Shape == (Nullable)0;
		if (component != null)
		{
			if (TicTacToeGame.CheckIsCenter(oldIndex) || TicTacToeGame.CheckIsCenter(newIndex) || !flag)
			{
				component.OnTicTacToePieceMove(tempJigsawIndex2, AfterTicTacToePieceMove);
				return;
			}
			RefreshPieceCircleMovePoints(oldIndex, newIndex);
			component.OnTicTacToePieceMove(tempJigsawIndex2, AfterTicTacToePieceMove, PieceMovePoint0, PieceMovePoint1, PieceMovePoint2);
		}
	}

	private void AfterTicTacToePieceMove(AActor actor, SceneItemJigsawItemComponent item, JigsawIndex newJigsawIndex)
	{
		if (RefreshPickBoundsEvent != null && actor != null)
		{
			RefreshPickBoundsEvent(actor);
		}
		MoveTicTacTocItem(item, newJigsawIndex);
	}

	private void AfterTicTacToePieceMoveEventFinish()
	{
		if (!IsTicTacToeRoundRunning || TicTacToeGame == null)
		{
			return;
		}
		if (TicTacToeGame.IsFinish)
		{
			RequestFinish();
		}
		else if (IsRequestingMove)
		{
			IsRequestingMove = false;
			TicTacToeGame.NextRound();
			if (TicTacToeGame.IsPlayerRound)
			{
				IsTicTacToeRoundRunning = false;
				IsTicTacToePieceMoving = false;
			}
		}
	}

	private void OnTicTacToeGamePiecesFinish()
	{
		List<IJigsawPieceMatch> initMatchList = Config.InitMatchList;
		int column = Config.JigsawConfig.Column;
		CreatureDataComp.ComponentDataMap.TryGetValue("RenjuDataPb", out EntityComponentPb value);
		RenjuDataPb val = ((value != null) ? value.RenjuDataPb : null);
		if (val != null)
		{
			TicTacToeGame.SetCurrentRound(val.MoveCount);
			int lastMoveEntityConfigId = val.LastMoveEntityConfigId;
			if (lastMoveEntityConfigId != 0)
			{
				foreach (KeyValuePair<int, OccupiedBoardGridInfo> item in CreatureDataComp.OccupiedGridInfo)
				{
					if (lastMoveEntityConfigId != item.Key)
					{
						continue;
					}
					BoardGridPositionInfo pos = item.Value.Pos;
					if (pos != null)
					{
						int index = pos.Row * column + pos.Column;
						if (TicTacToeGame.CheckGameOver(index))
						{
							RequestFinish();
							return;
						}
					}
				}
				foreach (IJigsawPieceMatch item2 in initMatchList)
				{
					if (lastMoveEntityConfigId == item2.EntityId)
					{
						IPieceIndex index2 = item2.Index;
						int index3 = index2.RowIndex * column + index2.ColumnIndex;
						if (TicTacToeGame.CheckGameOver(index3))
						{
							RequestFinish();
							return;
						}
					}
				}
			}
		}
		PlayerPieceChessmans.Clear();
		int[] playerPieces = TicTacToeGame.GetPlayerPieces();
		foreach (int num in playerPieces)
		{
			int col = num % column;
			int row = (int)Math.Floor((double)num / (double)column);
			JigsawIndex? tempJigsawIndex = TempJigsawIndex;
			tempJigsawIndex.SetValue(row, col);
			string key = tempJigsawIndex.GetKey();
			if (!ItemOnBase.TryGetValue(key, out SceneItemJigsawItemComponent value2) || value2 == null)
			{
				continue;
			}
			Entity entity = ((EntityComponent)value2).Entity;
			SceneItemChessmanComponent sceneItemChessmanComponent = ((entity != null) ? entity.GetComponent<SceneItemChessmanComponent>() : null);
			if (sceneItemChessmanComponent != null)
			{
				PlayerPieceChessmans.Add(sceneItemChessmanComponent);
				if (IsInPickInteraction)
				{
					sceneItemChessmanComponent.OnTicTacToePieceMovingChange(IsTicTacToePieceMoving);
				}
			}
		}
	}

	private void InitTicTacToeGame()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Invalid comparison between Unknown and I4
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		JigsawFoundation? config = Config;
		IJigsawCompleteCondition obj = ((config != null) ? config.CompleteCondition : null);
		IActiveRenjuPiece val = (IActiveRenjuPiece)(object)((obj is IActiveRenjuPiece) ? obj : null);
		if (val == null || val.RenjuConfig.Count < 2 || CreatureDataComp.OccupiedGridInfo.Count < 1)
		{
			return;
		}
		if (TicTacToeGame == null)
		{
			TicTacToeGame = new TicTacToeGame();
		}
		TempJigsawIndex = new JigsawIndex(0, 0);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		IRenjuConfig val2 = null;
		IRenjuConfig val3 = null;
		foreach (IRenjuConfig item in val.RenjuConfig)
		{
			if ((int)item.Controller == 0)
			{
				val3 = item;
			}
			else if ((int)item.Controller == 1)
			{
				val2 = item;
			}
		}
		int column = Config.JigsawConfig.Column;
		bool isAiOffensive = false;
		if (val2 != null && val3 != null && val2.Order > val3.Order)
		{
			isAiOffensive = true;
		}
		TicTacToeGame.Init(isAiOffensive, OnTicTacToePieceMove);
		ChildPiecePbdataIds.Clear();
		WaitInitPieces.Clear();
		foreach (IJigsawPieceMatch initMatch in Config.InitMatchList)
		{
			IPieceIndex index = initMatch.Index;
			ChildPiecePbdataIds.Add(initMatch.EntityId);
			if (val2 != null && val2.EntityIds?.Contains(initMatch.EntityId) == true)
			{
				int num = index.RowIndex * column + index.ColumnIndex;
				dictionary.Add(initMatch.EntityId, num);
				list.Add(num);
			}
			else if (val3 != null && val3.EntityIds?.Contains(initMatch.EntityId) == true)
			{
				int num2 = index.RowIndex * column + index.ColumnIndex;
				dictionary2.Add(initMatch.EntityId, num2);
				list2.Add(num2);
			}
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(initMatch.EntityId);
			if (entityByPbDataId == null || !entityByPbDataId.IsInit)
			{
				WaitInitPieces.Add(initMatch.EntityId);
			}
		}
		TicTacToeGame.InitBoardInfo(list2, list, initOriginBoardInfo: true);
		list2.Clear();
		list.Clear();
		foreach (KeyValuePair<int, OccupiedBoardGridInfo> item2 in CreatureDataComp.OccupiedGridInfo)
		{
			BoardGridPositionInfo pos = item2.Value.Pos;
			if (pos != null)
			{
				if (val2 != null && val2.EntityIds?.Contains(item2.Key) == true)
				{
					int value = pos.Row * column + pos.Column;
					dictionary[item2.Key] = value;
				}
				else if (val3 != null && val3.EntityIds?.Contains(item2.Key) == true)
				{
					int value2 = pos.Row * column + pos.Column;
					dictionary2[item2.Key] = value2;
				}
			}
		}
		foreach (int value3 in dictionary.Values)
		{
			list.Add(value3);
		}
		foreach (int value4 in dictionary2.Values)
		{
			list2.Add(value4);
		}
		TicTacToeGame.InitBoardInfo(list2, list);
		if (WaitInitPieces.Count == 0)
		{
			OnTicTacToeGamePiecesFinish();
			OnWaitInitPiecesComplete?.Invoke();
		}
	}

	private void OnPieceAdd(int pbDataId)
	{
		if (WaitInitPieces.Remove(pbDataId) && WaitInitPieces.Count == 0 && (MultiActorComp == null || MultiActorComp.GetIsFinish()))
		{
			OnTicTacToeGameEnvironmentInitFinish();
		}
	}

	private void OnMultiInteractionActorsFinish()
	{
		if (TicTacToeGame != null && WaitInitPieces.Count == 0 && (MultiActorComp == null || MultiActorComp.GetIsFinish()))
		{
			OnTicTacToeGameEnvironmentInitFinish();
		}
	}

	private void OnTicTacToeGameEnvironmentInitFinish()
	{
		OnTicTacToeGamePiecesFinish();
		if (OnWaitInitPiecesComplete != null)
		{
			OnWaitInitPiecesComplete();
			return;
		}
		RenjuExitMatchedActionRequest val = RenjuExitMatchedActionRequest.Create();
		val.EntityId = MathUtils.Instance.NumberToLong(CreatureDataComp.GetCreatureDataId());
		Net.Instance.Call((ERequestMessageId)25656, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			RenjuExitMatchedActionResponse val2 = (RenjuExitMatchedActionResponse)msg;
			Log.Instance.Info((ELogModule)33, (ELogAuthor)37, "OnWaitInitPiecesComplete RenjuExitMatchedActionResponse", new ReadOnlySpan<(string, object)>(("ErrorCode", (object)val2.ErrCode)));
		}), 0);
	}

	public void ResetTicTacToeGame()
	{
		if (TicTacToeGame == null || (TicTacToeGame.IsFinish && !TicTacToeGameOverFailed))
		{
			return;
		}
		TicTacToeGameOverFailed = false;
		IsRequestingMove = false;
		RequestMoveSourceIndex = null;
		LastSelectPickPiece = null;
		IsTicTacToeRoundRunning = false;
		IsTicTacToePieceMovingInternal = false;
		long? num = CreatureDataComp?.GetCreatureDataId();
		if (!num.HasValue || num == 0)
		{
			return;
		}
		RenjuResetRequest val = RenjuResetRequest.Create();
		val.EntityId = num.Value;
		Net.Instance.Call((ERequestMessageId)16999, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			RenjuResetResponse val2 = (RenjuResetResponse)msg;
			if ((int)val2 != 0 && (int)val2.ErrCode == 0)
			{
				Dictionary<int, SceneItemJigsawItemComponent> dictionary = new Dictionary<int, SceneItemJigsawItemComponent>();
				foreach (SceneItemJigsawItemComponent value2 in ItemOnBase.Values)
				{
					int pbDataId = value2.CreatureDataComp.GetPbDataId();
					dictionary.Add(pbDataId, value2);
				}
				JigsawFoundation? config = Config;
				List<IJigsawPieceMatch> list = ((config != null) ? config.InitMatchList : null);
				if (list != null)
				{
					ItemOnBase.Clear();
					foreach (IJigsawPieceMatch item in list)
					{
						int entityId = item.EntityId;
						if (dictionary.TryGetValue(entityId, out var value))
						{
							JigsawIndex jigsawIndex = new JigsawIndex(item.Index.RowIndex, item.Index.ColumnIndex);
							ItemOnBase.Add(jigsawIndex.GetKey(), value);
							MoveTicTacTocItem(value, jigsawIndex, checkFinish: false, requestMove: false);
							((EntityComponent)value).Entity.GetComponent<SceneItemChessmanComponent>()?.SetTicTacToePieceLocation(jigsawIndex, RefreshPickBoundsEvent);
						}
					}
					TicTacToeGame.ResetGame();
				}
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("PbDataId", CreatureDataComp?.GetPbDataId());
				instance.Info((ELogModule)33, (ELogAuthor)37, "ResetTicTacToeGame Failed", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	public List<Vector>? OnItemTicTacToeSelect(SceneItemPickInteractComponent pickItem)
	{
		JigsawIndex index = pickItem.Index;
		if (index == null)
		{
			return null;
		}
		if (TicTacToeSelectLocations == null)
		{
			TicTacToeSelectLocations = new List<Vector>();
		}
		int column = Config.JigsawConfig.Column;
		int selectIndex = index.Row * column + index.Col;
		IReadOnlyList<int> noneNeighbors = TicTacToeGame.GetNoneNeighbors(selectIndex);
		TicTacToeSelectLocations.Clear();
		foreach (int item in noneNeighbors)
		{
			int col = item % column;
			int row = (int)Math.Floor((double)item / (double)column);
			TempJigsawIndex.SetValue(row, col);
			Vector blockLocationByIndex = GetBlockLocationByIndex(TempJigsawIndex);
			if (blockLocationByIndex != null)
			{
				TicTacToeSelectLocations.Add(blockLocationByIndex);
			}
		}
		ChessSelectItem = pickItem;
		return TicTacToeSelectLocations;
	}

	public bool OnGridTicTacToeClick(JigsawIndex index)
	{
		SceneItemJigsawItemComponent sceneItemJigsawItemComponent = ChessSelectItem?.Item;
		if (sceneItemJigsawItemComponent == null)
		{
			return false;
		}
		int column = Config.JigsawConfig.Column;
		int index2 = index.Row * column + index.Col;
		if (!TicTacToeGame.CheckCanMove(index2))
		{
			return false;
		}
		OnItemTicTacToeMove(sceneItemJigsawItemComponent, index);
		if (ChessSelectItem != null)
		{
			ChessSelectItem.OnSelectEnd();
			ChessSelectItem = null;
		}
		return true;
	}

	private void MoveTicTacTocItem(SceneItemJigsawItemComponent item, JigsawIndex targetIndex, bool checkFinish = true, bool requestMove = true)
	{
		JigsawIndex sourceIndex = null;
		if (requestMove)
		{
			sourceIndex = new JigsawIndex(item.PutDownIndex.Row, item.PutDownIndex.Col);
		}
		item.OnPickUpFormBase(this);
		if (item.PutDownIndex == null)
		{
			JigsawIndex jigsawIndex = (item.PutDownIndex = new JigsawIndex(0, 0));
		}
		item.PutDownIndex.DeepCopy(targetIndex);
		if (requestMove)
		{
			RequestMoveItem(item, targetIndex, sourceIndex);
		}
		item.OnPutDownToBase(this);
		if (checkFinish)
		{
			CheckFinish();
		}
	}

	public void OnItemTicTacToeMove(SceneItemJigsawItemComponent item, JigsawIndex targetIndex)
	{
		if (IsTicTacToe)
		{
			int column = Config.JigsawConfig.Column;
			int oldIndex = item.PutDownIndex.Row * column + item.PutDownIndex.Col;
			int newIndex = targetIndex.Row * column + targetIndex.Col;
			TicTacToeGame.OnIndexMove(oldIndex, newIndex);
		}
	}

	public List<AActor> GetPickItemActors()
	{
		PickPieceMap.Clear();
		PickGridMap.Clear();
		List<AActor> list = new List<AActor>();
		foreach (int childPiecePbdataId in ChildPiecePbdataIds)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(childPiecePbdataId);
			if (entityByPbDataId == null)
			{
				continue;
			}
			SceneItemPickInteractComponent component = EntitySystem.Instance.GetComponent<SceneItemPickInteractComponent>(entityByPbDataId.Id);
			if (component == null)
			{
				continue;
			}
			SceneItemActorComponent component2 = EntitySystem.Instance.GetComponent<SceneItemActorComponent>(entityByPbDataId.Id);
			SceneItemJigsawItemComponent component3 = EntitySystem.Instance.GetComponent<SceneItemJigsawItemComponent>(entityByPbDataId.Id);
			if (component3 == null)
			{
				continue;
			}
			JigsawIndex putDownIndex = component3.PutDownIndex;
			int column = Config.JigsawConfig.Column;
			int index = putDownIndex.Row * column + putDownIndex.Col;
			TicTacToeGame? ticTacToeGame = TicTacToeGame;
			if (ticTacToeGame != null && ticTacToeGame.CheckIsPlayerPiece(index))
			{
				AActor val = component2?.GetInteractionMainActor();
				if (val != null)
				{
					PickPieceMap.Add(val, component);
					list.Add(val);
				}
			}
		}
		for (int i = 0; i < Config.JigsawConfig.Row; i++)
		{
			for (int j = 0; j < Config.JigsawConfig.Column; j++)
			{
				JigsawIndex jigsawIndex = new JigsawIndex(i, j);
				SceneInteractionActor interactionActorByIndex = MultiActorComp.GetInteractionActorByIndex(jigsawIndex);
				if (interactionActorByIndex != null)
				{
					PickGridMap.Add((AActor)(object)interactionActorByIndex, jigsawIndex);
					list.Add((AActor)(object)interactionActorByIndex);
				}
			}
		}
		return list;
	}

	public void ClearLevelPickSelect()
	{
		if (LastSelectPickPiece != null)
		{
			LastSelectPickPiece.OnSelectEnd();
			((EntityComponent)LastSelectPickPiece).Entity.GetComponent<SceneItemChessmanComponent>()?.OnTicTacToePieceSelect(select: false, controller: true);
			LastSelectPickPiece = null;
		}
		IsTicTacToePieceMoving = false;
	}

	public void LevelPickSelectUndefined()
	{
		if (LastSelectPickPiece == null)
		{
			return;
		}
		ClearLevelPickSelect();
		foreach (SceneItemChessmanComponent playerPieceChessman in PlayerPieceChessmans)
		{
			playerPieceChessman.OnTicTacToePieceSelect(select: false, controller: true);
		}
	}

	public void ForceResetPieceSelect(bool isEnter)
	{
		if (isEnter)
		{
			LastSelectPickPiece = null;
			IsTicTacToePieceMoving = false;
			{
				foreach (SceneItemChessmanComponent playerPieceChessman in PlayerPieceChessmans)
				{
					playerPieceChessman.OnTicTacToePieceSelect(select: false, controller: true);
				}
				return;
			}
		}
		foreach (SceneItemChessmanComponent playerPieceChessman2 in PlayerPieceChessmans)
		{
			playerPieceChessman2.OnTicTacToePieceSelect(select: false, controller: false);
		}
	}

	public void OnLevelPickClick(AActor actor)
	{
		TicTacToeGame? ticTacToeGame = TicTacToeGame;
		if ((ticTacToeGame != null && ticTacToeGame.IsFinish) || IsTicTacToePieceMoving || IsTicTacToeRoundRunning || (PickGridMap.TryGetValue(actor, out JigsawIndex value) && value != null && OnGridTicTacToeClick(value)) || !PickPieceMap.TryGetValue(actor, out SceneItemPickInteractComponent value2) || value2 == null)
		{
			return;
		}
		ClearLevelPickSelect();
		value2.OnSelect();
		LastSelectPickPiece = value2;
		SceneItemChessmanComponent component = ((EntityComponent)LastSelectPickPiece).Entity.GetComponent<SceneItemChessmanComponent>();
		component?.OnTicTacToePieceSelect(select: true, controller: false);
		foreach (SceneItemChessmanComponent playerPieceChessman in PlayerPieceChessmans)
		{
			if (playerPieceChessman != component)
			{
				playerPieceChessman.OnTicTacToePieceSelect(select: false, controller: false);
			}
		}
	}

	private void OnTicTacToeGameOver()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("PlayerWin", TicTacToeGame?.PlayerWin ?? false);
		buffer[1] = ("AiWin", TicTacToeGame?.AiWin ?? false);
		instance.Info((ELogModule)74, (ELogAuthor)37, "[SceneItemJigsawBaseComponent.OnTicTacToeGameOver]", (ReadOnlySpan<(string, object)>)buffer);
		TicTacToeGameOverEvent?.Invoke(TicTacToeGame?.PlayerWin ?? false);
	}

	public void RegisterPickControllerEvents(Action<AActor> refreshPickBoundsEvent, Action<bool> ticTacToeGameOverEvent, Action onWaitInitPiecesComplete, Action onPiecePostMoveEventStart, Action onPiecePostMoveEventEnd)
	{
		IsInPickInteraction = true;
		RefreshPickBoundsEvent = refreshPickBoundsEvent;
		TicTacToeGameOverEvent = ticTacToeGameOverEvent;
		OnWaitInitPiecesComplete = onWaitInitPiecesComplete;
		OnPiecePostMoveEventStart = onPiecePostMoveEventStart;
		OnPiecePostMoveEventEnd = onPiecePostMoveEventEnd;
	}

	public void UnregisterPickControllerEvents()
	{
		IsInPickInteraction = false;
		RefreshPickBoundsEvent = null;
		TicTacToeGameOverEvent = null;
		OnWaitInitPiecesComplete = null;
		OnPiecePostMoveEventStart = null;
		OnPiecePostMoveEventEnd = null;
	}

	public void RegisterAiInfo(BP_AIGearStrategy_C? config)
	{
		if (TicTacToeGame != null && config != null)
		{
			TicTacToeGame.RefreshAiInfo(config);
		}
	}

	public void RefreshAiEnable(bool enable)
	{
		if (TicTacToeGame != null)
		{
			TicTacToeGame.RefreshAiEnable(enable);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemJigsawBaseComponent sceneItemJigsawBaseComponent = (SceneItemJigsawBaseComponent)(object)componentTemplate;
		if (sceneItemJigsawBaseComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.MultiActorComp == null)
		{
			MultiActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MultiActorComp), "MultiActorComp"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.AllSockets != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AllSockets), "AllSockets"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.CacheIndexLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheIndexLocation), "CacheIndexLocation"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.ItemOnBase != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ItemOnBase), "ItemOnBase"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.CurrentAimIndex == null)
		{
			CurrentAimIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentAimIndex), "CurrentAimIndex"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.CurrentAimItem == null)
		{
			CurrentAimItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentAimItem), "CurrentAimItem"))
		{
			return false;
		}
		CurrentAimRotation = sceneItemJigsawBaseComponent.CurrentAimRotation;
		IsShowing = sceneItemJigsawBaseComponent.IsShowing;
		if (sceneItemJigsawBaseComponent.WaitAddingEntity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(WaitAddingEntity), "WaitAddingEntity"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.BoxTraceMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoxTraceMap), "BoxTraceMap"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.BoxTraceTimer == null)
		{
			BoxTraceTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BoxTraceTimer), "BoxTraceTimer"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.TicTacToeGame == null)
		{
			TicTacToeGame = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TicTacToeGame), "TicTacToeGame"))
		{
			return false;
		}
		TicTacToeGameOverFailed = sceneItemJigsawBaseComponent.TicTacToeGameOverFailed;
		IsRequestingMove = sceneItemJigsawBaseComponent.IsRequestingMove;
		if (sceneItemJigsawBaseComponent.RequestMoveSourceIndex == null)
		{
			RequestMoveSourceIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RequestMoveSourceIndex), "RequestMoveSourceIndex"))
		{
			return false;
		}
		IsBoardCanMovePiece = sceneItemJigsawBaseComponent.IsBoardCanMovePiece;
		if (sceneItemJigsawBaseComponent.PieceMovePoint0 == null)
		{
			PieceMovePoint0 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PieceMovePoint0), "PieceMovePoint0"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.PieceMovePoint1 == null)
		{
			PieceMovePoint1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PieceMovePoint1), "PieceMovePoint1"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.PieceMovePoint2 == null)
		{
			PieceMovePoint2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PieceMovePoint2), "PieceMovePoint2"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.OldPieceOffset == null)
		{
			OldPieceOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OldPieceOffset), "OldPieceOffset"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.NewPieceOffset == null)
		{
			NewPieceOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NewPieceOffset), "NewPieceOffset"))
		{
			return false;
		}
		IsTicTacToeRoundRunning = sceneItemJigsawBaseComponent.IsTicTacToeRoundRunning;
		IsTicTacToePieceMovingInternal = sceneItemJigsawBaseComponent.IsTicTacToePieceMovingInternal;
		if (sceneItemJigsawBaseComponent.TicTacToeSelectLocations == null)
		{
			TicTacToeSelectLocations = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TicTacToeSelectLocations), "TicTacToeSelectLocations"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.TempJigsawIndex == null)
		{
			TempJigsawIndex = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempJigsawIndex), "TempJigsawIndex"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.PickPieceMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PickPieceMap), "PickPieceMap"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.PickGridMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PickGridMap), "PickGridMap"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.ChessSelectItem == null)
		{
			ChessSelectItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ChessSelectItem), "ChessSelectItem"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.PlayerPieceChessmans != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<SceneItemChessmanComponent>(PlayerPieceChessmans), "PlayerPieceChessmans"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.WaitInitPieces != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(WaitInitPieces), "WaitInitPieces"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.ChildPiecePbdataIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(ChildPiecePbdataIds), "ChildPiecePbdataIds"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.LastSelectPickPiece == null)
		{
			LastSelectPickPiece = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSelectPickPiece), "LastSelectPickPiece"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.RefreshPickBoundsEvent == null)
		{
			RefreshPickBoundsEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RefreshPickBoundsEvent), "RefreshPickBoundsEvent"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.TicTacToeGameOverEvent == null)
		{
			TicTacToeGameOverEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TicTacToeGameOverEvent), "TicTacToeGameOverEvent"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.OnWaitInitPiecesComplete == null)
		{
			OnWaitInitPiecesComplete = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnWaitInitPiecesComplete), "OnWaitInitPiecesComplete"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.OnPiecePostMoveEventStart == null)
		{
			OnPiecePostMoveEventStart = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnPiecePostMoveEventStart), "OnPiecePostMoveEventStart"))
		{
			return false;
		}
		if (sceneItemJigsawBaseComponent.OnPiecePostMoveEventEnd == null)
		{
			OnPiecePostMoveEventEnd = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnPiecePostMoveEventEnd), "OnPiecePostMoveEventEnd"))
		{
			return false;
		}
		IsInPickInteraction = sceneItemJigsawBaseComponent.IsInPickInteraction;
		return true;
	}
}
