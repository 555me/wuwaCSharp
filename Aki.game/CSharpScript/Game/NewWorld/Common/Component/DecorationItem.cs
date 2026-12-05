using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class DecorationItem
{
	[StaticVariableRuleIgnore]
	private static Transform tmpTrans = Transform.Create();

	private UeSkeletalTickManageComponent? UeSkelTickMgrComp;

	public USkeletalMeshComponent? MeshComp;

	private int CurrentConfigId;

	private bool Visible = true;

	private bool RequireVisible = true;

	private BaseTagComponent? TagComp;

	public Dictionary<int, bool> DisplayTags = new Dictionary<int, bool>();

	public Dictionary<int, bool> HideTags = new Dictionary<int, bool>();

	private bool CurrentUseStaticMesh;

	private UStaticMeshComponent? StaticMeshComp;

	private List<int>? SpawnEffectHandleList;

	public BaseOutlookComponent Owner { get; set; }

	public USkeletalMeshComponent ParentMesh { get; set; }

	public int Index { get; set; }

	protected bool AlwaysUpdate { get; set; }

	protected bool NeedDelayShow { get; set; }

	public DecorationItem(BaseOutlookComponent owner, USkeletalMeshComponent parentMesh, int index, bool alwaysUpdate, bool needDelayShow)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		ParentMesh = parentMesh;
		Index = index;
		AlwaysUpdate = alwaysUpdate;
		NeedDelayShow = needDelayShow;
		TagComp = ((EntityComponent)Owner).Entity.GetComponent<BaseTagComponent>();
		UeSkelTickMgrComp = ((EntityComponent)Owner).Entity.GetComponent<UeSkeletalTickManageComponent>();
		AActor owner2 = ((UActorComponent)ParentMesh).GetOwner();
		TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass());
		FTransform val2 = new FTransform();
		UActorComponent val3 = owner2.AddComponentByClass(val, false, ref val2, false, new FName("Dec" + Index));
		MeshComp = (USkeletalMeshComponent?)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
		((UActorComponent)MeshComp).SetComponentTickEnabled(false);
		((USceneComponent)MeshComp).K2_AttachToComponent((USceneComponent)(object)ParentMesh, FNameUtil.NONE, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		UeSkelTickMgrComp?.AddOrRefreshSkeletalMeshComponent(MeshComp);
		UeSkelTickMgrComp?.EnableOrDisableSkelTick(MeshComp, enable: false);
	}

	private void ResetMeshAnimationState()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (MeshComp != null && ((UnrealObject)MeshComp).IsValid())
		{
			UKuroAnimLibrary.EndAnimNotifyStates(MeshComp.GetAnimInstance());
			((UActorComponent)MeshComp).SetComponentTickEnabled(false);
			MeshComp.SetAnimClass(default(UClassStackOnlyPtr));
			((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
			((USceneComponent)MeshComp).SetVisibility(false, false);
		}
	}

	public bool SetDecorationId(int newId)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
		buffer[1] = ("Index", Index);
		buffer[2] = ("From", CurrentConfigId);
		buffer[3] = ("To", newId);
		instance.Info((ELogModule)329, (ELogAuthor)6, "[Decoration] Equip Decoration", (ReadOnlySpan<(string, object)>)buffer);
		if (CurrentConfigId == newId)
		{
			return true;
		}
		if (MeshComp == null)
		{
			return false;
		}
		CurrentConfigId = newId;
		if (newId == 0)
		{
			DisableSkeletalMesh();
			return true;
		}
		SDecorationConfig modelConfig = DataTableUtil.GetDataTableRowFromName<SDecorationConfig>(EDataTable.DecorationConfig, newId.ToString());
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer2[1] = ("Id", newId);
			buffer2[2] = ("DecConfigId", newId);
			instance2.Error((ELogModule)329, (ELogAuthor)6, "[Decoration] Equip Decoration Error. 缺失DT配置", (ReadOnlySpan<(string, object)>)buffer2);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		RequireVisible = true;
		DestroyEffects();
		AddTagsListenerInMap(DisplayTags, newId, modelConfig.DisplayTags.GameplayTags);
		AddTagsListenerInMap(HideTags, newId, modelConfig.HideTags.GameplayTags);
		Visible = ComputeFinalVisible();
		if (modelConfig.UseStaticMesh)
		{
			return SetStaticDecorationId(newId, modelConfig);
		}
		CurrentUseStaticMesh = false;
		ClearStaticMeshComponent();
		string text = ((FSoftObjectPtr)modelConfig.SkeletalMesh).ToAssetPathName();
		if (string.IsNullOrEmpty(text))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer3[1] = ("Id", newId);
			instance3.Error((ELogModule)329, (ELogAuthor)43, "[Decoration] Equip Decoration Error. SkeletalMesh路径为空", (ReadOnlySpan<(string, object)>)buffer3);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		ResourceSystem.Instance.LoadAsync<USkeletalMesh>(text, (Action<USkeletalMesh, string>)((USkeletalMesh? skelMesh, string _) =>
		{
			OnMeshLoaded(skelMesh, newId, modelConfig);
		}), 100, "js_undefined");
		return CurrentConfigId == newId;
	}

	private void OnMeshLoaded(USkeletalMesh? skelMesh, int newId, SDecorationConfig modelConfig)
	{
		if (MeshComp == null || !((UnrealObject)MeshComp).IsValid())
		{
			if (CurrentConfigId == newId)
			{
				CurrentConfigId = 0;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer[1] = ("Id", newId);
			instance.Warn((ELogModule)329, (ELogAuthor)43, "[Decoration] Mesh Load Finished but MeshComp is invalid, skip", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			if (CurrentConfigId != newId)
			{
				return;
			}
			if (skelMesh == null || !((UnrealObject)skelMesh).IsValid())
			{
				CurrentConfigId = 0;
				DisableSkeletalMesh();
				return;
			}
			ResetMeshAnimationState();
			((USkinnedMeshComponent)MeshComp).SetSkeletalMesh(skelMesh, true);
			bool finalVisible = ComputeFinalVisible();
			if (modelConfig.SetMasterFollow)
			{
				ApplyMasterFollow(newId, modelConfig, finalVisible);
			}
			else
			{
				ApplyIndependentAttach(newId, modelConfig, finalVisible);
			}
		}
	}

	private void ApplyMasterFollow(int newId, SDecorationConfig modelConfig, bool finalVisible)
	{
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent subMeshComponent = GetSubMeshComponent(modelConfig.SubMeshName);
		if (subMeshComponent == null || !((UnrealObject)subMeshComponent).IsValid() || subMeshComponent == MeshComp || ((USkinnedMeshComponent)subMeshComponent).SkeletalMesh == null || !((UnrealObject)((USkinnedMeshComponent)subMeshComponent).SkeletalMesh).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer[1] = ("Id", newId);
			buffer[2] = ("SubMeshName", modelConfig.SubMeshName);
			buffer[3] = ("MasterValid", subMeshComponent != null && ((UnrealObject)subMeshComponent).IsValid());
			buffer[4] = ("MasterSkeletalMeshValid", ((subMeshComponent != null) ? ((USkinnedMeshComponent)subMeshComponent).SkeletalMesh : null) != null && ((UnrealObject)((USkinnedMeshComponent)subMeshComponent).SkeletalMesh).IsValid());
			buffer[5] = ("SameAsSelf", subMeshComponent == MeshComp);
			instance.Error((ELogModule)329, (ELogAuthor)43, "[Decoration] SetMasterFollow 失败: master 无效或缺少 SkeletalMesh", (ReadOnlySpan<(string, object)>)buffer);
			((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
			SpawnEffects(newId, modelConfig, finalVisible);
			ApplyPresentationVisibility("SetDecorationId.SetMasterFollow.Fallback", finalVisible);
		}
		else
		{
			((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)(object)subMeshComponent, true);
			((UActorComponent)MeshComp).SetComponentTickEnabled(true);
			((USceneComponent)MeshComp).K2_AttachToComponent((USceneComponent)(object)subMeshComponent, FNameUtil.NONE, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			SpawnEffects(newId, modelConfig, finalVisible);
			ApplyPresentationVisibility("SetDecorationId.SetMasterFollow", finalVisible);
		}
	}

	private void ApplyIndependentAttach(int newId, SDecorationConfig modelConfig, bool finalVisible)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
		string text = ((FSoftObjectPtr)modelConfig.AnimBlueprint).ToAssetPathName();
		if (!string.IsNullOrEmpty(text))
		{
			ResourceSystem.Instance.LoadAsync<UClass>(text, (Action<UClass, string>)((UClass? abpClass, string _) =>
			{
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				if (CurrentConfigId == newId)
				{
					MeshComp.SetAnimClass(abpClass.ClassStackOnlyPtr);
					((UActorComponent)MeshComp).SetComponentTickEnabled(Visible);
				}
			}), 100, "js_undefined");
		}
		else
		{
			((UActorComponent)MeshComp).SetComponentTickEnabled(finalVisible);
		}
		FName val = ((modelConfig.AttachSocket.Num() > 0) ? modelConfig.AttachSocket.Get(0) : FNameUtil.NONE);
		((USceneComponent)MeshComp).K2_AttachToComponent((USceneComponent)(object)ParentMesh, val, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		ApplyAttachTransform((USceneComponent)(object)MeshComp, modelConfig);
		SpawnEffects(newId, modelConfig, finalVisible);
		ApplyPresentationVisibility("SetDecorationId", finalVisible);
	}

	private void ApplyAttachTransform(USceneComponent meshComp, SDecorationConfig modelConfig)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (modelConfig.AttachTrans.Num() > 0)
		{
			int num = 0;
			int skinId = Owner.GetSkinId();
			int num2 = default;
			if (skinId > 0 && modelConfig.SkinAttachTrans != null && modelConfig.SkinAttachTrans.TryGetValue(skinId, ref num2) && num2 < modelConfig.AttachTrans.Num())
			{
				num = num2;
			}
			Transform val = tmpTrans;
			FTransform val2 = modelConfig.AttachTrans.Get(num);
			val.FromUeTransform(ref val2);
		}
		else
		{
			tmpTrans.SetLocation((IVector)(object)Vector.ZeroVectorProxy);
			tmpTrans.SetRotation((IQuat)(object)Quat.IdentityProxy);
			tmpTrans.SetScale3D((IVector)(object)Vector.OneVectorProxy);
		}
		FHitResult val3 = new FHitResult();
		FTransformDouble val4 = tmpTrans.ToUeTransform();
		meshComp.D_K2_SetRelativeTransform(ref val4, false, ref val3, false);
	}

	private void DisableSkeletalMesh()
	{
		if (MeshComp != null)
		{
			DestroyEffects();
			SetVisible(visible: false, "DisableSkeletalMesh");
			RemoveTagsListenerInMap(DisplayTags);
			RemoveTagsListenerInMap(HideTags);
			ResetMeshAnimationState();
			USkeletalMeshComponent? meshComp = MeshComp;
			if (meshComp != null)
			{
				((USkinnedMeshComponent)meshComp).SetSkeletalMesh((USkeletalMesh)null, true);
			}
			ClearStaticMeshComponent();
			CurrentUseStaticMesh = false;
			UeSkelTickMgrComp?.AddOrRefreshSkeletalMeshComponent(MeshComp);
			UeSkelTickMgrComp?.EnableOrDisableSkelTick(MeshComp, enable: false);
		}
	}

	private bool CheckHasTagInMap(Dictionary<int, bool> map, bool zero)
	{
		if (map.Count == 0)
		{
			return zero;
		}
		foreach (KeyValuePair<int, bool> item in map)
		{
			if (item.Value)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckHasTag()
	{
		if (CheckHasTagInMap(DisplayTags, zero: true))
		{
			return !CheckHasTagInMap(HideTags, zero: false);
		}
		return false;
	}

	private void AddTagsListenerInMap(Dictionary<int, bool> map, int id, TArray<FGameplayTag> gameplayTags)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (TagComp == null)
		{
			return;
		}
		RemoveTagsListenerInMap(map);
		for (int i = 0; i < gameplayTags.Num(); i++)
		{
			FGameplayTag val = gameplayTags.Get(i);
			if (GameplayTagExtensions.TagId(val) != 0 && !map.ContainsKey(GameplayTagExtensions.TagId(val)))
			{
				map[GameplayTagExtensions.TagId(val)] = TagComp.HasTag(GameplayTagExtensions.TagId(val));
				TagComp.ListenForTagAddOrRemove(GameplayTagExtensions.TagId(val), SetDecorationDisplay);
			}
		}
	}

	private void RemoveTagsListenerInMap(Dictionary<int, bool> map)
	{
		foreach (KeyValuePair<int, bool> item in map)
		{
			TagComp?.RemoveTagAddOrRemoveListener(item.Key, SetDecorationDisplay);
		}
		map.Clear();
	}

	private void DestroyEffects()
	{
		if (SpawnEffectHandleList == null)
		{
			return;
		}
		foreach (int spawnEffectHandle in SpawnEffectHandleList)
		{
			EffectSystem.Instance.StopEffectById(spawnEffectHandle, "[Decoration] SpawnEffects", immediately: true);
		}
		SpawnEffectHandleList = null;
	}

	private void DisplayEffects(bool display)
	{
		if (SpawnEffectHandleList == null)
		{
			return;
		}
		foreach (int spawnEffectHandle in SpawnEffectHandleList)
		{
			EffectSystem.Instance.SetEffectHidden(spawnEffectHandle, !display, "[Decoration] SetVisible");
		}
	}

	private void SpawnEffects(int id, SDecorationConfig modelConfig, bool visible)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		if (modelConfig.Effects.Num() <= 0 || MeshComp == null)
		{
			return;
		}
		for (int i = 0; i < modelConfig.Effects.Num(); i++)
		{
			SDecorationConfig_Effect sDecorationConfig_Effect = modelConfig.Effects.Get(i);
			string text = ((FSoftObjectPtr)sDecorationConfig_Effect.EffectData).ToAssetPathName();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			EffectSystem instance = EffectSystem.Instance;
			UWorld? world = GlobalData.World;
			FTransform effectTrans = sDecorationConfig_Effect.EffectTrans;
			int num = instance.SpawnEffect((UObject?)(object)world, new Nullable(new FTransformDouble(ref effectTrans)), text, "[Decoration] SpawnEffects", new EffectContext(null, (UObject?)(object)MeshComp));
			if (EffectSystem.Instance.IsValid(num))
			{
				if (SpawnEffectHandleList == null)
				{
					SpawnEffectHandleList = new List<int>();
				}
				SpawnEffectHandleList.Add(num);
				EffectSystem.Instance.GetEffectActor(num).K2_AttachToComponent((USceneComponent?)(object)MeshComp, FNameUtil.GetDynamicFName(sDecorationConfig_Effect.EffectSocketName), (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, bWeldSimulatedBodies: false);
				if (!visible)
				{
					EffectSystem.Instance.SetEffectHidden(num, bHidden: true, "[Decoration] SpawnEffectsInitHidden");
				}
			}
		}
		DisplayEffects(visible);
	}

	private void SetDecorationDisplay(int tagId, bool tagExist)
	{
		if (DisplayTags.ContainsKey(tagId))
		{
			DisplayTags[tagId] = tagExist;
		}
		if (HideTags.ContainsKey(tagId))
		{
			HideTags[tagId] = tagExist;
		}
		RefreshVisibility("TagChangeExist");
	}

	public void SetVisible(bool visible, string reason)
	{
		RequireVisible = visible;
		if (visible)
		{
			RefreshVisibility(reason);
		}
		else
		{
			ApplyPresentationVisibility(reason, visible: false);
		}
	}

	private bool ComputeFinalVisible()
	{
		if (RequireVisible && CheckHasTag())
		{
			return IsActive();
		}
		return false;
	}

	public void RefreshVisibility(string reason, bool force = false)
	{
		bool flag = CheckHasTag();
		bool flag2 = IsActive();
		bool flag3 = RequireVisible & flag & flag2;
		if (Visible != flag3 || force)
		{
			ApplyPresentationVisibility(reason, flag3);
		}
	}

	private void ApplyPresentationVisibility(string reason, bool visible)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		Visible = visible;
		if (CurrentUseStaticMesh)
		{
			if (NeedDelayShow && Visible)
			{
				TimerSystem.Instance.Next((TTimerAction)((float _) =>
				{
					UStaticMeshComponent? staticMeshComp2 = StaticMeshComp;
					if (staticMeshComp2 != null)
					{
						((USceneComponent)staticMeshComp2).SetVisibility(Visible, false);
					}
					DisplayEffects(Visible);
				}), (Stat)null, (string)null);
			}
			else
			{
				UStaticMeshComponent? staticMeshComp = StaticMeshComp;
				if (staticMeshComp != null)
				{
					((USceneComponent)staticMeshComp).SetVisibility(Visible, false);
				}
				DisplayEffects(Visible);
			}
			return;
		}
		USkeletalMeshComponent? meshComp = MeshComp;
		UKuroAnimLibrary.EndAnimNotifyStates((meshComp != null) ? meshComp.GetAnimInstance() : null);
		if (AlwaysUpdate)
		{
			USkeletalMeshComponent? meshComp2 = MeshComp;
			if (meshComp2 != null)
			{
				((USceneComponent)meshComp2).SetVisibility(Visible, false);
			}
			DisplayEffects(Visible);
			return;
		}
		USkeletalMeshComponent? meshComp3 = MeshComp;
		if (((meshComp3 != null) ? ((USkinnedMeshComponent)meshComp3).SkeletalMesh : null) != null)
		{
			UeSkelTickMgrComp?.AddOrRefreshSkeletalMeshComponent(MeshComp);
			UeSkelTickMgrComp?.EnableOrDisableSkelTick(MeshComp, Visible);
		}
		if (NeedDelayShow && Visible)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				USkeletalMeshComponent? meshComp5 = MeshComp;
				if (meshComp5 != null)
				{
					((USceneComponent)meshComp5).SetVisibility(Visible, false);
				}
				DisplayEffects(Visible);
			}), (Stat)null, (string)null);
		}
		else
		{
			USkeletalMeshComponent? meshComp4 = MeshComp;
			if (meshComp4 != null)
			{
				((USceneComponent)meshComp4).SetVisibility(Visible, false);
			}
			DisplayEffects(Visible);
		}
	}

	private bool IsActive()
	{
		if (ParentMesh == null)
		{
			return false;
		}
		if (((EntityComponent)Owner).Active)
		{
			return ((EntityComponent)Owner).Entity.Active;
		}
		return false;
	}

	private bool SetStaticDecorationId(int newId, SDecorationConfig modelConfig)
	{
		string text = ((FSoftObjectPtr)modelConfig.StaticMesh).ToAssetPathName();
		if (string.IsNullOrEmpty(text))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer[1] = ("Id", newId);
			instance.Error((ELogModule)329, (ELogAuthor)43, "[Decoration] Equip Decoration Error. StaticMesh路径为空", (ReadOnlySpan<(string, object)>)buffer);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		CurrentUseStaticMesh = true;
		ResetMeshAnimationState();
		USkeletalMeshComponent? meshComp = MeshComp;
		if (meshComp != null)
		{
			((USkinnedMeshComponent)meshComp).SetSkeletalMesh((USkeletalMesh)null, true);
		}
		ResourceSystem.Instance.LoadAsync<UStaticMesh>(text, (Action<UStaticMesh, string>)((UStaticMesh? staticMesh, string _) =>
		{
			OnStaticMeshLoaded(staticMesh, newId, modelConfig);
		}), 100, "js_undefined");
		return CurrentConfigId == newId;
	}

	private void OnStaticMeshLoaded(UStaticMesh? staticMesh, int newId, SDecorationConfig modelConfig)
	{
		if (CurrentConfigId != newId || !CurrentUseStaticMesh)
		{
			return;
		}
		if (staticMesh == null || !((UnrealObject)staticMesh).IsValid())
		{
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return;
		}
		UStaticMeshComponent val = EnsureStaticMeshComponent();
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer[1] = ("Id", newId);
			instance.Warn((ELogModule)329, (ELogAuthor)43, "[Decoration] StaticMesh Load Finished but StaticMeshComp is invalid, skip", (ReadOnlySpan<(string, object)>)buffer);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
		}
		else
		{
			val.SetStaticMesh(staticMesh);
			ApplyStaticIndependentAttach(newId, modelConfig, ComputeFinalVisible());
		}
	}

	private UStaticMeshComponent? EnsureStaticMeshComponent()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (StaticMeshComp != null && ((UnrealObject)StaticMeshComp).IsValid())
		{
			return StaticMeshComp;
		}
		AActor owner = ((UActorComponent)ParentMesh).GetOwner();
		TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UStaticMeshComponent.StaticClass());
		FTransform val2 = new FTransform();
		UActorComponent val3 = owner.AddComponentByClass(val, false, ref val2, false, new FName("DecStatic" + Index));
		StaticMeshComp = (UStaticMeshComponent?)(object)((val3 is UStaticMeshComponent) ? val3 : null);
		if (StaticMeshComp == null)
		{
			return null;
		}
		((UActorComponent)StaticMeshComp).SetComponentTickEnabled(false);
		((USceneComponent)StaticMeshComp).K2_AttachToComponent((USceneComponent)(object)ParentMesh, FNameUtil.NONE, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
		return StaticMeshComp;
	}

	private void ApplyStaticIndependentAttach(int newId, SDecorationConfig modelConfig, bool finalVisible)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UStaticMeshComponent val = EnsureStaticMeshComponent();
		if (val != null)
		{
			FName val2 = ((modelConfig.AttachSocket.Num() > 0) ? modelConfig.AttachSocket.Get(0) : FNameUtil.NONE);
			((USceneComponent)val).K2_AttachToComponent((USceneComponent)(object)ParentMesh, val2, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			ApplyAttachTransform((USceneComponent)(object)val, modelConfig);
			ApplyPresentationVisibility("SetDecorationId.StaticMesh", finalVisible);
		}
	}

	private void ClearStaticMeshComponent()
	{
		if (StaticMeshComp != null && ((UnrealObject)StaticMeshComp).IsValid())
		{
			StaticMeshComp.SetStaticMesh((UStaticMesh)null);
			((USceneComponent)StaticMeshComp).SetVisibility(false, false);
		}
	}

	private USkeletalMeshComponent? GetSubMeshComponent(string mesh)
	{
		USkeletalMeshComponent parentMesh = ParentMesh;
		if (parentMesh == null || !((UnrealObject)parentMesh).IsValid())
		{
			return null;
		}
		if (((UActorComponent)ParentMesh).GetOwner() == null || mesh.Length == 0)
		{
			return ParentMesh;
		}
		TArray<USceneComponent> val = new TArray<USceneComponent>();
		((USceneComponent)ParentMesh).GetChildrenComponents(true, ref val);
		TArray<USceneComponent> val2 = val;
		int num = val2.Num();
		for (int i = 0; i < num; i++)
		{
			USceneComponent val3 = val2.Get(i);
			string name = ((UnrealUObject)val3).GetName();
			USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
			if (val4 != null && name == mesh)
			{
				return val4;
			}
		}
		return ParentMesh;
	}

	public void Clear()
	{
		_ = CurrentConfigId;
		DestroyEffects();
		RemoveTagsListenerInMap(DisplayTags);
		RemoveTagsListenerInMap(HideTags);
		ResetMeshAnimationState();
		USkeletalMeshComponent? meshComp = MeshComp;
		if (meshComp != null)
		{
			((USkinnedMeshComponent)meshComp).SetSkeletalMesh((USkeletalMesh)null, true);
		}
		ClearStaticMeshComponent();
		CurrentConfigId = 0;
		CurrentUseStaticMesh = false;
		Visible = false;
		RequireVisible = false;
	}

	public int GetDecorationConfigId()
	{
		return CurrentConfigId;
	}
}
