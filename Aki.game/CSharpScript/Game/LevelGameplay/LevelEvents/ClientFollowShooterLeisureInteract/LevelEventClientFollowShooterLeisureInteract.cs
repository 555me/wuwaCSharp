using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.ClientFollowShooterLeisureInteract;

public sealed class LevelEventClientFollowShooterLeisureInteract : LevelEventBase
{
	private readonly Dictionary<EClientFollowShooterLeisureInteractType, ClientFollowShooterLeisureInteractBase> InteractMap;

	private ClientFollowShooterLeisureInteractBase? ActiveInteract;

	private bool HasFinished;

	public LevelEventClientFollowShooterLeisureInteract(int id)
		: base(id)
	{
		InteractMap = new Dictionary<EClientFollowShooterLeisureInteractType, ClientFollowShooterLeisureInteractBase>
		{
			[(EClientFollowShooterLeisureInteractType)0] = new ClientFollowShooterPlayAnimation(this),
			[(EClientFollowShooterLeisureInteractType)2] = new ClientFollowShooterPlaySkill(this)
		};
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		HasFinished = false;
		ClientFollowShooterLeisureInteract val = (ClientFollowShooterLeisureInteract)(object)((inParams is ClientFollowShooterLeisureInteract) ? inParams : null);
		if (val == null)
		{
			FinishInteract(null, result: false);
			return;
		}
		EntityHandle followShooter = GetFollowShooter(val.Id);
		if (followShooter == null)
		{
			FinishInteract(null, result: false);
			return;
		}
		IClientFollowShooterLeisureInteractType interactType = val.InteractType;
		if (interactType == null || !InteractMap.TryGetValue(interactType.Type, out ClientFollowShooterLeisureInteractBase value))
		{
			Log instance = Log.Instance;
			(string, object) reference = ("InteractType", (interactType != null) ? new Nullable(interactType.Type) : ((Nullable)null));
			instance.Error((ELogModule)122, (ELogAuthor)10, "辅助机场景交互类型未注册", new ReadOnlySpan<(string, object)>(in reference));
			FinishInteract(null, result: false);
		}
		else
		{
			ActiveInteract = value;
			value.Execute(interactType, followShooter);
		}
	}

	internal void FinishInteract(ClientFollowShooterLeisureInteractBase? interact, bool result)
	{
		if (!HasFinished && (interact == null || interact == ActiveInteract))
		{
			HasFinished = true;
			FinishExecute(result);
		}
	}

	protected override void OnReset()
	{
		ActiveInteract?.Reset();
		ActiveInteract = null;
		HasFinished = false;
	}

	private static EntityHandle? GetFollowShooter(int followShooterId)
	{
		EntityHandle playerFollowShooter = FollowUtils.GetPlayerFollowShooter(CreatureModel.Instance.GetPlayerId());
		WorldEntity worldEntity = playerFollowShooter?.Entity;
		if (playerFollowShooter == null || !playerFollowShooter.Valid || worldEntity == null)
		{
			Log.Instance.Warn((ELogModule)122, (ELogAuthor)10, "辅助机场景交互执行失败，当前辅助机不存在", new ReadOnlySpan<(string, object)>(("FollowShooterId", (object)followShooterId)));
			return null;
		}
		CreatureDataComponent component = ((Entity)worldEntity).GetComponent<CreatureDataComponent>();
		if (component != null && component.SummonCfgId == followShooterId)
		{
			return playerFollowShooter;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("FollowShooterId", followShooterId);
		buffer[1] = ("CurrentFollowShooterId", component?.SummonCfgId);
		buffer[2] = ("EntityId", ((ObjectBase)worldEntity).Id);
		instance.Warn((ELogModule)122, (ELogAuthor)10, "辅助机场景交互执行失败，当前辅助机与配置不匹配", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}
}
