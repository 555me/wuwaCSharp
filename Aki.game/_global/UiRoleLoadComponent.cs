using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using UnrealEngine;

public class UiRoleLoadComponent : UiModelLoadComponent
{
	private UiRoleDataComponent? UiRoleDataComponent;

	private UiRoleMorphComponent? UiRoleMorphComponent;

	private Func<TargetMipRequestView?>? ResolveRoleViewMipView;

	private bool RoleViewMipEnabled;

	private int RoleViewMipGeneration;

	private readonly HashSet<TargetMipRequest> RoleViewMipRequests = new HashSet<TargetMipRequest>();

	protected override bool UseStreamingLoadStrategy
	{
		get
		{
			if (RoleViewMipEnabled && Owner.UseWay == EUiModelUseWay.RoleInRoleView)
			{
				return ResolveRoleViewMipView != null;
			}
			return false;
		}
	}

	protected override void OnInit()
	{
		base.OnInit();
		UiRoleDataComponent = Owner.CheckGetComponent<UiRoleDataComponent>();
		UiRoleMorphComponent = Owner.GetComponent<UiRoleMorphComponent>();
	}

	protected override void OnEnd()
	{
		SetRoleViewMipStrategy(null);
		base.OnEnd();
	}

	public void LoadModelByRoleDataId(int roleDataId, int roleSkinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null)
	{
		if (roleDataId == UiRoleDataComponent.RoleDataId && roleSkinId == UiRoleDataComponent?.RoleSkinId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RoleDataId", roleDataId);
			buffer[1] = ("RoleSkinId", roleSkinId);
			instance.Error((ELogModule)29, (ELogAuthor)44, "重复加载角色", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			UiRoleDataComponent.SetRoleDataId(roleDataId, roleSkinId);
			LoadFinishCallBack = loadFinishCallBack;
			LoadModel(waitMeshStreaming);
		}
	}

	public void LoadModelByRoleConfigId(int roleConfigId, int skinId, bool waitMeshStreaming = false, Action? loadFinishCallBack = null)
	{
		if (roleConfigId == UiRoleDataComponent.RoleConfigId)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)44, "重复加载角色", new ReadOnlySpan<(string, object)>(("RoleConfigId", (object)roleConfigId)));
			return;
		}
		UiRoleDataComponent.SetRoleConfigId(roleConfigId, skinId);
		LoadFinishCallBack = loadFinishCallBack;
		LoadModel(waitMeshStreaming);
	}

	protected override string GetAnimClassPath()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (UiRoleDataComponent.RoleSkinId <= 0)
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(UiRoleDataComponent.RoleConfigId).Value;
			return value.UiScenePerformanceABP;
		}
		RoleSkin roleSkinConfig = RoleSkinModel.Instance.GetRoleSkinData(UiRoleDataComponent.RoleSkinId).GetRoleSkinConfig();
		return roleSkinConfig.UiScenePerformanceABP;
	}

	protected override List<string>? GetAllMorphPathList()
	{
		return UiRoleMorphComponent?.GetAllMorphPathList();
	}

	protected override void FinishLoad()
	{
		base.FinishLoad();
		UiRoleMorphComponent?.PreloadMorphData();
	}

	public void SetRoleViewMipStrategy(Func<TargetMipRequestView?>? resolveView)
	{
		if ((object)ResolveRoleViewMipView == resolveView)
		{
			return;
		}
		RoleViewMipGeneration++;
		ResolveRoleViewMipView = resolveView;
		RoleViewMipEnabled = resolveView != null && RoleViewMipSettings.IsMipRequestEnabled();
		foreach (TargetMipRequest roleViewMipRequest in RoleViewMipRequests)
		{
			roleViewMipRequest.Release();
		}
		RoleViewMipRequests.Clear();
	}

	protected override void ConfigureMeshStreamTask(MeshStreamTaskContext context, int loadRequestId)
	{
		Func<TargetMipRequestView?> resolveView = ResolveRoleViewMipView;
		UiModelActorComponent actor = UiModelActorComponent;
		if (!UseStreamingLoadStrategy || resolveView == null || actor == null)
		{
			return;
		}
		int generation = RoleViewMipGeneration;
		TargetMipRequestView view = null;
		TargetMipRequest request = new TargetMipRequest(context.SkeletalMeshes, $"RoleView LoadRequestId={loadRequestId} RoleDataId={UiRoleDataComponent?.RoleDataId ?? 0} RoleConfigId={UiRoleDataComponent?.RoleConfigId ?? 0} SkinId={UiRoleDataComponent?.RoleSkinId ?? 0}", () => view, () => ResolveRoleViewMipComponents(actor));
		RoleViewMipRequests.Add(request);
		context.PollMipRequest = () =>
		{
			if (generation != RoleViewMipGeneration || request.RequestHandle < 0)
			{
				return -1;
			}
			view = resolveView();
			return (view != null) ? request.Poll() : (-1);
		};
		context.ReleaseMipRequest = () =>
		{
			request.Release();
			RoleViewMipRequests.Remove(request);
		};
	}

	internal TargetMipRequest? CreateRoleViewMipPreloadRequest(string tabName, Func<TargetMipRequestView?> resolveView)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		UiModelActorComponent actor = UiModelActorComponent;
		if (!UseStreamingLoadStrategy || actor == null)
		{
			return null;
		}
		TArray<USkeletalMeshComponent> val = ResolveRoleViewMipComponents(actor);
		if (val == null)
		{
			return null;
		}
		TArray<USkeletalMesh> val2 = new TArray<USkeletalMesh>();
		Enumerator<USkeletalMeshComponent> enumerator = val.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				USkeletalMesh skeletalMesh = ((USkinnedMeshComponent)enumerator.Current).SkeletalMesh;
				if (skeletalMesh == null || !((UnrealObject)skeletalMesh).IsValid())
				{
					return null;
				}
				val2.Add(skeletalMesh);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return new TargetMipRequest(val2, $"RoleView Preload Tab={tabName} RoleConfigId={UiRoleDataComponent?.RoleConfigId ?? 0} SkinId={UiRoleDataComponent?.RoleSkinId ?? 0}", resolveView, () => ResolveRoleViewMipComponents(actor));
	}

	private static TArray<USkeletalMeshComponent>? ResolveRoleViewMipComponents(UiModelActorComponent actor)
	{
		AActor? actor2 = actor.Actor;
		TArray<USkeletalMeshComponent> components;
		if (actor2 != null && ((UnrealObject)actor2).IsValid())
		{
			USkeletalMeshComponent? mainMeshComponent = actor.MainMeshComponent;
			if (mainMeshComponent != null && ((UnrealObject)mainMeshComponent).IsValid())
			{
				components = new TArray<USkeletalMeshComponent>();
				components.Add(actor.MainMeshComponent);
				if (!AddComponents(actor.ChildMeshComponentList) || !AddComponents(actor.DecorationMeshComponentList))
				{
					return null;
				}
				return components;
			}
		}
		return null;
		bool AddComponents(List<USkeletalMeshComponent>? source)
		{
			if (source == null)
			{
				return true;
			}
			foreach (USkeletalMeshComponent item in source)
			{
				if (item == null || !((UnrealObject)item).IsValid())
				{
					return false;
				}
				components.Add(item);
			}
			return true;
		}
	}
}
