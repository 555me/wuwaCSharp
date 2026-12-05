using System;
using System.Collections.Generic;
using Aki.Protocol.Summon;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Utils.Command;
using CSharpScript.Game.Utils.ResponsibilityChain;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowableComponent : EntityComponent, IFollowable, IStaticVariableResetter
{
	private static IParameterHandler<EntityHandleParameterContext>? getHandlerTypeChain;

	private static Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandlerFactory<IPlayerFollowerHandler>>? FollowerHandlerFactory;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<Type, EPlayerFollowerHandlerType> PlayerFollowerHandlerTypeNameToEnum;

	public CommandInvoker? CommandInvoker;

	private Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandler>? FollowerHandlesMap;

	private Dictionary<int, long>? FollowersMap;

	private int PlayerId;

	public override bool NeedClearInternal => true;

	static PlayerFollowableComponent()
	{
		PlayerFollowerHandlerTypeNameToEnum = new Dictionary<Type, EPlayerFollowerHandlerType>
		{
			{
				typeof(IPlayerFollowerFollowShooterHandler),
				EPlayerFollowerHandlerType.FollowShooter
			},
			{
				typeof(IPlayerFollowerVehicleHandler),
				EPlayerFollowerHandlerType.Vehicle
			},
			{
				typeof(IPlayerFollowerChairHandler),
				EPlayerFollowerHandlerType.Chair
			}
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	[Obsolete]
	public EntityHandle? GetFollower()
	{
		return FollowUtils.GetPlayerFollowShooter(PlayerId);
	}

	[Obsolete]
	public bool IsFollowerEnable()
	{
		return FollowUtils.IsFollowShooterEnable(PlayerId);
	}

	public static void CreateStaticDefaultValue()
	{
		getHandlerTypeChain = new RegardAsFollowShooterHandler();
		getHandlerTypeChain.SetNext(new RegardAsVehicleHandler()).SetNext(new RegardAsChairHandler());
		FollowerHandlerFactory = new Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandlerFactory<IPlayerFollowerHandler>>
		{
			{
				EPlayerFollowerHandlerType.FollowShooter,
				new PlayerFollowerFollowShooterHandlerFactory()
			},
			{
				EPlayerFollowerHandlerType.Vehicle,
				new PlayerFollowerVehicleHandlerFactory()
			},
			{
				EPlayerFollowerHandlerType.Chair,
				new PlayerFollowerChairHandlerFactory()
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		getHandlerTypeChain = null;
		FollowerHandlerFactory = null;
	}

	public IPlayerFollowerHandler? GetOrCreateHandlerByCreatureDataId(long creatureDataId)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] UpdatePlayerFollowers 无实体Handle", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return null;
		}
		EntityHandleParameterContext entityHandleParameterContext = new EntityHandleParameterContext(entity);
		getHandlerTypeChain.Handle(entityHandleParameterContext);
		if (!entityHandleParameterContext.OutPlayerFollowerHandlerType.HasValue)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] UpdatePlayerFollowers 无handler类型", new ReadOnlySpan<(string, object)>(("CreatureDataId", (object)creatureDataId)));
			return null;
		}
		return GetOrCreateHandler(entityHandleParameterContext.OutPlayerFollowerHandlerType.Value);
	}

	public T? GetOrCreateHandler<T>() where T : class, IPlayerFollowerHandler
	{
		if (PlayerFollowerHandlerTypeNameToEnum.TryGetValue(typeof(T), out var value))
		{
			return GetOrCreateHandler(value) as T;
		}
		return null;
	}

	public IPlayerFollowerHandler? GetOrCreateHandler(EPlayerFollowerHandlerType handlerType)
	{
		Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandler>? followerHandlesMap = FollowerHandlesMap;
		if (followerHandlesMap != null && followerHandlesMap.ContainsKey(handlerType))
		{
			return FollowerHandlesMap.GetValueOrDefault(handlerType);
		}
		IPlayerFollowerHandlerFactory<IPlayerFollowerHandler> valueOrDefault = FollowerHandlerFactory.GetValueOrDefault(handlerType);
		if (valueOrDefault == null)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] UpdatePlayerFollowers handler工厂旷工", new ReadOnlySpan<(string, object)>(("HandlerType", (object)handlerType)));
			return null;
		}
		IPlayerFollowerHandler playerFollowerHandler = valueOrDefault.Create(PlayerId);
		if (playerFollowerHandler == null)
		{
			return null;
		}
		if (FollowerHandlesMap != null)
		{
			FollowerHandlesMap[handlerType] = playerFollowerHandler;
		}
		return playerFollowerHandler;
	}

	public void UpdatePlayerFollowers(IEnumerable<IPlayerFollowerItemInfo> followers)
	{
		if (FollowersMap == null || FollowerHandlesMap == null)
		{
			return;
		}
		CommandInvoker?.ClearAllCommand();
		foreach (IPlayerFollowerItemInfo follower in followers)
		{
			long num = MathUtils.Instance.LongToNumber(follower.EntityId);
			if (num <= 0)
			{
				if (!FollowersMap.ContainsKey(follower.Type))
				{
					continue;
				}
				long valueOrDefault = FollowersMap.GetValueOrDefault(follower.Type, 0L);
				FollowersMap.Remove(follower.Type);
				IGameCommandWithReceivers<ICommandTypeRemoveFollower> gameCommandWithReceivers = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsRemoveFollower
				{
					CreatureDataId = valueOrDefault
				});
				foreach (IPlayerFollowerHandler value2 in FollowerHandlesMap.Values)
				{
					gameCommandWithReceivers.AddReceiver(value2.RemoveFollowerReceiver());
				}
				CommandInvoker?.SubmitCommand(gameCommandWithReceivers, immediatelyExecuteCommands: false);
				continue;
			}
			if (FollowersMap.TryGetValue(follower.Type, out var value) && value != num)
			{
				IGameCommandWithReceivers<ICommandTypeRemoveFollower> gameCommandWithReceivers2 = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsRemoveFollower
				{
					CreatureDataId = value
				});
				foreach (IPlayerFollowerHandler value3 in FollowerHandlesMap.Values)
				{
					gameCommandWithReceivers2.AddReceiver(value3.RemoveFollowerReceiver());
				}
				CommandInvoker?.SubmitCommand(gameCommandWithReceivers2, immediatelyExecuteCommands: false);
			}
			FollowersMap[follower.Type] = num;
		}
		foreach (var (num4, creatureDataId) in FollowersMap)
		{
			int? valueOrNull = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)FollowDefine.PlayerFollowerPriority, num4);
			IGameCommandWithReceivers<ICommandTypeAddFollower> gameCommandWithReceivers3 = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsAddFollower
			{
				PlayerFollowerInfo = new PlayerFollowerInfo(creatureDataId, valueOrNull)
			});
			foreach (IPlayerFollowerHandler value4 in FollowerHandlesMap.Values)
			{
				gameCommandWithReceivers3.AddReceiver(value4.AddFollowerReceiver());
			}
			CommandInvoker?.SubmitCommand(gameCommandWithReceivers3, immediatelyExecuteCommands: false);
		}
		IGameCommandWithReceivers<ICommandTypeFlushFollower> gameCommandWithReceivers4 = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsFlushFollower());
		foreach (IPlayerFollowerHandler value5 in FollowerHandlesMap.Values)
		{
			gameCommandWithReceivers4.AddReceiver(value5.FlushFollowerReceiver());
		}
		CommandInvoker?.SubmitCommand(gameCommandWithReceivers4, immediatelyExecuteCommands: false);
		CommandInvoker?.ExecuteAllCommand();
	}

	public long GetFollowerCreatureDataId(EClientPlayerFollower type)
	{
		Dictionary<int, long>? followersMap = FollowersMap;
		return ((followersMap != null) ? DictionaryExtension.GetValueOrNull<int, long>((IReadOnlyDictionary<int, long>)followersMap, (int)type) : ((long?)null)).GetValueOrDefault();
	}

	public long GetFollowerCreatureDataId(EPlayerFollower type)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		Dictionary<int, long>? followersMap = FollowersMap;
		return ((followersMap != null) ? DictionaryExtension.GetValueOrNull<int, long>((IReadOnlyDictionary<int, long>)followersMap, (int)type) : ((long?)null)).GetValueOrDefault();
	}

	public long GetFollowerCreatureDataId(int type)
	{
		Dictionary<int, long>? followersMap = FollowersMap;
		return ((followersMap != null) ? DictionaryExtension.GetValueOrNull<int, long>((IReadOnlyDictionary<int, long>)followersMap, type) : ((long?)null)).GetValueOrDefault();
	}

	[Obsolete]
	public void SetFollowerEnable(bool enable)
	{
		FollowUtils.SetPlayerFollowShooterEnable(PlayerId, enable);
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected I4, but got Unknown
		((EntityComponent)this).OnInitData(args);
		FollowersMap = new Dictionary<int, long>();
		FollowerHandlesMap = new Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandler>();
		CommandInvoker = new CommandInvoker();
		CreatureDataComponent creatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		PlayerId = creatureDataComponent?.GetPlayerId() ?? 0;
		foreach (EPlayerFollowerHandlerType key in FollowerHandlerFactory.Keys)
		{
			GetOrCreateHandler(key);
		}
		object obj;
		if (creatureDataComponent == null)
		{
			obj = null;
		}
		else
		{
			PlayerFollowersComponentPb? playerFollowersInfo = creatureDataComponent.PlayerFollowersInfo;
			obj = ((playerFollowersInfo != null) ? playerFollowersInfo.ListPlayerFollowerPb : null);
		}
		RepeatedField<PlayerFollowerPb> val = (RepeatedField<PlayerFollowerPb>)obj;
		if (val != null)
		{
			List<PlayerFollowerItemInfo> list = new List<PlayerFollowerItemInfo>();
			foreach (PlayerFollowerPb item in val)
			{
				if (item != null)
				{
					list.Add(new PlayerFollowerItemInfo
					{
						Type = (int)item.Type,
						EntityId = item.EntityId
					});
				}
			}
			UpdatePlayerFollowers(list);
		}
		return true;
	}

	protected override bool OnClear()
	{
		FollowersMap?.Clear();
		FollowersMap = null;
		if (FollowerHandlesMap != null)
		{
			foreach (IPlayerFollowerHandler value in FollowerHandlesMap.Values)
			{
				value.OnClear();
			}
		}
		CommandInvoker?.ClearAllCommand();
		CommandInvoker = null;
		FollowerHandlesMap?.Clear();
		FollowerHandlesMap = null;
		return ((EntityComponent)this).OnClear();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerFollowableComponent playerFollowableComponent = (PlayerFollowableComponent)(object)componentTemplate;
		if (playerFollowableComponent.CommandInvoker == null)
		{
			CommandInvoker = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommandInvoker), "CommandInvoker"))
		{
			return false;
		}
		if (playerFollowableComponent.FollowerHandlesMap == null)
		{
			FollowerHandlesMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FollowerHandlesMap), "FollowerHandlesMap"))
		{
			return false;
		}
		if (playerFollowableComponent.FollowersMap == null)
		{
			FollowersMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FollowersMap), "FollowersMap"))
		{
			return false;
		}
		PlayerId = playerFollowableComponent.PlayerId;
		return true;
	}
}
