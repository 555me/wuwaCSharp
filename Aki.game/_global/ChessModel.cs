using System;
using System.Collections.Generic;

[Model(0)]
public class ChessModel : ModelBase
{
	private IChessManager? ChessManager;

	private EChessAgentType ChessAgentType;

	private readonly Dictionary<int, ChessboardPoint> ChessboardPoints = new Dictionary<int, ChessboardPoint>();

	private readonly Dictionary<int, ChessItem> ChessItems = new Dictionary<int, ChessItem>();

	private ChessboardPoint? TerminalPoint;

	public int[]? CacheRankingItemIdList;

	private static ChessModel? _Instance;

	public static ChessModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		ClearAll();
		return true;
	}

	protected override bool OnClear()
	{
		ClearAll();
		return true;
	}

	public void ClearAll()
	{
		ChessManager = null;
		ChessboardPoints.Clear();
		foreach (KeyValuePair<int, ChessItem> chessItem in ChessItems)
		{
			chessItem.Value.OnClear();
		}
		ChessItems.Clear();
		TerminalPoint = null;
		CacheRankingItemIdList = null;
	}

	public IChessManager? GetChessManager()
	{
		return ChessManager;
	}

	public ChessItem? GetChessItem(int id)
	{
		if (ChessItems.TryGetValue(id, out ChessItem value))
		{
			return value;
		}
		return null;
	}

	public List<int> GetChessItemIdList(Comparison<ChessItem>? compare = null)
	{
		List<int> list = new List<int>();
		if (compare == null)
		{
			foreach (KeyValuePair<int, ChessItem> chessItem in ChessItems)
			{
				list.Add(chessItem.Key);
			}
			return list;
		}
		List<ChessItem> list2 = new List<ChessItem>();
		foreach (KeyValuePair<int, ChessItem> chessItem2 in ChessItems)
		{
			list2.Add(chessItem2.Value);
		}
		list2.Sort(compare);
		foreach (ChessItem item in list2)
		{
			list.Add(item.GetId());
		}
		return list;
	}

	public ChessboardPoint? GetChessboardPoint(int id)
	{
		if (ChessboardPoints.TryGetValue(id, out ChessboardPoint value))
		{
			return value;
		}
		return null;
	}

	public ChessboardPoint? GetTerminalPoint()
	{
		return TerminalPoint;
	}

	public void UpdateChessMode(EChessMode mode, EChessAgentType agentType = EChessAgentType.EntityComponent)
	{
		ChessAgentType = agentType;
		ChessManager = ChessManagerCreator.CreateChessManager(mode);
	}

	public void AddChessboardPoint(int id, Vector location, Rotator rotator, Rotator? backwardRotation, int sortIndex)
	{
		if (ChessManager == null)
		{
			Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "请先设置正确的棋局模式", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ChessboardPoint chessboardPoint = ChessManager.CreateChessboardPoint();
		chessboardPoint.Init(id, location, rotator, backwardRotation, sortIndex);
		ChessboardPoints.Add(id, chessboardPoint);
	}

	public void AddChessItem(int id, EntityHandle entityHandle, bool rotationIsForward)
	{
		if (ChessManager == null)
		{
			Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "请设置正确的棋局模式", default(ReadOnlySpan<(string, object)>));
			return;
		}
		IChessAgent chessAgent = ChessManager.GetChessAgent(ChessAgentType, entityHandle);
		if (chessAgent == null)
		{
			Log.Instance.Error((ELogModule)263, (ELogAuthor)49, "创建棋子代理失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		ChessItem chessItem = ChessManager.CreateChessItem();
		chessItem.Init(id, chessAgent, rotationIsForward);
		ChessItems.Add(id, chessItem);
	}

	public void UpdateTerminalPoint(int pointId)
	{
		if (ChessboardPoints.TryGetValue(pointId, out ChessboardPoint value))
		{
			TerminalPoint = value;
		}
		else
		{
			TerminalPoint = null;
		}
	}

	public static ChessModel GetOrCreateInstance()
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
		_Instance = new ChessModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ChessModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
