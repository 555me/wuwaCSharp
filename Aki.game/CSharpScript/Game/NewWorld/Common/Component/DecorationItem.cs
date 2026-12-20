using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Effect;
using UnrealEngine;
using UnrealEngine.Interface;

namespace CSharpScript.Game.NewWorld.Common.Component;

public class DecorationItem
{
	private sealed class DecorationLoadRequest
	{
		public int RequestId = -1;

		public bool IsCompleted;
	}

	[StaticVariableRuleIgnore]
	private static Transform tmpTrans = Transform.Create();

	private UeSkeletalTickManageComponent? UeSkelTickMgrComp;

	public USkeletalMeshComponent? MeshComp;

	private USkeletalMeshComponent? CreatedMeshComp;

	private int CurrentConfigId;

	private bool RenderMeshRegistered;

	private bool Destroyed;

	private readonly HashSet<DecorationLoadRequest> PendingLoads = new HashSet<DecorationLoadRequest>();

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

	private bool IsCurrentDecoration(int configId)
	{
		if (!Destroyed)
		{
			return CurrentConfigId == configId;
		}
		return false;
	}

	public void Destroy()
	{
		if (!Destroyed)
		{
			Destroyed = true;
			Clear();
			USkeletalMeshComponent? createdMeshComp = CreatedMeshComp;
			if (createdMeshComp != null && ((UnrealObject)createdMeshComp).IsValid())
			{
				((UActorComponent)CreatedMeshComp).K2_DestroyComponent((UObject)(object)((UActorComponent)CreatedMeshComp).GetOwner());
			}
			CreatedMeshComp = null;
			UStaticMeshComponent? staticMeshComp = StaticMeshComp;
			if (staticMeshComp != null && ((UnrealObject)staticMeshComp).IsValid())
			{
				((UActorComponent)StaticMeshComp).K2_DestroyComponent((UObject)(object)((UActorComponent)StaticMeshComp).GetOwner());
			}
			StaticMeshComp = null;
		}
	}

	private void LoadDecorationAsset<T>(string path, Action<T?> onLoaded) where T : UObject, IUnrealUObject
	{
		DecorationLoadRequest request = new DecorationLoadRequest();
		PendingLoads.Add(request);
		request.RequestId = ResourceSystem.Instance.LoadAsync<T>(path, (Action<T, string>)((T? asset, string _) =>
		{
			request.IsCompleted = true;
			if (PendingLoads.Remove(request))
			{
				onLoaded(asset);
			}
		}), 100, "js_undefined");
		if (!request.IsCompleted && !PendingLoads.Contains(request) && request.RequestId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(request.RequestId);
		}
	}

	private void CancelPendingLoads()
	{
		if (PendingLoads.Count == 0)
		{
			return;
		}
		DecorationLoadRequest[] array = NoLinq.ToArray<DecorationLoadRequest>((IEnumerable<DecorationLoadRequest>)PendingLoads);
		PendingLoads.Clear();
		DecorationLoadRequest[] array2 = array;
		foreach (DecorationLoadRequest decorationLoadRequest in array2)
		{
			if (decorationLoadRequest.RequestId != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(decorationLoadRequest.RequestId);
			}
		}
	}

	public DecorationItem(BaseOutlookComponent owner, USkeletalMeshComponent parentMesh, int index, bool alwaysUpdate, bool needDelayShow)
	{
		Owner = owner;
		ParentMesh = parentMesh;
		Index = index;
		AlwaysUpdate = alwaysUpdate;
		NeedDelayShow = needDelayShow;
		TagComp = ((EntityComponent)Owner).Entity.GetComponent<BaseTagComponent>();
		UeSkelTickMgrComp = ((EntityComponent)Owner).Entity.GetComponent<UeSkeletalTickManageComponent>();
	}

	private void ResetMeshAnimationState()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		if (MeshComp != null && ((UnrealObject)MeshComp).IsValid())
		{
			UKuroAnimLibrary.EndAnimNotifyStates(MeshComp.GetAnimInstance());
			((UActorComponent)MeshComp).SetComponentTickEnabled(false);
			MeshComp.SetAnimClass(default(UClassStackOnlyPtr));
			((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
			((USceneComponent)MeshComp).SetVisibility(false, false);
			if (ParentMesh != null && ((UnrealObject)ParentMesh).IsValid())
			{
				((USceneComponent)MeshComp).K2_AttachToComponent((USceneComponent)(object)ParentMesh, FNameUtil.NONE, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			}
		}
	}

	public bool SetDecorationId(int newId)
	{
		if (Destroyed)
		{
			return false;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
		buffer[1] = ("Index", Index);
		buffer[2] = ("From", CurrentConfigId);
		buffer[3] = ("To", newId);
		instance.Info((ELogModule)332, (ELogAuthor)6, "[Decoration] Equip Decoration", (ReadOnlySpan<(string, object)>)buffer);
		if (CurrentConfigId == newId)
		{
			return true;
		}
		CancelPendingLoads();
		CurrentConfigId = newId;
		if (newId == 0)
		{
			DisableSkeletalMesh();
			return true;
		}
		SDecorationConfig modelConfig = Owner.ResolveDecorationConfig(newId);
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer2[1] = ("Id", newId);
			buffer2[2] = ("DecConfigId", newId);
			instance2.Error((ELogModule)332, (ELogAuthor)6, "[Decoration] Equip Decoration Error. 缺失DT配置", (ReadOnlySpan<(string, object)>)buffer2);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		if (UsesSubMesh() || (!modelConfig.UseStaticMesh && HasSubMeshName(modelConfig.SubMeshName)))
		{
			DisableSkeletalMesh();
			if (!IsCurrentDecoration(newId))
			{
				return false;
			}
		}
		else
		{
			DestroyEffects();
			RemoveTagsListenerInMap(DisplayTags);
			RemoveTagsListenerInMap(HideTags);
		}
		RequireVisible = true;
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
			instance3.Error((ELogModule)332, (ELogAuthor)43, "[Decoration] Equip Decoration Error. SkeletalMesh路径为空", (ReadOnlySpan<(string, object)>)buffer3);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		if (!SelectDecorationMesh(modelConfig.SubMeshName))
		{
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		USkeletalMeshComponent meshComp = MeshComp;
		Owner.OnDecorationMeshSelected(this);
		if (!IsCurrentDecoration(newId) || MeshComp != meshComp)
		{
			return false;
		}
		LoadDecorationAsset<USkeletalMesh>(text, (Action<USkeletalMesh?>)((USkeletalMesh? skelMesh) =>
		{
			OnMeshLoaded(skelMesh, newId, modelConfig);
		}));
		return CurrentConfigId == newId;
	}

	private void OnMeshLoaded(USkeletalMesh? skelMesh, int newId, SDecorationConfig modelConfig)
	{
		if (MeshComp == null || !((UnrealObject)MeshComp).IsValid())
		{
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer[1] = ("Id", newId);
			instance.Warn((ELogModule)332, (ELogAuthor)43, "[Decoration] Mesh Load Finished but MeshComp is invalid, skip", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (skelMesh == null || !((UnrealObject)skelMesh).IsValid())
		{
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return;
		}
		USkeletalMeshComponent meshComp = MeshComp;
		bool flag = !RenderMeshRegistered || ((USkinnedMeshComponent)meshComp).SkeletalMesh != skelMesh;
		if (flag)
		{
			RemoveRenderMesh();
		}
		if (!IsCurrentDecoration(newId) || MeshComp != meshComp)
		{
			return;
		}
		ResetMeshAnimationState();
		((USkinnedMeshComponent)MeshComp).SetSkeletalMesh(skelMesh, true);
		if (UsesSubMesh() && Owner.ShouldUnhideSubMeshOnEquip())
		{
			((USceneComponent)MeshComp).SetHiddenInGame(false, false);
		}
		if (flag)
		{
			USkeletalMeshComponent meshComp2 = MeshComp;
			RenderMeshRegistered = true;
			Owner.AddRenderMesh(this);
			if (!IsCurrentDecoration(newId) || MeshComp != meshComp2)
			{
				return;
			}
		}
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

	private void ApplyMasterFollow(int newId, SDecorationConfig modelConfig, bool finalVisible)
	{
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent parentMesh = ParentMesh;
		if (parentMesh == null || !((UnrealObject)parentMesh).IsValid() || parentMesh == MeshComp || ((USkinnedMeshComponent)parentMesh).SkeletalMesh == null || !((UnrealObject)((USkinnedMeshComponent)parentMesh).SkeletalMesh).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
			buffer[1] = ("Id", newId);
			buffer[2] = ("SubMeshName", modelConfig.SubMeshName);
			buffer[3] = ("MasterValid", parentMesh != null && ((UnrealObject)parentMesh).IsValid());
			buffer[4] = ("MasterSkeletalMeshValid", ((parentMesh != null) ? ((USkinnedMeshComponent)parentMesh).SkeletalMesh : null) != null && ((UnrealObject)((USkinnedMeshComponent)parentMesh).SkeletalMesh).IsValid());
			buffer[5] = ("SameAsSelf", parentMesh == MeshComp);
			instance.Error((ELogModule)332, (ELogAuthor)43, "[Decoration] SetMasterFollow 失败: master 无效或缺少 SkeletalMesh", (ReadOnlySpan<(string, object)>)buffer);
			((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
			SpawnEffects(newId, modelConfig, finalVisible);
			ApplyPresentationVisibility("SetDecorationId.SetMasterFollow.Fallback", finalVisible);
		}
		else
		{
			((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)(object)parentMesh, true);
			((UActorComponent)MeshComp).SetComponentTickEnabled(true);
			((USceneComponent)MeshComp).K2_AttachToComponent((USceneComponent)(object)parentMesh, FNameUtil.NONE, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)0, false, true);
			SpawnEffects(newId, modelConfig, finalVisible);
			ApplyPresentationVisibility("SetDecorationId.SetMasterFollow", finalVisible);
			Owner.OnDecorationAnimationReady(this);
		}
	}

	private void ApplyIndependentAttach(int newId, SDecorationConfig modelConfig, bool finalVisible)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		((USkinnedMeshComponent)MeshComp).SetMasterPoseComponent((USkinnedMeshComponent)null, false);
		USkeletalMeshComponent targetMesh = MeshComp;
		string text = ((FSoftObjectPtr)modelConfig.AnimBlueprint).ToAssetPathName();
		if (!string.IsNullOrEmpty(text))
		{
			LoadDecorationAsset<UClass>(text, (Action<UClass?>)((UClass? abpClass) =>
			{
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				USkeletalMeshComponent val2 = targetMesh;
				if (val2 != null && ((UnrealObject)val2).IsValid() && abpClass != null && ((UnrealObject)abpClass).IsValid())
				{
					targetMesh.SetAnimClass(abpClass.ClassStackOnlyPtr);
					if (IsCurrentDecoration(newId) && MeshComp == targetMesh)
					{
						if (UeSkelTickMgrComp != null)
						{
							UeSkelTickMgrComp.AddOrRefreshSkeletalMeshComponent(targetMesh);
							UeSkelTickMgrComp.EnableOrDisableSkelTick(targetMesh, Visible);
						}
						else
						{
							((UActorComponent)targetMesh).SetComponentTickEnabled(Visible);
						}
						Owner.OnDecorationAnimationReady(this);
					}
				}
			}));
			if (!IsCurrentDecoration(newId) || MeshComp != targetMesh)
			{
				return;
			}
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
		if (string.IsNullOrEmpty(text))
		{
			Owner.OnDecorationAnimationReady(this);
		}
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
		CancelPendingLoads();
		DestroyEffects();
		USkeletalMeshComponent? meshComp = MeshComp;
		if (meshComp == null || !((UnrealObject)meshComp).IsValid())
		{
			MeshComp = null;
		}
		SetVisible(visible: false, "DisableSkeletalMesh");
		RemoveTagsListenerInMap(DisplayTags);
		RemoveTagsListenerInMap(HideTags);
		RemoveRenderMesh();
		ResetMeshAnimationState();
		USkeletalMeshComponent? meshComp2 = MeshComp;
		if (meshComp2 != null)
		{
			((USkinnedMeshComponent)meshComp2).SetSkeletalMesh((USkeletalMesh)null, true);
		}
		ClearStaticMeshComponent();
		CurrentUseStaticMesh = false;
		USkeletalMeshComponent? meshComp3 = MeshComp;
		if (meshComp3 != null && ((UnrealObject)meshComp3).IsValid())
		{
			UeSkelTickMgrComp?.AddOrRefreshSkeletalMeshComponent(MeshComp);
			UeSkelTickMgrComp?.EnableOrDisableSkelTick(MeshComp, enable: false);
		}
		MeshComp = null;
	}

	private void RemoveRenderMesh()
	{
		if (RenderMeshRegistered)
		{
			RenderMeshRegistered = false;
			Owner.OnDecorationMeshRemoved(this);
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
			EffectSystem.Instance.SetEffectHidden(spawnEffectHandle, !display, "[Decoration] SetVisible", Owner.ShouldUseLogicHiddenForEffects());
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
					EffectSystem.Instance.SetEffectHidden(num, bHidden: true, "[Decoration] SpawnEffectsInitHidden", Owner.ShouldUseLogicHiddenForEffects());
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
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected Obj, but got Unknown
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
		if (!AlwaysUpdate)
		{
			USkeletalMeshComponent? meshComp2 = MeshComp;
			if (meshComp2 != null && ((UnrealObject)meshComp2).IsValid() && ((USkinnedMeshComponent)MeshComp).SkeletalMesh != null)
			{
				UeSkelTickMgrComp?.AddOrRefreshSkeletalMeshComponent(MeshComp);
				UeSkelTickMgrComp?.EnableOrDisableSkelTick(MeshComp, Visible);
			}
		}
		if (!AlwaysUpdate && NeedDelayShow && Visible)
		{
			USkeletalMeshComponent targetMesh = MeshComp;
			int configId = CurrentConfigId;
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				if (IsCurrentDecoration(configId) && MeshComp == targetMesh)
				{
					USkeletalMeshComponent val = targetMesh;
					if (val != null && ((UnrealObject)val).IsValid())
					{
						((USceneComponent)targetMesh).SetVisibility(Visible, false);
						DisplayEffects(Visible);
					}
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			USkeletalMeshComponent? meshComp3 = MeshComp;
			if (meshComp3 != null)
			{
				((USceneComponent)meshComp3).SetVisibility(Visible, false);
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
			instance.Error((ELogModule)332, (ELogAuthor)43, "[Decoration] Equip Decoration Error. StaticMesh路径为空", (ReadOnlySpan<(string, object)>)buffer);
			CurrentConfigId = 0;
			DisableSkeletalMesh();
			return false;
		}
		USkeletalMeshComponent meshComp = MeshComp;
		RemoveRenderMesh();
		if (!IsCurrentDecoration(newId) || MeshComp != meshComp)
		{
			return false;
		}
		CurrentUseStaticMesh = true;
		ResetMeshAnimationState();
		USkeletalMeshComponent? meshComp2 = MeshComp;
		if (meshComp2 != null)
		{
			((USkinnedMeshComponent)meshComp2).SetSkeletalMesh((USkeletalMesh)null, true);
		}
		LoadDecorationAsset<UStaticMesh>(text, (Action<UStaticMesh?>)((UStaticMesh? staticMesh) =>
		{
			OnStaticMeshLoaded(staticMesh, newId, modelConfig);
		}));
		return CurrentConfigId == newId;
	}

	private void OnStaticMeshLoaded(UStaticMesh? staticMesh, int newId, SDecorationConfig modelConfig)
	{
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
			instance.Warn((ELogModule)332, (ELogAuthor)43, "[Decoration] StaticMesh Load Finished but StaticMeshComp is invalid, skip", (ReadOnlySpan<(string, object)>)buffer);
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

	private static bool HasSubMeshName(string componentName)
	{
		if (!string.IsNullOrEmpty(componentName))
		{
			return !string.Equals(componentName, "None", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public bool UsesSubMesh()
	{
		if (MeshComp != null)
		{
			return MeshComp != CreatedMeshComp;
		}
		return false;
	}

	private bool SelectDecorationMesh(string componentName)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent parentMesh = ParentMesh;
		if (parentMesh != null && ((UnrealObject)parentMesh).IsValid())
		{
			AActor owner = ((UActorComponent)ParentMesh).GetOwner();
			if (owner != null && ((UnrealObject)owner).IsValid())
			{
				AActor owner2 = ((UActorComponent)ParentMesh).GetOwner();
				USkeletalMeshComponent val = null;
				if (!HasSubMeshName(componentName))
				{
					USkeletalMeshComponent? createdMeshComp = CreatedMeshComp;
					if (createdMeshComp == null || !((UnrealObject)createdMeshComp).IsValid())
					{
						TSubclassOf<UActorComponent> val2 = TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass());
						FTransform val3 = new FTransform();
						UActorComponent val4 = owner2.AddComponentByClass(val2, false, ref val3, false, new FName("Dec" + Index));
						CreatedMeshComp = (USkeletalMeshComponent?)(object)((val4 is USkeletalMeshComponent) ? val4 : null);
					}
					val = CreatedMeshComp;
				}
				else
				{
					TArray<UActorComponent> val5 = owner2.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
					for (int i = 0; i < val5.Num(); i++)
					{
						UActorComponent val6 = val5.Get(i);
						USkeletalMeshComponent val7 = (USkeletalMeshComponent)(object)((val6 is USkeletalMeshComponent) ? val6 : null);
						if (val7 != null && ((UnrealUObject)val7).GetName() == componentName)
						{
							val = val7;
							break;
						}
					}
				}
				if (val == null || !((UnrealObject)val).IsValid() || val == ParentMesh || !Owner.CanUseDecorationMesh(this, val))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)Owner).Entity).Id);
					buffer[1] = ("Id", CurrentConfigId);
					buffer[2] = ("SubMeshName", componentName);
					instance.Error((ELogModule)332, (ELogAuthor)43, "[Decoration] 饰品组件名称无效、指向主 Mesh 或已被其他饰品占用", (ReadOnlySpan<(string, object)>)buffer);
					return false;
				}
				if (MeshComp != val)
				{
					((UActorComponent)val).SetComponentTickEnabled(false);
				}
				MeshComp = val;
				return true;
			}
		}
		return false;
	}

	public void Clear()
	{
		_ = CurrentConfigId;
		DisableSkeletalMesh();
		CurrentConfigId = 0;
	}

	public int GetDecorationConfigId()
	{
		return CurrentConfigId;
	}
}
