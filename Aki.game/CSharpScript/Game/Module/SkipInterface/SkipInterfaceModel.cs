using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.SkipInterface;

[Model(0)]
public class SkipInterfaceModel : ModelBase
{
	public int ResetToBattleViewCount;

	public int ContainerLimitCount = 3;

	private readonly SkipConditionContext SkipConditionContext = new SkipConditionContext();

	private readonly Dictionary<int, AccessPathConfig> AccessPathTimeServerConfigMap = new Dictionary<int, AccessPathConfig>();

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
