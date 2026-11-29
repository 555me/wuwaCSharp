using System;
using Aki.Game.Module.Eavesdrop;
using Aki.TDConfigMgr.Quest;

namespace Aki.Game.LevelGamePlay.SceneInteractEavesdrop;

[Model(0)]
public class EavesdropInteractModel : ModelBase
{
	private static EavesdropInteractModel? _Instance;

	public int? PendingPointId { get; private set; }

	public bool IsRequestPending => PendingPointId.HasValue;

	public int RequestId { get; private set; }

	public bool IsEavesdropping { get; private set; }

	public static EavesdropInteractModel Instance => _Instance;

	public bool SetEavesdropping(bool isEavesdropping)
	{
		if (IsEavesdropping == isEavesdropping)
		{
			return true;
		}
		int? id = PlayerInfoModel.Instance.GetId();
		IEavesdropGamePlayConfig? config = EavesdropModel.Instance.Config;
		int valueOrDefault = ((config != null) ? config.EavesdroppingTag : ((int?)null)).GetValueOrDefault();
		if (isEavesdropping && valueOrDefault != 0)
		{
			if (id.HasValue)
			{
				WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(id.Value);
				if (((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerTagComponent>() : null) != null)
				{
					goto IL_006d;
				}
			}
			return false;
		}
		goto IL_006d;
		IL_006d:
		IsEavesdropping = isEavesdropping;
		if (id.HasValue && valueOrDefault != 0)
		{
			if (isEavesdropping)
			{
				FormationDataController.Instance.AddPlayerTag(id.Value, valueOrDefault);
			}
			else
			{
				FormationDataController.Instance.RemovePlayerTag(id.Value, valueOrDefault);
			}
		}
		return true;
	}

	public void BeginRequest(int pointId)
	{
		int requestId = RequestId + 1;
		RequestId = requestId;
		PendingPointId = pointId;
	}

	public void ClearRequest()
	{
		PendingPointId = null;
	}

	protected override bool OnClear()
	{
		ClearRequest();
		SetEavesdropping(isEavesdropping: false);
		return true;
	}

	public static EavesdropInteractModel GetOrCreateInstance()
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
		_Instance = new EavesdropInteractModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EavesdropInteractModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
