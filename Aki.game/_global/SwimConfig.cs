using System;
using System.Collections.Generic;
using Aki.Config;

public class SwimConfig : ConfigBase
{
	private const int NORMAL_SWIM_CONFIG_ID = 0;

	private const int NO_INPUT_CONFIG_ID = 1;

	private const int FAST_SWIM_CONFIG_ID = 3;

	private Dictionary<string, Swim>? CacheConfig;

	private long? BuffIdWithInputForNormalSwim;

	private long? BuffIdWithInputForFastSwim;

	private long? BuffIdWithNoInput;

	private static SwimConfig? _Instance;

	public static SwimConfig Instance => _Instance;

	protected override bool OnInit()
	{
		CacheConfig = new Dictionary<string, Swim>();
		BuffIdWithInputForNormalSwim = 0L;
		BuffIdWithInputForFastSwim = 0L;
		BuffIdWithNoInput = 0L;
		InitSwimBuffConfig();
		return true;
	}

	protected override bool OnClear()
	{
		CacheConfig = null;
		BuffIdWithInputForNormalSwim = null;
		BuffIdWithInputForFastSwim = null;
		BuffIdWithNoInput = null;
		return true;
	}

	public Nullable GetSwimConfigByRoleBodyId(string roleBodyId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (CacheConfig.TryGetValue(roleBodyId, out var value))
		{
			return value;
		}
		Nullable config = ConfigSwimById.GetConfig(roleBodyId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "以下身高没有配置游泳", new ReadOnlySpan<(string, object)>(("RoleBody", (object)roleBodyId)));
		}
		CacheConfig.Add(roleBodyId, config.Value);
		return config;
	}

	public long? GetSwimBuffId(bool hasInput, bool bFastSwim)
	{
		if (!hasInput)
		{
			return BuffIdWithNoInput;
		}
		if (bFastSwim)
		{
			return BuffIdWithInputForFastSwim;
		}
		return BuffIdWithInputForNormalSwim;
	}

	public void InitSwimBuffConfig()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSwimBuffById.GetConfig(0, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "游泳Buff表没有配置Id为0的基础配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SwimBuff value = config.Value;
		BuffIdWithInputForNormalSwim = value.BuffId;
		Nullable config2 = ConfigSwimBuffById.GetConfig(1, true);
		if (!config2.HasValue)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "游泳Buff表没有配置Id为1的基础配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		value = config2.Value;
		BuffIdWithNoInput = value.BuffId;
		Nullable config3 = ConfigSwimBuffById.GetConfig(3, true);
		if (!config3.HasValue)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)58, "游泳Buff表没有配置Id为3的基础配置", default(ReadOnlySpan<(string, object)>));
			return;
		}
		value = config3.Value;
		BuffIdWithInputForFastSwim = value.BuffId;
	}

	public static SwimConfig GetOrCreateInstance()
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
		_Instance = new SwimConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SwimConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
