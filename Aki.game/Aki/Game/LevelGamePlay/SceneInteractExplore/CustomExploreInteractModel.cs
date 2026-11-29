using System;

namespace Aki.Game.LevelGamePlay.SceneInteractExplore;

[Model(0)]
public class CustomExploreInteractModel : ModelBase
{
	private static CustomExploreInteractModel? _Instance;

	public int? InteractingPointId { get; private set; }

	public int? InteractingEntityId { get; private set; }

	public bool IsInteracting
	{
		get
		{
			if (InteractingPointId.HasValue)
			{
				return InteractingEntityId.HasValue;
			}
			return false;
		}
	}

	public static CustomExploreInteractModel Instance => _Instance;

	public void BeginInteraction(int entityId, int pointId)
	{
		InteractingEntityId = entityId;
		InteractingPointId = pointId;
	}

	public void ClearInteraction()
	{
		InteractingPointId = null;
		InteractingEntityId = null;
	}

	protected override bool OnClear()
	{
		ClearInteraction();
		return true;
	}

	public static CustomExploreInteractModel GetOrCreateInstance()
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
		_Instance = new CustomExploreInteractModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CustomExploreInteractModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
