using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiMechaPartComponent : UiModelComponentBase
{
	private class MechaPartEntry
	{
		public int TagHandle;

		public SkeletalObserverHandle? Handle;

		public bool LoadSettled;

		public int MeshStreamTaskId = -1;

		public int MaterialId = -1;

		public string MaterialPath = string.Empty;

		public bool DyeApplied;

		public readonly List<int> HighlightMaterialIds = new List<int>();
	}

	private readonly Dictionary<int, List<MechaPartEntry>> PartObserverMap = new Dictionary<int, List<MechaPartEntry>>();

	private readonly Dictionary<int, (int PartId, long[] BuffIds)> PartBuffMap = new Dictionary<int, (int, long[])>();

	private UiMechaDataComponent? MechaDataComponent;

	private UiModelActorComponent? MechaActorComponent;

	private UiModelTagConditionWatcher? TagConditionWatcher;

	protected override void OnInit()
	{
		MechaDataComponent = Owner.CheckGetComponent<UiMechaDataComponent>();
		MechaActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		TagConditionWatcher = new UiModelTagConditionWatcher(Owner.GetComponent<UiModelTagComponent>(), SyncAllPartVisible);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeMechaLoad);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeMechaLoad);
		RemoveAllPart();
		MechaDataComponent = null;
		MechaActorComponent = null;
		TagConditionWatcher = null;
	}

	public void LoadAllPart()
	{
		List<MechaPartLoadParam> list = new List<MechaPartLoadParam>(MechaDataComponent.GetPartMap().Values);
		for (int i = 0; i < list.Count; i++)
		{
			ReplacePart(list[i]);
		}
	}

	public bool IsPartModelReusable(int partTypeId, int partId)
	{
		UiMechaDataComponent? mechaDataComponent = MechaDataComponent;
		if (mechaDataComponent == null || !mechaDataComponent.IsPartModelSame(partTypeId, partId))
		{
			return false;
		}
		if (!PartObserverMap.TryGetValue(partTypeId, out List<MechaPartEntry> value) || value.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (!value[i].LoadSettled)
			{
				return false;
			}
		}
		return true;
	}

	public void ReplacePart(MechaPartLoadParam param, Action? loadFinishCallBack = null)
	{
		int partTypeId = param.PartTypeId;
		if (IsPartModelReusable(partTypeId, param.PartId))
		{
			MechaDataComponent.SetPart(param);
			ReapplyPartPaint(partTypeId, param);
			loadFinishCallBack?.Invoke();
			Owner.CheckGetComponent<UiMechaLoadComponent>()?.RefreshMechaReady();
			return;
		}
		MechaDataComponent.SetPart(param);
		ClearPartEntries(partTypeId);
		int partModelCount = MechaSystemUtil.GetPartModelCount(param.PartId);
		List<(SDecorationMechConfig, string)> list = new List<(SDecorationMechConfig, string)>(partModelCount);
		for (int i = 0; i < partModelCount; i++)
		{
			SDecorationMechConfig partDecorationConfig = MechaSystemUtil.GetPartDecorationConfig(param.PartId, i);
			if (!((UnrealScriptStructProxy)(object)partDecorationConfig == (UnrealScriptStructProxy)null))
			{
				string validAssetPath = UiModelUtil.GetValidAssetPath(((FSoftObjectPtr)partDecorationConfig.SkeletalMesh).ToAssetPathName());
				if (string.IsNullOrEmpty(validAssetPath))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("部位Id", partTypeId);
					buffer[1] = ("部件Id", param.PartId);
					instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件缺少网格体配置", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					list.Add((partDecorationConfig, validAssetPath));
				}
			}
		}
		if (list.Count <= 0)
		{
			loadFinishCallBack?.Invoke();
			return;
		}
		List<MechaPartEntry> list2 = new List<MechaPartEntry>(list.Count);
		PartObserverMap[partTypeId] = list2;
		for (int j = 0; j < list.Count; j++)
		{
			list2.Add(new MechaPartEntry
			{
				TagHandle = (TagConditionWatcher?.Register(list[j].Item1.UIDisplayTags, list[j].Item1.UIHideTags) ?? 0),
				Handle = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.MechaPartOnMecha)
			});
		}
		int pending = list.Count;
		for (int k = 0; k < list.Count; k++)
		{
			LoadPartModel(list2[k], list[k].Item1, list[k].Item2, param, () =>
			{
				pending--;
				if (pending <= 0)
				{
					loadFinishCallBack?.Invoke();
				}
			});
		}
	}

	private void ReapplyPartPaint(int partTypeId, MechaPartLoadParam param)
	{
		if (!PartObserverMap.TryGetValue(partTypeId, out List<MechaPartEntry> value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			UiModelBase uiModelBase = value[i].Handle?.Model;
			if (uiModelBase != null)
			{
				ApplyPartPaint(uiModelBase, param, value[i]);
			}
		}
	}

	public void RemovePart(int partTypeId)
	{
		MechaDataComponent.RemovePart(partTypeId);
		ClearPartEntries(partTypeId);
		Owner.CheckGetComponent<UiMechaAttachmentComponent>()?.RemovePartAttachment(partTypeId);
		Owner.CheckGetComponent<UiMechaLoadComponent>()?.RefreshMechaReady();
	}

	public bool IsAllPartSettled()
	{
		foreach (List<MechaPartEntry> value in PartObserverMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (!value[i].LoadSettled)
				{
					return false;
				}
			}
		}
		return true;
	}

	public Nullable GetPartLguiPos(int partTypeId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		Nullable partTypeConfig = MechaSystemConfig.Instance.GetPartTypeConfig(partTypeId);
		object obj;
		if (!partTypeConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaPartType valueOrDefault = partTypeConfig.GetValueOrDefault();
			obj = valueOrDefault.UiSocketName;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName((string)obj);
		if (!dynamicFName.HasValue)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部位缺少UI挂点配置", new ReadOnlySpan<(string, object)>(("部位Id", (object)partTypeId)));
			return null;
		}
		Nullable socketLguiPos = GetSocketLguiPos(MechaActorComponent, dynamicFName.Value);
		if (socketLguiPos.HasValue)
		{
			return socketLguiPos;
		}
		if (PartObserverMap.TryGetValue(partTypeId, out List<MechaPartEntry> value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				socketLguiPos = GetSocketLguiPos(value[i].Handle?.Model?.CheckGetComponent<UiModelActorComponent>(), dynamicFName.Value);
				if (socketLguiPos.HasValue)
				{
					return socketLguiPos;
				}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("部位Id", partTypeId);
		buffer[1] = ("挂点", ((object)dynamicFName.Value/*cast due to constrained. prefix*/).ToString());
		instance.Error((ELogModule)357, (ELogAuthor)98, "机甲主机体和部件模型上都找不到该UI挂点", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	private static Nullable GetSocketLguiPos(UiModelActorComponent? actorComponent, FName socketName)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = actorComponent?.MainMeshComponent;
		AActor val2 = actorComponent?.GetActor();
		if (val == null || val2 == null || !((USceneComponent)val).DoesSocketExist(socketName))
		{
			return null;
		}
		FVectorDouble val3 = ((USceneComponent)val).D_GetSocketLocation(socketName);
		FVectorDouble val4 = val2.D_K2_GetActorLocation();
		Vector offset = Vector.Create(val3.X - val4.X, val3.Y - val4.Y, val3.Z - val4.Z);
		return UiModelUtil.Instance.GetActorLguiPos(val2, offset);
	}

	private void ClearPartEntries(int partTypeId)
	{
		RemovePartBuffs(partTypeId);
		if (PartObserverMap.TryGetValue(partTypeId, out List<MechaPartEntry> value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				DestroyPart(value[i]);
			}
			PartObserverMap.Remove(partTypeId);
		}
	}

	private void RemoveAllPart()
	{
		foreach (List<MechaPartEntry> value in PartObserverMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				DestroyPart(value[i]);
			}
		}
		PartObserverMap.Clear();
		TagConditionWatcher?.Clear();
		RemoveAllPartBuffs();
	}

	private void DestroyPart(MechaPartEntry entry)
	{
		TagConditionWatcher?.Unregister(entry.TagHandle);
		if (entry.MeshStreamTaskId != -1)
		{
			MeshStreamController.Instance.RemoveMeshStreamTask(entry.MeshStreamTaskId);
			entry.MeshStreamTaskId = -1;
		}
		if (entry.Handle != null)
		{
			UiMechaLoadComponent.UnbindSubModelMaterialSync(entry.Handle.Model);
			SkeletalObserverManager.DestroySkeletalObserver(entry.Handle);
			entry.Handle = null;
		}
	}

	private void LoadPartModel(MechaPartEntry entry, SDecorationMechConfig config, string meshPath, MechaPartLoadParam param, Action loadFinishCallBack)
	{
		UiModelBase model = entry.Handle?.Model;
		UiMechaLoadComponent loadComponent = Owner.CheckGetComponent<UiMechaLoadComponent>();
		if (model == null || loadComponent == null)
		{
			SettlePart(entry, param, loadFinishCallBack);
			return;
		}
		loadComponent.LoadSubModel(model, config, meshPath, () => IsEntryAlive(param.PartTypeId, entry), (int taskId) =>
		{
			entry.MeshStreamTaskId = taskId;
		}, (bool isSuccess) =>
		{
			if (!isSuccess)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("部位Id", param.PartTypeId);
				buffer[1] = ("meshPath", meshPath);
				instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件网格体加载失败", (ReadOnlySpan<(string, object)>)buffer);
				SettlePart(entry, param, loadFinishCallBack);
			}
			else
			{
				UiModelActorComponent partActorComponent = model.CheckGetComponent<UiModelActorComponent>();
				AttachPart(partActorComponent, config);
				TrySetExtraFollowOwner(partActorComponent, param);
				loadComponent.BindSubModelMaterialSync(model, config);
				ApplyPartDefaultMaterial(model, param);
				ApplyPartPaint(model, param, entry);
				loadComponent.SpawnSubModelUiEffects(model, config);
				ApplyPartVisible(entry);
				SettlePart(entry, param, loadFinishCallBack);
			}
		});
	}

	private void SettlePart(MechaPartEntry entry, MechaPartLoadParam param, Action loadFinishCallBack)
	{
		entry.LoadSettled = true;
		if (IsEntryAlive(param.PartTypeId, entry))
		{
			ApplyPartBuffs(param.PartTypeId, param.PartId);
		}
		loadFinishCallBack();
		Owner.CheckGetComponent<UiMechaLoadComponent>()?.RefreshMechaReady();
	}

	private void ApplyPartBuffs(int partTypeId, int partId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (PartBuffMap.TryGetValue(partTypeId, out (int, long[]) value) && value.Item1 == partId)
		{
			return;
		}
		RemovePartBuffs(partTypeId);
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(partId);
		object obj;
		if (!partConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MechaPart valueOrDefault = partConfig.GetValueOrDefault();
			obj = valueOrDefault.GetUiBuffsArray();
		}
		long[] array = (long[])obj;
		UiModelBuffComponent uiModelBuffComponent = Owner.CheckGetComponent<UiModelBuffComponent>();
		if (array != null && array.Length != 0 && uiModelBuffComponent != null)
		{
			long[] array2 = array;
			foreach (long buffId in array2)
			{
				uiModelBuffComponent.AddBuffByBuffId(buffId);
			}
			PartBuffMap[partTypeId] = (partId, array);
		}
	}

	private void RemovePartBuffs(int partTypeId)
	{
		if (!PartBuffMap.Remove(partTypeId, out (int, long[]) value))
		{
			return;
		}
		UiModelBuffComponent uiModelBuffComponent = Owner.CheckGetComponent<UiModelBuffComponent>();
		if (uiModelBuffComponent != null)
		{
			long[] item = value.Item2;
			foreach (long buffId in item)
			{
				uiModelBuffComponent.RemoveBuffByBuffId(buffId);
			}
		}
	}

	private void RemoveAllPartBuffs()
	{
		List<int> list = new List<int>(PartBuffMap.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			RemovePartBuffs(list[i]);
		}
	}

	private void AttachPart(UiModelActorComponent partActorComponent, SDecorationMechConfig config)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = MechaActorComponent?.MainMeshComponent;
		AActor actor = partActorComponent.Actor;
		if (val == null || actor == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("父网格体为空", val == null);
			buffer[1] = ("部件Actor为空", actor == null);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲部件挂接失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (config.SetMasterFollow)
		{
			USkeletalMeshComponent? mainMeshComponent = partActorComponent.MainMeshComponent;
			if (mainMeshComponent != null)
			{
				((USkinnedMeshComponent)mainMeshComponent).SetMasterPoseComponent((USkinnedMeshComponent)(object)val, true);
			}
			actor.K2_AttachToComponent((USceneComponent)(object)val, FName.NAME_None, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			return;
		}
		actor.K2_AttachToComponent((USceneComponent)(object)val, config.AttachSocket, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		if (config.AttachTrans.Num() > 0)
		{
			FHitResult val2 = new FHitResult();
			FTransform val3 = config.AttachTrans.Get(0);
			actor.K2_SetActorRelativeTransform(ref val3, false, ref val2, false);
		}
	}

	private void TrySetExtraFollowOwner(UiModelActorComponent partActorComponent, MechaPartLoadParam param)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		UiModelActorComponent? mechaActorComponent = MechaActorComponent;
		object obj;
		if (mechaActorComponent == null)
		{
			obj = null;
		}
		else
		{
			USkeletalMeshComponent? mainMeshComponent = mechaActorComponent.MainMeshComponent;
			obj = ((mainMeshComponent != null) ? mainMeshComponent.GetAnimInstance() : null);
		}
		UAnimInstance val = (UAnimInstance)obj;
		if (val != null)
		{
			USkeletalMeshComponent? mainMeshComponent2 = partActorComponent.MainMeshComponent;
			UAnimInstance val2 = ((mainMeshComponent2 != null) ? mainMeshComponent2.GetAnimInstance() : null);
			if (val2 != null && val2.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) is ABP_BaseMechaPart_C aBP_BaseMechaPart_C)
			{
				aBP_BaseMechaPart_C.SetExtraFollowOwner(val, UseAllAnims: false);
			}
		}
	}

	private void ApplyPartDefaultMaterial(UiModelBase model, MechaPartLoadParam param)
	{
		string partDefaultMaterialPath = MechaSystemUtil.GetPartDefaultMaterialPath(param.PartId);
		if (!string.IsNullOrEmpty(partDefaultMaterialPath))
		{
			model.CheckGetComponent<UiModelRenderingMaterialComponent>()?.AddRenderingMaterialByPath(partDefaultMaterialPath);
		}
	}

	private void ApplyPartPaint(UiModelBase model, MechaPartLoadParam param, MechaPartEntry entry)
	{
		string text = ((param.ChromaId != 0) ? MechaSystemUtil.GetChromaMaterialPath(param.ChromaId) : string.Empty);
		UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = model.CheckGetComponent<UiModelRenderingMaterialComponent>();
		if (entry.MaterialPath != text)
		{
			if (entry.MaterialId != -1)
			{
				uiModelRenderingMaterialComponent?.RemoveRenderingMaterial(entry.MaterialId);
				entry.MaterialId = -1;
			}
			entry.MaterialPath = text;
			if (!string.IsNullOrEmpty(text))
			{
				entry.MaterialId = uiModelRenderingMaterialComponent?.AddRenderingMaterialByPath(text) ?? (-1);
			}
		}
		ApplyPartDye(model, param, entry);
	}

	private void ApplyPartDye(UiModelBase model, MechaPartLoadParam param, MechaPartEntry entry)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		int[] array = param.ZoneColors;
		if (array == null && !entry.DyeApplied)
		{
			return;
		}
		CharRenderingComponent charRenderingComponent = model.CheckGetComponent<UiModelActorComponent>()?.CharRenderingComponent;
		if (charRenderingComponent != null)
		{
			if (array != null)
			{
				array = MechaSystemUtil.GetPartMaterialZoneColors(param.PartId, array);
			}
			charRenderingComponent.SetjaegerParameterModify((array == null) ? FLinearColor.White : GetZoneColorValue(array, 0), (array == null) ? FLinearColor.White : GetZoneColorValue(array, 1), (array == null) ? FLinearColor.White : GetZoneColorValue(array, 2), (array == null) ? FLinearColor.White : GetZoneColorValue(array, 3), "CharacterMesh0");
			entry.DyeApplied = array != null;
		}
	}

	private static FLinearColor GetZoneColorValue(int[] zoneColors, int zoneIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (zoneIndex >= zoneColors.Length)
		{
			return FLinearColor.White;
		}
		FLinearColor dyeColorValue = MechaSystemUtil.GetDyeColorValue(zoneColors[zoneIndex]);
		FColor val = dyeColorValue.ToFColor(true);
		return val.ReinterpretAsLinear();
	}

	public void PlayZoneHighlight(int partTypeId, int zoneId)
	{
		MechaPartLoadParam mechaPartLoadParam = MechaDataComponent?.GetPart(partTypeId);
		if (mechaPartLoadParam == null || !PartObserverMap.TryGetValue(partTypeId, out List<MechaPartEntry> value))
		{
			return;
		}
		List<string> partZoneHighlightEffects = MechaSystemUtil.GetPartZoneHighlightEffects(mechaPartLoadParam.PartId, MechaSystemUtil.GetPartZoneMaterialIndex(mechaPartLoadParam.PartId, zoneId));
		if (partZoneHighlightEffects.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = value[i].Handle?.Model?.CheckGetComponent<UiModelRenderingMaterialComponent>();
			if (uiModelRenderingMaterialComponent != null)
			{
				for (int j = 0; j < partZoneHighlightEffects.Count; j++)
				{
					value[i].HighlightMaterialIds.Add(uiModelRenderingMaterialComponent.SetRenderingMaterial(partZoneHighlightEffects[j]));
				}
			}
		}
	}

	public void StopZoneHighlight()
	{
		foreach (List<MechaPartEntry> value in PartObserverMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				MechaPartEntry mechaPartEntry = value[i];
				if (mechaPartEntry.HighlightMaterialIds.Count > 0)
				{
					UiModelRenderingMaterialComponent uiModelRenderingMaterialComponent = mechaPartEntry.Handle?.Model?.CheckGetComponent<UiModelRenderingMaterialComponent>();
					for (int j = 0; j < mechaPartEntry.HighlightMaterialIds.Count; j++)
					{
						uiModelRenderingMaterialComponent?.RemoveRenderingMaterialWithEnding(mechaPartEntry.HighlightMaterialIds[j]);
					}
					mechaPartEntry.HighlightMaterialIds.Clear();
				}
			}
		}
	}

	public void SyncAllPartVisible()
	{
		foreach (List<MechaPartEntry> value in PartObserverMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				ApplyPartVisible(value[i]);
			}
		}
	}

	private void ApplyPartVisible(MechaPartEntry entry)
	{
		UiModelBase uiModelBase = entry.Handle?.Model;
		if (uiModelBase != null)
		{
			UiMechaLoadComponent? uiMechaLoadComponent = Owner.CheckGetComponent<UiMechaLoadComponent>();
			bool visible = (uiMechaLoadComponent == null || uiMechaLoadComponent.IsMechaShown()) && (TagConditionWatcher?.IsConditionMet(entry.TagHandle) ?? true);
			UiModelUtil.Instance.SetVisible(uiModelBase, visible);
			uiModelBase.CheckGetComponent<UiModelActorComponent>()?.OnModelVisibleChange(visible);
		}
	}

	private bool IsEntryAlive(int partTypeId, MechaPartEntry entry)
	{
		if (PartObserverMap.TryGetValue(partTypeId, out List<MechaPartEntry> value))
		{
			return value.Contains(entry);
		}
		return false;
	}

	private void OnBeforeMechaLoad()
	{
		RemoveAllPart();
	}
}
