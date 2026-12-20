using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class UiModelRenderingMaterialComponent : UiModelComponentBase
{
	public UiModelActorComponent? ActorComponent;

	public UiModelDataComponent? UiModelDataComponent;

	private readonly Dictionary<int, IMaterialHandle> MaterialMap = new Dictionary<int, IMaterialHandle>();

	private int StartIndex;

	private readonly HashSet<int> MaterialToAdd = new HashSet<int>();

	private int MaterialId => ++StartIndex;

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		UiModelDataComponent = Owner.CheckGetComponent<UiModelDataComponent>();
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.OnUiModelLoadComplete, OnModelLoadComplete);
		foreach (IMaterialHandle value in MaterialMap.Values)
		{
			int handleId = value.HandleId;
			if (handleId != 0 && handleId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(handleId);
			}
		}
		MaterialMap.Clear();
		ActorComponent.CharRenderingComponent?.ResetAllRenderingState();
	}

	public int SetRenderingMaterial(string effectId)
	{
		int materialId = MaterialId;
		MaterialHandle value = new MaterialHandle
		{
			EffectId = effectId,
			HandleId = -1,
			RenderingId = -1
		};
		MaterialMap[materialId] = value;
		MaterialToAdd.Add(materialId);
		Execute();
		return materialId;
	}

	public int AddRenderingMaterialByPath(string path)
	{
		int materialId = MaterialId;
		MaterialHandle value = new MaterialHandle
		{
			EffectPath = path,
			HandleId = -1,
			RenderingId = -1
		};
		MaterialMap[materialId] = value;
		MaterialToAdd.Add(materialId);
		Execute();
		return materialId;
	}

	public int AddRenderingMaterialByData(PD_CharacterControllerData_C data)
	{
		int materialId = MaterialId;
		MaterialHandle value = new MaterialHandle
		{
			MaterialAssetData = (UObject?)(object)data,
			HandleId = -1,
			RenderingId = -1
		};
		MaterialMap[materialId] = value;
		MaterialToAdd.Add(materialId);
		Execute();
		return materialId;
	}

	public int AddRenderingMaterialWithAnimObject(PD_CharacterControllerData_C data, USkeletalMeshComponent meshComp)
	{
		int materialId = MaterialId;
		MaterialHandle value = new MaterialHandle
		{
			MaterialAssetData = (UObject?)(object)data,
			HandleId = -1,
			RenderingId = -1,
			WithAnimObject = true,
			AnimMeshComp = meshComp
		};
		MaterialMap[materialId] = value;
		MaterialToAdd.Add(materialId);
		Execute();
		return materialId;
	}

	public int AddRenderingMaterialGroup(PD_CharacterControllerDataGroup_C data)
	{
		int materialId = MaterialId;
		MaterialHandle value = new MaterialHandle
		{
			MaterialAssetData = (UObject?)(object)data,
			HandleId = -1,
			RenderingId = -1,
			IsGroup = true
		};
		MaterialMap[materialId] = value;
		MaterialToAdd.Add(materialId);
		Execute();
		return materialId;
	}

	private void Execute()
	{
		UiModelDataComponent? uiModelDataComponent = UiModelDataComponent;
		if (uiModelDataComponent == null || uiModelDataComponent.GetModelLoadState() != EUiModelLoadState.LoadComplete)
		{
			return;
		}
		foreach (int item in MaterialToAdd)
		{
			AddRenderingMaterialById(item);
		}
		MaterialToAdd.Clear();
	}

	private void AddRenderingMaterialById(int materialId)
	{
		IMaterialHandle materialHandle = MaterialMap[materialId];
		CharRenderingComponent charRenderingComp = ActorComponent.CharRenderingComponent;
		if (!string.IsNullOrEmpty(materialHandle.EffectId) || !string.IsNullOrEmpty(materialHandle.EffectPath))
		{
			string text = ((!string.IsNullOrEmpty(materialHandle.EffectId)) ? EffectUtil.GetEffectPath(materialHandle.EffectId) : materialHandle.EffectPath);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			materialHandle.HandleId = ResourceSystem.Instance.LoadAsync<UObject>(text, (Action<UObject, string>)CallBack, 100, "Ui.UiSceneModel");
		}
		if (materialHandle.MaterialAssetData != null)
		{
			if (materialHandle.WithAnimObject == true)
			{
				materialHandle.RenderingId = (int)charRenderingComp.AddMaterialControllerDataWithAnimObject(materialHandle.MaterialAssetData, materialHandle.AnimMeshComp);
				Owner.OnRenderingMaterialAdd(materialId, materialHandle.MaterialAssetData, isGroup: false, withAnimObject: true);
			}
			else if (materialHandle.IsGroup == true)
			{
				materialHandle.RenderingId = charRenderingComp.AddMaterialControllerDataGroup(materialHandle.MaterialAssetData);
				Owner.OnRenderingMaterialAdd(materialId, materialHandle.MaterialAssetData, isGroup: true, withAnimObject: false);
			}
			else
			{
				materialHandle.RenderingId = charRenderingComp.AddMaterialControllerData(materialHandle.MaterialAssetData);
				Owner.OnRenderingMaterialAdd(materialId, materialHandle.MaterialAssetData, isGroup: false, withAnimObject: false);
			}
		}
		void CallBack(UObject? materialData, string _)
		{
			if (materialData != null)
			{
				bool flag = materialData is PD_CharacterControllerDataGroup_C;
				materialHandle.IsGroup = flag;
				materialHandle.RenderingId = (flag ? charRenderingComp.AddMaterialControllerDataGroup(materialData) : charRenderingComp.AddMaterialControllerData(materialData));
				Owner.OnRenderingMaterialAdd(materialId, materialData, flag, withAnimObject: false);
			}
		}
	}

	public void RemoveRenderingMaterial(int materialId)
	{
		if (!MaterialMap.TryGetValue(materialId, out IMaterialHandle value))
		{
			return;
		}
		bool? isGroup = value.IsGroup;
		int handleId = value.HandleId;
		if (handleId != 0 && handleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(handleId);
		}
		int renderingId = value.RenderingId;
		if (renderingId != 0 && renderingId != -1)
		{
			if (isGroup == true)
			{
				ActorComponent.CharRenderingComponent.RemoveMaterialControllerDataGroup(renderingId);
			}
			else
			{
				ActorComponent.CharRenderingComponent.RemoveMaterialControllerData(renderingId);
			}
			Owner.OnRenderingMaterialRemove(materialId, isGroup == true, withAnimObject: false);
		}
		else
		{
			MaterialToAdd.Remove(materialId);
		}
		MaterialMap.Remove(materialId);
	}

	public void RemoveRenderingMaterialWithEnding(int materialId)
	{
		if (!MaterialMap.TryGetValue(materialId, out IMaterialHandle value))
		{
			return;
		}
		bool? isGroup = value.IsGroup;
		int handleId = value.HandleId;
		if (handleId != 0 && handleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(handleId);
		}
		int renderingId = value.RenderingId;
		CharRenderingComponent charRenderingComponent = ActorComponent.CharRenderingComponent;
		if (renderingId != 0 && renderingId != -1)
		{
			if (isGroup == true)
			{
				charRenderingComponent.RemoveMaterialControllerDataGroupWithEnding(renderingId);
			}
			else
			{
				charRenderingComponent.RemoveMaterialControllerDataWithEnding(renderingId);
			}
			Owner.OnRenderingMaterialRemove(materialId, isGroup == true, withAnimObject: true);
		}
		MaterialMap.Remove(materialId);
	}

	public void OnModelLoadComplete()
	{
		Execute();
	}
}
