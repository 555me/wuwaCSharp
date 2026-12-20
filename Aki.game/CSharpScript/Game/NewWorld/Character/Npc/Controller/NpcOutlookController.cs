using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Npc.Component;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.Character.Npc.Controller;

[Controller(0)]
public class NpcOutlookController : ControllerBase
{
	private bool IsInitialized;

	private static NpcOutlookController? _Instance;

	public static NpcOutlookController Instance => _Instance;

	protected override bool OnInit()
	{
		if (IsInitialized)
		{
			return true;
		}
		IsInitialized = Net.Instance.Register((ENotifyMessageId)25220, (Action<IMessage, CallbackStatus>)OnEntityDecorationChangeNotify);
		return IsInitialized;
	}

	protected override bool OnClear()
	{
		if (IsInitialized)
		{
			IsInitialized = false;
			Net.Instance.UnRegister((ENotifyMessageId)25220);
		}
		return true;
	}

	private void OnEntityDecorationChangeNotify(IMessage? message, CallbackStatus? status)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		EntityDecorationChangeNotify val = (EntityDecorationChangeNotify)(object)((message is EntityDecorationChangeNotify) ? message : null);
		if (val == null)
		{
			return;
		}
		EntityHandle entity = CreatureModel.Instance.GetEntity(val.EntityId);
		if (entity == null || !entity.Valid || entity.PendingRemoving)
		{
			return;
		}
		WorldEntity? entity2 = entity.Entity;
		CreatureDataComponent creatureDataComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CreatureDataComponent>() : null);
		if (creatureDataComponent == null)
		{
			return;
		}
		if (!creatureDataComponent.IsNpc() || creatureDataComponent.GetSubEntityType() != 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", val.EntityId);
			buffer[1] = ("EntityType", creatureDataComponent.GetEntityType());
			buffer[2] = ("SubEntityType", creatureDataComponent.GetSubEntityType());
			instance.Warn((ELogModule)332, (ELogAuthor)43, "[NpcDecoration] 饰品通知仅支持 Common NPC", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			WorldEntity? entity3 = entity.Entity;
			NpcOutlookComponent npcOutlookComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<NpcOutlookComponent>() : null);
			if (npcOutlookComponent == null || !((EntityComponent)npcOutlookComponent).Valid)
			{
				Log.Instance.Warn((ELogModule)332, (ELogAuthor)43, "[NpcDecoration] Common NPC 缺少有效饰品组件", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)val.EntityId)));
			}
			else
			{
				npcOutlookComponent.SetServerDecorations((IEnumerable<string>)val.DecorationIds);
			}
		}
	}

	public static NpcOutlookController GetOrCreateInstance()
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
		_Instance = new NpcOutlookController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcOutlookController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
