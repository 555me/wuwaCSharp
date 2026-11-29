using System;
using System.Collections.Generic;
using CSharpScript.Game.Utils.Command;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowerMechaHandler : PlayerFollowerSwallowHandler, IPlayerFollowerMechaHandler, IPlayerFollowerHandler
{
	private long? PlayerMechaFollower;

	private int? OwnerPlayerId;

	private readonly Dictionary<long, WaitEntityTask> WaitEntityTasks = new Dictionary<long, WaitEntityTask>();

	public void SetPlayerId(int playerId)
	{
		OwnerPlayerId = playerId;
	}

	public long? GetPlayerFollowMecha()
	{
		return PlayerMechaFollower;
	}

	public override bool HasFollower(long creatureDataId)
	{
		return PlayerMechaFollower == creatureDataId;
	}

	public override IReceiver<ICommandTypeAddFollower> AddFollowerReceiver()
	{
		return new Receiver<ICommandTypeAddFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeAddFollower> @params) =>
			{
				TCommandHandleParamsAddFollower tCommandHandleParamsAddFollower = (TCommandHandleParamsAddFollower)@params;
				PlayerFollowerInfo playerFollowerInfo = tCommandHandleParamsAddFollower.PlayerFollowerInfo;
				WaitEntityTask valueOrDefault = WaitEntityTasks.GetValueOrDefault(playerFollowerInfo.CreatureDataId);
				if (valueOrDefault != null)
				{
					valueOrDefault.Cancel();
					WaitEntityTasks.Remove(playerFollowerInfo.CreatureDataId);
				}
				WaitEntityTask waitEntityTask = WaitEntityTask.Create("PlayerFollowerMechaHandler.AddFollower", playerFollowerInfo.CreatureDataId, (bool? result) =>
				{
					WaitEntityTasks.Remove(playerFollowerInfo.CreatureDataId);
					if (result == true)
					{
						EntityHandle entity = CreatureModel.Instance.GetEntity(playerFollowerInfo.CreatureDataId);
						bool? flag;
						if (entity == null)
						{
							flag = null;
						}
						else
						{
							WorldEntity? entity2 = entity.Entity;
							flag = ((entity2 == null) ? ((bool?)null) : ((Entity)entity2).GetComponent<CreatureDataComponent>()?.IsMecha());
						}
						bool? flag2 = flag;
						if (flag2 == true)
						{
							Log.Instance.Info((ELogModule)357, (ELogAuthor)114, "机甲Follower创建", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)playerFollowerInfo.CreatureDataId)));
							if (PlayerMechaFollower.HasValue && PlayerMechaFollower != 0)
							{
								OnRemovePlayerMechaFollower(PlayerMechaFollower.Value);
							}
							PlayerMechaFollower = playerFollowerInfo.CreatureDataId;
							OnAddPlayerMechaFollower(entity);
						}
					}
				}, 90000, checkExist: false, waitUntil: true);
				if (waitEntityTask != null)
				{
					WaitEntityTasks[playerFollowerInfo.CreatureDataId] = waitEntityTask;
				}
			}
		};
	}

	public override IReceiver<ICommandTypeRemoveFollower> RemoveFollowerReceiver()
	{
		return new Receiver<ICommandTypeRemoveFollower>
		{
			ReceiveExecute = (TCommandHandleParams<ICommandTypeRemoveFollower> @params) =>
			{
				long creatureDataId = ((TCommandHandleParamsRemoveFollower)@params).CreatureDataId;
				WaitEntityTask valueOrDefault = WaitEntityTasks.GetValueOrDefault(creatureDataId);
				if (valueOrDefault != null)
				{
					valueOrDefault.Cancel();
					WaitEntityTasks.Remove(creatureDataId);
				}
				if (PlayerMechaFollower == creatureDataId)
				{
					OnRemovePlayerMechaFollower(creatureDataId);
					PlayerMechaFollower = null;
				}
			}
		};
	}

	public override void OnClear()
	{
		PlayerMechaFollower = null;
		foreach (WaitEntityTask value in WaitEntityTasks.Values)
		{
			value.Cancel();
		}
		WaitEntityTasks.Clear();
	}

	private void OnAddPlayerMechaFollower(EntityHandle? entityHandle)
	{
	}

	private void OnRemovePlayerMechaFollower(long creatureDataId)
	{
	}
}
