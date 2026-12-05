using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.UiNavigation.UIComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SkinShowView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		BackBtn,
		RoleSpine,
		FrameTexture1,
		FrameTexture2,
		PnlDrag
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshRoleSpine_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleSkin skinConfig;

		public SkinShowView _003C_003E4__this;

		private (bool Success, string AtlasPath, string SkeletonPath) _003Cresources_003E5__2;

		private USpineSkeletonAnimationComponent _003Cspine_003E5__3;

		private Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkinShowView skinShowView = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00e9;
				}
				_003Cresources_003E5__2 = SkinPreviewUtil.TryGetSpinePreviewResources(skinConfig, reportMissingResources: true);
				if (_003Cresources_003E5__2.Success)
				{
					_003Cspine_003E5__3 = skinShowView.GetSpine(1);
					if (_003Cspine_003E5__3 != null && ((UnrealObject)_003Cspine_003E5__3).IsValid())
					{
						goto IL_00e9;
					}
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("RoleId", skinShowView.RoleId);
					buffer[1] = ("SkinId", skinShowView.SkinId);
					buffer[2] = ("Component", "SpineRole");
					instance.Error((ELogModule)250, (ELogAuthor)118, "[RefreshRoleSpine] Spine预览组件无效", (ReadOnlySpan<(string, object)>)buffer);
				}
				goto end_IL_000e;
				IL_00e9:
				try
				{
					Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)> val;
					if (num != 0)
					{
						val = UniTaskExtensions.AttachExternalCancellation<(USpineAtlasAsset, USpineSkeletonDataAsset)>(UniTask.WhenAll<USpineAtlasAsset, USpineSkeletonDataAsset>(skinShowView.AtlasLoadModule.LoadAtlasAssetAsync(_003Cresources_003E5__2.AtlasPath, _003Cspine_003E5__3), skinShowView.SkeletonLoadModule.LoadAtlasAssetAsync(_003Cresources_003E5__2.SkeletonPath, _003Cspine_003E5__3)), skinShowView.SpineLoadCancellation.Token).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(USpineAtlasAsset, USpineSkeletonDataAsset)>, _003CRefreshRoleSpine_003Ed__34>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					(USpineAtlasAsset, USpineSkeletonDataAsset) result = val.GetResult();
					if (!skinShowView.IsDestroyOrDestroying && !skinShowView.IsPendingDestroy && ((UnrealObject)_003Cspine_003E5__3).IsValid())
					{
						if (result.Item1 == null || !((UnrealObject)result.Item1).IsValid() || result.Item2 == null || !((UnrealObject)result.Item2).IsValid())
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
							buffer2[0] = ("Table", "RoleSkin");
							buffer2[1] = ("RoleId", skinShowView.RoleId);
							buffer2[2] = ("SkinId", skinShowView.SkinId);
							buffer2[3] = ("SmallSpineAtlas", _003Cresources_003E5__2.AtlasPath);
							buffer2[4] = ("SpineSkeletonData", _003Cresources_003E5__2.SkeletonPath);
							instance2.Error((ELogModule)250, (ELogAuthor)118, "[RefreshRoleSpine] Spine预览资源加载失败", (ReadOnlySpan<(string, object)>)buffer2);
						}
						else
						{
							((USpineSkeletonComponent)_003Cspine_003E5__3).Atlas = result.Item1;
							((USpineSkeletonComponent)_003Cspine_003E5__3).SkeletonData = result.Item2;
							_003Cspine_003E5__3.SetAnimation(0, ESkinSpineAnimation.Idle.ToEnumString(), true);
							EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, skinShowView.OnInputControllerChange);
							skinShowView.SetupFreeDrag2D();
						}
					}
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception item)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
					buffer3[0] = ("RoleId", skinShowView.RoleId);
					buffer3[1] = ("SkinId", skinShowView.SkinId);
					buffer3[2] = ("SmallSpineAtlas", _003Cresources_003E5__2.AtlasPath);
					buffer3[3] = ("SpineSkeletonData", _003Cresources_003E5__2.SkeletonPath);
					buffer3[4] = ("Exception", item);
					instance3.Error((ELogModule)250, (ELogAuthor)118, "[RefreshRoleSpine] Spine预览资源加载或播放发生异常", (ReadOnlySpan<(string, object)>)buffer3);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cresources_003E5__2 = default;
				_003Cspine_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cresources_003E5__2 = default;
			_003Cspine_003E5__3 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly UiSpineAtlasLoadModule AtlasLoadModule = new UiSpineAtlasLoadModule();

	private readonly UiSpineSkeletonLoadModule SkeletonLoadModule = new UiSpineSkeletonLoadModule();

	private CancellationTokenSource? SpineLoadCancellation;

	private int SkinId;

	private int RoleId;

	private UUIItem? DragItem;

	private USceneComponent? DragParent;

	private UUIDraggableComponent? DraggableComponent;

	private FVector2D InitialAnchorOffset;

	private FVector2D MinimumOffset;

	private FVector2D MaximumOffset;

	private FVector2D LastPointerPosition;

	private double RequestedOffsetX;

	private double RequestedOffsetY;

	private float ReboundTime;

	private float ElasticDistance;

	private float DragRatio;

	private float GamepadDragSpeed;

	private bool IsFreeDragging;

	private readonly List<FreeDrag2DComponent> FreeDrag2DComponents = new List<FreeDrag2DComponent>();

	private bool IsDragConfigured;

	private bool IsPreviewVisible;

	private bool IsDragging;

	private int ActivePointerId;

	private ULTweener? PositionTweener;

	private FLTweenVector2SetterDynamic? TweenSetter;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(USpineSkeletonAnimationComponent)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBackBtn)) };
	}

	protected override void OnStart()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		if (!(OpenParam is int))
		{
			Log.Instance.Error((ELogModule)250, (ELogAuthor)118, "[OnStart] Spine预览打开参数必须是皮肤编号", new ReadOnlySpan<(string, object)>(("OpenParam", OpenParam)));
			return;
		}
		SkinId = (int)OpenParam;
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(SkinId);
		if (!roleSkinConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Table", "RoleSkin");
			buffer[1] = ("SkinId", SkinId);
			instance.Error((ELogModule)250, (ELogAuthor)118, "[OnStart] Spine预览的角色皮肤配置缺失", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		RoleSkin value = roleSkinConfig.Value;
		RoleId = value.RoleId;
		SpineLoadCancellation = new CancellationTokenSource();
		value = roleSkinConfig.Value;
		string roleObtainColor = value.RoleObtainColor1;
		value = roleSkinConfig.Value;
		RefreshFrameTextureColor(roleObtainColor, value.RoleObtainColor2);
		InitializeDrag(roleSkinConfig.Value);
		ReadGamepadDragConfig();
		UniTaskExtensions.Forget(RefreshRoleSpine(roleSkinConfig.Value));
	}

	protected override void OnAfterShow()
	{
		IsPreviewVisible = true;
		RefreshFreeDrag2DEnabled();
		ReboundToBoundary();
	}

	protected override void OnBeforeHide()
	{
		StopInteraction();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		StopInteraction();
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
		foreach (FreeDrag2DComponent freeDrag2DComponent in FreeDrag2DComponents)
		{
			freeDrag2DComponent.SetDataCallback(null, null, null, null);
		}
		FreeDrag2DComponents.Clear();
		AUIBaseActor? rootActor = RootActor;
		if (((rootActor != null) ? ((AActor)rootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationPanelConfig.StaticClass())) : null) is TsUiNavigationPanelConfig tsUiNavigationPanelConfig && ((UnrealObject)tsUiNavigationPanelConfig).IsValid())
		{
			HotKeyComponentUtil.ClearCacheCallback(tsUiNavigationPanelConfig, EHotKeyCacheKey.FreeDrag2D);
		}
		if (DraggableComponent != null && ((UnrealObject)DraggableComponent).IsValid())
		{
			((FScriptDelegate)DraggableComponent.OnPointerDownCallBack).Unbind();
			((FScriptDelegate)DraggableComponent.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)DraggableComponent.OnPointerUpCallBack).Unbind();
			((FScriptDelegate)DraggableComponent.OnPointerCancelCallBack).Unbind();
			((FScriptDelegate)DraggableComponent.OnPointerEndDragCallBack).Unbind();
		}
		if (TweenSetter != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenUpdate));
			TweenSetter = null;
		}
		SpineLoadCancellation?.Cancel();
		AtlasLoadModule.Clear();
		SkeletonLoadModule.Clear();
		SpineLoadCancellation?.Dispose();
		SpineLoadCancellation = null;
		DraggableComponent = null;
		DragParent = null;
		DragItem = null;
		IsDragConfigured = false;
		GamepadDragSpeed = 0f;
	}

	private void OnClickBackBtn()
	{
		StopInteraction();
		CloseMe();
	}

	[AsyncStateMachine(typeof(_003CRefreshRoleSpine_003Ed__34))]
	private UniTask RefreshRoleSpine(RoleSkin skinConfig)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshRoleSpine_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.skinConfig = skinConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshRoleSpine_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshFrameTextureColor(string? color1, string? color2)
	{
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 2; i++)
		{
			EComponent eComponent = ((i == 0) ? EComponent.FrameTexture1 : EComponent.FrameTexture2);
			string text = ((i == 0) ? color1 : color2);
			UUITexture texture = GetTexture((int)eComponent);
			if (texture == null || !((UnrealObject)texture).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("RoleId", RoleId);
				buffer[1] = ("SkinId", SkinId);
				buffer[2] = ("Component", eComponent);
				instance.Error((ELogModule)250, (ELogAuthor)118, "[RefreshFrameTextureColor] Spine预览底色组件无效", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (!IsValidColor(text))
			{
				((UUIItem)texture).SetUIActive(false);
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray6<(string, object)> buffer2 = default;
				buffer2[0] = ("Table", "RoleSkin");
				buffer2[1] = ("RoleId", RoleId);
				buffer2[2] = ("SkinId", SkinId);
				buffer2[3] = ("Component", eComponent);
				buffer2[4] = ("RoleObtainColor1", color1);
				buffer2[5] = ("RoleObtainColor2", color2);
				instance2.Error((ELogModule)250, (ELogAuthor)118, "[RefreshFrameTextureColor] Spine预览底色配置无效，隐藏对应底色", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				((UUIItem)texture).SetColor(FColor.FromHex(text));
				((UUIItem)texture).SetUIActive(true);
			}
		}
	}

	private bool IsValidColor(string? color)
	{
		if (string.IsNullOrEmpty(color))
		{
			return false;
		}
		int num = ((color[0] == '#') ? 1 : 0);
		int num2 = color.Length - num;
		if (num2 != 3 && num2 != 6 && num2 != 8)
		{
			return false;
		}
		for (int i = num; i < color.Length; i++)
		{
			if (!Uri.IsHexDigit(color[i]))
			{
				return false;
			}
		}
		return true;
	}

	private void InitializeDrag(RoleSkin skinConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		if (ReadDragConfig(skinConfig))
		{
			DragItem = GetItem(4);
			if (DragItem != null && ((UnrealObject)DragItem).IsValid())
			{
				DragParent = ((USceneComponent)DragItem).GetAttachParent();
				AActor owner = ((UActorComponent)DragItem).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass())) : null);
				DraggableComponent = (UUIDraggableComponent?)(object)((obj is UUIDraggableComponent) ? obj : null);
			}
			if (DragItem == null || !((UnrealObject)DragItem).IsValid() || DragParent == null || !((UnrealObject)DragParent).IsValid() || DraggableComponent == null || !((UnrealObject)DraggableComponent).IsValid())
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("RoleId", RoleId);
				buffer[1] = ("SkinId", SkinId);
				buffer[2] = ("Component", "PnlDrag");
				buffer[3] = ("RegistryIndex", 4);
				instance.Error((ELogModule)250, (ELogAuthor)118, "[InitializeDrag] Spine拖拽节点、父节点或拖拽组件无效，禁用拖拽", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				InitialAnchorOffset = DragItem.GetAnchorOffset();
				TweenSetter = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenUpdate));
				DraggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
				DraggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDrag);
				DraggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerReleased);
				DraggableComponent.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerReleased);
				DraggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerReleased);
				IsDragConfigured = true;
			}
		}
	}

	private bool ReadDragConfig(RoleSkin skinConfig)
	{
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		string text = ESkinSpinePreviewParam.ReboundTime.ToEnumString();
		string text2 = ESkinSpinePreviewParam.ElasticDistance.ToEnumString();
		string text3 = ESkinSpinePreviewParam.DragRatio.ToEnumString();
		float? floatConfig = ConfigCommonParamById.GetFloatConfig(text);
		float? floatConfig2 = ConfigCommonParamById.GetFloatConfig(text2);
		float? floatConfig3 = ConfigCommonParamById.GetFloatConfig(text3);
		if (!floatConfig.HasValue || !float.IsFinite(floatConfig.Value) || floatConfig.Value <= 0f || !floatConfig2.HasValue || !float.IsFinite(floatConfig2.Value) || floatConfig2.Value <= 0f || !floatConfig3.HasValue || !float.IsFinite(floatConfig3.Value) || floatConfig3.Value <= 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("Table", "CommonParam");
			buffer[1] = ("RoleId", RoleId);
			buffer[2] = ("SkinId", SkinId);
			buffer[3] = (text, floatConfig);
			buffer[4] = (text2, floatConfig2);
			buffer[5] = (text3, floatConfig3);
			instance.Error((ELogModule)250, (ELogAuthor)118, "[ReadDragConfig] Spine回弹时长、弹性距离和拖动比例必须是有限正数，禁用拖拽", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		MinimumOffset = new FVector2D((float)(-skinConfig.SpinePreviewBoundary(2)), (float)(-skinConfig.SpinePreviewBoundary(1)));
		MaximumOffset = new FVector2D((float)skinConfig.SpinePreviewBoundary(3), (float)skinConfig.SpinePreviewBoundary(0));
		ReboundTime = floatConfig.Value;
		ElasticDistance = floatConfig2.Value;
		DragRatio = floatConfig3.Value;
		return true;
	}

	private bool CanDrag()
	{
		if (IsDragConfigured && IsPreviewVisible && !IsDestroyOrDestroying && DragItem != null && ((UnrealObject)DragItem).IsValid() && DragParent != null)
		{
			return ((UnrealObject)DragParent).IsValid();
		}
		return false;
	}

	private void ReadGamepadDragConfig()
	{
		GamepadDragSpeed = 0f;
		string text = ESkinSpinePreviewParam.GamepadDragSpeed.ToEnumString();
		float? floatConfig = ConfigCommonParamById.GetFloatConfig(text);
		if (!floatConfig.HasValue || !float.IsFinite(floatConfig.Value) || floatConfig.Value <= 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("Table", "CommonParam");
			buffer[1] = ("RoleId", RoleId);
			buffer[2] = ("SkinId", SkinId);
			buffer[3] = (text, floatConfig);
			instance.Error((ELogModule)250, (ELogAuthor)118, "[ReadGamepadDragConfig] Spine轴拖拽速度必须是有限正数，禁用轴拖拽", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			GamepadDragSpeed = floatConfig.Value;
		}
	}

	private void SetupFreeDrag2D()
	{
		HotKeyComponentUtil.SetupComponents<FreeDrag2DComponent>(RootItem, EHotKeyCacheKey.FreeDrag2D, ConfigureFreeDrag2DComponent);
		RefreshFreeDrag2DEnabled();
	}

	private void ConfigureFreeDrag2DComponent(FreeDrag2DComponent component)
	{
		if (!IsDestroyOrDestroying && !IsPendingDestroy)
		{
			if (!FreeDrag2DComponents.Contains(component))
			{
				FreeDrag2DComponents.Add(component);
			}
			component.SetDataCallback(OnFreeDrag2DStarted, OnFreeDrag2DUpdated, OnFreeDrag2DEnded, OnFreeDrag2DCanceled);
			component.SetInputEnabled(CanFreeDrag2D());
		}
	}

	private bool CanFreeDrag2D()
	{
		if (CanDrag() && !IsPendingDestroy && GamepadDragSpeed > 0f)
		{
			return !IsDragging;
		}
		return false;
	}

	private void RefreshFreeDrag2DEnabled()
	{
		bool inputEnabled = CanFreeDrag2D();
		foreach (FreeDrag2DComponent freeDrag2DComponent in FreeDrag2DComponents)
		{
			freeDrag2DComponent.SetInputEnabled(inputEnabled);
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		SetupFreeDrag2D();
	}

	private bool OnFreeDrag2DStarted()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!CanFreeDrag2D())
		{
			return false;
		}
		StopRebound();
		FVector2D anchorOffset = DragItem.GetAnchorOffset();
		FVector2D val = (ref anchorOffset) - (ref InitialAnchorOffset);
		RequestedOffsetX = GetRequestedOffset(val.X, MinimumOffset.X, MaximumOffset.X);
		RequestedOffsetY = GetRequestedOffset(val.Y, MinimumOffset.Y, MaximumOffset.Y);
		IsFreeDragging = true;
		return true;
	}

	private bool OnFreeDrag2DUpdated(FreeDrag2DInput input)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		if (!CanFreeDrag2D() || !IsFreeDragging)
		{
			return false;
		}
		RequestedOffsetX += (double)input.Value.X * (double)GamepadDragSpeed * (double)input.DeltaSeconds;
		RequestedOffsetY += (double)input.Value.Y * (double)GamepadDragSpeed * (double)input.DeltaSeconds;
		FVector2D val = new FVector2D(GetElasticOffset(RequestedOffsetX, MinimumOffset.X, MaximumOffset.X), GetElasticOffset(RequestedOffsetY, MinimumOffset.Y, MaximumOffset.Y));
		DragItem.SetAnchorOffset((ref InitialAnchorOffset) + (ref val));
		return true;
	}

	private void OnFreeDrag2DEnded()
	{
		FinishFreeDrag2D();
	}

	private void OnFreeDrag2DCanceled()
	{
		FinishFreeDrag2D();
	}

	private void FinishFreeDrag2D()
	{
		bool isFreeDragging = IsFreeDragging;
		IsFreeDragging = false;
		if (isFreeDragging && CanDrag() && !IsPendingDestroy && !IsDragging)
		{
			ReboundToBoundary();
		}
	}

	private (bool Success, FVector2D Position) TryGetPointerPosition(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FVector worldPointInPlane = eventData.GetWorldPointInPlane();
		FTransform val = DragParent.K2_GetComponentToWorld();
		FVector val2 = UKismetMathLibrary.InverseTransformLocation(ref val, worldPointInPlane);
		FVector2D val3 = new FVector2D(val2.X, val2.Y);
		return (Success: float.IsFinite(val3.X) && float.IsFinite(val3.Y), Position: val3);
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (CanDrag() && !IsDragging && eventData != null && ((UnrealObject)eventData).IsValid())
		{
			(bool, FVector2D) tuple = TryGetPointerPosition(eventData);
			if (tuple.Item1)
			{
				FVector2D item = tuple.Item2;
				StopRebound();
				FVector2D anchorOffset = DragItem.GetAnchorOffset();
				FVector2D val = (ref anchorOffset) - (ref InitialAnchorOffset);
				RequestedOffsetX = GetRequestedOffset(val.X, MinimumOffset.X, MaximumOffset.X);
				RequestedOffsetY = GetRequestedOffset(val.Y, MinimumOffset.Y, MaximumOffset.Y);
				LastPointerPosition = item;
				ActivePointerId = eventData.pointerID;
				IsDragging = true;
				RefreshFreeDrag2DEnabled();
			}
		}
	}

	private void OnPointerDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		if (CanDrag() && IsDragging && eventData != null && ((UnrealObject)eventData).IsValid() && eventData.pointerID == ActivePointerId)
		{
			(bool, FVector2D) tuple = TryGetPointerPosition(eventData);
			if (!tuple.Item1)
			{
				OnPointerReleased(eventData);
				return;
			}
			FVector2D item = tuple.Item2;
			RequestedOffsetX += ((double)item.X - (double)LastPointerPosition.X) * (double)DragRatio;
			RequestedOffsetY += ((double)item.Y - (double)LastPointerPosition.Y) * (double)DragRatio;
			LastPointerPosition = item;
			FVector2D val = new FVector2D(GetElasticOffset(RequestedOffsetX, MinimumOffset.X, MaximumOffset.X), GetElasticOffset(RequestedOffsetY, MinimumOffset.Y, MaximumOffset.Y));
			DragItem.SetAnchorOffset((ref InitialAnchorOffset) + (ref val));
		}
	}

	private void OnPointerReleased(ULGUIPointerEventData? eventData)
	{
		if (IsDragging && eventData != null && ((UnrealObject)eventData).IsValid() && eventData.pointerID == ActivePointerId)
		{
			IsDragging = false;
			ReboundToBoundary();
			RefreshFreeDrag2DEnabled();
		}
	}

	private float GetElasticOffset(double requested, float minimum, float maximum)
	{
		double num = Math.Clamp(requested, minimum, maximum);
		double num2 = requested - num;
		return (float)(num + num2 * (double)ElasticDistance / ((double)ElasticDistance + Math.Abs(num2)));
	}

	private double GetRequestedOffset(float displayed, float minimum, float maximum)
	{
		double num = Math.Clamp(displayed, minimum, maximum);
		double value = (double)displayed - num;
		double num2 = MathF.BitDecrement(ElasticDistance);
		value = Math.Clamp(value, 0.0 - num2, num2);
		return num + value * (double)ElasticDistance / ((double)ElasticDistance - Math.Abs(value));
	}

	private void ReboundToBoundary()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (CanDrag())
		{
			FVector2D anchorOffset = DragItem.GetAnchorOffset();
			FVector2D val = (ref anchorOffset) - (ref InitialAnchorOffset);
			FVector2D val2 = new FVector2D(Math.Clamp(val.X, MinimumOffset.X, MaximumOffset.X), Math.Clamp(val.Y, MinimumOffset.Y, MaximumOffset.Y));
			if (val.X != val2.X || val.Y != val2.Y)
			{
				StopRebound();
				PositionTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, TweenSetter, anchorOffset, (ref InitialAnchorOffset) + (ref val2), ReboundTime, 0f, (LTweenEase)2);
			}
		}
	}

	private void OnTweenUpdate(FVector2D position)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (CanDrag() && !IsDragging && !IsFreeDragging)
		{
			DragItem.SetAnchorOffset(position);
		}
	}

	private void StopRebound()
	{
		if (PositionTweener != null && ((UnrealObject)PositionTweener).IsValid())
		{
			PositionTweener.Kill(false);
		}
		PositionTweener = null;
	}

	private void StopInteraction()
	{
		IsPreviewVisible = false;
		IsDragging = false;
		RefreshFreeDrag2DEnabled();
		IsFreeDragging = false;
		StopRebound();
	}
}
