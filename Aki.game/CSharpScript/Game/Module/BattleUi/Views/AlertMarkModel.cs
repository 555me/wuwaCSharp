using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

[Model(0)]
public class AlertMarkModel : ModelBase
{
	private readonly Dictionary<int, IAlertMarkData> AlertMarks = new Dictionary<int, IAlertMarkData>();

	private Dictionary<int, IAlertMarkOperation> PendingOperations = new Dictionary<int, IAlertMarkOperation>();

	private static AlertMarkModel? _Instance;

	public static AlertMarkModel Instance => _Instance;

	public IReadOnlyDictionary<int, IAlertMarkData> TakeInitializationSnapshot()
	{
		PendingOperations.Clear();
		return AlertMarks;
	}

	public void SetAlertMark(int entityId, EAlertnessType type)
	{
		IAlertMarkData? valueOrDefault = AlertMarks.GetValueOrDefault(entityId);
		if (valueOrDefault == null || valueOrDefault.AlertnessType != type)
		{
			AlertMarks[entityId] = new AlertMarkData(type);
			PendingOperations[entityId] = new AlertMarkOperation(EAlertMarkOperationType.Set, type);
		}
	}

	public void SetLawlessZoneAlertMark(int entityId, ELawlessZoneAlertState state)
	{
		IAlertMarkData valueOrDefault = AlertMarks.GetValueOrDefault(entityId);
		if (state == ELawlessZoneAlertState.Idle)
		{
			RemoveAlertMark(entityId, EAlertnessType.LawlessZone);
		}
		else if (!(valueOrDefault is LawlessZoneAlertMarkData lawlessZoneAlertMarkData) || lawlessZoneAlertMarkData.State != state)
		{
			AlertMarks[entityId] = new LawlessZoneAlertMarkData(state);
			PendingOperations[entityId] = new AlertMarkOperation(EAlertMarkOperationType.Set, EAlertnessType.LawlessZone);
		}
	}

	public void RemoveAlertMark(int entityId, EAlertnessType type)
	{
		IAlertMarkData? valueOrDefault = AlertMarks.GetValueOrDefault(entityId);
		if (valueOrDefault != null && valueOrDefault.AlertnessType == type)
		{
			AlertMarks.Remove(entityId);
			PendingOperations[entityId] = new AlertMarkOperation(EAlertMarkOperationType.Remove, type);
		}
	}

	public void RemoveAlertMarkByEntity(int entityId)
	{
		IAlertMarkData valueOrDefault = AlertMarks.GetValueOrDefault(entityId);
		if (valueOrDefault != null)
		{
			AlertMarks.Remove(entityId);
			PendingOperations[entityId] = new AlertMarkOperation(EAlertMarkOperationType.Remove, valueOrDefault.AlertnessType);
		}
	}

	public void RemoveAllByType(EAlertnessType type)
	{
		foreach (var (key, alertMarkData2) in NoLinq.ToList<KeyValuePair<int, IAlertMarkData>>((IEnumerable<KeyValuePair<int, IAlertMarkData>>)AlertMarks))
		{
			if (alertMarkData2.AlertnessType == type)
			{
				AlertMarks.Remove(key);
				PendingOperations[key] = new AlertMarkOperation(EAlertMarkOperationType.Remove, type);
			}
		}
	}

	public IReadOnlyDictionary<int, IAlertMarkOperation>? TakePendingOperations()
	{
		if (PendingOperations.Count == 0)
		{
			return null;
		}
		Dictionary<int, IAlertMarkOperation> pendingOperations = PendingOperations;
		PendingOperations = new Dictionary<int, IAlertMarkOperation>();
		return pendingOperations;
	}

	public IAlertMarkOperation? TakePendingOperation(int entityId)
	{
		IAlertMarkOperation? valueOrDefault = PendingOperations.GetValueOrDefault(entityId);
		if (valueOrDefault != null)
		{
			PendingOperations.Remove(entityId);
		}
		return valueOrDefault;
	}

	public IAlertMarkData? GetAlertMark(int entityId)
	{
		return AlertMarks.GetValueOrDefault(entityId);
	}

	public void QueueAlertMarkSync(int entityId)
	{
		IAlertMarkData valueOrDefault = AlertMarks.GetValueOrDefault(entityId);
		if (valueOrDefault != null)
		{
			PendingOperations[entityId] = new AlertMarkOperation(EAlertMarkOperationType.Set, valueOrDefault.AlertnessType);
		}
	}

	protected override bool OnClear()
	{
		AlertMarks.Clear();
		PendingOperations.Clear();
		return true;
	}

	public static AlertMarkModel GetOrCreateInstance()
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
		_Instance = new AlertMarkModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AlertMarkModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
