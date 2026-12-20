using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.ActorFxEmote;

[Controller(0)]
public class ActorFxEmoteController : ControllerBase
{
	private class GameplayCueEffectOverrideImpl : IGameplayCueEffectOverride
	{
		public string? SocketName { get; set; }

		public Nullable RelativePosition { get; set; }

		public Nullable RelativeRotation { get; set; }

		public Nullable Scale { get; set; }
	}

	private static ActorFxEmoteController? _Instance;

	public static ActorFxEmoteController Instance => _Instance;

	protected override bool OnInit()
	{
		EventSystem.Instance.Add(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		StopAll();
		return true;
	}

	public int Play(int entityId, long fxEmoteId, string socketName, Vector relativePosition, Rotator relativeRotation, Vector scale)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		BaseGameplayCueComponent cueComp = GetCueComp(entityId);
		if (cueComp == null)
		{
			Log.Instance.Warn((ELogModule)79, (ELogAuthor)104, "[ActorFxEmote] 播放失败：找不到 GameplayCue 组件", new ReadOnlySpan<(string, object)>(("EntityId", (object)entityId)));
			return 0;
		}
		string text = socketName ?? "__default";
		ActorFxEmoteData orCreateEntityData = ActorFxEmoteModel.Instance.GetOrCreateEntityData(entityId);
		RemoveSocketHandle(orCreateEntityData, cueComp, text);
		if (cueComp.GetCueByCueId(fxEmoteId) != null)
		{
			RemoveHandlesByCueId(orCreateEntityData, cueComp, fxEmoteId);
		}
		GameplayCueBase cueByCueId = cueComp.GetCueByCueId(fxEmoteId);
		GameplayCueParam value = new GameplayCueParam
		{
			RelativePositionOverride = new FVector((float)relativePosition.X, (float)relativePosition.Y, (float)relativePosition.Z),
			RelativeRotationOverride = new FVector(relativeRotation.Pitch, relativeRotation.Yaw, relativeRotation.Roll),
			ScaleOverride = new FVector((float)scale.X, (float)scale.Y, (float)scale.Z)
		};
		if (!string.IsNullOrEmpty(socketName))
		{
			value.SocketNameOverride = socketName;
		}
		int num = cueComp.AddCue(fxEmoteId, value);
		if (num == 0 || num == -1)
		{
			return 0;
		}
		if (cueByCueId != null)
		{
			GameplayCueBase cueByHandle = cueComp.GetCueByHandle(num);
			if (cueByHandle != null)
			{
				GameplayCueEffectOverrideImpl gameplayCueEffectOverrideImpl = new GameplayCueEffectOverrideImpl
				{
					SocketName = socketName,
					RelativePosition = new FVector((float)relativePosition.X, (float)relativePosition.Y, (float)relativePosition.Z),
					RelativeRotation = new FVector(relativeRotation.Pitch, relativeRotation.Yaw, relativeRotation.Roll),
					Scale = new FVector((float)scale.X, (float)scale.Y, (float)scale.Z)
				};
				cueByHandle.OnGameplayCueEffectOverride(gameplayCueEffectOverrideImpl);
			}
		}
		orCreateEntityData.SocketHandles[text] = num;
		return num;
	}

	public void StopSocket(int entityId, string socketName)
	{
		ActorFxEmoteData entityData = ActorFxEmoteModel.Instance.GetEntityData(entityId);
		if (entityData != null)
		{
			BaseGameplayCueComponent cueComp = GetCueComp(entityId);
			if (cueComp != null)
			{
				RemoveSocketHandle(entityData, cueComp, socketName ?? "__default");
			}
		}
	}

	public void StopEntity(int entityId)
	{
		ActorFxEmoteData entityData = ActorFxEmoteModel.Instance.GetEntityData(entityId);
		if (entityData == null)
		{
			return;
		}
		BaseGameplayCueComponent cueComp = GetCueComp(entityId);
		if (cueComp != null)
		{
			foreach (int value in entityData.SocketHandles.Values)
			{
				cueComp.RemoveCueByHandle(value);
			}
		}
		entityData.SocketHandles.Clear();
		ActorFxEmoteModel.Instance.RemoveEntityData(entityId);
	}

	public void StopAll()
	{
		ActorFxEmoteModel.Instance.ForEachEntityData((int entityId, ActorFxEmoteData entityData) =>
		{
			BaseGameplayCueComponent cueComp = GetCueComp(entityId);
			if (cueComp != null)
			{
				foreach (int value in entityData.SocketHandles.Values)
				{
					cueComp.RemoveCueByHandle(value);
				}
			}
			entityData.SocketHandles.Clear();
		});
	}

	private void RemoveSocketHandle(ActorFxEmoteData entityData, BaseGameplayCueComponent queComp, string socketKey)
	{
		if (entityData.SocketHandles.TryGetValue(socketKey, out var value) && value != 0)
		{
			queComp.RemoveCueByHandle(value);
		}
		entityData.SocketHandles.Remove(socketKey);
	}

	private void RemoveHandlesByCueId(ActorFxEmoteData entityData, BaseGameplayCueComponent queComp, long cueId)
	{
		foreach (var (key, num2) in new List<KeyValuePair<string, int>>(entityData.SocketHandles))
		{
			GameplayCueBase? cueByHandle = queComp.GetCueByHandle(num2);
			if (cueByHandle != null && cueByHandle.CueConfig.Id == cueId)
			{
				queComp.RemoveCueByHandle(num2);
				entityData.SocketHandles.Remove(key);
			}
		}
	}

	private BaseGameplayCueComponent? GetCueComp(int entityId)
	{
		return EntitySystem.Instance.GetComponent<BaseGameplayCueComponent>(entityId);
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (handle != null)
		{
			StopEntity(handle.Id);
		}
	}

	public static ActorFxEmoteController GetOrCreateInstance()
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
		_Instance = new ActorFxEmoteController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActorFxEmoteController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
