using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiModelMorphComponent : UiModelComponentBase
{
	protected EUiModelMorphType MorphType;

	protected bool IsEnableMorphInternal;

	protected Dictionary<EUiModelMorphType, IUiMorphData>? MorphDataMap;

	protected Dictionary<EUiModelMorphType, IUiMorphId>? MorphIdMap;

	protected UiModelDataComponent? UiModelDataComponent;

	protected UiModelActorComponent? UiModelActorComponent;

	protected override void OnStart()
	{
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
		UiModelActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
	}

	protected override void OnEnd()
	{
		MorphType = EUiModelMorphType.默认形态;
		MorphDataMap = null;
		MorphIdMap = null;
		UiModelDataComponent = null;
		UiModelActorComponent = null;
		IsEnableMorphInternal = false;
	}

	public EUiModelMorphType GetMorphType()
	{
		return MorphType;
	}

	public bool SetMorphType(EUiModelMorphType morphType)
	{
		if (!IsEnableMorphInternal)
		{
			Log.Instance.Info((ELogModule)37, (ELogAuthor)79, "该角色不支持多形态", new ReadOnlySpan<(string, object)>(("roleId", (object)UiModelDataComponent.ModelConfigId)));
			return false;
		}
		if (MorphType == morphType)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("morphType", morphType);
			buffer[1] = ("this.MorphType", MorphType);
			instance.Info((ELogModule)37, (ELogAuthor)79, "当前形态与目标形态相同", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		MorphType = morphType;
		if (MorphDataMap == null)
		{
			return false;
		}
		if (!MorphDataMap.TryGetValue(morphType, out IUiMorphData value))
		{
			Log.Instance.Info((ELogModule)37, (ELogAuthor)79, "[UiModelMorphComponent]初始化获取morphData有误", new ReadOnlySpan<(string, object)>(("MorphType", (object)morphType)));
			return false;
		}
		UiModelActorComponent?.ChangeMesh(value.MainSkeletalMesh, value.AnimClass, value.ChildSkeletalMesh, value.DecorationParamList);
		EventSystem.Instance.EmitWithTarget(Owner, EEventName.OnUiModelSetMorphTypeComplete);
		return true;
	}

	public IUiMorphData? GetCurrentMorphData()
	{
		if (MorphDataMap == null)
		{
			return null;
		}
		if (MorphDataMap.TryGetValue(MorphType, out IUiMorphData value))
		{
			return value;
		}
		return null;
	}

	protected virtual void PreloadMorphId()
	{
		MorphIdMap = null;
		IsEnableMorphInternal = false;
	}

	public void PreloadMorphData()
	{
		PreloadMorphId();
		if (MorphIdMap == null)
		{
			return;
		}
		if (MorphDataMap != null)
		{
			MorphDataMap.Clear();
			MorphDataMap = null;
		}
		Dictionary<EUiModelMorphType, IUiMorphData> dictionary = new Dictionary<EUiModelMorphType, IUiMorphData>();
		foreach (KeyValuePair<EUiModelMorphType, IUiMorphId> item in MorphIdMap)
		{
			EUiModelMorphType key = item.Key;
			IUiMorphId value = item.Value;
			if (string.IsNullOrEmpty(value.MainMeshPath) || string.IsNullOrEmpty(value.AnimPath))
			{
				continue;
			}
			string mainMeshPath = value.MainMeshPath;
			string animPath = value.AnimPath;
			List<string> childMeshPathList = value.ChildMeshPathList;
			TArray<SModelDecorationConfig> decorationMeshConfigArray = value.DecorationMeshConfigArray;
			USkeletalMesh loadedAsset = ResourceSystem.Instance.GetLoadedAsset<USkeletalMesh>(mainMeshPath);
			if (loadedAsset == null)
			{
				Log.Instance.Error((ELogModule)37, (ELogAuthor)79, "[UiRoleMorphComponent]获取mainMesh失败", new ReadOnlySpan<(string, object)>(("MainMeshPath", (object)mainMeshPath)));
			}
			UClass loadedAsset2 = ResourceSystem.Instance.GetLoadedAsset<UClass>(animPath);
			if (loadedAsset2 == null)
			{
				Log.Instance.Error((ELogModule)37, (ELogAuthor)79, "[UiRoleMorphComponent]获取animClass失败", new ReadOnlySpan<(string, object)>(("AnimClassPath", (object)animPath)));
			}
			List<UiModelChildMeshParam> list = null;
			if (childMeshPathList != null)
			{
				list = new List<UiModelChildMeshParam>();
				foreach (string item2 in childMeshPathList)
				{
					USkeletalMesh loadedAsset3 = ResourceSystem.Instance.GetLoadedAsset<USkeletalMesh>(item2);
					if (loadedAsset3 == null)
					{
						Log.Instance.Error((ELogModule)37, (ELogAuthor)79, "[UiRoleMorphComponent]获取childMesh失败", new ReadOnlySpan<(string, object)>(("ChildMeshPath", (object)item2)));
						continue;
					}
					list.Add(new UiModelChildMeshParam
					{
						SlotKey = $"MorphChildMesh{list.Count}",
						SkeletalMesh = loadedAsset3
					});
				}
			}
			UiMorphData value2 = new UiMorphData
			{
				MainSkeletalMesh = loadedAsset,
				AnimClass = loadedAsset2,
				ChildSkeletalMesh = list,
				DecorationParamList = GetModelMeshDecorationList(decorationMeshConfigArray),
				RoleBody = value.RoleBody
			};
			dictionary[key] = value2;
		}
		MorphDataMap = dictionary;
		MorphType = EUiModelMorphType.默认形态;
	}

	public virtual List<string>? GetAllMorphPathList()
	{
		return null;
	}

	public virtual List<IUiMorphId>? GetSpecialMorphIdList()
	{
		return null;
	}

	public void ClearData()
	{
		if (MorphDataMap != null)
		{
			MorphDataMap.Clear();
		}
		if (MorphIdMap != null)
		{
			MorphIdMap.Clear();
		}
		MorphDataMap = null;
		MorphIdMap = null;
	}

	public List<UiModelDecorationParam> GetModelMeshDecorationList(TArray<SModelDecorationConfig> configArray)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		int num = configArray.Num();
		List<UiModelDecorationParam> list = new List<UiModelDecorationParam>();
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				SModelDecorationConfig sModelDecorationConfig = configArray.Get(i);
				string text = ((FSoftObjectPtr)sModelDecorationConfig.SkeletalMesh).ToAssetPathName();
				USkeletalMesh loadedAsset = ResourceSystem.Instance.GetLoadedAsset<USkeletalMesh>(text);
				if (loadedAsset == null)
				{
					Log.Instance.Error((ELogModule)37, (ELogAuthor)59, "[UiRoleMorphComponent]获取decorationMesh失败", new ReadOnlySpan<(string, object)>(("DecorationMeshPath", (object)text)));
					continue;
				}
				UiModelDecorationParam item = new UiModelDecorationParam
				{
					SocketName = sModelDecorationConfig.SocketName,
					Transform = sModelDecorationConfig.Transform,
					SkeletalMesh = loadedAsset
				};
				list.Add(item);
			}
		}
		return list;
	}
}
