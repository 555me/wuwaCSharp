using System;
using System.Collections.Generic;
using UnrealEngine;

public class DangoAbyssActorManager : IStaticVariableResetter
{
	private static EUiModelUseWay CreateUseWay;

	private static Dictionary<int, SkeletalObserverHandle> DangoSkeletalObserverHandleMap;

	static DangoAbyssActorManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CreateUseWay = EUiModelUseWay.AbyssDango;
		DangoSkeletalObserverHandleMap = new Dictionary<int, SkeletalObserverHandle>();
	}

	public static void ResetStaticDefaultValue()
	{
		CreateUseWay = EUiModelUseWay.RoleInLogin;
		DangoSkeletalObserverHandleMap = null;
	}

	public static void InitIndexDangoSkeletalObserverHandle(int index)
	{
		if (!DangoSkeletalObserverHandleMap.TryGetValue(index, out SkeletalObserverHandle value))
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "初始化 DangoActorObserver", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			value = SkeletalObserverManager.NewSkeletalObserver(CreateUseWay);
			DangoSkeletalObserverHandleMap.Add(index, value);
		}
	}

	public static void RefreshDangoSkeletalObserverHandle(int index, DangoAbyssDefine.IDangoAbyssActorData data, Action? callBack)
	{
		DangoSkeletalObserverHandleMap.TryGetValue(index, out SkeletalObserverHandle value);
		if (value == null || value.Model == null)
		{
			DestroyDangoSkeletalObserverHandle(index);
			InitIndexDangoSkeletalObserverHandle(index);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("index", index);
			buffer[1] = ("handleExist", value != null);
			buffer[2] = ("modelExist", value?.Model != null);
			instance.Error((ELogModule)202, (ELogAuthor)28, "RefreshDangoSkeletalObserverHandle使用错误", (ReadOnlySpan<(string, object)>)buffer);
			DangoSkeletalObserverHandleMap.TryGetValue(index, out value);
		}
		UiModelActorComponent actorComponent;
		UiModelAnimationComponent animationComponent;
		if (value != null)
		{
			UiModelBase model = value.Model;
			int meshId = data.MeshId;
			UiModelDataComponent uiModelDataComponent = model.CheckGetComponent<UiModelDataComponent>();
			if (uiModelDataComponent != null && uiModelDataComponent.ModelConfigId == meshId)
			{
				if (uiModelDataComponent.GetModelLoadState() == EUiModelLoadState.LoadComplete)
				{
					callBack?.Invoke();
				}
			}
			else
			{
				if ((UnrealScriptStructProxy)(object)SkeletalObserverConfig.Instance.GetMeshConfig(meshId) == (UnrealScriptStructProxy)null)
				{
					return;
				}
				actorComponent = model.CheckGetComponent<UiModelActorComponent>();
				animationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
				animationComponent.StopAnimation();
				string dangoPointCase = data.DangoPointCase;
				actorComponent.SetTransformByTag(dangoPointCase);
				UiAbyssDangoLoadComponent loadComponent = model.CheckGetComponent<UiAbyssDangoLoadComponent>();
				animationComponent.SetAnimationMode((EAnimationMode)1);
				string standAnimationName = data.StandAnimationName;
				ResourceSystem.Instance.LoadAsync<UAnimationAsset>(standAnimationName, (Action<UAnimationAsset, string>)((UAnimationAsset? result, string _) =>
				{
					if (result != null)
					{
						loadComponent.LoadModelByDangoId(data.DangoId, meshId, waitMeshStreaming: true, () =>
						{
							loadFinishCallBack(result);
						});
					}
				}), 100, "Ui.DangoUi");
			}
		}
		else
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)28, "没有初始化index observer", new ReadOnlySpan<(string, object)>(("index", (object)index)));
		}
		void loadFinishCallBack(UAnimationAsset asset)
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Expected Obj, but got Unknown
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			animationComponent.PlayAnimation(asset);
			Nullable transform = data.Transform;
			if (transform.HasValue)
			{
				FHitResult sweepHitResult = new FHitResult();
				actorComponent.SetAllMeshComponentRelativeTransform(transform.Value, bSweep: false, ref sweepHitResult);
			}
			callBack?.Invoke();
		}
	}

	public static void RefreshSkeletalObserverAnimation(int index, string animationName, bool loop)
	{
		if (DangoSkeletalObserverHandleMap.TryGetValue(index, out SkeletalObserverHandle value))
		{
			UiModelBase model = value.Model;
			UiModelAnimationComponent animationComponent = model.CheckGetComponent<UiModelAnimationComponent>();
			animationComponent.StopAnimation();
			ResourceSystem.Instance.LoadAsync<UAnimationAsset>(animationName, (Action<UAnimationAsset, string>)((UAnimationAsset? result, string? _) =>
			{
				if (result != null)
				{
					animationComponent.PlayAnimation(result, loop);
				}
			}), 100, "Ui.DangoUi");
		}
		else
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)28, "没有初始化index observer", new ReadOnlySpan<(string, object)>(("index", (object)index)));
		}
	}

	public static void ClearAllDangoSkeletalObserverHandle()
	{
		foreach (SkeletalObserverHandle value in DangoSkeletalObserverHandleMap.Values)
		{
			SkeletalObserverManager.DestroySkeletalObserver(value);
		}
		DangoSkeletalObserverHandleMap.Clear();
	}

	public static void DestroyDangoSkeletalObserverHandle(int index)
	{
		if (DangoSkeletalObserverHandleMap.TryGetValue(index, out SkeletalObserverHandle value))
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "销毁 DangoActorObserver", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			SkeletalObserverManager.DestroySkeletalObserver(value);
			DangoSkeletalObserverHandleMap.Remove(index);
		}
	}
}
