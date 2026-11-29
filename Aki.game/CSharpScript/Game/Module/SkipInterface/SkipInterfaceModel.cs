using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.SkipInterface;

[Model(0)]
public class SkipInterfaceModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadResolvedAccessPathIds_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<int> ids;

		public SkipInterfaceModel _003C_003E4__this;

		private Awaiter<Dictionary<int, HashSet<int>>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkipInterfaceModel skipInterfaceModel = _003C_003E4__this;
			try
			{
				Dictionary<int, HashSet<int>> serverStateMap;
				Awaiter<Dictionary<int, HashSet<int>>> val;
				List<int>.Enumerator enumerator;
				if (num != 0)
				{
					List<int> list = new List<int>();
					enumerator = ids.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							skipInterfaceModel.CollectServerJudgedGroupIds(current, list);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					serverStateMap = null;
					if (list.Count <= 0)
					{
						goto IL_00cb;
					}
					val = SkipInterfaceController.Instance.RequestConditionGroupState(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<int, HashSet<int>>>, _003CPreloadResolvedAccessPathIds_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				serverStateMap = val.GetResult();
				goto IL_00cb;
				IL_00cb:
				enumerator = ids.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						int current2 = enumerator.Current;
						int? num2 = skipInterfaceModel.ResolveByServerState(current2, serverStateMap);
						if (num2.HasValue)
						{
							skipInterfaceModel.ResolvedAccessPathIdMap[current2] = num2.Value;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CResolveAccessPathIdAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int?> _003C_003Et__builder;

		public SkipInterfaceModel _003C_003E4__this;

		public int id;

		private Awaiter<Dictionary<int, HashSet<int>>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkipInterfaceModel skipInterfaceModel = _003C_003E4__this;
			int? result;
			try
			{
				Dictionary<int, HashSet<int>> serverStateMap;
				Awaiter<Dictionary<int, HashSet<int>>> val;
				if (num != 0)
				{
					List<int> list = new List<int>();
					skipInterfaceModel.CollectServerJudgedGroupIds(id, list);
					serverStateMap = null;
					if (list.Count <= 0)
					{
						goto IL_0096;
					}
					val = SkipInterfaceController.Instance.RequestConditionGroupState(list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<int, HashSet<int>>>, _003CResolveAccessPathIdAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				serverStateMap = val.GetResult();
				goto IL_0096;
				IL_0096:
				result = skipInterfaceModel.ResolveByServerState(id, serverStateMap);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	public int ResetToBattleViewCount;

	public int ContainerLimitCount = 3;

	private readonly SkipConditionContext SkipConditionContext = new SkipConditionContext();

	private readonly Dictionary<int, AccessPathConfig> AccessPathTimeServerConfigMap = new Dictionary<int, AccessPathConfig>();

	private readonly Dictionary<int, int> ResolvedAccessPathIdMap = new Dictionary<int, int>();

	private static SkipInterfaceModel? _Instance;

	public static SkipInterfaceModel Instance => _Instance;

	protected override bool OnInit()
	{
		ResetToBattleViewCount = ConfigCommonParamById.GetIntConfig("ResetToBattleViewCount").GetValueOrDefault();
		return true;
	}

	public bool CheckAccessPathCondition(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(id);
		if (accessPathConfig.HasValue)
		{
			AccessPath value = accessPathConfig.Value;
			int[] array = value.ClientCondition();
			if (array != null && array.Length > 1)
			{
				int conditionType = array[0];
				int[] array2 = new int[array.Length - 1];
				Array.Copy(array, 1, array2, 0, array2.Length);
				flag = SkipConditionContext.Check((ESkipConditionType)conditionType, array2);
			}
		}
		return flag && IsAccessPathInOpenTime(id);
	}

	public void FullUpdateAccessPathTimeServerConfig(IReadOnlyList<AccessPathConfig> configs)
	{
		AccessPathTimeServerConfigMap.Clear();
		foreach (AccessPathConfig config in configs)
		{
			AccessPathTimeServerConfigMap[config.Id] = config;
		}
	}

	public bool IsAccessPathInOpenTime(int id)
	{
		if (AccessPathTimeServerConfigMap.TryGetValue(id, out AccessPathConfig value))
		{
			long beginTime = value.BeginTime;
			long endTime = value.EndTime;
			double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
			if (serverTimeStamp >= (double)beginTime && serverTimeStamp <= (double)endTime)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CPreloadResolvedAccessPathIds_003Ed__9))]
	public UniTask PreloadResolvedAccessPathIds(List<int> ids)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadResolvedAccessPathIds_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ids = ids;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadResolvedAccessPathIds_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public int? GetResolvedAccessPathId(int id)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (ResolvedAccessPathIdMap.TryGetValue(id, out var value))
		{
			return value;
		}
		Nullable conditionalAccessPathConfig = SkipInterfaceConfig.Instance.GetConditionalAccessPathConfig(id);
		if (conditionalAccessPathConfig.HasValue)
		{
			ConditionalAccessPath value2 = conditionalAccessPathConfig.Value;
			if (value2.IsComposite)
			{
				Log.Instance.Warn((ELogModule)222, (ELogAuthor)109, "复合途径未预解析就被取用，需要在展示前调用PreloadResolvedAccessPathIds", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				return ResolveByServerState(id, null);
			}
		}
		return id;
	}

	public int? GetCachedResolvedAccessPathId(int id)
	{
		if (ResolvedAccessPathIdMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public void ClearResolvedAccessPathIdCache()
	{
		ResolvedAccessPathIdMap.Clear();
	}

	[AsyncStateMachine(typeof(_003CResolveAccessPathIdAsync_003Ed__13))]
	public UniTask<int?> ResolveAccessPathIdAsync(int id)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveAccessPathIdAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int?>.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveAccessPathIdAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CollectServerJudgedGroupIds(int id, List<int> outServerGroupIds)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionalAccessPathConfig = SkipInterfaceConfig.Instance.GetConditionalAccessPathConfig(id);
		if (!conditionalAccessPathConfig.HasValue)
		{
			return;
		}
		ConditionalAccessPath value = conditionalAccessPathConfig.Value;
		if (!value.IsComposite)
		{
			return;
		}
		value = conditionalAccessPathConfig.Value;
		foreach (DicIntInt item in value.ConditionalIndexIter())
		{
			DicIntInt current = item;
			if (current.Key == 0)
			{
				break;
			}
			if (IsServerJudgedGroup(current.Key) && !outServerGroupIds.Contains(current.Key))
			{
				outServerGroupIds.Add(current.Key);
			}
		}
	}

	private int? ResolveByServerState(int id, Dictionary<int, HashSet<int>>? serverStateMap)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionalAccessPathConfig = SkipInterfaceConfig.Instance.GetConditionalAccessPathConfig(id);
		if (conditionalAccessPathConfig.HasValue)
		{
			ConditionalAccessPath value = conditionalAccessPathConfig.Value;
			if (value.IsComposite)
			{
				value = conditionalAccessPathConfig.Value;
				foreach (DicIntInt item in value.ConditionalIndexIter())
				{
					DicIntInt current = item;
					if (current.Key == 0)
					{
						return current.Value;
					}
					if ((serverStateMap == null || !serverStateMap.TryGetValue(current.Key, out HashSet<int> value2)) ? LevelGeneralController.Instance.CheckCondition(current.Key.ToString(), null, false) : CheckGroupByServerFinished(current.Key, value2))
					{
						return current.Value;
					}
				}
				Log.Instance.Error((ELogModule)222, (ELogAuthor)109, "复合途径没有命中任何条件组，且未配置默认途径", new ReadOnlySpan<(string, object)>(("id", (object)id)));
				return null;
			}
		}
		return id;
	}

	private bool IsServerJudgedGroup(int conditionGroupId)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(conditionGroupId);
		if (!conditionGroupConfig.HasValue)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			ConditionGroup value = conditionGroupConfig.Value;
			if (num2 >= value.GroupIdLength)
			{
				break;
			}
			ConditionConfig instance = ConditionConfig.Instance;
			value = conditionGroupConfig.Value;
			Nullable conditionConfig = instance.GetConditionConfig(value.GroupId(num));
			if (conditionConfig.HasValue)
			{
				LevelConditionCenter instance2 = LevelConditionCenter.Instance;
				Condition value2 = conditionConfig.Value;
				if (instance2.GetCondition(value2.Type) == null)
				{
					return true;
				}
			}
			num++;
		}
		return false;
	}

	private bool CheckGroupByServerFinished(int conditionGroupId, HashSet<int> finishedConditionIds)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(conditionGroupId);
		if (!conditionGroupConfig.HasValue)
		{
			return false;
		}
		ConditionGroup value = conditionGroupConfig.Value;
		bool flag = value.Relation != 0;
		bool flag2 = false;
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = conditionGroupConfig.Value;
			if (num2 >= value.GroupIdLength)
			{
				break;
			}
			value = conditionGroupConfig.Value;
			int num3 = value.GroupId(num);
			Nullable conditionConfig = ConditionConfig.Instance.GetConditionConfig(num3);
			if (conditionConfig.HasValue)
			{
				LevelConditionCenter instance = LevelConditionCenter.Instance;
				Condition value2 = conditionConfig.Value;
				flag2 = ((instance.GetCondition(value2.Type) == null) ? finishedConditionIds.Contains(num3) : LevelGeneralController.Instance.HandleCondition(conditionConfig.Value, null, conditionGroupId.ToString()));
				if (flag & flag2)
				{
					return true;
				}
				if (!flag && !flag2)
				{
					return false;
				}
			}
			num++;
		}
		return flag2;
	}

	public static SkipInterfaceModel GetOrCreateInstance()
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
		_Instance = new SkipInterfaceModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkipInterfaceModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
