using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Npc.Component;

public class NpcOutlookComponent : BaseOutlookComponent
{
	private sealed class DecorationEntry
	{
		public required string RowName;

		public required int Uid;

		public required DecorationItem Item;

		public string BodyName = string.Empty;

		public CharRenderingComponent? Rendering;
	}

	private CharacterActorComponent? ActorComp;

	private CharRenderingComponent? RenderComp;

	private bool IsReady;

	private bool IsRefreshing;

	private bool NeedsRebuild;

	private long RefreshVersion;

	private int DecorationIndex;

	private readonly List<string> DecorationIds = new List<string>();

	private bool IsDecorationDataInitialized;

	private readonly Dictionary<string, DecorationEntry> Decorations = new Dictionary<string, DecorationEntry>(StringComparer.OrdinalIgnoreCase);

	private readonly Dictionary<DecorationItem, DecorationEntry> EntriesByItem = new Dictionary<DecorationItem, DecorationEntry>();

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		RefreshActorComponents();
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnMainMeshChanged);
		return true;
	}

	protected override void OnActivate()
	{
		((EntityComponent)this).OnActivate();
		InitializeDecorationIds();
	}

	protected override void OnPostActivate()
	{
		((EntityComponent)this).OnPostActivate();
		IsReady = true;
		RefreshDecorations();
		RefreshDecorationVisibility("NpcOutlookComponent.OnPostActivate");
	}

	protected override bool OnEnd()
	{
		StopDecorations();
		return ((EntityComponent)this).OnEnd();
	}

	protected override bool OnClear()
	{
		StopDecorations();
		DecorationIds.Clear();
		IsDecorationDataInitialized = false;
		ActorComp = null;
		RenderComp = null;
		SkelMeshComp = null;
		DecorationIndex = 0;
		NeedsRebuild = false;
		return base.OnClear();
	}

	private void StopDecorations()
	{
		IsReady = false;
		RefreshVersion++;
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnMainMeshChanged);
		ReleaseNpcDecorations();
	}

	private void OnMainMeshChanged()
	{
		NeedsRebuild = true;
		RefreshVersion++;
		RefreshDecorations();
	}

	private void RefreshActorComponents()
	{
		SkelMeshComp = ActorComp?.SkeletalMesh;
		RenderComp = ActorComp?.Actor.CharRenderingComponent;
	}

	public void AddDecoration(string rowName)
	{
		if (!((EntityComponent)this).Valid)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(rowName) || string.Equals(rowName, "None", StringComparison.OrdinalIgnoreCase))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("RowName", rowName);
			instance.Warn((ELogModule)332, (ELogAuthor)43, "[NpcDecoration] 追加饰品行名无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		InitializeDecorationIds();
		foreach (string decorationId in DecorationIds)
		{
			if (string.Equals(decorationId, rowName, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
		}
		DecorationIds.Add(rowName);
		OnDecorationIdsChanged();
	}

	public void RemoveDecoration(string rowName)
	{
		if (!((EntityComponent)this).Valid)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(rowName) || string.Equals(rowName, "None", StringComparison.OrdinalIgnoreCase))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("RowName", rowName);
			instance.Warn((ELogModule)332, (ELogAuthor)43, "[NpcDecoration] 移除饰品行名无效", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		InitializeDecorationIds();
		bool flag = false;
		for (int num = DecorationIds.Count - 1; num >= 0; num--)
		{
			if (string.Equals(DecorationIds[num], rowName, StringComparison.OrdinalIgnoreCase))
			{
				DecorationIds.RemoveAt(num);
				flag = true;
			}
		}
		if (flag)
		{
			OnDecorationIdsChanged();
		}
	}

	public void RemoveAllDecorations()
	{
		if (((EntityComponent)this).Valid)
		{
			DecorationIds.Clear();
			IsDecorationDataInitialized = true;
			OnDecorationIdsChanged();
		}
	}

	private void InitializeDecorationIds()
	{
		if (!IsDecorationDataInitialized)
		{
			EntityComponentPb val = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.ComponentDataMap.GetValueOrDefault("EntityDecorationComponentPb");
			if (((val != null) ? val.EntityDecorationComponentPb : null) != null)
			{
				DecorationIds.AddRange((IEnumerable<string>)val.EntityDecorationComponentPb.DecorationIds);
			}
			IsDecorationDataInitialized = true;
		}
	}

	public void SetServerDecorations(IEnumerable<string> decorationIds)
	{
		DecorationIds.Clear();
		DecorationIds.AddRange(decorationIds);
		IsDecorationDataInitialized = true;
		OnDecorationIdsChanged();
	}

	private void OnDecorationIdsChanged()
	{
		RefreshVersion++;
		RefreshDecorations();
	}

	private void RefreshDecorations()
	{
		if (!IsReady || IsRefreshing || !IsDecorationDataInitialized)
		{
			return;
		}
		IsRefreshing = true;
		long refreshVersion;
		do
		{
			refreshVersion = RefreshVersion;
			if (NeedsRebuild)
			{
				NeedsRebuild = false;
				ReleaseNpcDecorations();
				if (!IsReady || refreshVersion != RefreshVersion)
				{
					NeedsRebuild = true;
					continue;
				}
				RefreshActorComponents();
			}
			ApplyDecorationIds(refreshVersion);
		}
		while (IsReady && refreshVersion != RefreshVersion);
		IsRefreshing = false;
	}

	private void ApplyDecorationIds(long version)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		List<string> list = new List<string>();
		foreach (string decorationId in DecorationIds)
		{
			if (string.IsNullOrWhiteSpace(decorationId) || string.Equals(decorationId, "None", StringComparison.OrdinalIgnoreCase))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("RowName", decorationId);
				instance.Warn((ELogModule)332, (ELogAuthor)43, "[NpcDecoration] 饰品行名为空", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (hashSet.Add(decorationId))
			{
				list.Add(decorationId);
			}
		}
		DecorationEntry[] array = NoLinq.ToArray<DecorationEntry>((IEnumerable<DecorationEntry>)Decorations.Values);
		foreach (DecorationEntry decorationEntry in array)
		{
			if (!hashSet.Contains(decorationEntry.RowName))
			{
				ReleaseDecoration(decorationEntry);
				if (!IsReady || version != RefreshVersion)
				{
					return;
				}
			}
		}
		USkeletalMeshComponent? skelMeshComp = SkelMeshComp;
		if (skelMeshComp == null || !((UnrealObject)skelMeshComp).IsValid())
		{
			return;
		}
		USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)SkelMeshComp).SkeletalMesh;
		if (skeletalMesh == null || !((UnrealObject)skeletalMesh).IsValid())
		{
			return;
		}
		CharRenderingComponent? renderComp = RenderComp;
		if (renderComp == null || !((UnrealObject)renderComp).IsValid())
		{
			return;
		}
		foreach (string item3 in list)
		{
			if (!Decorations.TryGetValue(item3, out DecorationEntry value))
			{
				(int, DecorationItem) tuple = CreateDecorationPair(SkelMeshComp, ++DecorationIndex);
				int item = tuple.Item1;
				DecorationItem item2 = tuple.Item2;
				value = new DecorationEntry
				{
					RowName = item3,
					Uid = item,
					Item = item2
				};
				Decorations.Add(item3, value);
				EntriesByItem.Add(item2, value);
			}
			if (value.Item.GetDecorationConfigId() != value.Uid)
			{
				value.Item.SetDecorationId(value.Uid);
			}
			if (!IsReady || version != RefreshVersion)
			{
				break;
			}
		}
	}

	public override SDecorationConfig? ResolveDecorationConfig(int configId)
	{
		if (!AllDecoration.TryGetValue(configId, out DecorationItem value) || !EntriesByItem.TryGetValue(value, out DecorationEntry value2))
		{
			return null;
		}
		SDecorationConfig? dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SDecorationConfig>(EDataTable.DecorationConfig, value2.RowName);
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("RowName", value2.RowName);
			instance.Error((ELogModule)332, (ELogAuthor)43, "[NpcDecoration] 找不到饰品配置", (ReadOnlySpan<(string, object)>)buffer);
		}
		return dataTableRowFromName;
	}

	private void ReleaseDecoration(DecorationEntry entry)
	{
		Decorations.Remove(entry.RowName);
		ReleaseDecorationItem(entry.Uid);
		EntriesByItem.Remove(entry.Item);
	}

	private void ReleaseNpcDecorations()
	{
		DecorationEntry[] array = NoLinq.ToArray<DecorationEntry>((IEnumerable<DecorationEntry>)Decorations.Values);
		foreach (DecorationEntry entry in array)
		{
			ReleaseDecoration(entry);
		}
	}

	public override void AddRenderMesh(DecorationItem item)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady || !EntriesByItem.TryGetValue(item, out DecorationEntry value))
		{
			return;
		}
		USkeletalMeshComponent? meshComp = item.MeshComp;
		if (meshComp != null && ((UnrealObject)meshComp).IsValid())
		{
			CharRenderingComponent? renderComp = RenderComp;
			if (renderComp != null && ((UnrealObject)renderComp).IsValid())
			{
				USkeletalMeshComponent meshComp2 = item.MeshComp;
				CharRenderingComponent renderComp2 = RenderComp;
				FName skeletalMeshComponentBodyName = renderComp2.GetSkeletalMeshComponentBodyName(meshComp2);
				value.BodyName = ((skeletalMeshComponentBodyName != FName.NAME_None) ? ((object)skeletalMeshComponentBodyName/*cast due to constrained. prefix*/).ToString() : ((UnrealUObject)meshComp2).GetName());
				value.Rendering = renderComp2;
				renderComp2.AddComponent(value.BodyName, (UMeshComponent)(object)meshComp2);
			}
		}
	}

	public override void OnDecorationMeshRemoved(DecorationItem item)
	{
		if (!EntriesByItem.TryGetValue(item, out DecorationEntry value))
		{
			return;
		}
		CharRenderingComponent rendering = value.Rendering;
		string bodyName = value.BodyName;
		value.Rendering = null;
		value.BodyName = string.Empty;
		if (rendering != null && ((UnrealObject)rendering).IsValid() && bodyName.Length != 0)
		{
			USkeletalMeshComponent skeletalMeshComponent = rendering.GetSkeletalMeshComponent(bodyName);
			if (skeletalMeshComponent != null && (!((UnrealObject)skeletalMeshComponent).IsValid() || skeletalMeshComponent == item.MeshComp))
			{
				rendering.RemoveComponent(bodyName);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		NpcOutlookComponent npcOutlookComponent = (NpcOutlookComponent)(object)componentTemplate;
		if (npcOutlookComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (npcOutlookComponent.RenderComp == null)
		{
			RenderComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RenderComp), "RenderComp"))
		{
			return false;
		}
		IsReady = npcOutlookComponent.IsReady;
		IsRefreshing = npcOutlookComponent.IsRefreshing;
		NeedsRebuild = npcOutlookComponent.NeedsRebuild;
		RefreshVersion = npcOutlookComponent.RefreshVersion;
		DecorationIndex = npcOutlookComponent.DecorationIndex;
		if (npcOutlookComponent.DecorationIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DecorationIds), "DecorationIds"))
		{
			return false;
		}
		IsDecorationDataInitialized = npcOutlookComponent.IsDecorationDataInitialized;
		if (npcOutlookComponent.Decorations != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Decorations), "Decorations"))
		{
			return false;
		}
		if (npcOutlookComponent.EntriesByItem != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EntriesByItem), "EntriesByItem"))
		{
			return false;
		}
		return true;
	}
}
