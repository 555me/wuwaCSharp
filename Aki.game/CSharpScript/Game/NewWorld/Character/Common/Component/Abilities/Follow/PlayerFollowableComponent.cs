using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using Aki.Protocol.Summon;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Utils.Command;
using CSharpScript.Game.Utils.ResponsibilityChain;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowableComponent : EntityComponent, IFollowable, IStaticVariableResetter
{
	private sealed class PlayerFollowerRecord(long creatureDataId, EPlayerFollowerHandlerType handlerType)
	{
		public long CreatureDataId { get; } = creatureDataId;

		public EPlayerFollowerHandlerType HandlerType { get; } = handlerType;
	}

	private static IParameterHandler<EntityHandleParameterContext>? getHandlerTypeChain;

	private static Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandlerFactory<IPlayerFollowerHandler>>? FollowerHandlerFactory;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<Type, EPlayerFollowerHandlerType> PlayerFollowerHandlerTypeNameToEnum;

	public CommandInvoker? CommandInvoker;

	private Dictionary<EPlayerFollowerHandlerType, IPlayerFollowerHandler>? FollowerHandlesMap;

	private Dictionary<int, PlayerFollowerRecord>? FollowersMap;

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
			},
			{
				typeof(IPlayerFollowerMechaHandler),
				EPlayerFollowerHandlerType.Mecha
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
		getHandlerTypeChain.SetNext(new RegardAsVehicleHandler()).SetNext(new RegardAsChairHandler()).SetNext(new RegardAsMechaHandler());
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
			},
			{
				EPlayerFollowerHandlerType.Mecha,
				new PlayerFollowerMechaHandlerFactory()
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

	private void SubmitRemoveFollowerCommand(PlayerFollowerRecord record, HashSet<EPlayerFollowerHandlerType> affectedHandlerTypes)
	{
		IPlayerFollowerHandler playerFollowerHandler = FollowerHandlesMap?.GetValueOrDefault(record.HandlerType);
		if (playerFollowerHandler != null)
		{
			IGameCommandWithReceivers<ICommandTypeRemoveFollower> gameCommandWithReceivers = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsRemoveFollower
			{
				CreatureDataId = record.CreatureDataId
			});
			gameCommandWithReceivers.AddReceiver(playerFollowerHandler.RemoveFollowerReceiver());
			CommandInvoker?.SubmitCommand(gameCommandWithReceivers, immediatelyExecuteCommands: false);
			affectedHandlerTypes.Add(record.HandlerType);
		}
	}

	public void UpdatePlayerFollowers(IEnumerable<IPlayerFollowerItemInfo> followers)
	{
		if (FollowersMap == null || FollowerHandlesMap == null)
		{
			return;
		}
		CommandInvoker?.ClearAllCommand();
		HashSet<EPlayerFollowerHandlerType> hashSet = new HashSet<EPlayerFollowerHandlerType>();
		foreach (IPlayerFollowerItemInfo follower in followers)
		{
			long num = MathUtils.Instance.LongToNumber(follower.EntityId);
			if (num <= 0)
			{
				if (FollowersMap.Remove(follower.Type, out PlayerFollowerRecord value))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("FollowerType", follower.Type);
					buffer[1] = ("CreatureDataId", value.CreatureDataId);
					buffer[2] = ("HandlerType", value.HandlerType);
					instance.Info((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] 删除Follower", (ReadOnlySpan<(string, object)>)buffer);
					SubmitRemoveFollowerCommand(value, hashSet);
				}
				continue;
			}
			PlayerFollowerRecord value2 = null;
			if (FollowersMap.TryGetValue(follower.Type, out value2))
			{
				if (value2.CreatureDataId == num)
				{
					continue;
				}
				SubmitRemoveFollowerCommand(value2, hashSet);
				FollowersMap.Remove(follower.Type);
			}
			PlayerFollowerHandlerResolveResult playerFollowerHandlerResolveResult = PlayerFollowerHandlerTypeResolver.Resolve(follower.Type);
			if (playerFollowerHandlerResolveResult.Status == EPlayerFollowerHandlerResolveStatus.DataNotReady)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("FollowerType", follower.Type);
				buffer2[1] = ("CreatureDataId", num);
				buffer2[2] = ("ResolveType", playerFollowerHandlerResolveResult.ResolveType);
				instance2.Warn((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] Follower Handler解析所需数据未就绪", (ReadOnlySpan<(string, object)>)buffer2);
				continue;
			}
			if (playerFollowerHandlerResolveResult.Status == EPlayerFollowerHandlerResolveStatus.Failed || !playerFollowerHandlerResolveResult.HandlerType.HasValue)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("FollowerType", follower.Type);
				buffer3[1] = ("CreatureDataId", num);
				buffer3[2] = ("ResolveType", playerFollowerHandlerResolveResult.ResolveType);
				instance3.Error((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] UpdatePlayerFollowers 无法识别Follower对应的handler", (ReadOnlySpan<(string, object)>)buffer3);
				continue;
			}
			EPlayerFollowerHandlerType value3 = playerFollowerHandlerResolveResult.HandlerType.Value;
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
			buffer4[0] = ("FollowerType", follower.Type);
			buffer4[1] = ("CreatureDataId", num);
			buffer4[2] = ("HandlerType", value3);
			buffer4[3] = ("ResolveType", playerFollowerHandlerResolveResult.ResolveType);
			instance4.Info((ELogModule)9, (ELogAuthor)73, "[PlayerFollowableComponent] Follower Handler解析成功", (ReadOnlySpan<(string, object)>)buffer4);
			Log instance5 = Log.Instance;
			string text = ((value2 == null) ? "[PlayerFollowableComponent] 新增Follower" : "[PlayerFollowableComponent] 替换Follower");
			_003C_003Ey__InlineArray5<(string, object)> buffer5 = default;
			buffer5[0] = ("FollowerType", follower.Type);
			buffer5[1] = ("PreviousCreatureDataId", value2?.CreatureDataId ?? 0);
			buffer5[2] = ("PreviousHandlerType", value2?.HandlerType);
			buffer5[3] = ("CreatureDataId", num);
			buffer5[4] = ("HandlerType", value3);
			instance5.Info((ELogModule)9, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer5);
			FollowersMap[follower.Type] = new PlayerFollowerRecord(num, value3);
		}
		foreach (var (num3, playerFollowerRecord2) in FollowersMap)
		{
			IPlayerFollowerHandler valueOrDefault = FollowerHandlesMap.GetValueOrDefault(playerFollowerRecord2.HandlerType);
			if (valueOrDefault != null)
			{
				hashSet.Add(playerFollowerRecord2.HandlerType);
				int? valueOrNull = DictionaryExtension.GetValueOrNull<int, int>((IReadOnlyDictionary<int, int>)FollowDefine.PlayerFollowerPriority, num3);
				IGameCommandWithReceivers<ICommandTypeAddFollower> gameCommandWithReceivers = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsAddFollower
				{
					PlayerFollowerInfo = new PlayerFollowerInfo(playerFollowerRecord2.CreatureDataId, valueOrNull)
				});
				gameCommandWithReceivers.AddReceiver(valueOrDefault.AddFollowerReceiver());
				CommandInvoker?.SubmitCommand(gameCommandWithReceivers, immediatelyExecuteCommands: false);
			}
		}
		IGameCommandWithReceivers<ICommandTypeFlushFollower> gameCommandWithReceivers2 = GameCommandFactory.CreateGameCommandWithReceivers(new TCommandHandleParamsFlushFollower());
		foreach (EPlayerFollowerHandlerType item in hashSet)
		{
			IPlayerFollowerHandler valueOrDefault2 = FollowerHandlesMap.GetValueOrDefault(item);
			if (valueOrDefault2 != null)
			{
				gameCommandWithReceivers2.AddReceiver(valueOrDefault2.FlushFollowerReceiver());
			}
		}
		CommandInvoker?.SubmitCommand(gameCommandWithReceivers2, immediatelyExecuteCommands: false);
		CommandInvoker?.ExecuteAllCommand();
	}

	public long GetFollowerCreatureDataId(EClientPlayerFollower type)
	{
		return GetFollowerCreatureDataId((int)type);
	}

	public long GetFollowerCreatureDataId(EPlayerFollower type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		return GetFollowerCreatureDataId((int)type);
	}

	public long GetFollowerCreatureDataId(int type)
	{
		Dictionary<int, PlayerFollowerRecord>? followersMap = FollowersMap;
		if (followersMap == null || !followersMap.TryGetValue(type, out PlayerFollowerRecord value))
		{
			return 0L;
		}
		return value.CreatureDataId;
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
		FollowersMap = new Dictionary<int, PlayerFollowerRecord>();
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
