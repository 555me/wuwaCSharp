using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class UiMechaAttachmentComponent : UiModelComponentBase
{
	private class MechaAttachmentEntry
	{
		public int TagHandle;

		public SkeletalObserverHandle? Handle;

		public bool LoadSettled;

		public int MeshStreamTaskId = -1;
	}

	private readonly Dictionary<int, List<MechaAttachmentEntry>> PartAttachmentMap = new Dictionary<int, List<MechaAttachmentEntry>>();

	private UiMechaDataComponent? MechaDataComponent;

	private UiModelActorComponent? MechaActorComponent;

	private UiModelTagConditionWatcher? TagConditionWatcher;

	protected override void OnInit()
	{
		MechaDataComponent = Owner.CheckGetComponent<UiMechaDataComponent>();
		MechaActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		TagConditionWatcher = new UiModelTagConditionWatcher(Owner.GetComponent<UiModelTagComponent>(), SyncAllAttachmentVisible);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.AddWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeMechaLoad);
	}

	protected override void OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget(Owner, EEventName.BeforeUiModelLoadStart, OnBeforeMechaLoad);
		RemoveAllAttachment();
		MechaDataComponent = null;
		MechaActorComponent = null;
		TagConditionWatcher = null;
	}

	public void LoadAllAttachment()
	{
		List<int> list = new List<int>(MechaDataComponent.GetPartMap().Keys);
		for (int i = 0; i < list.Count; i++)
		{
			ReloadPartAttachment(list[i]);
		}
	}

	public void ReloadPartAttachment(int partTypeId)
	{
		RemovePartAttachment(partTypeId);
		MechaPartLoadParam mechaPartLoadParam = MechaDataComponent?.GetPart(partTypeId);
		if (mechaPartLoadParam == null)
		{
			return;
		}
		int attachmentModelCount = MechaSystemUtil.GetAttachmentModelCount(mechaPartLoadParam.PartId);
		for (int i = 0; i < attachmentModelCount; i++)
		{
			SDecorationMechConfig attachmentDecorationConfig = MechaSystemUtil.GetAttachmentDecorationConfig(mechaPartLoadParam.PartId, i);
			if (!((UnrealScriptStructProxy)(object)attachmentDecorationConfig == (UnrealScriptStructProxy)null))
			{
				AddAttachment(partTypeId, mechaPartLoadParam.PartId, attachmentDecorationConfig);
			}
		}
	}

	public void RemovePartAttachment(int partTypeId)
	{
		if (PartAttachmentMap.TryGetValue(partTypeId, out List<MechaAttachmentEntry> value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				DestroyAttachment(value[i]);
			}
			PartAttachmentMap.Remove(partTypeId);
			Owner.CheckGetComponent<UiMechaLoadComponent>()?.RefreshMechaReady();
		}
	}

	public bool IsAllAttachmentSettled()
	{
		foreach (List<MechaAttachmentEntry> value in PartAttachmentMap.Values)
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

	private void RemoveAllAttachment()
	{
		foreach (List<MechaAttachmentEntry> value in PartAttachmentMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				DestroyAttachment(value[i]);
			}
		}
		PartAttachmentMap.Clear();
		TagConditionWatcher?.Clear();
	}

	private void DestroyAttachment(MechaAttachmentEntry entry)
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

	private void AddAttachment(int partTypeId, int partId, SDecorationMechConfig config)
	{
		string validAssetPath = UiModelUtil.GetValidAssetPath(((FSoftObjectPtr)config.SkeletalMesh).ToAssetPathName());
		if (string.IsNullOrEmpty(validAssetPath))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("部位Id", partTypeId);
			buffer[1] = ("部件Id", partId);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲附属物缺少网格体配置", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!PartAttachmentMap.TryGetValue(partTypeId, out List<MechaAttachmentEntry> value))
		{
			value = new List<MechaAttachmentEntry>();
			PartAttachmentMap[partTypeId] = value;
		}
		MechaAttachmentEntry mechaAttachmentEntry = new MechaAttachmentEntry
		{
			TagHandle = (TagConditionWatcher?.Register(config.UIDisplayTags, config.UIHideTags) ?? 0),
			Handle = SkeletalObserverManager.NewSkeletalObserver(EUiModelUseWay.MechaPartOnMecha)
		};
		value.Add(mechaAttachmentEntry);
		LoadAttachmentModel(mechaAttachmentEntry, partTypeId, validAssetPath, config);
	}

	private void LoadAttachmentModel(MechaAttachmentEntry entry, int partTypeId, string meshPath, SDecorationMechConfig config)
	{
		UiModelBase model = entry.Handle?.Model;
		UiMechaLoadComponent loadComponent = Owner.CheckGetComponent<UiMechaLoadComponent>();
		if (model == null || loadComponent == null)
		{
			SettleAttachment(entry);
			return;
		}
		loadComponent.LoadSubModel(model, config, meshPath, () => IsEntryAlive(partTypeId, entry), (int taskId) =>
		{
			entry.MeshStreamTaskId = taskId;
		}, (bool isSuccess) =>
		{
			if (!isSuccess)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("部位Id", partTypeId);
				buffer[1] = ("meshPath", meshPath);
				instance.Error((ELogModule)357, (ELogAuthor)98, "机甲附属物网格体加载失败", (ReadOnlySpan<(string, object)>)buffer);
				SettleAttachment(entry);
			}
			else
			{
				AttachToMechaMainMesh(model.CheckGetComponent<UiModelActorComponent>(), config);
				loadComponent.BindSubModelMaterialSync(model, config);
				loadComponent.SpawnSubModelUiEffects(model, config);
				ApplyAttachmentVisible(entry);
				SettleAttachment(entry);
			}
		});
	}

	private void SettleAttachment(MechaAttachmentEntry entry)
	{
		entry.LoadSettled = true;
		Owner.CheckGetComponent<UiMechaLoadComponent>()?.RefreshMechaReady();
	}

	private void AttachToMechaMainMesh(UiModelActorComponent attachmentActorComponent, SDecorationMechConfig config)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = MechaActorComponent?.MainMeshComponent;
		AActor actor = attachmentActorComponent.Actor;
		if (val == null || actor == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("父网格体为空", val == null);
			buffer[1] = ("附属物Actor为空", actor == null);
			instance.Error((ELogModule)357, (ELogAuthor)98, "机甲附属物挂接失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (config.SetMasterFollow)
		{
			USkeletalMeshComponent? mainMeshComponent = attachmentActorComponent.MainMeshComponent;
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

	public void SyncAllAttachmentVisible()
	{
		foreach (List<MechaAttachmentEntry> value in PartAttachmentMap.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				ApplyAttachmentVisible(value[i]);
			}
		}
	}

	private void ApplyAttachmentVisible(MechaAttachmentEntry entry)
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

	private bool IsEntryAlive(int partTypeId, MechaAttachmentEntry entry)
	{
		if (PartAttachmentMap.TryGetValue(partTypeId, out List<MechaAttachmentEntry> value))
		{
			return value.Contains(entry);
		}
		return false;
	}

	private void OnBeforeMechaLoad()
	{
		RemoveAllAttachment();
	}
}
