using System;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace CSharpScript.Game.LevelGamePlay.TurntableControl;

[Model(0)]
public class TurntableControlModel : ModelBase
{
	private Entity? CurControllerEntityInternal;

	private SceneItemTurntableControllerComponent? CurControllerEntityCompInternal;

	private static TurntableControlModel? _Instance;

	public Entity? CurControllerEntity => CurControllerEntityInternal;

	public SceneItemTurntableControllerComponent? CurControllerEntityComp => CurControllerEntityCompInternal;

	public static TurntableControlModel Instance => _Instance;

	public void SetCurControllerEntity(int entityId)
	{
		Entity val = EntitySystem.Instance.Get<Entity>(entityId);
		SceneItemTurntableControllerComponent sceneItemTurntableControllerComponent = ((val != null) ? val.GetComponent<SceneItemTurntableControllerComponent>() : null);
		if (sceneItemTurntableControllerComponent == null)
		{
			ClearCurControllerEntity();
		}
		CurControllerEntityInternal = val;
		CurControllerEntityCompInternal = sceneItemTurntableControllerComponent;
	}

	public void ClearCurControllerEntity()
	{
		CurControllerEntityInternal = null;
		CurControllerEntityCompInternal = null;
	}

	protected override bool OnClear()
	{
		ClearCurControllerEntity();
		return true;
	}

	public static TurntableControlModel GetOrCreateInstance()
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
		_Instance = new TurntableControlModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TurntableControlModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
