using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using UnrealEngine;

public class ModelAssetSkillManager : IStaticVariableResetter
{
	public readonly ModelAssetElement ModelAssetElement;

	private Dictionary<int, OneOf<PreloadSkillSaveData, EntitySkillPreload>>? SkillPreloadMap;

	public Dictionary<int, AssetElement> SkillAssetMap = new Dictionary<int, AssetElement>();

	private UHoldPreloadObject? HoldAssetObject;

	private static Stat? _addSkillStat1;

	private static Stat AddSkillStat1 => _addSkillStat1;

	static ModelAssetSkillManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public ModelAssetSkillManager(ModelAssetElement modelAssetElement)
	{
		ModelAssetElement = modelAssetElement;
	}

	public Nullable GetEntitySkillPreload(int skillId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (SkillPreloadMap == null)
		{
			SkillPreloadMap = new Dictionary<int, OneOf<PreloadSkillSaveData, EntitySkillPreload>>();
			string blueprintClassPath = ModelAssetElement.BlueprintClassPath;
			if (!string.IsNullOrEmpty(blueprintClassPath))
			{
				Nullable skillPreloadData = PreloadModelNew.Instance.GetSkillPreloadData(blueprintClassPath);
				if (skillPreloadData.HasValue)
				{
					if (skillPreloadData.Value.IsT1)
					{
						foreach (PreloadSkillSaveData item in skillPreloadData.Value.AsT1)
						{
							SkillPreloadMap[item.SkillId] = OneOf<PreloadSkillSaveData, EntitySkillPreload>.op_Implicit(item);
						}
					}
					else if (skillPreloadData.Value.IsT2)
					{
						foreach (EntitySkillPreload item2 in skillPreloadData.Value.AsT2)
						{
							EntitySkillPreload current2 = item2;
							SkillPreloadMap[current2.SkillId] = OneOf<PreloadSkillSaveData, EntitySkillPreload>.op_Implicit(current2);
						}
					}
				}
			}
		}
		return DictionaryExtension.GetValueOrNull<int, OneOf<PreloadSkillSaveData, EntitySkillPreload>>((IReadOnlyDictionary<int, OneOf<PreloadSkillSaveData, EntitySkillPreload>>)SkillPreloadMap, skillId);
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
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "[预加载] assetElement无效，添加技能失败", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
			return false;
		}
		SkillAssetMap[skillId] = assetElement;
		assetElement.AddObjectCallback = (UObject @object, string path) =>
		{
			if (!ModelAssetElement.IsDestroy)
			{
				HoldAssetObject.AddEntityAsset(skillId, @object);
			}
		};
		return true;
	}

	public void Clear()
	{
		SkillPreloadMap?.Clear();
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
