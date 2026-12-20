using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialContainer;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.MaterialController;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.Render;
using UnrealEngine;

public class MechaOutlookComponent : BaseOutlookComponent
{
	private sealed class PartGroup
	{
		public MechaPartLoadParam Param = new MechaPartLoadParam();

		public readonly List<PartEntry> Models = new List<PartEntry>();

		public readonly List<PartEntry> Attachments = new List<PartEntry>();
	}

	private sealed class PartEntry
	{
		public int Uid;

		public int ModelId;

		public DecorationItem Item;

		public PartGroup Group;

		public bool IsAttachment;

		public USkeletalMesh? MeshBeforeLoad;

		public string BodyName = string.Empty;

		public bool DyeApplied;

		public readonly MaterialState DefaultMaterial = new MaterialState();

		public readonly MaterialState ChromaMaterial = new MaterialState();
	}

	private sealed class MaterialState
	{
		public string Path = string.Empty;

		public int RequestId = -1;

		public int Handle = -1;

		public long Version;

		public bool IsLoading;

		public UObject? Data;

		public CharRenderingComponent? Rendering;
	}

	private CharacterActorComponent? ActorComp;

	private CharRenderingComponent? RenderComp;

	private MechaSuitPb? SuitSnapshot;

	private bool IsReady;

	private int DecorationIndex;

	private readonly Dictionary<int, PartGroup> PartGroups = new Dictionary<int, PartGroup>();

	private readonly Dictionary<DecorationItem, PartEntry> PartEntries = new Dictionary<DecorationItem, PartEntry>();

	private readonly Dictionary<USkeletalMeshComponent, USkeletalMesh?> OriginalPresetMeshes = new Dictionary<USkeletalMeshComponent, USkeletalMesh>();

	private const int DYE_PARAMETER_COUNT = 4;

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
		CharacterActorComponent? actorComp = ActorComp;
		SkelMeshComp = ((actorComp != null) ? ((ACharacter)actorComp.Actor).Mesh : null);
		RenderComp = ActorComp?.Actor.CharRenderingComponent;
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnMainMeshChanged);
		return true;
	}

	protected override void OnActivate()
	{
		((EntityComponent)this).OnActivate();
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return;
		}
		MechaSuitPb val = MechaController.Instance.TakePendingMechaSuit(component.GetCreatureDataId());
		EntityComponentPb value;
		if (val != null)
		{
			SetServerSuit(val);
		}
		else if (SuitSnapshot == null && component.ComponentDataMap.TryGetValue("MechaComponentPb", out value))
		{
			MechaComponentPb mechaComponentPb = value.MechaComponentPb;
			object suitSnapshot;
			if (mechaComponentPb == null)
			{
				suitSnapshot = null;
			}
			else
			{
				MechaSuitPb suit = mechaComponentPb.Suit;
				suitSnapshot = ((suit != null) ? suit.Clone() : null);
			}
			SuitSnapshot = (MechaSuitPb?)suitSnapshot;
		}
	}

	protected override void OnPostActivate()
	{
		((EntityComponent)this).OnPostActivate();
		IsReady = true;
		RefreshSuit();
		RefreshDecorationVisibility("MechaOutlookComponent.OnPostActivate");
	}

	protected override bool OnEnd()
	{
		IsReady = false;
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnMainMeshChanged);
		ClearParts();
		return ((EntityComponent)this).OnEnd();
	}

	protected override bool OnClear()
	{
		IsReady = false;
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnMainMeshChanged);
		ClearParts();
		SuitSnapshot = null;
		ActorComp = null;
		RenderComp = null;
		SkelMeshComp = null;
		DecorationIndex = 0;
		return base.OnClear();
	}

	private void OnMainMeshChanged()
	{
		ClearParts();
		CharacterActorComponent? actorComp = ActorComp;
		SkelMeshComp = ((actorComp != null) ? ((ACharacter)actorComp.Actor).Mesh : null);
		RenderComp = ActorComp?.Actor.CharRenderingComponent;
		RefreshSuit();
	}

	public void SetServerSuit(MechaSuitPb suit)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0040: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0068: Expected Obj, but got Unknown
		SuitSnapshot = suit.Clone();
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component != null)
		{
			if (!component.ComponentDataMap.TryGetValue("MechaComponentPb", out EntityComponentPb value))
			{
				value = new EntityComponentPb
				{
					MechaComponentPb = new MechaComponentPb()
				};
				component.ComponentDataMap["MechaComponentPb"] = value;
			}
			EntityComponentPb val = value;
			if (val.MechaComponentPb == null)
			{
				MechaComponentPb val2 = new MechaComponentPb();
				MechaComponentPb val3 = val2;
				val.MechaComponentPb = val2;
			}
			value.MechaComponentPb.Suit = SuitSnapshot.Clone();
		}
		RefreshSuit();
	}

	private void RefreshSuit()
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		if (!IsReady || SuitSnapshot == null)
		{
			return;
		}
		USkeletalMeshComponent? skelMeshComp = SkelMeshComp;
		if (skelMeshComp == null || !((UnrealObject)skelMeshComp).IsValid() || ((USkinnedMeshComponent)SkelMeshComp).SkeletalMesh == null)
		{
			return;
		}
		CharRenderingComponent? renderComp = RenderComp;
		if (renderComp == null || !((UnrealObject)renderComp).IsValid())
		{
			return;
		}
		Dictionary<int, MechaPartPaintPb> dictionary = new Dictionary<int, MechaPartPaintPb>();
		foreach (MechaPartPaintPb partPaint in SuitSnapshot.PartPaints)
		{
			dictionary[partPaint.PartId] = partPaint;
		}
		Dictionary<int, MechaPartLoadParam> dictionary2 = new Dictionary<int, MechaPartLoadParam>();
		for (int i = 1; i <= 5; i++)
		{
			int requestedPartId = ((i <= SuitSnapshot.Parts.Count) ? SuitSnapshot.Parts[i - 1] : 0);
			Nullable val = ResolvePartConfig(SuitSnapshot.ModelId, i, requestedPartId);
			if (val.HasValue)
			{
				MechaPart value = val.Value;
				int id = value.Id;
				dictionary.TryGetValue(id, out var value2);
				MechaPartLoadParam mechaPartLoadParam = new MechaPartLoadParam
				{
					PartTypeId = i,
					PartId = id
				};
				int? num;
				if (value2 == null)
				{
					num = null;
				}
				else
				{
					MechaChromaPaintPb chroma = value2.Chroma;
					num = ((chroma != null) ? new int?(chroma.ChromaId) : ((int?)null));
				}
				int? num2 = num;
				mechaPartLoadParam.ChromaId = num2.GetValueOrDefault();
				mechaPartLoadParam.ZoneColors = ((((value2 != null) ? value2.Dye : null) != null) ? NoLinq.ToArray<int>((IEnumerable<int>)value2.Dye.ZoneColors) : null);
				MechaPartLoadParam source = mechaPartLoadParam;
				MechaPartLoadParam mechaPartLoadParam2 = MechaSystemUtil.NormalizePartLoadParam(SuitSnapshot.ModelId, i, source);
				if (mechaPartLoadParam2 != null)
				{
					dictionary2[i] = mechaPartLoadParam2;
				}
			}
		}
		int[] array = NoLinq.ToArray<int>((IEnumerable<int>)PartGroups.Keys);
		foreach (int num3 in array)
		{
			PartGroup partGroup = PartGroups[num3];
			if (!dictionary2.TryGetValue(num3, out var value3) || !CanReusePart(partGroup, value3))
			{
				RemovePart(num3);
			}
		}
		foreach (MechaPartLoadParam value5 in dictionary2.Values)
		{
			if (PartGroups.TryGetValue(value5.PartTypeId, out PartGroup value4))
			{
				value4.Param = value5;
				foreach (PartEntry model in value4.Models)
				{
					RefreshPartPaint(model);
				}
			}
			else
			{
				CreatePart(value5);
			}
		}
		RestoreUnusedPresetMeshes();
	}

	private static bool IsPartConfigValid(Nullable config, int modelId, int partTypeId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (config.HasValue)
		{
			MechaPart value = config.Value;
			if (value.PartTypeId == partTypeId && MechaSystemUtil.IsPartMatchModel(modelId, config.Value))
			{
				value = config.Value;
				return value.ModelIdsLength > 0;
			}
		}
		return false;
	}

	private static Nullable ResolvePartConfig(int modelId, int partTypeId, int requestedPartId)
	{
		if (requestedPartId != 0)
		{
			Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(requestedPartId);
			if (IsPartConfigValid(partConfig, modelId, partTypeId))
			{
				return partConfig;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("ModelId", modelId);
			buffer[1] = ("PartTypeId", partTypeId);
			buffer[2] = ("PartId", requestedPartId);
			instance.Error((ELogModule)357, (ELogAuthor)43, "[MechaOutlook] 部件配置无效或模型列表为空，回退默认部件", (ReadOnlySpan<(string, object)>)buffer);
		}
		int defaultPartId = MechaSystemConfig.Instance.GetDefaultPartId(modelId, partTypeId);
		Nullable val = ((defaultPartId == 0) ? ((Nullable)null) : MechaSystemConfig.Instance.GetPartConfig(defaultPartId));
		if (IsPartConfigValid(val, modelId, partTypeId))
		{
			return val;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
		buffer2[0] = ("ModelId", modelId);
		buffer2[1] = ("PartTypeId", partTypeId);
		buffer2[2] = ("DefaultPartId", defaultPartId);
		instance2.Error((ELogModule)357, (ELogAuthor)43, "[MechaOutlook] 默认部件配置无效或模型列表为空，停止该部位装配", (ReadOnlySpan<(string, object)>)buffer2);
		return null;
	}

	private static IEnumerable<PartEntry> EnumeratePartEntries(List<PartEntry> first, List<PartEntry> second)
	{
		foreach (PartEntry item in first)
		{
			yield return item;
		}
		foreach (PartEntry item2 in second)
		{
			yield return item2;
		}
	}

	public override SDecorationConfig? ResolveDecorationConfig(int configId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		SDecorationMechConfig dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SDecorationMechConfig>(EDataTable.DecorationMechConfig, configId.ToString());
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		TArray<FName> val = new TArray<FName>();
		val.Add(dataTableRowFromName.AttachSocket);
		return new SDecorationConfig
		{
			SkeletalMesh = dataTableRowFromName.SkeletalMesh,
			SetMasterFollow = dataTableRowFromName.SetMasterFollow,
			SubMeshName = (string.Equals(dataTableRowFromName.SubMeshName, "None", StringComparison.OrdinalIgnoreCase) ? string.Empty : dataTableRowFromName.SubMeshName),
			AnimBlueprint = dataTableRowFromName.AnimBlueprint,
			AttachSocket = val,
			AttachTrans = dataTableRowFromName.AttachTrans,
			DisplayTags = dataTableRowFromName.DisplayTags,
			HideTags = dataTableRowFromName.HideTags,
			Effects = dataTableRowFromName.Effects
		};
	}

	internal override bool ShouldUseLogicHiddenForEffects()
	{
		return true;
	}

	private static bool CanReusePart(PartGroup group, MechaPartLoadParam target)
	{
		if (group.Param.PartId != target.PartId || group.Models.Count == 0)
		{
			return false;
		}
		foreach (PartEntry item in EnumeratePartEntries(group.Models, group.Attachments))
		{
			if (item.Item.GetDecorationConfigId() != item.ModelId)
			{
				return false;
			}
		}
		return true;
	}

	private void CreatePart(MechaPartLoadParam param)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(param.PartId);
		if (!partConfig.HasValue || SkelMeshComp == null)
		{
			return;
		}
		PartGroup partGroup = new PartGroup
		{
			Param = param
		};
		PartGroups[param.PartTypeId] = partGroup;
		int num = 0;
		MechaPart value;
		while (true)
		{
			int num2 = num;
			value = partConfig.Value;
			if (num2 >= value.ModelIdsLength)
			{
				break;
			}
			List<PartEntry> models = partGroup.Models;
			value = partConfig.Value;
			models.Add(CreatePartEntry(partGroup, value.ModelIds(num), SkelMeshComp, isAttachment: false));
			num++;
		}
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			value = partConfig.Value;
			if (num4 >= value.AttachmentModelIdsLength)
			{
				break;
			}
			List<PartEntry> attachments = partGroup.Attachments;
			value = partConfig.Value;
			attachments.Add(CreatePartEntry(partGroup, value.AttachmentModelIds(num3), SkelMeshComp, isAttachment: true));
			num3++;
		}
		foreach (PartEntry item in EnumeratePartEntries(partGroup.Models, partGroup.Attachments))
		{
			item.Item.SetDecorationId(item.ModelId);
		}
	}

	private PartEntry CreatePartEntry(PartGroup group, int modelId, USkeletalMeshComponent parentMesh, bool isAttachment)
	{
		(int, DecorationItem) tuple = CreateDecorationPair(parentMesh, ++DecorationIndex);
		int item = tuple.Item1;
		DecorationItem item2 = tuple.Item2;
		PartEntry partEntry = new PartEntry
		{
			Uid = item,
			ModelId = modelId,
			Item = item2,
			Group = group,
			IsAttachment = isAttachment
		};
		PartEntries[item2] = partEntry;
		return partEntry;
	}

	public override void AddRenderMesh(DecorationItem item)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (PartEntries.TryGetValue(item, out PartEntry value) && item.MeshComp != null && RenderComp != null)
		{
			USkeletalMeshComponent meshComp = item.MeshComp;
			CharRenderingComponent renderComp = RenderComp;
			FName val = (renderComp.UseMaterialContainerV2 ? renderComp.GetSkeletalMeshComponentBodyName(meshComp) : FName.NAME_None);
			string text = ((object)val/*cast due to constrained. prefix*/).ToString();
			bool flag = val != FName.NAME_None && renderComp.GetSkeletalMeshComponent(text) == meshComp;
			bool num = flag && value.MeshBeforeLoad == ((USkinnedMeshComponent)meshComp).SkeletalMesh;
			value.MeshBeforeLoad = null;
			value.BodyName = (flag ? text : ((UnrealUObject)meshComp).GetName());
			if (num)
			{
				renderComp.UpdateMaterialEffectsOnly();
			}
			else
			{
				renderComp.AddComponent(value.BodyName, (UMeshComponent)(object)meshComp);
			}
			RefreshPartPaint(value);
		}
	}

	private bool IsPartMeshRegistered(PartEntry entry)
	{
		CharRenderingComponent? renderComp = RenderComp;
		if (renderComp != null && ((UnrealObject)renderComp).IsValid() && entry.BodyName.Length > 0)
		{
			USkeletalMeshComponent? meshComp = entry.Item.MeshComp;
			if (meshComp != null && ((UnrealObject)meshComp).IsValid())
			{
				return RenderComp.GetSkeletalMeshComponent(entry.BodyName) == entry.Item.MeshComp;
			}
		}
		return false;
	}

	public override void OnDecorationMeshRemoved(DecorationItem item)
	{
		if (!PartEntries.TryGetValue(item, out PartEntry value))
		{
			return;
		}
		ClearMaterial(value.ChromaMaterial);
		ClearMaterial(value.DefaultMaterial);
		value.DyeApplied = false;
		if (value.BodyName.Length > 0)
		{
			CharRenderingComponent? renderComp = RenderComp;
			if (renderComp != null && ((UnrealObject)renderComp).IsValid())
			{
				USkeletalMeshComponent skeletalMeshComponent = RenderComp.GetSkeletalMeshComponent(value.BodyName);
				if (skeletalMeshComponent == null || !((UnrealObject)skeletalMeshComponent).IsValid() || skeletalMeshComponent == item.MeshComp)
				{
					RenderComp.RemoveComponent(value.BodyName);
				}
			}
		}
		value.BodyName = string.Empty;
		USkeletalMeshComponent? meshComp = item.MeshComp;
		if (meshComp != null && ((UnrealObject)meshComp).IsValid())
		{
			((UMeshComponent)item.MeshComp).OverrideMaterials.Empty(true);
		}
	}

	public override void OnDecorationAnimationReady(DecorationItem item)
	{
		if (PartEntries.TryGetValue(item, out PartEntry value))
		{
			RefreshPartAnimation(value);
		}
	}

	private static void RefreshPartAnimation(PartEntry entry)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance animInstance = entry.Item.ParentMesh.GetAnimInstance();
		USkeletalMeshComponent? meshComp = entry.Item.MeshComp;
		UAnimInstance val = ((meshComp != null) ? meshComp.GetAnimInstance() : null);
		if (animInstance != null && ((val != null) ? val.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) : null) is ABP_BaseMechaPart_C aBP_BaseMechaPart_C)
		{
			aBP_BaseMechaPart_C.SetExtraFollowOwner(animInstance, UseAllAnims: false);
		}
	}

	private void RemovePart(int partTypeId)
	{
		if (!PartGroups.Remove(partTypeId, out PartGroup value))
		{
			return;
		}
		foreach (PartEntry item in EnumeratePartEntries(value.Attachments, value.Models))
		{
			ReleaseDecorationItem(item.Uid);
			PartEntries.Remove(item.Item);
		}
	}

	private void ClearParts()
	{
		int[] array = NoLinq.ToArray<int>((IEnumerable<int>)PartGroups.Keys);
		foreach (int partTypeId in array)
		{
			RemovePart(partTypeId);
		}
		RestorePresetMeshes();
	}

	internal override bool ShouldUnhideSubMeshOnEquip()
	{
		return false;
	}

	public override void OnDecorationMeshSelected(DecorationItem item)
	{
		USkeletalMeshComponent meshComp = item.MeshComp;
		if (PartEntries.TryGetValue(item, out PartEntry value) && item.UsesSubMesh() && meshComp != null && ((UnrealObject)meshComp).IsValid())
		{
			value.MeshBeforeLoad = ((USkinnedMeshComponent)meshComp).SkeletalMesh;
			OriginalPresetMeshes.TryAdd(meshComp, ((USkinnedMeshComponent)meshComp).SkeletalMesh);
		}
	}

	private void RestoreUnusedPresetMeshes()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (PartEntry value in PartEntries.Values)
		{
			string text = ResolveDecorationConfig(value.ModelId)?.SubMeshName;
			if (!string.IsNullOrEmpty(text))
			{
				hashSet.Add(text);
			}
		}
		RestorePresetMeshes(hashSet);
	}

	private void RestorePresetMeshes(HashSet<string>? retainedNames = null)
	{
		KeyValuePair<USkeletalMeshComponent, USkeletalMesh>[] array = NoLinq.ToArray<KeyValuePair<USkeletalMeshComponent, USkeletalMesh>>((IEnumerable<KeyValuePair<USkeletalMeshComponent, USkeletalMesh>>)OriginalPresetMeshes);
		for (int i = 0; i < array.Length; i++)
		{
			var (val3, val4) = array[i];
			if (!((UnrealObject)val3).IsValid() || retainedNames == null || !retainedNames.Contains(((UnrealUObject)val3).GetName()))
			{
				OriginalPresetMeshes.Remove(val3);
				if (((UnrealObject)val3).IsValid())
				{
					((USkinnedMeshComponent)val3).SetSkeletalMesh((val4 != null && ((UnrealObject)val4).IsValid()) ? val4 : null, true);
				}
			}
		}
	}

	private void ApplyDye(PartEntry entry)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		int[] array = ((entry.Group.Param.ChromaId == 0) ? entry.Group.Param.ZoneColors : null);
		if (array == null)
		{
			RemoveDye(entry);
		}
		else
		{
			if (!IsPartMeshRegistered(entry))
			{
				return;
			}
			array = MechaSystemUtil.GetPartMaterialZoneColors(entry.Group.Param.PartId, array);
			CharRenderingComponent renderComp = RenderComp;
			CharMaterialContainerV2 charMaterialContainerV = renderComp.GetComponent(13) as CharMaterialContainerV2;
			for (int i = 0; i < 4; i++)
			{
				FLinearColor val;
				if (i >= array.Length)
				{
					val = FLinearColor.White;
				}
				else
				{
					FLinearColor dyeColorValue = MechaSystemUtil.GetDyeColorValue(array[i]);
					FColor val2 = dyeColorValue.ToFColor(true);
					val = val2.ReinterpretAsLinear();
				}
				FLinearColor val3 = val;
				FName val4 = new FName(i + "_DyeColor");
				if (renderComp.UseMaterialContainerV2 && charMaterialContainerV != null)
				{
					charMaterialContainerV.SetColorUpdateParamPermanentCustom(val4, val3, FName.op_Implicit(entry.BodyName), (EKuroCharSlotSpecifiedType)0);
				}
				else
				{
					SetLegacyDye(entry, val4, val3, remove: false);
				}
			}
			entry.DyeApplied = true;
		}
	}

	private void RemoveDye(PartEntry entry)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		bool dyeApplied = entry.DyeApplied;
		entry.DyeApplied = false;
		if (!dyeApplied || !IsPartMeshRegistered(entry))
		{
			return;
		}
		CharRenderingComponent renderComp = RenderComp;
		CharMaterialContainerV2 charMaterialContainerV = renderComp.GetComponent(13) as CharMaterialContainerV2;
		for (int i = 0; i < 4; i++)
		{
			FName val = new FName(i + "_DyeColor");
			if (renderComp.UseMaterialContainerV2 && charMaterialContainerV != null)
			{
				charMaterialContainerV.RemoveColorUpdateParamPermanentCustom(val, FName.op_Implicit(entry.BodyName), (EKuroCharSlotSpecifiedType)0);
			}
			else
			{
				SetLegacyDye(entry, val, FLinearColor.White, remove: true);
			}
		}
	}

	private void SetLegacyDye(PartEntry entry, FName parameterName, FLinearColor color, bool remove)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		CharBodyInfo value = default;
		if (!(RenderComp?.GetComponent(1) is CharMaterialContainer { AllBodyInfoList: var allBodyInfoList } charMaterialContainer) || allBodyInfoList?.TryGetValue(entry.BodyName, out value) != true)
		{
			return;
		}
		if (remove)
		{
			value.RevertColor(parameterName, ECharacterSlotSpecifiedType.All);
		}
		else
		{
			value.SetColor(parameterName, color, ECharacterSlotSpecifiedType.All);
		}
		if (value.MaterialSlotList != null)
		{
			CharMaterialSlot[] materialSlotList = value.MaterialSlotList;
			foreach (CharMaterialSlot charMaterialSlot in materialSlotList)
			{
				if (charMaterialSlot.ReplaceMaterialArray == null)
				{
					continue;
				}
				foreach (UMaterialInstanceDynamic item in charMaterialSlot.ReplaceMaterialArray)
				{
					item.SetVectorParameterValue(parameterName, color);
				}
			}
		}
		charMaterialContainer.MarkForceUpdateThisFrame();
	}

	private void RefreshPartPaint(PartEntry entry)
	{
		if (entry.IsAttachment || entry.BodyName.Length == 0)
		{
			return;
		}
		string partDefaultMaterialPath = MechaSystemUtil.GetPartDefaultMaterialPath(entry.Group.Param.PartId);
		if (NeedsMaterialLoad(entry.DefaultMaterial, partDefaultMaterialPath))
		{
			ClearMaterial(entry.ChromaMaterial);
			ApplyDye(entry);
			LoadMaterial(entry, entry.DefaultMaterial, partDefaultMaterialPath, () =>
			{
				RefreshChroma(entry);
			});
		}
		else if (entry.DefaultMaterial.IsLoading)
		{
			ApplyDye(entry);
		}
		else
		{
			RefreshChroma(entry);
		}
	}

	private void RefreshChroma(PartEntry entry)
	{
		int chromaId = entry.Group.Param.ChromaId;
		string path = ((chromaId == 0) ? string.Empty : MechaSystemUtil.GetChromaMaterialPath(chromaId));
		if (NeedsMaterialLoad(entry.ChromaMaterial, path))
		{
			if (chromaId != 0)
			{
				RemoveDye(entry);
			}
			LoadMaterial(entry, entry.ChromaMaterial, path, () =>
			{
				ApplyDye(entry);
			});
		}
		else
		{
			ApplyDye(entry);
		}
	}

	private static bool NeedsMaterialLoad(MaterialState state, string path)
	{
		if (!(state.Path != path))
		{
			if (path.Length > 0 && !state.IsLoading)
			{
				return !IsMaterialCurrent(state);
			}
			return false;
		}
		return true;
	}

	private void LoadMaterial(PartEntry entry, MaterialState state, string path, Action onLoaded)
	{
		ClearMaterial(state);
		state.Path = path;
		if (path.Length == 0)
		{
			onLoaded();
			return;
		}
		state.IsLoading = true;
		long version = state.Version;
		bool completed = false;
		int num = ResourceSystem.Instance.LoadAsync<UObject>(path, (Action<UObject, string>)((UObject? asset, string _) =>
		{
			completed = true;
			if (state.Version == version)
			{
				state.RequestId = -1;
				state.IsLoading = false;
				CharRenderingComponent renderComp = RenderComp;
				USkeletalMeshComponent meshComp = entry.Item.MeshComp;
				if (renderComp != null && ((UnrealObject)renderComp).IsValid() && meshComp != null && ((UnrealObject)meshComp).IsValid())
				{
					if (renderComp.GetSkeletalMeshComponent(entry.BodyName) != meshComp)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
						buffer[1] = ("PartId", entry.Group.Param.PartId);
						buffer[2] = ("BodyName", entry.BodyName);
						buffer[3] = ("Path", path);
						instance.Error((ELogModule)357, (ELogAuthor)43, "[MechaOutlook] 材质目标网格未登记", (ReadOnlySpan<(string, object)>)buffer);
						onLoaded();
					}
					else
					{
						UObject val = CreateScopedMaterial(asset, entry.BodyName);
						if (val == null)
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
							buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
							buffer2[1] = ("PartId", entry.Group.Param.PartId);
							buffer2[2] = ("Path", path);
							instance2.Error((ELogModule)357, (ELogAuthor)43, "[MechaOutlook] 材质控制器加载或复制失败", (ReadOnlySpan<(string, object)>)buffer2);
							onLoaded();
						}
						else
						{
							int handle = ((val is PD_CharacterControllerDataGroup_C) ? ((int)renderComp.AddMaterialControllerDataGroupWithAnimObject(val, meshComp)) : ((int)renderComp.AddMaterialControllerDataWithAnimObject(val, meshComp)));
							if (state.Version != version)
							{
								RemoveMaterialHandle(renderComp, handle, val);
							}
							else
							{
								state.Data = val;
								state.Rendering = renderComp;
								state.Handle = handle;
								onLoaded();
							}
						}
					}
				}
			}
		}), 100, "js_undefined");
		if (!completed)
		{
			if (state.Version == version)
			{
				state.RequestId = num;
			}
			else if (num != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
		}
	}

	private UObject? CreateScopedMaterial(UObject? source, string bodyName)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter tsBaseCharacter = ActorComp?.Actor;
		if (source == null || !((UnrealObject)source).IsValid() || tsBaseCharacter == null)
		{
			return null;
		}
		if (source is PD_CharacterControllerData_C source2)
		{
			return (UObject?)(object)CreateScopedMaterialData(source2, (UObject)(object)tsBaseCharacter, bodyName);
		}
		if (!(source is PD_CharacterControllerDataGroup_C pD_CharacterControllerDataGroup_C))
		{
			return null;
		}
		PD_CharacterControllerDataGroup_C pD_CharacterControllerDataGroup_C2 = UObjectGlobals.DuplicateObject<PD_CharacterControllerDataGroup_C>(pD_CharacterControllerDataGroup_C, (UnrealUObject)(object)tsBaseCharacter);
		if (pD_CharacterControllerDataGroup_C2 == null)
		{
			return null;
		}
		pD_CharacterControllerDataGroup_C2.CleanOriginEffect = false;
		TMap<PD_CharacterControllerData_C, float> val = new TMap<PD_CharacterControllerData_C, float>();
		Enumerator<PD_CharacterControllerData_C, float> enumerator = pD_CharacterControllerDataGroup_C.DataMap.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<PD_CharacterControllerData_C, float> current = enumerator.Current;
				PD_CharacterControllerData_C pD_CharacterControllerData_C = CreateScopedMaterialData(current.Key, (UObject)(object)tsBaseCharacter, bodyName);
				if (pD_CharacterControllerData_C == null)
				{
					return null;
				}
				val.Add(pD_CharacterControllerData_C, current.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		pD_CharacterControllerDataGroup_C2.DataMap = val;
		return (UObject?)(object)pD_CharacterControllerDataGroup_C2;
	}

	private static PD_CharacterControllerData_C? CreateScopedMaterialData(PD_CharacterControllerData_C source, UObject outer, string bodyName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		PD_CharacterControllerData_C pD_CharacterControllerData_C = UObjectGlobals.DuplicateObject<PD_CharacterControllerData_C>(source, (UnrealUObject)(object)outer);
		if (pD_CharacterControllerData_C == null)
		{
			return null;
		}
		TArray<FName> val = new TArray<FName>();
		val.Add(new FName(bodyName));
		pD_CharacterControllerData_C.SpecifiedBodyType = TEnumAsByte<ECharacterBodySpecifiedType>.op_Implicit(ECharacterBodySpecifiedType.External);
		((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).ExtraBodyNames = val;
		((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).CleanOriginEffect = false;
		((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).NeverBeCleanedByOthers = true;
		pD_CharacterControllerData_C.HiddenAfterEffect = false;
		((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).bAllowMaterialUnreverted = false;
		pD_CharacterControllerData_C.OnlyApplyOnLocalPlayer = false;
		pD_CharacterControllerData_C.NeverApplyOnLocalPlayer = false;
		pD_CharacterControllerData_C.ForceUpdateOnAdd = true;
		((UKuroMaterialControllerDataAsset)pD_CharacterControllerData_C).ResetDataCache(true);
		return pD_CharacterControllerData_C;
	}

	private void ClearMaterial(MaterialState state)
	{
		state.Version++;
		int requestId = state.RequestId;
		int handle = state.Handle;
		UObject data = state.Data;
		CharRenderingComponent rendering = state.Rendering;
		state.RequestId = -1;
		state.Handle = -1;
		state.IsLoading = false;
		state.Path = string.Empty;
		state.Data = null;
		state.Rendering = null;
		if (requestId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(requestId);
		}
		if (rendering != null && ((UnrealObject)rendering).IsValid() && data != null)
		{
			RemoveMaterialHandle(rendering, handle, data);
		}
	}

	private static bool IsMaterialCurrent(MaterialState state)
	{
		CharRenderingComponent? rendering = state.Rendering;
		if (rendering != null && ((UnrealObject)rendering).IsValid() && state.Data != null)
		{
			return IsMaterialHandleCurrent(state.Rendering, state.Handle, state.Data);
		}
		return false;
	}

	private static bool IsMaterialHandleCurrent(CharRenderingComponent rendering, int handle, UObject data)
	{
		if (handle < 0)
		{
			return false;
		}
		if (data is PD_CharacterControllerDataGroup_C)
		{
			Dictionary<int, CharMaterialControlRuntimeDataGroup>? allMaterialControlRuntimeDataGroupMap = rendering.AllMaterialControlRuntimeDataGroupMap;
			if (allMaterialControlRuntimeDataGroupMap != null && allMaterialControlRuntimeDataGroupMap.TryGetValue(handle, out CharMaterialControlRuntimeDataGroup value) && !value.IsDead)
			{
				return (object)value.DataGroup == data;
			}
			return false;
		}
		if (rendering.UseMaterialContainerV2)
		{
			return (rendering.GetComponent(14) as CharMaterialControllerV2)?.IsMaterialControllerDataCurrent(handle, data) ?? false;
		}
		CharMaterialController obj = rendering.GetComponent(2) as CharMaterialController;
		CharMaterialControlRuntimeData value2 = default;
		if (obj != null && obj.AllMaterialControlRuntimeDataMap?.TryGetValue(handle, out value2) == true)
		{
			return (object)value2.DataCache?.Data == data;
		}
		return false;
	}

	private static void RemoveMaterialHandle(CharRenderingComponent rendering, int handle, UObject data)
	{
		if (IsMaterialHandleCurrent(rendering, handle, data))
		{
			if (data is PD_CharacterControllerDataGroup_C)
			{
				rendering.RemoveMaterialControllerDataGroup(handle);
			}
			else
			{
				rendering.RemoveMaterialControllerData(handle);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaOutlookComponent mechaOutlookComponent = (MechaOutlookComponent)(object)componentTemplate;
		if (mechaOutlookComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (mechaOutlookComponent.RenderComp == null)
		{
			RenderComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RenderComp), "RenderComp"))
		{
			return false;
		}
		if (mechaOutlookComponent.SuitSnapshot == null)
		{
			SuitSnapshot = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SuitSnapshot), "SuitSnapshot"))
		{
			return false;
		}
		IsReady = mechaOutlookComponent.IsReady;
		DecorationIndex = mechaOutlookComponent.DecorationIndex;
		if (mechaOutlookComponent.PartGroups != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartGroups), "PartGroups"))
		{
			return false;
		}
		if (mechaOutlookComponent.PartEntries != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartEntries), "PartEntries"))
		{
			return false;
		}
		if (mechaOutlookComponent.OriginalPresetMeshes != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OriginalPresetMeshes), "OriginalPresetMeshes"))
		{
			return false;
		}
		return true;
	}
}
