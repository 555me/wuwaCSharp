using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Container;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class MarkItemView(CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem holder) : MarkPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeMarkItemViewNewAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarkItemView _003C_003E4__this;

		public Action createCb;

		private UniTaskCompletionSource _003CloadingPromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected Obj, but got Unknown
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemView markItemView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CloadingPromise_003E5__2 = new UniTaskCompletionSource();
					markItemView.LoadingTaskCompletionSource = _003CloadingPromise_003E5__2;
					UniTask val = markItemView.CreateThenShowByPoolResourceIdAsync("UiItem_WorldMapMark_Prefab", markItemView.Holder.ViewRoot);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeMarkItemViewNewAsync_003Ed__39>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				_003CloadingPromise_003E5__2.TrySetResult();
				markItemView.LoadingTaskCompletionSource = null;
				createCb();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CloadingPromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CloadingPromise_003E5__2 = null;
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

	public const float SCALE_TWEEN_DURATION = 0.2f;

	public CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? Holder = holder;

	private bool MarkLogicSelected;

	private double MarkSelectedTime;

	private TimerHandle? RefreshTimer;

	public bool IsShowIcon = true;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private bool IsScaleChangedLast;

	protected IMarkItemComponentContext? MarkComponentContext;

	protected readonly Dictionary<EMarkViewComponentType, IMarkItemHandle> MarkItemComponentHandleMap = new Dictionary<EMarkViewComponentType, IMarkItemHandle>();

	protected MarkItemTopRightIconHandle MarkItemTopRightIconHandle => MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.TopRightIcon) as MarkItemTopRightIconHandle;

	protected IMarkItemHandle MarkItemRangeHandle => MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.Range);

	protected MarkItemNameHandle MarkItemNameHandle => (MarkItemNameHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.Name);

	protected MarkItemOutOfBoundHandle MarkItemOutOfBoundHandle => (MarkItemOutOfBoundHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.OutOfBound);

	protected MarkItemSelectHandle MarkItemSelectHandle => (MarkItemSelectHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.Select);

	protected MarkItemTrackHandle MarkItemTrackHandle => (MarkItemTrackHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.Track);

	protected MarkItemChildIconHandle MarkItemChildIconHandle => (MarkItemChildIconHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.ChildIcon);

	protected MarkItemVerticalPointerHandle MarkItemVerticalPointerHandle => (MarkItemVerticalPointerHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.VerticalPointer);

	protected MarkItemGravityReverseIconHandle MarkItemGravityReverseIconHandle => (MarkItemGravityReverseIconHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.GravityReverse);

	protected MarkItemAutoPilotTrackHandle MarkItemAutoPilotTrackHandle => (MarkItemAutoPilotTrackHandle)MarkItemComponentHandleMap.GetValueOrDefault(EMarkViewComponentType.AutoPilotTrack);

	public bool IsSelected => Holder.IsSelected;

	public bool ViewInitialized { get; private set; }

	public bool IsViewReady
	{
		get
		{
			if ((IsStart || IsShowOrShowing) && !IsDestroyOrDestroying)
			{
				return !IsHideOrHiding;
			}
			return false;
		}
	}

	public void NotifySelectedChanged(bool newState)
	{
		OnSelectedStateChange(newState);
	}

	protected virtual void OnSelectedStateChange(bool newState)
	{
	}

	[AsyncStateMachine(typeof(_003CInitializeMarkItemViewNewAsync_003Ed__39))]
	public UniTask InitializeMarkItemViewNewAsync(Action createCb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeMarkItemViewNewAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.createCb = createCb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeMarkItemViewNewAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void InitializeData(CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem holder)
	{
		Holder = holder;
		OnDataInitialized(Holder);
	}

	public void InitializeView()
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (ViewInitialized)
		{
			return;
		}
		ViewInitialized = true;
		((UUIItem)GetSprite(2)).SetUIActive(false);
		((UUIItem)GetSprite(1)).SetUIActive(false);
		RefreshActorLabel();
		ResetScale();
		InitComponentHandles();
		ApplyRootAnchorOffset();
		OnViewInitialize();
		if (Holder.MapType != EMapType.WorldMap)
		{
			return;
		}
		UUISprite sprite = GetSprite(4);
		object key = Holder.MarkId;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("MarkId", Holder.MarkId);
		ref(string, object) reference = ref buffer[1];
		object item;
		if (sprite == null)
		{
			item = null;
		}
		else
		{
			ULGUISpriteData_BaseObject sprite2 = ((UUISpriteBase)sprite).GetSprite();
			if (sprite2 == null)
			{
				item = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)sprite2).GetClass();
				item = val.GetName();
			}
		}
		reference = ("className", item);
		ref(string, object) reference2 = ref buffer[2];
		object item2;
		if (sprite == null)
		{
			item2 = null;
		}
		else
		{
			ULGUISpriteData_BaseObject sprite3 = ((UUISpriteBase)sprite).sprite;
			item2 = ((sprite3 != null) ? sprite3.GetAtlasTexture() : null);
		}
		reference2 = ("GetAtlasTexture", item2);
		buffer[3] = ("bNotUseDynamicSpriteAtlas", (sprite != null) ? new bool?(((UUISpriteBase)sprite).bNotUseDynamicSpriteAtlas) : ((bool?)null));
		MapLogger.InfoOnce(key, (ELogAuthor)87, "MapMarkSprite", buffer);
	}

	public void RefreshView()
	{
		IsShowIcon = true;
		RefreshActorLabel();
		ApplyRootAnchorOffset();
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		if (item != null)
		{
			item.SetAlpha(1f);
		}
		RefreshDisplayStyle();
		MarkComponentContext.MarkItem = Holder;
		MarkComponentContext.MarkParentItem = RootItem.GetParentAsUIItem();
		MarkComponentContext.MarkRootItem = RootItem;
		ResetComponentHandlesVisibleState();
		ResetScale();
		ResetIcon();
		OnViewRefresh();
		DoRegisterEvents();
	}

	public void RefreshDisplayStyle()
	{
		if (Holder != null && !IsDestroyOrDestroying)
		{
			bool flag = Holder.MapType == EMapType.WorldMap && WorldMapModel.Instance.MarkDisplayStyle == EWorldMapMarkDisplayStyle.Translucent;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAlpha(flag ? 0.5f : 1f);
			}
		}
	}

	public void RecycleView(bool? recycleToPoolImmediately)
	{
		DoUnRegisterEvents();
		OnViewRecycle();
		if (recycleToPoolImmediately == true)
		{
			RecycleToPool();
			return;
		}
		SetVisible(visible: false);
		MarkSpritePool.UnRef(ComponentId);
		OnRecycle();
	}

	public override void RecycleToPool()
	{
		DestroyView();
		base.RecycleToPool();
	}

	public void DestroyView()
	{
		DisposeComponentHandles();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		EventSystem.Instance.Emit(EEventName.OnMarkItemViewDestroy, this);
		ClearData();
	}

	public void ClearData()
	{
		Holder = null;
	}

	protected virtual void OnDataInitialized(CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem holder)
	{
	}

	protected virtual void OnViewInitialize()
	{
	}

	protected virtual void OnViewRefresh()
	{
	}

	protected virtual void OnViewRecycle()
	{
	}

	public virtual void RefreshGamePlayStateView()
	{
	}

	public virtual UUIItem? GetIconItem()
	{
		return (UUIItem?)(object)GetSprite(1);
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		if (Holder != null)
		{
			CreateComponentHandles();
			InitLevelSequencePlayer();
			EventSystem.Instance.Emit(EEventName.OnMarkItemViewCreate, this);
		}
	}

	protected override void OnBeforeDestroy()
	{
		DisposeComponentHandles();
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		LoadingTaskCompletionSource = null;
		EventSystem.Instance.Emit(EEventName.OnMarkItemViewDestroy, this);
		Holder = null;
	}

	protected void RefreshActorLabel()
	{
	}

	private FVector GetParentWorldScale()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		UUIItem? rootItem = RootItem;
		USceneComponent val = ((rootItem != null) ? ((USceneComponent)rootItem).GetAttachParent() : null);
		while (val != null && ((UnrealObject)val).IsValid())
		{
			FVector relativeScale3D = val.RelativeScale3D;
			num *= relativeScale3D.X;
			num2 *= relativeScale3D.Y;
			num3 *= relativeScale3D.Z;
			val = val.GetAttachParent();
		}
		return new FVector((Math.Abs(num) > 1E-08f) ? num : 1f, (Math.Abs(num2) > 1E-08f) ? num2 : 1f, (Math.Abs(num3) > 1E-08f) ? num3 : 1f);
	}

	protected void InitLevelSequencePlayer()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
			LevelSequencePlayer.BindSequenceStartEvent(OnLevelSequenceStart);
			LevelSequencePlayer.BindSequenceCloseEvent(OnLevelSequenceStop);
		}
	}

	public virtual void SetScale(float scale)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (IsHolderValid())
		{
			bool flag = Holder.MapType == EMapType.MiniMap;
			float num = (flag ? 1f : WorldMapModel.Instance.MapScale);
			float num2 = 1f / num;
			FVector val = (flag ? GetParentWorldScale() : Vector.OneVector);
			float num3 = scale * num2 / val.X;
			float num4 = scale * num2 / val.Y;
			float num5 = scale * num2 / val.Z;
			FVector val2 = new FVector(num3, num4, num5);
			RootItem.SetUIRelativeScale3D(ref val2);
		}
	}

	protected bool IsHolderValid()
	{
		if (Holder != null)
		{
			return ViewInitialized;
		}
		return false;
	}

	public void OnUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		if (Holder == null || IsRegister)
		{
			return;
		}
		IsScaleChangedLast = bIsScale;
		CheckPlayShowHideSequence();
		if (Holder.MapType == EMapType.WorldMap)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null && rootItem.bIsUIActive)
			{
				PlayAndSetScaleSelected(IsSelected);
			}
		}
		bool isCanShowView = Holder.IsCanShowView;
		if (!isCanShowView)
		{
			return;
		}
		if (isCanShowView)
		{
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 == null || !rootItem2.bIsUIActive)
			{
				SetUiActive(visibility: true);
			}
		}
		if (MarkComponentContext != null)
		{
			UpdateComponents(playerLocation, bDragging);
			OnSafeUpdate(playerLocation, bDragging, bIsScale);
			OnLateUpdate();
			if (!isCanShowView && Holder.NeedPlayShowOrHideSeq == null)
			{
				SetUiActive(visibility: false);
			}
		}
	}

	public void ApplyOutOfBoundActive(bool active)
	{
		MarkItemOutOfBoundHandle.SetVisible(active);
		MarkItemOutOfBoundHandle.ApplyModified();
	}

	private void UpdateComponents(Vector playerLocation, bool bDragging = false)
	{
		MarkItemTrackHandle.SetVisible(Holder.IsTracked && !bDragging);
		MarkItemSelectHandle.SetVisible(IsSelected);
		MarkItemVerticalPointerHandle.UpdateVerticalPointerType(Holder.WorldPosition, playerLocation);
		MarkItemAutoPilotTrackHandle.SetVisible(Holder.IsAutoPilotTracked);
		MarkItemGravityReverseIconHandle.SetVisible(Holder.ShowGravityReverseIcon);
		UpdateComponentHandles();
	}

	protected virtual void OnSafeUpdate(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
	}

	protected virtual void OnLateUpdate()
	{
		UpdateGravityIcon();
		ApplyComponentHandlesModified();
	}

	private void CheckPlayShowHideSequence()
	{
		if (Holder == null)
		{
			return;
		}
		if (IsScaleChangedLast)
		{
			if (Holder.NeedPlayShowOrHideSeq != null)
			{
				string needPlayShowOrHideSeq = Holder.NeedPlayShowOrHideSeq;
				if (!(needPlayShowOrHideSeq == "ShowView"))
				{
					if (needPlayShowOrHideSeq == "HideView")
					{
						PlayOutShowScaleRangeSequence();
					}
				}
				else
				{
					PlayInShowScaleRangeSequence();
				}
				Holder.NeedPlayShowOrHideSeq = null;
			}
		}
		else
		{
			Holder.NeedPlayShowOrHideSeq = null;
			Holder.OnLevelSequenceStop("HideView");
		}
		IsScaleChangedLast = false;
	}

	private void ResetIcon()
	{
		OnIconPathChanged(Holder.IconPath);
		UpdateGravityIcon();
	}

	private void UpdateGravityIcon()
	{
		((UUIItem)GetSprite(1)).SetAlpha(WorldMapModel.Instance.IsMarkInGravityLayer(Holder.MarkId, Holder.Gravity) ? 1f : 0.4f);
	}

	public virtual void OnIconPathChanged(string iconPath)
	{
		UUISprite sprite = GetSprite(1);
		LoadIcon(sprite, iconPath);
	}

	protected void LoadIcon(UUISprite iconComponent, string iconPath)
	{
		if (!ObjectUtils.IsValid((UObject)(object)iconComponent))
		{
			return;
		}
		if (!string.IsNullOrEmpty(iconPath))
		{
			SetSpriteByPath(iconPath, iconComponent, setSize: false, null, (bool _) =>
			{
				if (((UnrealObject)iconComponent).IsValid())
				{
					((UUIItem)iconComponent).SetUIActive(IsShowIcon);
				}
			});
		}
		else
		{
			((UUIItem)iconComponent).SetUIActive(false);
		}
	}

	public virtual bool GetInteractiveFlag()
	{
		return Holder?.IsCanShowView ?? false;
	}

	protected virtual void OnLevelSequenceStart(string sequenceName)
	{
		Holder?.OnLevelSequenceStart(sequenceName);
	}

	protected virtual void OnLevelSequenceStop(string sequenceName)
	{
		Holder?.OnLevelSequenceStop(sequenceName);
		if (!(sequenceName == "HideView"))
		{
			if (sequenceName == "ShowView")
			{
				RefreshDisplayStyle();
			}
			return;
		}
		bool showMarkView = Holder.ShowMarkView;
		SetUiActive(showMarkView);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetAlpha(1f);
		}
	}

	protected void PlayInShowScaleRangeSequence()
	{
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlayLevelSequenceByName("ShowView");
	}

	protected void PlayOutShowScaleRangeSequence()
	{
		LevelSequencePlayer.StopCurrentSequence();
		LevelSequencePlayer.PlayLevelSequenceByName("HideView");
	}

	public virtual UniTask PlayUnlockSequence()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	private void PlayAndSetScaleSelected(bool selected)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		if (MarkLogicSelected == selected)
		{
			if (!IsOnScaleTween())
			{
				float num = (MarkLogicSelected ? ConfigCommonParamById.GetFloatConfig("MapMarkSelectedAdditionScale").Value : 0f);
				float scale = Holder.MarkScale + num;
				SetScale(scale);
			}
		}
		else
		{
			MarkLogicSelected = selected;
			MarkSelectedTime = Time.Instance.NowSeconds;
			ClearTimer();
			RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, 50f, 1f, (Stat)null, (string)null, true);
		}
	}

	private void OnTimerRefresh(float delta)
	{
		if (Holder == null)
		{
			ClearTimer();
			return;
		}
		float value = ConfigCommonParamById.GetFloatConfig("MapMarkSelectedAdditionScale").Value;
		float num = Holder.MarkScale + value;
		if (IsOnScaleTween())
		{
			double num2 = (Time.Instance.NowSeconds - MarkSelectedTime) / 0.20000000298023224;
			float num3 = (MarkLogicSelected ? Holder.MarkScale : num);
			float num4 = (MarkLogicSelected ? num : Holder.MarkScale);
			double num5 = MathUtils.Instance.Lerp((double)num3, (double)num4, num2);
			SetScale((float)num5);
		}
		else
		{
			ClearTimer();
			PlayAndSetScaleSelected(MarkLogicSelected);
		}
	}

	private bool IsOnScaleTween()
	{
		if (MarkSelectedTime > 0.0)
		{
			return MarkSelectedTime + 0.20000000298023224 >= Time.Instance.NowSeconds;
		}
		return false;
	}

	private void ClearTimer()
	{
		if (TimerSystem.GameplayTimeInstance.Has(RefreshTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	public void OnRecycle()
	{
		RecycleHandles();
		LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		MarkSpritePool.UnRef(ComponentId);
		ClearTimer();
	}

	protected void ApplyRootAnchorOffset()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		RootItem.SetAnchorOffset(Vector2D.Create(Holder.InitUiPosition.X, Holder.InitUiPosition.Y).ToUeVector2D(false));
	}

	private void ResetScale()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		SetScale(Holder.MarkScale);
		float configScale = Holder.ConfigScale;
		FVector uIItemScale = new FVector(configScale, configScale, configScale);
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIItemScale(uIItemScale);
		}
		UUISprite? sprite2 = GetSprite(4);
		if (sprite2 != null)
		{
			FVectorDouble val = Holder.CornerScaleVector.ToUeVector(false);
			((UUIItem)sprite2).SetUIItemScale(FVectorDouble.op_Implicit(ref val));
		}
	}

	private void InitComponentHandles()
	{
		foreach (IMarkItemHandle value in MarkItemComponentHandleMap.Values)
		{
			value.Init();
		}
	}

	protected virtual void CreateComponentHandles()
	{
		((UUISpriteBase)GetSprite(4)).bNotUseDynamicSpriteAtlas = true;
		MarkComponentContext = new MarkItemComponentContext
		{
			TopRightIconSprite = GetSprite(4),
			SetSpriteByPathAction = SetSpriteByPath,
			MarkComponentContainer = GetItem(0),
			MarkParentItem = RootItem.GetParentAsUIItem(),
			MarkRootItem = RootItem,
			MarkItem = Holder
		};
		MarkItemComponentHandleMap[EMarkViewComponentType.TopRightIcon] = CreateTopRightHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.Range] = CreateRangeHandle<MarkRangeImageComponent>(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.Name] = CreateNameHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.OutOfBound] = CreateOutOfBoundHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.Select] = CreateSelectHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.Track] = CreateTrackHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.ChildIcon] = CreateChildIconHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.VerticalPointer] = CreateVerticalPointerHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.GravityReverse] = CreateGravityReverseIconHandle(MarkComponentContext);
		MarkItemComponentHandleMap[EMarkViewComponentType.AutoPilotTrack] = CreateAutoPilotTrackHandle(MarkComponentContext);
	}

	private void UpdateComponentHandles()
	{
		if (!MarkComponentContext.CanExecuteComponentLogic())
		{
			return;
		}
		foreach (IMarkItemHandle value in MarkItemComponentHandleMap.Values)
		{
			value.UpdateNoCheck();
		}
	}

	private void ApplyComponentHandlesModified()
	{
		if (!MarkComponentContext.CanExecuteComponentLogic())
		{
			return;
		}
		foreach (IMarkItemHandle value in MarkItemComponentHandleMap.Values)
		{
			value.ApplyModifiedNoCheck();
		}
	}

	private void ResetComponentHandlesVisibleState()
	{
		foreach (IMarkItemHandle value in MarkItemComponentHandleMap.Values)
		{
			value.ResetVisibleState();
		}
	}

	private void RecycleHandles()
	{
		foreach (IMarkItemHandle value in MarkItemComponentHandleMap.Values)
		{
			value.SetVisible(active: false);
			value.ApplyModified();
		}
	}

	private void DisposeComponentHandles()
	{
		foreach (IMarkItemHandle value in MarkItemComponentHandleMap.Values)
		{
			value.Dispose();
		}
		MarkItemComponentHandleMap.Clear();
	}

	protected virtual IMarkItemHandle CreateTopRightHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemTopRightIconHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateRangeHandle<T>(IMarkItemComponentContext markComponentContext) where T : MarkPanelBase, new()
	{
		return new MarkItemRangeHandle<T>(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateNameHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemNameHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateOutOfBoundHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemOutOfBoundHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateSelectHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemSelectHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateTrackHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemTrackHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateChildIconHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemChildIconHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateVerticalPointerHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemVerticalPointerHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateGravityReverseIconHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemGravityReverseIconHandle(markComponentContext);
	}

	protected virtual IMarkItemHandle CreateAutoPilotTrackHandle(IMarkItemComponentContext markComponentContext)
	{
		return new MarkItemAutoPilotTrackHandle(markComponentContext);
	}
}
