using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Fight.UI;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi;

public class SpecialEnergyBarInfo
{
	public int Id;

	public int PrefabType;

	public int ExtraType;

	public int SlotNum;

	public List<float> ExtraFloatParams = new List<float>();

	public string PrefabPath = string.Empty;

	public int AttributeId;

	public int MaxAttributeId;

	public long BuffId;

	public int KeyEnableTagId;

	public Dictionary<int, int>? TagEnergyBarIdMap;

	public string? EffectColor;

	public List<string> OtherEffectColorList = new List<string>();

	public string? PointColor;

	public string[] PointColorList = Array.Empty<string>();

	public string? IconPath;

	public string? EnableIconPath;

	public string? FrontIconPath;

	public List<string> NiagaraPathList = new List<string>();

	public int KeyEnableNiagaraIndex;

	public int KeyType;

	public float DisableKeyOnPercent;

	public List<SpecialEnergyBarKeyInfo> KeyInfoList = new List<SpecialEnergyBarKeyInfo>();

	public void Init(int id, SSpecialEnergyBar config)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		PrefabType = TEnumAsByte<ESpecialEnergyBarPrefabType>.op_Implicit(config.PrefabType);
		ExtraType = config.ExtraType;
		SlotNum = config.SlotNum;
		InitExtraParams(config.ExtraFloatParams, ExtraFloatParams);
		PrefabPath = ((FSoftObjectPtr)config.PrefabPath).ToAssetPathName();
		AttributeId = config.AttributeId;
		MaxAttributeId = config.MaxAttributeId;
		BuffId = config.BuffId;
		TagEnergyBarIdMap = ParseGameplayAnySimple<int>(config.TagEnergyBarIdMap);
		if (!string.IsNullOrEmpty(config.EffectColor))
		{
			string[] array = config.EffectColor.Split('#');
			EffectColor = array[0];
			OtherEffectColorList = new List<string>(array[1..]);
		}
		else
		{
			EffectColor = null;
		}
		if (!string.IsNullOrEmpty(config.PointColor))
		{
			string[] array2 = config.PointColor.Split('#');
			PointColor = array2[0];
			PointColorList = array2;
		}
		else
		{
			PointColor = null;
		}
		IconPath = ((FSoftObjectPtr)config.TexturePath).ToAssetPathName();
		EnableIconPath = ((FSoftObjectPtr)config.EnableTexturePath).ToAssetPathName();
		FrontIconPath = ((FSoftObjectPtr)config.FrontTexturePath).ToAssetPathName();
		InitPathList(config.NiagaraList, NiagaraPathList);
		KeyEnableNiagaraIndex = config.KeyEnableNiagaraIndex;
		if (KeyEnableNiagaraIndex >= NiagaraPathList.Count)
		{
			KeyEnableNiagaraIndex = -1;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("", config.Name);
			buffer[1] = ("索引", KeyEnableNiagaraIndex);
			buffer[2] = ("数组长度", NiagaraPathList.Count);
			instance.Error((ELogModule)35, (ELogAuthor)17, "能量条配置错误, 可用时粒子特效索引超出粒子数组长度", (ReadOnlySpan<(string, object)>)buffer);
		}
		KeyType = config.KeyType;
		DisableKeyOnPercent = (float)config.DisableKeyOnPercent / 100f;
		if (config.KeyEnableTag.TagName != FName.NAME_None)
		{
			KeyEnableTagId = GameplayTagExtensions.TagId(config.KeyEnableTag);
		}
		else
		{
			KeyEnableTagId = 0;
		}
		InitKeyInfo(config.KeyInfoList);
	}

	private void InitKeyInfo(TArray<SSpecialEnergyBarKey> keyInfoList)
	{
		int num = keyInfoList.Num();
		for (int i = 0; i < num; i++)
		{
			SSpecialEnergyBarKey sSpecialEnergyBarKey = keyInfoList.Get(i);
			SpecialEnergyBarKeyInfo item = new SpecialEnergyBarKeyInfo
			{
				Action = sSpecialEnergyBarKey.Action,
				ActionType = sSpecialEnergyBarKey.ActionType
			};
			KeyInfoList.Add(item);
		}
	}

	private Dictionary<int, T> ParseGameplayAnySimple<T>(TMap<FGameplayTag, T> map)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		int num = map.Num();
		Dictionary<int, T> dictionary = new Dictionary<int, T>(num);
		if (num <= 0)
		{
			return dictionary;
		}
		Enumerator<FGameplayTag, T> enumerator = map.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				var (val3, value) = enumerator.Current;
				dictionary[GameplayTagExtensions.TagId(val3)] = value;
			}
			return dictionary;
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void InitExtraParams<T>(TArray<T> srcArray, List<T> destArray)
	{
		int num = srcArray.Num();
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				T item = srcArray.Get(i);
				destArray.Add(item);
			}
		}
	}

	private void InitPathList(TArray<TSoftObjectPtr<UNiagaraSystem>> srcArray, List<string> destArray)
	{
		int num = srcArray.Num();
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				TSoftObjectPtr<UNiagaraSystem> val = srcArray.Get(i);
				destArray.Add(((FSoftObjectPtr)val).ToAssetPathName());
			}
		}
	}
}
