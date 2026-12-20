using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraActorDisplayComponent : UiCameraComponent
{
	private readonly Dictionary<int, int> PlayerDisableHandles = new Dictionary<int, int>();

	private readonly Dictionary<int, Dictionary<int, int>> CreatureDisableHandles = new Dictionary<int, Dictionary<int, int>>();

	public bool IsPlayerDisabled => PlayerDisableHandles.Count > 0;

	public void DisablePlayerActor()
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			Log.Instance.Warn((ELogModule)69, (ELogAuthor)59, "Ui镜头隐藏玩家Actor失败，找不到当前玩家Entity", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (PlayerDisableHandles.ContainsKey(((ObjectBase)worldEntity).Id))
		{
			Log.Instance.Info((ELogModule)69, (ELogAuthor)59, "Ui镜头已经隐藏过当前玩家Actor", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)worldEntity).Id)));
			return;
		}
		BaseActorComponent component = ((Entity)worldEntity).GetComponent<BaseActorComponent>();
		if (component != null)
		{
			PlayerDisableHandles.Add(((ObjectBase)worldEntity).Id, component.DisableActor("UiCameraActorDisplayComponent.DisablePlayerActor"));
			Log.Instance.Info((ELogModule)69, (ELogAuthor)59, "Ui镜头隐藏玩家Actor", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)worldEntity).Id)));
		}
		else
		{
			Log.Instance.Warn((ELogModule)69, (ELogAuthor)59, "Ui镜头隐藏玩家Actor失败，找不到BaseActorComponent", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)worldEntity).Id)));
		}
	}

	public void EnablePlayerActor()
	{
		foreach (var (num3, num4) in PlayerDisableHandles)
		{
			Entity val = EntitySystem.Instance.Get(num3);
			BaseActorComponent baseActorComponent = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
			if (baseActorComponent == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", num3);
				buffer[1] = ("DisableHandleId", num4);
				instance.Warn((ELogModule)69, (ELogAuthor)59, "Ui镜头恢复玩家Actor失败，找不到BaseActorComponent", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				baseActorComponent.EnableActor(num4);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("EntityId", num3);
				buffer2[1] = ("DisableHandleId", num4);
				instance2.Info((ELogModule)69, (ELogAuthor)59, "Ui镜头在清理表现时显示玩家Actor", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		PlayerDisableHandles.Clear();
	}

	public void DisableCustomCreatureActor(int position)
	{
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		CreatureDataComponent creatureDataComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CreatureDataComponent>() : null);
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid || creatureDataComponent == null || position <= 0 || position > creatureDataComponent.CustomServerEntityIds.Count)
		{
			return;
		}
		long num = creatureDataComponent.CustomServerEntityIds[position - 1];
		WorldEntity? worldEntity2 = CreatureModel.Instance.GetEntity(num)?.Entity;
		BaseActorComponent baseActorComponent = ((worldEntity2 != null) ? ((Entity)worldEntity2).GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent != null)
		{
			if (!CreatureDisableHandles.TryGetValue(((ObjectBase)worldEntity).Id, out Dictionary<int, int> value))
			{
				value = new Dictionary<int, int>();
				CreatureDisableHandles.Add(((ObjectBase)worldEntity).Id, value);
			}
			if (!value.ContainsKey(position))
			{
				value.Add(position, baseActorComponent.DisableActor("UiCameraActorDisplayComponent.DisableCustomCreatureActor"));
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)worldEntity).Id);
				buffer[1] = ("Position", position);
				buffer[2] = ("CustomEntityId", num);
				instance.Info((ELogModule)69, (ELogAuthor)59, "Ui镜头隐藏玩家伴生物", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public void EnableCustomCreatureActor()
	{
		foreach (KeyValuePair<int, Dictionary<int, int>> creatureDisableHandle in CreatureDisableHandles)
		{
			creatureDisableHandle.Deconstruct(out var key, out var value);
			int num = key;
			Dictionary<int, int> dictionary = value;
			Entity val = EntitySystem.Instance.Get(num);
			CreatureDataComponent creatureDataComponent = ((val != null) ? val.GetComponent<CreatureDataComponent>() : null);
			if (creatureDataComponent == null)
			{
				continue;
			}
			foreach (KeyValuePair<int, int> item in dictionary)
			{
				item.Deconstruct(out key, out var value2);
				int num2 = key;
				int handle = value2;
				if (num2 > 0 && num2 <= creatureDataComponent.CustomServerEntityIds.Count)
				{
					long num3 = creatureDataComponent.CustomServerEntityIds[num2 - 1];
					EntityHandle? entity = CreatureModel.Instance.GetEntity(num3);
					object obj;
					if (entity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity2 = entity.Entity;
						obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
					}
					BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
					if (baseActorComponent == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("EntityId", num);
						buffer[1] = ("Position", num2);
						buffer[2] = ("CustomEntityId", num3);
						instance.Warn((ELogModule)69, (ELogAuthor)59, "Ui镜头恢复玩家伴生物失败，找不到BaseActorComponent", (ReadOnlySpan<(string, object)>)buffer);
					}
					else
					{
						baseActorComponent.EnableActor(handle);
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
						buffer2[0] = ("EntityId", num);
						buffer2[1] = ("Position", num2);
						buffer2[2] = ("CustomEntityId", num3);
						instance2.Info((ELogModule)69, (ELogAuthor)59, "Ui镜头在清理表现时显示玩家伴生物", (ReadOnlySpan<(string, object)>)buffer2);
					}
				}
			}
		}
		CreatureDisableHandles.Clear();
	}

	public override void Clear()
	{
		EnablePlayerActor();
		EnableCustomCreatureActor();
		Global.BaseCharacter?.SetDitherEffect(1f, ECharacterDitherType.Sequence);
	}
}
