using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Effect;
using UnrealEngine;

public class AssetElement
{
	private readonly EntityAssetElement? EntityAssetElement;

	protected readonly Dictionary<string, int> AssetForIndexMap = new Dictionary<string, int>();

	public bool HasError;

	public readonly HashSet<string> AssetPathSet = new HashSet<string>();

	public readonly List<string> NeedLoadAssets = new List<string>();

	public readonly List<EAssetType> NeedLoadAssetTypes = new List<EAssetType>();

	public readonly HashSet<string> LoadingSet = new HashSet<string>();

	public readonly HashSet<string> LoadedSet = new HashSet<string>();

	public Action<UObject, string>? AddObjectCallback;

	public readonly EResourceLoadPriority LoadPriority = (EResourceLoadPriority)100;

	public Dictionary<string, string> ReplaceEffectMap = new Dictionary<string, string>();

	public Dictionary<string, string> ReplaceMontageMap = new Dictionary<string, string>();

	private HashSet<object>? PromiseSet;

	private Action<bool>? Callback;

	public Dictionary<string, string> SetupReplaceEffect(string replaceTablePath)
	{
		List<SReplaceEffect> dataTableAllRowFromTable = DataTableUtil.GetDataTableAllRowFromTable<SReplaceEffect>(ResourceSystem.Instance.Load<UDataTable>(replaceTablePath, "js_undefined"));
		if (dataTableAllRowFromTable.Count > 0)
		{
			foreach (SReplaceEffect item in dataTableAllRowFromTable)
			{
				string text = ((FSoftObjectPtr)item.NewEffect).ToAssetPathName();
				if (!string.IsNullOrEmpty(text) && !(text == "None"))
				{
					string text2 = ((FSoftObjectPtr)item.OldEffect).ToAssetPathName();
					if (text.Contains("GA_"))
					{
						text += "_C";
						text2 += "_C";
					}
					ReplaceEffectMap[text2] = text;
				}
			}
		}
		return ReplaceEffectMap;
	}

	public Dictionary<string, string> SetupReplaceMontage(string replaceTablePath)
	{
		List<SReplaceMontage> dataTableAllRowFromTable = DataTableUtil.GetDataTableAllRowFromTable<SReplaceMontage>(ResourceSystem.Instance.Load<UDataTable>(replaceTablePath, "js_undefined"));
		if (dataTableAllRowFromTable.Count > 0)
		{
			foreach (SReplaceMontage item in dataTableAllRowFromTable)
			{
				string text = ((FSoftObjectPtr)item.NewMontage).ToAssetPathName();
				if (!string.IsNullOrEmpty(text) && !(text == "None"))
				{
					ReplaceMontageMap[((FSoftObjectPtr)item.OldMontage).ToAssetPathName()] = ((FSoftObjectPtr)item.NewMontage).ToAssetPathName();
				}
			}
		}
		return ReplaceMontageMap;
	}

	public AssetElement(EntityAssetElement? entityAssetElement)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		EntityAssetElement = entityAssetElement;
		if (entityAssetElement?.MainAsset?.ReplaceEffectMap != null)
		{
			ReplaceEffectMap = entityAssetElement.MainAsset.ReplaceEffectMap;
		}
		if (entityAssetElement?.MainAsset?.ReplaceMontageMap != null)
		{
			ReplaceMontageMap = entityAssetElement.MainAsset.ReplaceMontageMap;
		}
	}

	public EntityAssetElement? GetEntityAssetElement()
	{
		return EntityAssetElement;
	}

	public void AddPromise(object? promise)
	{
		if (promise != null)
		{
			if (PromiseSet == null)
			{
				PromiseSet = new HashSet<object>();
			}
			PromiseSet.Add(promise);
		}
	}

	public void SetPromiseResult(object result)
	{
		if (PromiseSet == null)
		{
			return;
		}
		HashSet<object> promiseSet = PromiseSet;
		PromiseSet = null;
		if (result is bool flag)
		{
			{
				foreach (object item in promiseSet)
				{
					if (item is GameModePromise gameModePromise)
					{
						gameModePromise.SetResult(flag);
					}
					else if (item is CustomPromise<ELoadResultType> val)
					{
						val.SetResult(flag ? ELoadResultType.Done : ELoadResultType.Destroy);
					}
				}
				return;
			}
		}
		if (!(result is ELoadResultType eLoadResultType))
		{
			return;
		}
		foreach (object item2 in promiseSet)
		{
			if (item2 is GameModePromise gameModePromise2)
			{
				gameModePromise2.SetResult(eLoadResultType == ELoadResultType.Done);
			}
			else if (item2 is CustomPromise<ELoadResultType> val2)
			{
				val2.SetResult(eLoadResultType);
			}
		}
	}

	public void SetCallback(Action<bool>? value)
	{
		Callback = value;
	}

	public void ExecuteCallback()
	{
		Action<bool>? callback = Callback;
		Callback = null;
		callback?.Invoke(!HasError);
	}

	protected bool CheckPath(string asset)
	{
		if (string.IsNullOrEmpty(asset))
		{
			Log.Instance.Error((ELogModule)83, (ELogAuthor)3, "搜集资源失败，asset=undefined或asset.length=0。", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	protected bool AddPath(string asset)
	{
		if (AssetPathSet.Contains(asset))
		{
			return false;
		}
		AssetPathSet.Add(asset);
		return true;
	}

	public virtual bool AddObject(string path, UObject @object)
	{
		if (LoadedSet.Contains(path))
		{
			return false;
		}
		LoadedSet.Add(path);
		AddObjectCallback?.Invoke(@object, path);
		return true;
	}

	public bool AddActorClass(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		if (!AddPath(asset))
		{
			return false;
		}
		NeedLoadAssets.Add(asset);
		NeedLoadAssetTypes.Add(EAssetType.ActorClass);
		return true;
	}

	public bool AddAnimation(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		string valueOrDefault = ReplaceMontageMap.GetValueOrDefault(asset, asset);
		if (!AddPath(valueOrDefault))
		{
			return false;
		}
		NeedLoadAssets.Add(valueOrDefault);
		NeedLoadAssetTypes.Add(EAssetType.Animation);
		return true;
	}

	public bool AddEffect(string asset)
	{
		if (GlobalData.IsPlayInEditor && (GameModeModel.Instance.MapId < 3000 || GameModeModel.Instance.MapId > 4000 || GameModeModel.Instance.MapId == 1))
		{
			return true;
		}
		if (!CheckPath(asset))
		{
			return false;
		}
		string valueOrDefault = ReplaceEffectMap.GetValueOrDefault(asset, asset);
		if (!AddPath(valueOrDefault))
		{
			return false;
		}
		if (EffectSystem.Instance.IsEffectSpawnBlocked((((ObjectBase)(EntityAssetElement?.Entity?)).Id).GetValueOrDefault(), valueOrDefault))
		{
			return false;
		}
		NeedLoadAssets.Add(valueOrDefault);
		NeedLoadAssetTypes.Add(EAssetType.Effect);
		return true;
	}

	public bool AddAudio(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		if (!AddPath(asset))
		{
			return false;
		}
		NeedLoadAssets.Add(asset);
		NeedLoadAssetTypes.Add(EAssetType.Audio);
		return true;
	}

	public bool AddMesh(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		if (!AddPath(asset))
		{
			return false;
		}
		NeedLoadAssets.Add(asset);
		NeedLoadAssetTypes.Add(EAssetType.Mesh);
		return true;
	}

	public bool AddMaterial(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		if (!AddPath(asset))
		{
			return false;
		}
		NeedLoadAssets.Add(asset);
		NeedLoadAssetTypes.Add(EAssetType.Material);
		return true;
	}

	public bool AddOther(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		string valueOrDefault = ReplaceEffectMap.GetValueOrDefault(asset, asset);
		if (!AddPath(valueOrDefault))
		{
			return false;
		}
		NeedLoadAssets.Add(valueOrDefault);
		NeedLoadAssetTypes.Add(EAssetType.Other);
		return true;
	}

	public bool AddAnimationBlueprint(string asset)
	{
		if (!CheckPath(asset))
		{
			return false;
		}
		if (!AddPath(asset))
		{
			return false;
		}
		NeedLoadAssets.Add(asset);
		NeedLoadAssetTypes.Add(EAssetType.AnimationBlueprint);
		return true;
	}

	public bool AddAsset(EAssetType type, string asset)
	{
		return type switch
		{
			EAssetType.ActorClass => AddActorClass(asset), 
			EAssetType.Animation => AddAnimation(asset), 
			EAssetType.Effect => AddEffect(asset), 
			EAssetType.Audio => AddAudio(asset), 
			EAssetType.Mesh => AddMesh(asset), 
			EAssetType.Material => AddMaterial(asset), 
			EAssetType.AnimationBlueprint => AddAnimationBlueprint(asset), 
			EAssetType.Other => AddOther(asset), 
			_ => true, 
		};
	}

	public int NeedLoadCount()
	{
		return NeedLoadAssets.Count;
	}

	public bool AddLoading(string path)
	{
		if (LoadedSet.Contains(path))
		{
			return false;
		}
		if (LoadingSet.Contains(path))
		{
			return false;
		}
		LoadingSet.Add(path);
		return true;
	}

	public bool RemoveLoading(string path)
	{
		return LoadingSet.Remove(path);
	}

	public bool RemoveLoaded(string path)
	{
		return LoadedSet.Remove(path);
	}

	public bool Loading()
	{
		if (NeedLoadAssets.Count <= 0)
		{
			return LoadingSet.Count > 0;
		}
		return true;
	}

	public virtual void Clear()
	{
		AssetForIndexMap.Clear();
		AssetPathSet.Clear();
		LoadedSet.Clear();
		LoadingSet.Clear();
	}

	public virtual void PrintDebugInfo()
	{
	}
}
