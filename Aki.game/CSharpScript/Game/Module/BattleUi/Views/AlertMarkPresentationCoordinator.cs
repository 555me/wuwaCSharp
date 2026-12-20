using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class AlertMarkPresentationCoordinator
{
	private readonly Dictionary<EAlertnessType, IAlertMarkPresentation> Presentations = new Dictionary<EAlertnessType, IAlertMarkPresentation>();

	private readonly Dictionary<int, EAlertnessType> AppliedTypes = new Dictionary<int, EAlertnessType>();

	private readonly UUIItem ParentItem;

	private readonly Action RefreshActiveStateCallback;

	public AlertMarkPresentationCoordinator(UUIItem parentItem, Action refreshActiveStateCallback)
	{
		ParentItem = parentItem;
		RefreshActiveStateCallback = refreshActiveStateCallback;
	}

	public void Initialize()
	{
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		foreach (IAlertMarkPresentation item in AlertMarkPresentationFactory.CreateAll(new AlertMarkPresentationContext
		{
			ParentItem = ParentItem,
			EnsureAlertMarkAppliedCallback = EnsureAlertMarkApplied
		}))
		{
			Presentations[item.AlertnessType] = item;
			item.Initialize();
		}
		foreach (var (entityId, data) in AlertMarkModel.Instance.TakeInitializationSnapshot())
		{
			ApplySet(entityId, data);
		}
		RefreshActiveStateCallback();
	}

	public void Tick()
	{
		if (ApplyPendingOperations())
		{
			RefreshActiveStateCallback();
		}
		foreach (IAlertMarkPresentation value in Presentations.Values)
		{
			value.Tick();
		}
	}

	public void SetHudVisible(bool visible)
	{
		foreach (IAlertMarkPresentation value in Presentations.Values)
		{
			value.SetHudVisible(visible);
		}
	}

	public bool HasScreenMarks()
	{
		foreach (IAlertMarkPresentation value in Presentations.Values)
		{
			if (value.IsScreenSpace && value.HasMarks())
			{
				return true;
			}
		}
		return false;
	}

	public void Reset()
	{
		EventSystem.Instance.Remove<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		foreach (IAlertMarkPresentation value in Presentations.Values)
		{
			value.Reset();
		}
		Presentations.Clear();
		AppliedTypes.Clear();
	}

	private bool ApplyPendingOperations()
	{
		IReadOnlyDictionary<int, IAlertMarkOperation> readOnlyDictionary = AlertMarkModel.Instance.TakePendingOperations();
		if (readOnlyDictionary == null)
		{
			return false;
		}
		foreach (var (entityId, operation) in readOnlyDictionary)
		{
			ApplyOperation(entityId, operation);
		}
		return true;
	}

	private void EnsureAlertMarkApplied(int entityId)
	{
		AlertMarkModel instance = AlertMarkModel.Instance;
		IAlertMarkOperation alertMarkOperation = instance.TakePendingOperation(entityId);
		if (alertMarkOperation != null)
		{
			ApplyOperation(entityId, alertMarkOperation);
			RefreshActiveStateCallback();
			return;
		}
		IAlertMarkData alertMark = instance.GetAlertMark(entityId);
		if (alertMark != null && !AppliedTypes.ContainsKey(entityId))
		{
			ApplySet(entityId, alertMark);
			RefreshActiveStateCallback();
		}
	}

	private void ApplyOperation(int entityId, IAlertMarkOperation operation)
	{
		if (operation.Type == EAlertMarkOperationType.Remove)
		{
			ApplyRemove(entityId, operation.AlertnessType);
			return;
		}
		AlertMarkData alertMarkData = new AlertMarkData(operation.AlertnessType);
		ApplySet(entityId, alertMarkData);
	}

	private void ApplySet(int entityId, IAlertMarkData data)
	{
		if (AppliedTypes.TryGetValue(entityId, out var value) && value != data.AlertnessType)
		{
			Presentations.GetValueOrDefault(value)?.Remove(entityId);
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			AlertMarkModel.Instance.RemoveAlertMarkByEntity(entityId);
			RemoveAppliedPresentation(entityId);
			return;
		}
		IAlertMarkPresentation valueOrDefault = Presentations.GetValueOrDefault(data.AlertnessType);
		if (valueOrDefault == null)
		{
			RemoveAppliedPresentation(entityId);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("AlertnessType", data.AlertnessType);
			instance.Error((ELogModule)40, (ELogAuthor)10, "[AlertMarkPresentationCoordinator] 不支持的警戒表现类型", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (valueOrDefault.Apply(entityId) == EAlertMarkApplyResult.Retry)
		{
			RemoveAppliedPresentation(entityId);
			AlertMarkModel.Instance.QueueAlertMarkSync(entityId);
		}
		else
		{
			AppliedTypes[entityId] = data.AlertnessType;
		}
	}

	private void ApplyRemove(int entityId, EAlertnessType fallbackType)
	{
		EAlertnessType valueOrDefault = AppliedTypes.GetValueOrDefault(entityId, fallbackType);
		Presentations.GetValueOrDefault(valueOrDefault)?.Remove(entityId);
		AppliedTypes.Remove(entityId);
	}

	private bool RemoveAppliedPresentation(int entityId)
	{
		if (!AppliedTypes.TryGetValue(entityId, out var value))
		{
			return false;
		}
		Presentations.GetValueOrDefault(value)?.Remove(entityId);
		AppliedTypes.Remove(entityId);
		return true;
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		int id = handle.Id;
		AlertMarkModel.Instance.RemoveAlertMarkByEntity(id);
		bool flag = ApplyPendingOperations();
		bool flag2 = RemoveAppliedPresentation(id);
		if (flag | flag2)
		{
			RefreshActiveStateCallback();
		}
	}
}
