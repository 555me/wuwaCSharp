using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Aki.Protocol;

public class EntityHandle
{
	public WorldEntity? Entity;

	public readonly int Id;

	public long CreatureDataId;

	public int PbDataId;

	public EntityConfigType ConfigType;

	public int EntityType;

	public readonly int Index;

	public EResourceLoadPriority Priority = (EResourceLoadPriority)100;

	public bool PendingRemoving;

	public bool HasSendingRequest;

	public readonly Dictionary<string, int> HoldEntityMap = new Dictionary<string, int>();

	public bool Valid => CharacterModel.Instance.IsValid(Id);

	public bool IsInit
	{
		get
		{
			if (!Valid)
			{
				return false;
			}
			return ((Entity)Entity).IsInit;
		}
	}

	public bool AllowDestroy => HoldEntityMap.Count == 0;

	public EntityHandle(WorldEntity Entity)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		this.Entity = Entity;
		Id = ((ObjectBase)Entity).Id;
		Index = ((ObjectBase)Entity).Index;
	}

	public bool AddHoldEntity(string reason)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int num = ((!HoldEntityMap.TryGetValue(reason, out num)) ? 1 : (num + 1));
		if (CreatureController.Instance.CheckEnableEntityLog(OneOf<EEntityType, EntityHandle>.op_Implicit((EEntityType)EntityType)))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("CreatureDataId", CreatureDataId);
			buffer[2] = ("EntityId", Id);
			buffer[3] = ("Count", num);
			instance.Info((ELogModule)0, (ELogAuthor)3, "AddHoldEntity", (ReadOnlySpan<(string, object)>)buffer);
		}
		HoldEntityMap[reason] = num;
		return true;
	}

	public bool RemoveHoldEntity(string reason)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (!HoldEntityMap.TryGetValue(reason, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Reason", reason);
			buffer[1] = ("CreatureDataId", CreatureDataId);
			buffer[2] = ("EntityId", Id);
			instance.Error((ELogModule)0, (ELogAuthor)3, "reason不存在，RemoveHoldEntity失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		value--;
		if (value <= 0)
		{
			HoldEntityMap.Remove(reason);
		}
		else
		{
			HoldEntityMap[reason] = value;
		}
		if (CreatureController.Instance.CheckEnableEntityLog(OneOf<EEntityType, EntityHandle>.op_Implicit((EEntityType)EntityType)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("Reason", reason);
			buffer2[1] = ("CreatureDataId", CreatureDataId);
			buffer2[2] = ("EntityId", Id);
			instance2.Info((ELogModule)0, (ELogAuthor)3, "RemoveHoldEntity", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return true;
	}

	public void ClearHoldEntity()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (CreatureController.Instance.CheckEnableEntityLog(OneOf<EEntityType, EntityHandle>.op_Implicit((EEntityType)EntityType)))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataId);
			buffer[1] = ("EntityId", Id);
			instance.Info((ELogModule)0, (ELogAuthor)3, "ClearHoldEntity", (ReadOnlySpan<(string, object)>)buffer);
		}
		HoldEntityMap.Clear();
	}

	public static bool operator !([NotNullWhen(false)] EntityHandle? handle)
	{
		if (handle != null)
		{
			return !handle.Valid;
		}
		return true;
	}
}
