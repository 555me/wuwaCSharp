using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class SyncTimeScaleEffect : BuffEffect, IStaticVariableResetter
{
	public SyncTimescaleGroup? Group;

	private int OwnerId;

	private static Dictionary<int, SyncTimescaleGroup>? _allGroups;

	private bool SameEntityError;

	private readonly HashSet<int> TimeScaleIdSet = new HashSet<int>();

	private static Dictionary<int, SyncTimescaleGroup> AllGroups => _allGroups;

	static SyncTimeScaleEffect()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_allGroups = new Dictionary<int, SyncTimescaleGroup>();
	}

	public static void ResetStaticDefaultValue()
	{
		_allGroups = null;
	}

	public SyncTimeScaleEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
	{
	}

	private bool CheckConflict()
	{
		return false;
	}

	public override void OnCreated()
	{
		if (InstigatorEntityId != ((ObjectBase)OwnerEntity).Id)
		{
			EntityHandle? instigatorEntity = InstigatorEntity;
			if (instigatorEntity != null && instigatorEntity.Valid && !CheckConflict())
			{
				OwnerId = ((ObjectBase)OwnerEntity).Id;
				if (!AllGroups.TryGetValue(InstigatorEntityId, out SyncTimescaleGroup value))
				{
					value = new SyncTimescaleGroup(InstigatorEntity, BuffId);
					AllGroups[InstigatorEntityId] = value;
				}
				Group = value;
				value.AddOwner(OwnerEntity);
				return;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Buff", BuffId);
		buffer[1] = ("Instigator", ((ObjectBase)OwnerEntity).Id);
		buffer[2] = ("Owner", ((ObjectBase)OwnerEntity).Id);
		buffer[3] = ("Instigator.Valid", InstigatorEntity?.Valid);
		instance.Error((ELogModule)110, (ELogAuthor)21, "顿帧同步效果 OnCreated", (ReadOnlySpan<(string, object)>)buffer);
		SameEntityError = true;
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		if (Group == null || SameEntityError)
		{
			return;
		}
		foreach (int item in TimeScaleIdSet)
		{
			RemoveTimeScale(item, deleteTimeScaleId: false);
		}
		TimeScaleIdSet.Clear();
		Group.RemoveOwner(OwnerId);
		if (Group.CanRelease())
		{
			Group.Release();
			AllGroups.Remove(InstigatorEntityId);
		}
		Group = null;
	}

	public int SetTimeScale(int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
	{
		SyncTimescaleGroup? syncTimescaleGroup = Group;
		if (syncTimescaleGroup != null)
		{
			CharacterTimeScaleComponent? instigatorTimeScaleComp = syncTimescaleGroup.InstigatorTimeScaleComp;
			if (((instigatorTimeScaleComp != null) ? new bool?(((EntityComponent)instigatorTimeScaleComp).Valid) : ((bool?)null)) == true)
			{
				int num = Group.InstigatorTimeScaleComp.SetTimeScale(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag, immuneSelfCenter);
				TimeScaleIdSet.Add(num);
				return num;
			}
		}
		return 0;
	}

	public void RemoveTimeScale(int id, bool deleteTimeScaleId = true)
	{
		if (deleteTimeScaleId)
		{
			TimeScaleIdSet.Remove(id);
		}
		Group?.InstigatorTimeScaleComp?.RemoveTimeScale(id);
	}
}
