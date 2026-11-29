using System;

[Model(0)]
public class CooperationModel : ModelBase
{
	private ICooperationHandler[]? Handlers;

	private static CooperationModel? _Instance;

	public static CooperationModel Instance => _Instance;

	protected override bool OnInit()
	{
		Handlers = new ICooperationHandler[4]
		{
			new LinkCooperationHandler(),
			new MechaCooperationHandler(),
			new QteCooperationHandler(),
			new SceneTeamCooperationHandler()
		};
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		if (Handlers != null)
		{
			ICooperationHandler[] handlers = Handlers;
			for (int i = 0; i < handlers.Length; i++)
			{
				handlers[i].Clear();
			}
		}
		return true;
	}

	public ICooperationHandler[] GetHandlers()
	{
		return Handlers;
	}

	public void MechaGoDown(SceneTeamItem goDownRole)
	{
		RoleTeamComponent roleTeamComponent = ((Entity)goDownRole.EntityHandle.Entity).CheckGetComponent<RoleTeamComponent>();
		MechaController.Instance.RequestChangeMechDriver(0L);
		roleTeamComponent.OnGoDownAction();
	}

	public static CooperationModel GetOrCreateInstance()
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
		_Instance = new CooperationModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CooperationModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
