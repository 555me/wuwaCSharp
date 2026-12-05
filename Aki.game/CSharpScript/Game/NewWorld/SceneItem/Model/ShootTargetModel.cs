using System;

namespace CSharpScript.Game.NewWorld.SceneItem.Model;

[Model(0)]
internal class ShootTargetModel : ModelBase
{
	private static ShootTargetModel? _Instance;

	public static ShootTargetModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	public void AddTarget(int entityId, int groupId)
	{
	}

	public void RemoveTarget(int entityId)
	{
	}

	protected override bool OnClear()
	{
		return true;
	}

	public static ShootTargetModel GetOrCreateInstance()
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
		_Instance = new ShootTargetModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ShootTargetModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
