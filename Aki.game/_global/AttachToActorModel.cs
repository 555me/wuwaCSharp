using System;
using System.Collections.Generic;
using UnrealEngine;

[Model(0)]
public class AttachToActorModel : ModelBase
{
	public bool ShowLog = true;

	private readonly Dictionary<int, AttachActorEntry> AttachActorMap = new Dictionary<int, AttachActorEntry>();

	private readonly Dictionary<AActor, int> ActorForEntityMap = new Dictionary<AActor, int>();

	private int AttachId;

	private static AttachToActorModel? _Instance;

	public static AttachToActorModel Instance => _Instance;

	protected override bool OnInit()
	{
		ShowLog = GlobalData.IsPlayInEditor;
		return true;
	}

	public bool AddEntityActor(int entityId, AActor actor, AActor parentActor, string reason, EDetachType detachType)
	{
		if (!AttachActorMap.TryGetValue(entityId, out AttachActorEntry value))
		{
			value = new AttachActorEntry();
			AttachActorMap[entityId] = value;
		}
		int num = ++AttachId;
		if (!value.AddAttachActorItem(num, entityId, actor, parentActor, reason, detachType))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", entityId);
			buffer[1] = ("AttachId", num);
			buffer[2] = ("ActorName", actor);
			buffer[3] = ("Reason", reason);
			instance.Error((ELogModule)9, (ELogAuthor)3, "AttachActor: 重复AttachActor", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (ShowLog)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("AttachId", num);
			buffer2[1] = ("ActorName", actor);
			buffer2[2] = ("EntityId", entityId);
			buffer2[3] = ("ParentActorName", ((UnrealUObject)parentActor).GetName());
			buffer2[4] = ("Reason", reason);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "AttachActor: 添加Attach数据", (ReadOnlySpan<(string, object)>)buffer2);
		}
		ActorForEntityMap[actor] = entityId;
		return true;
	}

	public bool RemoveEntityActor(int entityId, AActor actor, string reason)
	{
		if (!AttachActorMap.TryGetValue(entityId, out AttachActorEntry value))
		{
			return false;
		}
		if (ShowLog)
		{
			AttachActorItem attachActorItem = value.GetAttachActorItem(actor);
			if (attachActorItem != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("AttachId", attachActorItem.Id);
				buffer[1] = ("ActorName", attachActorItem.Name);
				buffer[2] = ("EntityId", attachActorItem.EntityId);
				buffer[3] = ("ParentActorName", attachActorItem.ParentActorName);
				buffer[4] = ("AttachReason", attachActorItem.Reason);
				buffer[5] = ("Reason", reason);
				instance.Info((ELogModule)9, (ELogAuthor)3, "AttachActor: 删除Attach数据", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (!value.RemoveAttachActorItem(actor))
		{
			return false;
		}
		if (value.Size() == 0)
		{
			AttachActorMap.Remove(entityId);
		}
		ActorForEntityMap.Remove(actor);
		return true;
	}

	public int GetEntityIdByActor(AActor actor)
	{
		if (!ActorForEntityMap.TryGetValue(actor, out var value))
		{
			return 0;
		}
		return value;
	}

	public AttachActorEntry? GetAttachActorEntry(int entityId)
	{
		if (!AttachActorMap.TryGetValue(entityId, out AttachActorEntry value))
		{
			return null;
		}
		return value;
	}

	public AttachActorItem? GetAttachActorItem(int entityId, AActor actor)
	{
		if (!AttachActorMap.TryGetValue(entityId, out AttachActorEntry value))
		{
			return null;
		}
		return value.GetAttachActorItem(actor);
	}

	public void ClearActorsByEntity(int entityId)
	{
		if (!AttachActorMap.TryGetValue(entityId, out AttachActorEntry value))
		{
			return;
		}
		foreach (AttachActorItem attachActorItem in value.GetAttachActorItems())
		{
			AActor? actor = attachActorItem.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				ActorForEntityMap.Remove(attachActorItem.Actor);
			}
			if (ShowLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("AttachId", attachActorItem.Id);
				buffer[1] = ("ActorName", attachActorItem.Name);
				buffer[2] = ("EntityId", attachActorItem.EntityId);
				buffer[3] = ("ParentActorName", attachActorItem.ParentActorName);
				buffer[4] = ("AttachReason", attachActorItem.Reason);
				instance.Info((ELogModule)9, (ELogAuthor)3, "AttachActor: 删除Attach数据", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		value.Clear();
	}

	public void ClearEntityActor(string reason)
	{
		foreach (KeyValuePair<int, AttachActorEntry> item in AttachActorMap)
		{
			if (ShowLog)
			{
				foreach (AttachActorItem attachActorItem in item.Value.GetAttachActorItems())
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray6<(string, object)> buffer = default;
					buffer[0] = ("AttachId", attachActorItem.Id);
					buffer[1] = ("ActorName", attachActorItem.Name);
					buffer[2] = ("EntityId", attachActorItem.EntityId);
					buffer[3] = ("ParentActorName", attachActorItem.ParentActorName);
					buffer[4] = ("AttachReason", attachActorItem.Reason);
					buffer[5] = ("Reason", reason);
					instance.Info((ELogModule)9, (ELogAuthor)3, "AttachActor: 删除Attach数据", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			item.Value.Clear();
		}
		AttachActorMap.Clear();
		ActorForEntityMap.Clear();
	}

	protected override bool OnLeaveLevel()
	{
		ClearEntityActor("AttachToActorModel.OnLeaveLevel");
		return true;
	}

	public static AttachToActorModel GetOrCreateInstance()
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
		_Instance = new AttachToActorModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AttachToActorModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
