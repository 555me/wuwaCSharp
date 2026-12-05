using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using AkiClient.Game.Aki.Data.Gameplay.Tetris;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGamePlay;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks;

[Model(0)]
public class SlidingBlocksModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitGameData_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public SlidingBlocksModel _003C_003E4__this;

		public IFinishTetris config;

		public Transform originTransform;

		public GeneralLogicTreeContext context;

		private Awaiter<Bp_Tetris_C?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlidingBlocksModel slidingBlocksModel = _003C_003E4__this;
			bool result2;
			try
			{
				Awaiter<Bp_Tetris_C> val;
				if (num != 0)
				{
					slidingBlocksModel.SwitchStage(SlidingBlocksDefine.EGameStage.Init, bFireEvent: false);
					val = SlidingBlocksGlobal.LoadSettingData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Bp_Tetris_C>, _003CInitGameData_003Ed__10>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				Bp_Tetris_C result = val.GetResult();
				if (result == null || !((UnrealObject)result).IsValid())
				{
					result2 = false;
				}
				else
				{
					slidingBlocksModel.GameData.Init(config, originTransform, result, context);
					if (slidingBlocksModel.GameData.AvailableTetrominoConfigs.Count == 0)
					{
						Log.Instance.Error((ELogModule)326, (ELogAuthor)19, "可用的组合方块列表为空", default(ReadOnlySpan<(string, object)>));
						result2 = false;
					}
					else
					{
						result2 = true;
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

	public readonly bool EnableDebug;

	public UStaticMesh? BoxMeshCache;

	public readonly SlidingBlocksGameData GameData = new SlidingBlocksGameData();

	public SlidingBlocksDefine.EGameStage GameStage;

	private static SlidingBlocksModel? _Instance;

	public bool IsInGame
	{
		get
		{
			SlidingBlocksDefine.EGameStage gameStage = GameStage;
			if (gameStage > SlidingBlocksDefine.EGameStage.None)
			{
				return gameStage <= SlidingBlocksDefine.EGameStage.Settlement;
			}
			return false;
		}
	}

	public bool IsGameRunning => GameStage == SlidingBlocksDefine.EGameStage.GameRunning;

	public static SlidingBlocksModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		EffectSystem.Instance.StopEffectById(GameData.AreaLoopEffectHandle, "SlidingBlocksModel.OnLeaveLevel", immediately: true);
		GameData.AreaLoopEffectHandle = 0;
		return true;
	}

	protected override bool OnClear()
	{
		BoxMeshCache = null;
		return true;
	}

	[AsyncStateMachine(typeof(_003CInitGameData_003Ed__10))]
	public UniTask<bool> InitGameData(IFinishTetris config, Transform originTransform, GeneralLogicTreeContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CInitGameData_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.originTransform = originTransform;
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitGameData_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnGameOver()
	{
		SwitchStage(SlidingBlocksDefine.EGameStage.None, bFireEvent: false);
		GameData.Reset();
		SlidingBlocksGlobal.ClearSettingData();
	}

	public bool AddMino(string styleName, double x, double y, SlidingBlocksDefine.EAddMinoReason reason)
	{
		AActor val = SlidingBlocksUtil.CreateDynamicCube(styleName, x, y, GameData.OriginTransform, BoxMeshCache);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("styleName", styleName);
			buffer[1] = ("coord", $"({x},{y})");
			instance.Error((ELogModule)326, (ELogAuthor)19, "SlidingBlocksModel.AddMino：创建cubeActor失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Mino minoData = new Mino(styleName, Vector2D.Create(x, y), val, SlidingBlocksDefine.EMinoParent.Board);
		GameData.AddMinoData(x, y, minoData, reason);
		return true;
	}

	public void EnterNextStage()
	{
		GameStage++;
		EventSystem.Instance.Emit(EEventName.SlidingBlockGameStageChanged);
	}

	public void SwitchStage(SlidingBlocksDefine.EGameStage stage, bool bFireEvent = true)
	{
		GameStage = stage;
		if (bFireEvent)
		{
			EventSystem.Instance.Emit(EEventName.SlidingBlockGameStageChanged);
		}
	}

	public void SetCurTetromino(Tetromino? tetromino)
	{
		if (tetromino != null)
		{
			GameData.CurTetromino = tetromino;
			GameData.AllTetrominoList.Add(tetromino);
		}
		else
		{
			GameData.CurTetromino = null;
		}
	}

	public bool CheckGridOccupied(double x, double y)
	{
		if (!GameData.GridColumns.TryGetValue(x, out TetrisGridColumn value))
		{
			return false;
		}
		return value.CheckOccupied(y);
	}

	public double FindUnoccupiedGrid(double x, double y)
	{
		if (!GameData.GridColumns.TryGetValue(x, out TetrisGridColumn value))
		{
			return GameData.GridMaxY;
		}
		return value.FindUnoccupiedGrid(y);
	}

	public bool CheckGridOccupiedUnderPlayer()
	{
		Vector2D playerCoord = GameData.PlayerCoord;
		return CheckGridOccupiedUnderCoord(playerCoord.X, playerCoord.Y);
	}

	public bool CheckGridOccupiedUnderCoord(double x, double y)
	{
		if (!y.Equals(GameData.GridMaxY))
		{
			return CheckGridOccupied(x, y + 1.0);
		}
		return true;
	}

	public bool CheckBeyondGrid(double x, double y)
	{
		double gridMinX = GameData.GridMinX;
		double gridMaxX = GameData.GridMaxX;
		double gridMinY = GameData.GridMinY;
		double gridMaxY = GameData.GridMaxY;
		if (!(x < gridMinX) && !(x > gridMaxX) && !(y < gridMinY))
		{
			return y > gridMaxY;
		}
		return true;
	}

	public void RegisterMinoTick(Mino mino)
	{
		if (!GameData.TickMinos.Contains(mino))
		{
			GameData.TickMinos.Add(mino);
		}
	}

	public void UnRegisterMinoTick(Mino mino)
	{
		GameData.TickMinos.Remove(mino);
	}

	public static SlidingBlocksModel GetOrCreateInstance()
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
		_Instance = new SlidingBlocksModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SlidingBlocksModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
