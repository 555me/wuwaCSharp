using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

public class SkillAssetManager : IStaticVariableResetter
{
	public readonly FightAssetManager FightAssetManager;

	private Dictionary<int, List<OneOf<PreloadSkillSaveData, EntitySkillPreload>>>? EntitySkillPreloadMap;

	public Dictionary<int, AssetElement> SkillAssetMap = new Dictionary<int, AssetElement>();

	private UHoldPreloadObject? HoldAssetObject;

	private static Stat? _addSkillStat1;

	private static Stat AddSkillStat1 => _addSkillStat1;

	static SkillAssetManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public SkillAssetManager(FightAssetManager fightAssetManager)
	{
		FightAssetManager = fightAssetManager;
	}

	private Dictionary<int, List<OneOf<PreloadSkillSaveData, EntitySkillPreload>>> EnsureEntitySkillPreloadMap()
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		if (EntitySkillPreloadMap == null)
		{
			EntitySkillPreloadMap = new Dictionary<int, List<OneOf<PreloadSkillSaveData, EntitySkillPreload>>>();
			string text = null;
			if (FightAssetManager.EntityAssetElement.IsT1)
			{
				text = FightAssetManager.EntityAssetElement.AsT1.BlueprintClassPath;
			}
			else if (FightAssetManager.EntityAssetElement.IsT2)
			{
				text = FightAssetManager.EntityAssetElement.AsT2.BlueprintClassPath;
			}
			if (!string.IsNullOrEmpty(text))
			{
				Nullable skillPreloadData = PreloadModelNew.Instance.GetSkillPreloadData(text);
				if (skillPreloadData.HasValue && skillPreloadData.GetValueOrDefault().IsT1)
				{
					foreach (PreloadSkillSaveData item in skillPreloadData.Value.AsT1)
					{
						AddEntitySkillPreloadToMap(item.SkillId, OneOf<PreloadSkillSaveData, EntitySkillPreload>.op_Implicit(item));
					}
				}
				else if (skillPreloadData.HasValue && skillPreloadData.GetValueOrDefault().IsT2)
				{
					foreach (EntitySkillPreload item2 in skillPreloadData.Value.AsT2)
					{
						EntitySkillPreload current2 = item2;
						AddEntitySkillPreloadToMap(current2.SkillId, OneOf<PreloadSkillSaveData, EntitySkillPreload>.op_Implicit(current2));
					}
				}
			}
			OneOf<EntityAssetElement, PbEntityAssetElement> entityAssetElement = FightAssetManager.EntityAssetElement;
			if (entityAssetElement.IsT1)
			{
				EntityAssetElement asT = entityAssetElement.AsT1;
				if (asT.HasMorphAssets && asT.MorphAssetsPaths != null)
				{
					foreach (string morphAssetsPath in asT.MorphAssetsPaths)
					{
						Nullable skillPreloadData2 = PreloadModelNew.Instance.GetSkillPreloadData(morphAssetsPath);
						if (skillPreloadData2.HasValue && skillPreloadData2.GetValueOrDefault().IsT1)
						{
							foreach (PreloadSkillSaveData item3 in skillPreloadData2.Value.AsT1)
							{
								AddEntitySkillPreloadToMap(item3.SkillId, OneOf<PreloadSkillSaveData, EntitySkillPreload>.op_Implicit(item3));
							}
						}
						else
						{
							if (!skillPreloadData2.HasValue || !skillPreloadData2.GetValueOrDefault().IsT2)
							{
								continue;
							}
							foreach (EntitySkillPreload item4 in skillPreloadData2.Value.AsT2)
							{
								EntitySkillPreload current5 = item4;
								AddEntitySkillPreloadToMap(current5.SkillId, OneOf<PreloadSkillSaveData, EntitySkillPreload>.op_Implicit(current5));
							}
						}
					}
				}
			}
		}
		return EntitySkillPreloadMap;
	}

	private void AddEntitySkillPreloadToMap(int skillId, OneOf<PreloadSkillSaveData, EntitySkillPreload> value)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!EntitySkillPreloadMap.TryGetValue(skillId, out List<OneOf<PreloadSkillSaveData, EntitySkillPreload>> value2))
		{
			value2 = new List<OneOf<PreloadSkillSaveData, EntitySkillPreload>>();
			EntitySkillPreloadMap[skillId] = value2;
		}
		value2.Add(value);
	}

	public IReadOnlyList<OneOf<PreloadSkillSaveData, EntitySkillPreload>>? GetEntitySkillPreloadBucket(int skillId)
	{
		return EnsureEntitySkillPreloadMap().GetValueOrDefault(skillId);
	}

	public bool AddSkill(int skillId, AssetElement? assetElement)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		if (HoldAssetObject == null)
		{
			HoldAssetObject = new UHoldPreloadObject((UnrealUObject)(object)GlobalData.GameInstance, (string)null, (EObjectFlags)0);
		}
		SkillAssetMap.ContainsKey(skillId);
		if (assetElement == null)
		{
			Log.Instance.Error((ELogModule)81, (ELogAuthor)3, "[预加载] assetElement无效，添加技能失败", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			return false;
		}
		SkillAssetMap[skillId] = assetElement;
		assetElement.AddObjectCallback = (UObject @object, string path) =>
		{
			ELoadResultType eLoadResultType = ELoadResultType.None;
			if (FightAssetManager.EntityAssetElement.IsT1)
			{
				eLoadResultType = FightAssetManager.EntityAssetElement.AsT1.LoadState;
			}
			else if (FightAssetManager.EntityAssetElement.IsT2)
			{
				eLoadResultType = FightAssetManager.EntityAssetElement.AsT2.LoadState;
			}
			if (eLoadResultType != ELoadResultType.Destroy)
			{
				HoldAssetObject.AddEntityAsset(skillId, @object);
			}
		};
		return true;
	}

	public bool RemoveSkill(int skillId)
	{
		if (!SkillAssetMap.Remove(skillId, out AssetElement value))
		{
			return false;
		}
		value.SetPromiseResult(ELoadResultType.Destroy);
		UHoldPreloadObject? holdAssetObject = HoldAssetObject;
		if (holdAssetObject != null)
		{
			holdAssetObject.RemoveEntityAssets(skillId);
		}
		return true;
	}

	public AssetElement? GetSkill(int skillId)
	{
		return SkillAssetMap.GetValueOrDefault(skillId);
	}

	public void ResetForLoadTypeChange()
	{
		EntitySkillPreloadMap?.Clear();
		foreach (int item in new List<int>(SkillAssetMap.Keys))
		{
			RemoveSkill(item);
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, AssetElement> item in SkillAssetMap)
		{
			item.Value.SetPromiseResult(ELoadResultType.Destroy);
		}
		SkillAssetMap.Clear();
		UHoldPreloadObject? holdAssetObject = HoldAssetObject;
		if (holdAssetObject != null)
		{
			holdAssetObject.Clear();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		_addSkillStat1 = Stat.Create("Preload.AddSkill.NewObject", "", "");
	}

	public static void ResetStaticDefaultValue()
	{
		_addSkillStat1 = null;
	}
}
