using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;

public class SyncTimescaleGroup
{
	private const string ForceTimeScaleLockKey = "ExtraEffect.SyncTimeScale";

	private readonly Dictionary<int, CharacterTimeScaleComponent> OwnerIds = new Dictionary<int, CharacterTimeScaleComponent>();

	public readonly CharacterTimeScaleComponent? InstigatorTimeScaleComp;

	public readonly EntityHandle InstigatorHandle;

	private readonly long BuffId;

	public SyncTimescaleGroup(EntityHandle instigatorHandle, long buffId)
	{
		InstigatorHandle = instigatorHandle;
		BuffId = buffId;
		WorldEntity? entity = InstigatorHandle.Entity;
		InstigatorTimeScaleComp = ((entity != null) ? ((Entity)entity).GetComponent<CharacterTimeScaleComponent>() : null);
		EventSystem.Instance.AddWithTarget((object)InstigatorHandle.Entity, EEventName.CharBeHitTimeScale, (Delegate)new Action<float, ETimeScaleSourceType>(OnInstigatorTimeScaleChanged));
	}

	public void Release()
	{
		if (InstigatorHandle.Valid)
		{
			EventSystem.Instance.RemoveWithTarget((object)InstigatorHandle.Entity, EEventName.CharBeHitTimeScale, (Delegate)new Action<float, ETimeScaleSourceType>(OnInstigatorTimeScaleChanged));
		}
	}

	public bool HasOwner(int ownerId)
	{
		return OwnerIds.ContainsKey(ownerId);
	}

	public void AddOwner(Entity? ownerEntity = null)
	{
		if (ownerEntity == null)
		{
			return;
		}
		if (OwnerIds.ContainsKey(((ObjectBase)ownerEntity).Id))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BuffId", BuffId);
			buffer[1] = ("Instigator", InstigatorHandle.Id);
			buffer[2] = ("Owner", ((ObjectBase)ownerEntity).Id);
			instance.Error((ELogModule)113, (ELogAuthor)21, "添加了多个Buff都有85号效果", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CharacterTimeScaleComponent component = ownerEntity.GetComponent<CharacterTimeScaleComponent>();
		if (component == null)
		{
			return;
		}
		OwnerIds[((ObjectBase)ownerEntity).Id] = component;
		if (((EntityComponent)component).Valid)
		{
			CharacterTimeScaleComponent? instigatorTimeScaleComp = InstigatorTimeScaleComp;
			if (instigatorTimeScaleComp != null && ((EntityComponent)instigatorTimeScaleComp).Valid)
			{
				component.AddForceTimeScale(InstigatorTimeScaleComp.CurrentTimeScale, "ExtraEffect.SyncTimeScale", refreshImmediately: true);
			}
		}
	}

	public string GetOwnerInfo()
	{
		return string.Join(",", OwnerIds.Keys);
	}

	public void RemoveOwner(int entityId)
	{
		if (OwnerIds.TryGetValue(entityId, out CharacterTimeScaleComponent value) && ((EntityComponent)value).Valid)
		{
			value.RemoveForceTimeScale("ExtraEffect.SyncTimeScale", refreshImmediately: true);
		}
		OwnerIds.Remove(entityId);
	}

	public void OnInstigatorTimeScaleChanged(float timeScale, ETimeScaleSourceType sourceType)
	{
		foreach (CharacterTimeScaleComponent value in OwnerIds.Values)
		{
			if (value != null && ((EntityComponent)value).Valid)
			{
				value.AddForceTimeScale(timeScale, "ExtraEffect.SyncTimeScale", refreshImmediately: true, sourceType);
			}
		}
	}

	public bool CanRelease()
	{
		return OwnerIds.Count <= 0;
	}
}
