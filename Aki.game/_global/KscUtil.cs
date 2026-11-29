using System;
using System.Collections.Generic;
using System.Reflection;
using Aki.Config;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;

public class KscUtil : IStaticVariableResetter
{
	private static int KscWorldHandle;

	static KscUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		KscWorldHandle = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		KscWorldHandle = 0;
	}

	public static void SetKscWorldHandle(int value)
	{
		KscWorldHandle = value;
	}

	public static List<T> GetDtRows<T>(UDataTable? dt) where T : FKSCTableRowBase
	{
		return DataTableUtil.GetDataTableAllRowFromTable<T>(dt);
	}

	public static void LoadDt<T>(UObject? context, string path, Dictionary<int, (T, string)>? rowContainer) where T : FKSCTableRowBase
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(path, "js_undefined");
		if (val == null)
		{
			return;
		}
		List<T> dtRows = GetDtRows<T>(val);
		for (int i = 0; i < dtRows.Count; i++)
		{
			T val2 = dtRows[i];
			string item = ((FSoftObjectPtr)((FKSCTableRowBase)val2).RuntimeDA).ToAssetPathName();
			if (rowContainer != null)
			{
				rowContainer[((FKSCTableRowBase)val2).Id] = (val2, item);
			}
		}
	}

	public static string? AssetPath2Name(string? assetPath)
	{
		if (string.IsNullOrEmpty(assetPath))
		{
			return null;
		}
		string[] array = assetPath.Split('.');
		if (array.Length == 0)
		{
			return assetPath;
		}
		return array[^1];
	}

	public static void AsyncLoadKscAsset<TD>(LoadAssetParams<TD> params_) where TD : UDataAsset
	{
		ResourceSystem.Instance.LoadAsync<UObject>(params_.Path, (Action<UObject, string>)((UObject? resultAsset, string resultPath) =>
		{
			if (resultAsset == null || !((UnrealObject)resultAsset).IsValid())
			{
				string text = "[加载Ksc资产] 失败 " + params_.Path;
				KscLog.Error(KscLog.EModule.Load, (ELogAuthor)85, params_.Context, text, default(ReadOnlySpan<(string, object)>));
				params_.FailCallback?.Invoke(text);
			}
			else if (params_.KscWorldHandle != KscWorldHandle)
			{
				string text2 = $"[加载Ksc资产] 场景不一致, {params_.Path}, LoadHandle: {params_.KscWorldHandle}, CurHandle: {KscWorldHandle}";
				KscLog.Info(KscLog.EModule.Load, (ELogAuthor)70, params_.Context, text2, default(ReadOnlySpan<(string, object)>));
				TD val = (TD)(object)resultAsset;
				params_.NativeContainer?.Add(val, params_.Id);
				params_.FailCallback?.Invoke(text2);
			}
			else
			{
				TD val2 = (TD)(object)resultAsset;
				params_.NativeContainer?.Add(val2, params_.Id);
				params_.Callback?.Invoke(val2);
			}
		}), 100, "js_undefined");
	}

	public static void AsyncLoadKscAssetDt<T, TD>(UObject? context, string path, Dictionary<int, string>? dtModelContainer, Dictionary<string, (string, TD)>? daModelContainer, TMap<TD, int>? nativeContainer) where T : UnrealScriptStructProxy where TD : UDataAsset
	{
		ResourceSystem.Instance.LoadAsync<UObject>(path, (Action<UObject, string>)((UObject? asset, string path_) =>
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if (asset == null || !((UnrealObject)asset).IsValid())
			{
				KscLog.Error(KscLog.EModule.Load, (ELogAuthor)85, context, "[DT加载] 失败", ("Path", (object)path_));
			}
			else
			{
				List<FKSCTableRowBase> dtRows = GetDtRows<FKSCTableRowBase>((UDataTable)asset);
				for (int i = 0; i < dtRows.Count; i++)
				{
					FKSCTableRowBase val = dtRows[i];
					int id = val.Id;
					string text = ((FSoftObjectPtr)val.RuntimeDA).ToAssetPathName();
					if (dtModelContainer != null)
					{
						dtModelContainer[id] = text;
					}
					AsyncLoadKscAsset(new LoadAssetParams<TD>
					{
						Context = context,
						Id = id,
						Path = text,
						NativeContainer = nativeContainer,
						KscWorldHandle = KscWorldHandle
					});
				}
			}
		}), (EResourceLoadPriority)100, "js_undefined");
	}

	public static Dictionary<int, int[]> GetFollowerSkillIdsByProxies(int[] proxyIds)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		if (proxyIds.Length != 0)
		{
			foreach (int num in proxyIds)
			{
				Nullable config = ConfigTrapDefenseAuxiliaryById.GetConfig(num, true);
				object obj;
				if (!config.HasValue)
				{
					obj = null;
				}
				else
				{
					TrapDefenseAuxiliary valueOrDefault = config.GetValueOrDefault();
					obj = valueOrDefault.InitSkills();
				}
				int[] array = (int[])obj;
				if (array != null)
				{
					dictionary[num] = array;
				}
			}
		}
		return dictionary;
	}

	public static int[] GetFollowerSkillIdsByProxy(int proxyId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int[] result = new int[0];
		Nullable config = ConfigTrapDefenseAuxiliaryById.GetConfig(proxyId, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			TrapDefenseAuxiliary valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.InitSkills();
		}
		int[] array = (int[])obj;
		if (array != null)
		{
			result = array;
		}
		return result;
	}

	public static int? GetFollowerCdSkillByProxy(int proxyId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTrapDefenseAuxiliaryById.GetConfig(proxyId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TrapDefenseAuxiliary valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.CDSkill;
	}

	public static int[]? GetFollowerCueIds(int proxyId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTrapDefenseAuxiliaryById.GetConfig(proxyId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TrapDefenseAuxiliary valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.CueIds();
	}

	public static int[]? GetFollowerCdCueIds(int proxyId, TDPlayerDefine.EFollowerState state)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTrapDefenseAuxiliaryById.GetConfig(proxyId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TrapDefenseAuxiliary value;
		switch (state)
		{
		case TDPlayerDefine.EFollowerState.InCD:
			value = config.Value;
			return value.CDCueId();
		case TDPlayerDefine.EFollowerState.CDReady:
			value = config.Value;
			return value.ReadyCueId();
		default:
			return null;
		}
	}

	public static int? GetFollowerPropertyIdByProxy(int proxyId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTrapDefenseAuxiliaryById.GetConfig(proxyId, true);
		if (!config.HasValue)
		{
			return null;
		}
		TrapDefenseAuxiliary valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.InitProperty;
	}

	public static Dictionary<EKSC_AttrType, float>? GetFollowerAttrsByProxy(int proxyId)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<EKSC_AttrType, float> result = new Dictionary<EKSC_AttrType, float>();
		int? followerPropertyIdByProxy = GetFollowerPropertyIdByProxy(proxyId);
		if (!followerPropertyIdByProxy.HasValue)
		{
			KscLog.Warn(KscLog.EModule.Attr, (ELogAuthor)85, (UObject?)(object)GlobalData.GameInstance, "塔防获取辅助机属性配置异常", ("辅助机proxy id", (object)proxyId));
			return result;
		}
		KscSubControllerBase curSubController = KuroSimpleCombatController.Instance.CurSubController;
		if (curSubController != null)
		{
			return curSubController.GetAttrsDefault(followerPropertyIdByProxy.Value);
		}
		Nullable config = ConfigKSCBasePropertyById.GetConfig(followerPropertyIdByProxy.Value, true);
		if (!config.HasValue)
		{
			KscLog.Error(KscLog.EModule.Attr, (ELogAuthor)17, (UObject?)(object)GlobalData.GameInstance, "KSC获取属性配置异常", ("propertyId", (object)followerPropertyIdByProxy));
			return null;
		}
		return GetAttrsDataByPropertyConfig(config.Value);
	}

	public static Dictionary<string, object> GetAttrsDataMapByType<T>(T config)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		FieldInfo[] fields = config.GetType().GetFields(BindingFlags.Public);
		foreach (FieldInfo fieldInfo in fields)
		{
			dictionary[fieldInfo.Name] = fieldInfo.GetValue(config);
		}
		return dictionary;
	}

	public static Dictionary<EKSC_AttrType, float> GetAttrsDataByPropertyConfig(KSCBaseProperty config)
	{
		return new Dictionary<EKSC_AttrType, float>
		{
			{
				(EKSC_AttrType)1,
				config.Lv
			},
			{
				(EKSC_AttrType)2,
				config.LifeMax
			},
			{
				(EKSC_AttrType)13,
				config.LifeMax
			},
			{
				(EKSC_AttrType)3,
				config.Life
			},
			{
				(EKSC_AttrType)4,
				config.Sheild
			},
			{
				(EKSC_AttrType)7,
				config.Atk
			},
			{
				(EKSC_AttrType)8,
				config.Crit
			},
			{
				(EKSC_AttrType)9,
				config.CritDamage
			},
			{
				(EKSC_AttrType)10,
				config.Def
			},
			{
				(EKSC_AttrType)190,
				config.MoveSpeed
			},
			{
				(EKSC_AttrType)117,
				config.SkillCoolDown
			},
			{
				(EKSC_AttrType)119,
				config.SkillCoolDownChangeMin
			},
			{
				(EKSC_AttrType)21,
				config.DamageChangePhys
			},
			{
				(EKSC_AttrType)22,
				config.DamageChangeElement1
			},
			{
				(EKSC_AttrType)23,
				config.DamageChangeElement2
			},
			{
				(EKSC_AttrType)24,
				config.DamageChangeElement3
			},
			{
				(EKSC_AttrType)25,
				config.DamageChangeElement4
			},
			{
				(EKSC_AttrType)26,
				config.DamageChangeElement5
			},
			{
				(EKSC_AttrType)27,
				config.DamageChangeElement6
			},
			{
				(EKSC_AttrType)28,
				config.DamageResistancePhys
			},
			{
				(EKSC_AttrType)29,
				config.DamageResistanceElement1
			},
			{
				(EKSC_AttrType)30,
				config.DamageResistanceElement2
			},
			{
				(EKSC_AttrType)31,
				config.DamageResistanceElement3
			},
			{
				(EKSC_AttrType)32,
				config.DamageResistanceElement4
			},
			{
				(EKSC_AttrType)33,
				config.DamageResistanceElement5
			},
			{
				(EKSC_AttrType)34,
				config.DamageResistanceElement6
			},
			{
				(EKSC_AttrType)35,
				config.HealChange
			},
			{
				(EKSC_AttrType)36,
				config.HealedChange
			},
			{
				(EKSC_AttrType)37,
				config.DamageReducePhys
			},
			{
				(EKSC_AttrType)38,
				config.DamageReduceElement1
			},
			{
				(EKSC_AttrType)39,
				config.DamageReduceElement2
			},
			{
				(EKSC_AttrType)40,
				config.DamageReduceElement3
			},
			{
				(EKSC_AttrType)41,
				config.DamageReduceElement4
			},
			{
				(EKSC_AttrType)42,
				config.DamageReduceElement5
			},
			{
				(EKSC_AttrType)43,
				config.DamageReduceElement6
			},
			{
				(EKSC_AttrType)99,
				config.IgnoreDefRate
			},
			{
				(EKSC_AttrType)100,
				config.IgnoreDamageResistancePhys
			},
			{
				(EKSC_AttrType)101,
				config.IgnoreDamageResistanceElement1
			},
			{
				(EKSC_AttrType)102,
				config.IgnoreDamageResistanceElement2
			},
			{
				(EKSC_AttrType)103,
				config.IgnoreDamageResistanceElement3
			},
			{
				(EKSC_AttrType)104,
				config.IgnoreDamageResistanceElement4
			},
			{
				(EKSC_AttrType)105,
				config.IgnoreDamageResistanceElement5
			},
			{
				(EKSC_AttrType)106,
				config.IgnoreDamageResistanceElement6
			},
			{
				(EKSC_AttrType)44,
				config.DamageAmplify1
			},
			{
				(EKSC_AttrType)45,
				config.DamageAmplify2
			}
		};
	}

	public static Dictionary<int, int> ToBuffParam(int[] bornBuff, HashSet<int>? bornBuffSet = null)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int key in bornBuff)
		{
			dictionary[key] = 1;
		}
		if (bornBuffSet != null)
		{
			foreach (int item in bornBuffSet)
			{
				dictionary[item] = 1;
			}
		}
		return dictionary;
	}
}
