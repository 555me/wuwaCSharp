using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class DropCatchGameplayDropItemMgr(IGameplayLogicContext context) : DropCatchGameplayBaseMgr(context)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSpawnDropItem_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DropCatchGameplayDropItemMgr _003C_003E4__this;

		public int itemId;

		public double posX;

		public double? posY;

		private int _003CinstanceId_003E5__2;

		private IDropItemInstance _003CdropItem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DropCatchGameplayDropItemMgr dropCatchGameplayDropItemMgr = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0199;
				}
				_003CinstanceId_003E5__2 = dropCatchGameplayDropItemMgr.NextInstanceId++;
				if (dropCatchGameplayDropItemMgr.DropItemPool.Count > 0)
				{
					_003CdropItem_003E5__3 = dropCatchGameplayDropItemMgr.DropItemPool[dropCatchGameplayDropItemMgr.DropItemPool.Count - 1];
					dropCatchGameplayDropItemMgr.DropItemPool.RemoveAt(dropCatchGameplayDropItemMgr.DropItemPool.Count - 1);
				}
				else
				{
					_003CdropItem_003E5__3 = new DropCatchGameplayDropItem();
				}
				Nullable dropCatchDropItemById = DropCatchConfig.Instance.GetDropCatchDropItemById(itemId);
				if (dropCatchDropItemById.HasValue)
				{
					IDropItemInstance dropItemInstance = _003CdropItem_003E5__3;
					IDropCatchDropItemParams dropCatchDropItemParams = new IDropCatchDropItemParams
					{
						InstanceId = _003CinstanceId_003E5__2,
						ItemId = itemId,
						PosX = posX
					};
					double? num2 = posY;
					double num3;
					if (!num2.HasValue)
					{
						double maxY = dropCatchGameplayDropItemMgr.Context.GetGameplayArea().MaxY;
						DropCatchDropItem value = dropCatchDropItemById.Value;
						num3 = maxY + (double)(value.Size(1) / 2f);
					}
					else
					{
						num3 = num2.GetValueOrDefault();
					}
					dropCatchDropItemParams.PosY = num3;
					dropCatchDropItemParams.Context = dropCatchGameplayDropItemMgr.Context;
					UniTask val2 = dropItemInstance.OnInit(dropCatchDropItemParams);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSpawnDropItem_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_0199;
				}
				Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "DropCatchGameplayDropItemMgr spawnDropItem failed, itemId is not found", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0199:
				val.GetResult();
				if (dropCatchGameplayDropItemMgr.ActiveDropItems.ContainsKey(_003CinstanceId_003E5__2))
				{
					dropCatchGameplayDropItemMgr.ActiveDropItems[_003CinstanceId_003E5__2] = _003CdropItem_003E5__3;
				}
				else
				{
					dropCatchGameplayDropItemMgr.ActiveDropItems.Add(_003CinstanceId_003E5__2, _003CdropItem_003E5__3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CdropItem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CdropItem_003E5__3 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly float INVALID_SPAWN_POS_X = 9999f;

	private readonly Dictionary<int, IDropPoolRuntime> DropPools = new Dictionary<int, IDropPoolRuntime>();

	private int NextInstanceId = 1;

	private readonly Dictionary<int, IDropItemInstance> ActiveDropItems = new Dictionary<int, IDropItemInstance>();

	private readonly List<IDropItemInstance> DropItemPool = new List<IDropItemInstance>();

	private int ConvertRuleId;

	private readonly List<int> RuleIdToRemove = new List<int>();

	private readonly Dictionary<int, IConvertRule> ConvertRules = new Dictionary<int, IConvertRule>();

	private readonly List<int> ExpiredPoolIds = new List<int>();

	public override void Init()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		Nullable gameplayConfig = Context.GetProxy().GetGameplayConfig();
		if (!gameplayConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "DropCatchGameplayDropItemMgr init failed, gameplayConfig is null", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DropPools.Clear();
		NextInstanceId = 1;
		foreach (int item in new List<int>(ActiveDropItems.Keys))
		{
			RecycleDropItem(item);
		}
		ConvertRules.Clear();
		RuleIdToRemove.Clear();
		ConvertRuleId = 0;
		DropCatchGameplay value = gameplayConfig.Value;
		foreach (int item2 in value.DropPoolListIter())
		{
			Nullable dropCatchDropPoolById = DropCatchConfig.Instance.GetDropCatchDropPoolById(item2);
			if (dropCatchDropPoolById.HasValue)
			{
				DropCatchDropPool value2 = dropCatchDropPoolById.Value;
				DropCatchGameplayAttribute spawnTimeInterval = new DropCatchGameplayAttribute("SpawnTimeInterval", value2.DropTimeInterval);
				IDropPoolRuntime dropPoolRuntime = new IDropPoolRuntime
				{
					PoolId = item2,
					LastSpawnTime = -1.0,
					SpawnTimeInterval = spawnTimeInterval,
					LastSpawnPosX = 0.0
				};
				value2 = dropCatchDropPoolById.Value;
				dropPoolRuntime.SpawnPosInterval = value2.DropPosInterval;
				value2 = dropCatchDropPoolById.Value;
				dropPoolRuntime.AliasTable = DropCatchGameplayHelper.BuildAliasTable(value2.DropItemList());
				IDropPoolRuntime dropPoolRuntime2 = dropPoolRuntime;
				List<double> timeRange = dropPoolRuntime2.TimeRange;
				value2 = dropCatchDropPoolById.Value;
				timeRange.Add(value2.TimeRange(0) * (float)TimeUtil.Instance.InverseMillisecond);
				value2 = dropCatchDropPoolById.Value;
				if (value2.TimeRange().Length > 1)
				{
					List<double> timeRange2 = dropPoolRuntime2.TimeRange;
					double num = dropPoolRuntime2.TimeRange[0];
					value2 = dropCatchDropPoolById.Value;
					timeRange2.Add(num + (double)(value2.TimeRange(1) * (float)TimeUtil.Instance.InverseMillisecond));
				}
				DropPools.Add(item2, dropPoolRuntime2);
			}
		}
	}

	public override void OnTick(float deltaTime)
	{
		UpdateConvertRules(deltaTime);
		UpdateDropPools();
		UpdateDropItems(deltaTime);
	}

	private void UpdateDropPools()
	{
		ExpiredPoolIds.Clear();
		float time = Context.GetGameplayTimeMgr().GetTime();
		foreach (KeyValuePair<int, IDropPoolRuntime> dropPool in DropPools)
		{
			int key = dropPool.Key;
			IDropPoolRuntime value = dropPool.Value;
			if (!((double)time < value.TimeRange[0]))
			{
				if (value.TimeRange.Count > 1 && (double)time > value.TimeRange[1])
				{
					ExpiredPoolIds.Add(key);
				}
				else if (value.LastSpawnTime == -1.0)
				{
					SpawnFromPool(value, isFirstTime: true);
					value.LastSpawnTime = time;
				}
				else if ((double)time - value.LastSpawnTime >= (double)(value.SpawnTimeInterval.GetFinalValue() * (float)TimeUtil.Instance.InverseMillisecond))
				{
					SpawnFromPool(value, isFirstTime: false);
					value.LastSpawnTime = time;
				}
			}
		}
		foreach (int expiredPoolId in ExpiredPoolIds)
		{
			DropPools.Remove(expiredPoolId);
		}
	}

	private void SpawnFromPool(IDropPoolRuntime pool, bool isFirstTime)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		int num = DropCatchGameplayHelper.SampleFromAliasTable(pool.AliasTable);
		if (num != -1)
		{
			num = ConvertItem(num);
			Nullable dropCatchDropItemById = DropCatchConfig.Instance.GetDropCatchDropItemById(num);
			if (!dropCatchDropItemById.HasValue)
			{
				Log.Instance.Error((ELogModule)324, (ELogAuthor)88, $"SpawnFromPool failed, itemId {num} not found in config", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				DropCatchDropItem value = dropCatchDropItemById.Value;
				float num2 = value.Size(0) / 2f;
				double num3 = (isFirstTime ? GetInitSpawnPosX(pool, num2) : GetRandomSpawnPosX(pool.SpawnPosInterval, pool.LastSpawnPosX, num2));
				SpawnDropItem(num, num3);
				pool.LastSpawnPosX = num3;
			}
		}
	}

	private double GetInitSpawnPosX(IDropPoolRuntime pool, double itemHalfWidth)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropCatchDropPoolById = DropCatchConfig.Instance.GetDropCatchDropPoolById(pool.PoolId);
		if (dropCatchDropPoolById.HasValue)
		{
			DropCatchDropPool value = dropCatchDropPoolById.Value;
			if (value.DropInitPosX != INVALID_SPAWN_POS_X)
			{
				value = dropCatchDropPoolById.Value;
				return value.DropInitPosX;
			}
		}
		return MathUtils.Instance.GetRandomRange(Context.GetGameplayArea().MinX + itemHalfWidth, Context.GetGameplayArea().MaxX - itemHalfWidth);
	}

	private double GetRandomSpawnPosX(double posInterval, double lastPosX, double itemHalfWidth)
	{
		double num = Context.GetGameplayArea().MinX + itemHalfWidth;
		double num2 = Context.GetGameplayArea().MaxX - itemHalfWidth - num;
		double randomRange = MathUtils.Instance.GetRandomRange(0.0 - posInterval, posInterval);
		return ((lastPosX + randomRange - num) % num2 + num2) % num2 + num;
	}

	[AsyncStateMachine(typeof(_003CSpawnDropItem_003Ed__16))]
	public UniTask SpawnDropItem(int itemId, double posX, double? posY = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnDropItem_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.itemId = itemId;
		obj.posX = posX;
		obj.posY = posY;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnDropItem_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateDropItems(float deltaTime)
	{
		foreach (IDropItemInstance value in ActiveDropItems.Values)
		{
			value.OnTick(deltaTime);
		}
	}

	public void RecycleDropItem(int instanceId)
	{
		Context.GetGameplayCollisionMgr().RemoveCheckCollisionDropItemInstanceId(instanceId);
		if (ActiveDropItems.TryGetValue(instanceId, out IDropItemInstance value))
		{
			value.OnRecycle();
			DropItemPool.Add(value);
			ActiveDropItems.Remove(instanceId);
		}
	}

	public IDropItemInstance? GetDropItem(int instanceId)
	{
		ActiveDropItems.TryGetValue(instanceId, out IDropItemInstance value);
		return value;
	}

	public DropCatchGameplayAttribute? GetSpawnTimeIntervalAttrByPoolId(int poolId)
	{
		DropPools.TryGetValue(poolId, out IDropPoolRuntime value);
		return value?.SpawnTimeInterval;
	}

	public void ConvertDropItem(int[] sourceItemId, int targetItemId, float duration = 0f)
	{
		ConvertRules.Add(ConvertRuleId++, new IConvertRule
		{
			SourceItemIds = new HashSet<int>(sourceItemId),
			TargetItemId = targetItemId,
			Duration = duration * (float)TimeUtil.Instance.InverseMillisecond
		});
	}

	private void UpdateConvertRules(float deltaTime)
	{
		if (ConvertRules.Count == 0)
		{
			return;
		}
		RuleIdToRemove.Clear();
		foreach (KeyValuePair<int, IConvertRule> convertRule in ConvertRules)
		{
			int key = convertRule.Key;
			IConvertRule value = convertRule.Value;
			if (value.Duration > 0.0)
			{
				value.Duration -= deltaTime;
				if (value.Duration <= 0.0)
				{
					RuleIdToRemove.Add(key);
				}
			}
		}
		foreach (int item in RuleIdToRemove)
		{
			ConvertRules.Remove(item);
		}
	}

	private int ConvertItem(int itemId)
	{
		if (ConvertRules.Count == 0)
		{
			return itemId;
		}
		foreach (IConvertRule value in ConvertRules.Values)
		{
			if (value.SourceItemIds.Contains(itemId))
			{
				return value.TargetItemId;
			}
		}
		return itemId;
	}

	public Dictionary<int, IDropPoolRuntime> GetDropPools()
	{
		return DropPools;
	}

	public override void Destroy()
	{
		foreach (IDropItemInstance value in ActiveDropItems.Values)
		{
			value.Destroy();
		}
		foreach (IDropItemInstance item in DropItemPool)
		{
			item.Destroy();
		}
		ActiveDropItems.Clear();
		DropItemPool.Clear();
		ConvertRules.Clear();
	}
}
