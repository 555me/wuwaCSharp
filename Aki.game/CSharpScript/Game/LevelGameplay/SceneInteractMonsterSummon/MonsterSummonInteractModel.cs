using System;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;

[Model(0)]
public class MonsterSummonInteractModel : ModelBase
{
	private static MonsterSummonInteractModel? _Instance;

	public int? PendingPointId { get; private set; }

	public bool IsRequestPending => PendingPointId.HasValue;

	public static MonsterSummonInteractModel Instance => _Instance;

	public void BeginRequest(int pointId)
	{
		PendingPointId = pointId;
	}

	public void ClearRequest()
	{
		PendingPointId = null;
	}

	protected override bool OnClear()
	{
		ClearRequest();
		return true;
	}

	public static MonsterSummonInteractModel GetOrCreateInstance()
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
		_Instance = new MonsterSummonInteractModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonsterSummonInteractModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
