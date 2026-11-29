using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Core.Config;
using CSharpScript.Core.Extension;

namespace CSharpScript.Game.World.Model;

[Model(0)]
public class DamageModel : ModelBase
{
	private const string DamageDbName = "db_damage.db";

	private Dictionary<long, Damage>? DamageConfigMap;

	private readonly Dictionary<long, DamageSnapshot> DamageSnapshotMap = new Dictionary<long, DamageSnapshot>();

	private Action? ReloadCallback;

	private bool UseConfigMapValue;

	private static DamageModel? _Instance;

	public static DamageModel Instance => _Instance;

	protected override bool OnInit()
	{
		UseConfigMapValue = Info.Instance.IsPs5Platform() || CloudGameManager.Instance.IsCloudGame;
		if (UseConfigMapValue)
		{
			PreloadAllDamageConfigs();
		}
		return true;
	}

	private void PreloadAllDamageConfigs()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<long, Damage> dictionary = new Dictionary<long, Damage>();
		IReadOnlyList<Damage> configList = ConfigDamageByAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (Damage item in configList)
			{
				Damage current = item;
				dictionary[current.Id] = current;
			}
		}
		else
		{
			Log.Instance.Warn((ELogModule)35, (ELogAuthor)103, "[Damage] 全量预热失败：GetConfigList 返回空，二级缓存未建立", default(ReadOnlySpan<(string, object)>));
		}
		DamageConfigMap = dictionary;
		Log.Instance.Info((ELogModule)35, (ELogAuthor)103, "[热更][db_damage.db] 全量预热完成", new ReadOnlySpan<(string, object)>(("二级缓存条数", (object)dictionary.Count)));
	}

	public void OnConfigReload()
	{
		DamageSnapshotMap.Clear();
		if (UseConfigMapValue)
		{
			PreloadAllDamageConfigs();
			Log.Instance.Info((ELogModule)35, (ELogAuthor)103, "[热更][db_damage.db] 配置热更回调：已清空并重建全量二级缓存", default(ReadOnlySpan<(string, object)>));
		}
	}

	public Nullable GetDamageConfigById(long damageId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return GetDamageSnapshotById(damageId)?.Config;
	}

	public DamageSnapshot? GetDamageSnapshotById(long damageId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (damageId <= 0)
		{
			return null;
		}
		if (DamageSnapshotMap.TryGetValue(damageId, out DamageSnapshot value))
		{
			return value;
		}
		Nullable val = ((!UseConfigMapValue) ? ConfigDamageById.GetConfig(damageId, true) : DictionaryExtension.GetValueOrNull<long, Damage>((IReadOnlyDictionary<long, Damage>)DamageConfigMap, damageId));
		if (!val.HasValue)
		{
			return null;
		}
		value = new DamageSnapshot(val.Value);
		DamageSnapshotMap[damageId] = value;
		return value;
	}

	protected override bool OnClear()
	{
		if (ReloadCallback != null)
		{
			ConfigReloadHub.UnregisterReloadCallback("db_damage.db", ReloadCallback);
			ReloadCallback = null;
		}
		DamageConfigMap?.Clear();
		DamageSnapshotMap.Clear();
		return true;
	}

	public static DamageModel GetOrCreateInstance()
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
		_Instance = new DamageModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DamageModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
