using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class EntityAddListener
{
	private TCbEntityAddCallback CbEntityAdd;

	private TCbEntityAddFilter CbFilter;

	private bool Inited;

	public void Init(TCbEntityAddCallback callback, TCbEntityAddFilter filter = null)
	{
		if (!Inited)
		{
			Inited = true;
			CbEntityAdd = callback;
			CbFilter = filter;
			EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnCreateEntity);
		}
	}

	private void OnCreateEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		if (handle != null && handle.Valid && CbEntityAdd != null && (CbFilter == null || CbFilter(handle)))
		{
			CbEntityAdd(handle);
		}
	}

	public void Clear()
	{
		EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnCreateEntity));
		CbEntityAdd = null;
		CbFilter = null;
		Inited = false;
	}

	public static TCbDispose ListenMonsterAddOnce(TCbEntityAddCallback callback, int excludeId = 0)
	{
		EntityAddListener listener = new EntityAddListener();
		bool disposed = false;
		listener.Init((EntityHandle handle) =>
		{
			if (!disposed && handle.Id != excludeId)
			{
				WorldEntity? entity = handle.Entity;
				CreatureDataComponent creatureDataComponent = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
				if (creatureDataComponent != null && creatureDataComponent.IsMonster())
				{
					disposed = true;
					listener.Clear();
					callback(handle);
				}
			}
		});
		return () =>
		{
			if (!disposed)
			{
				disposed = true;
				listener.Clear();
			}
		};
	}
}
