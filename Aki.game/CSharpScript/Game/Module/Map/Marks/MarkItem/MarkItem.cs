using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.ViewComponent.SteamingLoad;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public abstract class MarkItem : IWorldMapStreamingObject
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CGetRootItemAsync_003Ed__211 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		public MarkItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItem markItem = _003C_003E4__this;
			UUIItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				if (markItem.View != null)
				{
					if (markItem.View.IsCreating)
					{
						UniTask task = markItem.View.LoadingPromise.Task;
						val = task.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetRootItemAsync_003Ed__211>(ref val, ref this);
							return;
						}
						goto IL_0088;
					}
					goto IL_008f;
				}
				result = null;
				goto end_IL_000e;
				IL_008f:
				result = markItem.View.GetRootItem();
				goto end_IL_000e;
				IL_0088:
				val.GetResult();
				goto IL_008f;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitInnerViewAsync_003Ed__136 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarkItem _003C_003E4__this;

		public CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView view;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItem markItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					MarkItem markItem2 = _003C_003E4__this;
					CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView view = this.view;
					UniTask val = markItem.View.InitializeMarkItemViewNewAsync(() =>
					{
						if (markItem2.View == view)
						{
							markItem2.InitInnerView();
						}
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitInnerViewAsync_003Ed__136>(ref val2, ref this);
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
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CViewUpdateAsync_003Ed__127 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarkItem _003C_003E4__this;

		public Vector playerLocation;

		public bool bDragging;

		public bool bIsScale;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItem markItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					markItem.CreateOrCycleView();
					if (markItem.View?.LoadingPromise == null)
					{
						goto IL_0093;
					}
					UniTask task = markItem.View.LoadingPromise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CViewUpdateAsync_003Ed__127>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				goto IL_0093;
				IL_0093:
				if (!markItem.IsDestroy && markItem.View != null && !markItem.View.IsDestroyOrDestroying)
				{
					markItem.View.OnUpdate(playerLocation, bDragging, bIsScale);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	public IMarkConfig? Config;

	public bool IsTempMapMark;

	private float CornerScaleInner = 1f;

	private Vector? UiPositionVector;

	private Vector? WorldPositionVector;

	private readonly Vector2D PreloadThreshold = Vector2D.Create(0.0, 0.0);

	private int CachedDungeonMapConfigId;

	private int? CachedDungeonLocateWorldMapId;

	private bool CachedIsBelongWorld;

	private Vector? AnchorOffsetVector;

	private TTrackTarget? TrackTargetInner;

	protected bool EnableCachePosition = true;

	private ETrackSource TrackSourceInner = ETrackSource.Instance;

	private UUIItem? InnerViewRoot;

	private string Icon = string.Empty;

	public string TopRightIconPath = string.Empty;

	public bool ShowTopRightIcon;

	public string ChildIconPath = string.Empty;

	public bool ShowChildIcon;

	public float RangeSize;

	public Vector2D? OutOfBoundDirection;

	public bool IsOutOfBoundDirectionDirty;

	private bool _isOutOfBoundInner;

	private bool IsCanShowViewInner;

	protected bool IsCanShowViewFinally;

	public bool IsVisible { get; set; }

	public abstract int MarkId { get; set; }

	public abstract EMarkType MarkType { get; }

	public virtual EMarkItemType MarkItemType => EMarkItemType.Common;

	public EMapType MapType { get; set; }

	public int? EntityId { get; set; }

	public virtual EMapGravityDirection Gravity => EMapGravityDirection.All;

	public bool ShowGravityReverseIcon => WorldMapModel.Instance.CanShowMarkGravityChildIcon(MarkId, Gravity);

	public int ShowPriority { get; set; }

	public bool IsDestroy { get; set; }

	public bool IsIgnoreScaleShow { get; set; }

	public float ConfigScale { get; set; } = 1f;

	public float CornerScale
	{
		get
		{
			return CornerScaleInner;
		}
		set
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected Obj, but got Unknown
			CornerScaleInner = value;
			CornerScaleVector = new Vector((double)value, (double)value, (double)value);
		}
	}

	public Vector CornerScaleVector { get; private set; } = new Vector(1.0, 1.0, 1.0);

	public float TrackFxScale { get; set; } = 1f;

	private bool IsTeleporting => TeleportModel.Instance.IsTeleport;

	public int GridId { get; set; }

	public virtual int MapId => 0;

	public virtual int? InstanceDungeonId => null;

	public virtual int? RelativeInstanceDungeonId => InstanceDungeonId;

	public virtual int RelativeGamePlayId => 0;

	public virtual bool IsRelativeLevelPlay => false;

	public bool HasRequestGamePlay { get; set; }

	public int InstanceDungeonOrMapConfigId
	{
		get
		{
			int? instanceDungeonId = InstanceDungeonId;
			if ((instanceDungeonId.HasValue && instanceDungeonId.GetValueOrDefault() != 0) || 1 == 0)
			{
				return InstanceDungeonId.Value;
			}
			return MapId;
		}
	}

	public string? NeedPlayShowOrHideSeq { get; set; }

	public bool NeedPlayStartSequence { get; set; }

	public float MarkScale { get; }

	public Vector UiPosition
	{
		get
		{
			if (UiPositionVector == null)
			{
				return MapUtil.WorldPosition2UiPosition(WorldPosition, UiPositionVector);
			}
			return UiPositionVector;
		}
	}

	public Vector InitUiPosition
	{
		get
		{
			if (AnchorOffsetVector != null)
			{
				return AnchorOffsetVector;
			}
			return UiPosition;
		}
	}

	public bool IsSelectThisFloor { get; set; }

	public Vector WorldPosition
	{
		get
		{
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Expected Obj, but got Unknown
			if (MapType != EMapType.WorldMap && TrackTarget is TTrackTarget_Vector2D)
			{
				Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
				Vector2D value = (TrackTarget as TTrackTarget_Vector2D).Value;
				if (VectorSquareDistance(playerLocation, value) * 0.009999999776482582 * 0.009999999776482582 < 3600.0 && !IsTeleporting)
				{
					Vector val = MapUtil.WorldPosition2UiPosition(Vector.Create(value.X, value.Y, 0.0));
					Vector markPosition = MapController.Instance.GetMarkPosition(val.X, 0.0 - val.Y);
					if (markPosition != null)
					{
						UpdateCustomMapMarkPosition(markPosition);
					}
					else
					{
						TrackTarget = new TTrackTarget_Vector(Vector.Create(value.X, value.Y, 0.0));
					}
				}
			}
			if (WorldPositionVector == null || !EnableCachePosition)
			{
				WorldPositionVector = MapUtil.GetTrackPositionByTrackTargetConfig(TrackTarget, MapId, WorldPositionVector);
				if (WorldPositionVector == null)
				{
					WorldPositionVector = new Vector();
				}
				UiPositionVector = MapUtil.WorldPosition2UiPosition(WorldPositionVector, UiPositionVector);
			}
			return WorldPositionVector;
		}
	}

	public virtual bool IsStreaming { get; set; } = true;

	public bool IsInAoiRange { get; set; }

	public TTrackTarget? TrackTarget
	{
		get
		{
			return TrackTargetInner;
		}
		set
		{
			TrackTargetInner = value;
			UiPositionVector = null;
			WorldPositionVector = null;
			AnchorOffsetVector = null;
		}
	}

	public virtual int? TrackAreaId => null;

	public ETrackSource TrackSource => TrackSourceInner;

	public bool IsTracked { get; private set; }

	public bool IsAutoPilotTracked { get; private set; }

	public virtual bool PermanentUpdate
	{
		get
		{
			if (!IsTracked && !IsSelected)
			{
				return MarkDefine.PermanentUpdateTypeSet.Contains(MarkType);
			}
			return true;
		}
	}

	public bool CanOutOfBound
	{
		get
		{
			if (!IsTracked)
			{
				return MarkDefine.CanOutOfBoundUpdateTypeSet.Contains(MarkType);
			}
			if (MapType == EMapType.WorldMap)
			{
				return WorldMapModel.Instance.CanShowTrackedOutOfBound;
			}
			return true;
		}
	}

	public UUIItem? ViewRoot => InnerViewRoot;

	public CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView? View { get; set; }

	public virtual string IconPath
	{
		get
		{
			return Icon;
		}
		set
		{
			if (!string.Equals(Icon, value, StringComparison.Ordinal))
			{
				Icon = value;
			}
		}
	}

	public virtual bool EnableVerticalPointer => true;

	public bool ShowMarkView { get; private set; }

	public bool ShowMarkViewDirty { get; private set; } = true;

	public bool IsOutOfBound
	{
		get
		{
			return _isOutOfBoundInner;
		}
		set
		{
			_isOutOfBoundInner = value;
			CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView view = View;
			if (view != null && view.IsViewReady)
			{
				View.ApplyOutOfBoundActive(value);
			}
		}
	}

	public bool IsSelected { get; private set; }

	private bool IsCanShowViewExtra => MapModel.Instance.GetMarkForceVisible(MarkType, MarkId);

	protected bool IsCanShowViewIntermediately
	{
		get
		{
			if (IsCanShowViewInner)
			{
				return IsCanShowViewExtra;
			}
			return false;
		}
	}

	public bool IsCanShowView
	{
		get
		{
			if (!IsCanShowViewIntermediately)
			{
				return IsCanShowViewFinally;
			}
			return true;
		}
		set
		{
			IsCanShowViewInner = value;
		}
	}

	public virtual bool IsGamePlayFinishWithReward => IsGamePlayFinishRaw();

	public virtual Vector2D GetDisplayUiPosition(float mapScale)
	{
		return Vector2D.Create(UiPosition.X, UiPosition.Y);
	}

	public void SetAnchorOffset(Vector2D value)
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (Math.Abs(value.X - (AnchorOffsetVector?.X ?? 0.0)) > 1E-08 || Math.Abs(value.Y - (AnchorOffsetVector?.Y ?? 0.0)) > 1E-08)
		{
			UUIItem val = View?.GetRootItem();
			AnchorOffsetVector = Vector.Create(value.X, value.Y, 0.0);
			if (ObjectUtils.IsValid((UObject)(object)val))
			{
				FVector2D anchorOffset = value.ToUeVector2D(false);
				val.SetAnchorOffset(anchorOffset);
			}
		}
	}

	public virtual bool IsMultiMap()
	{
		return false;
	}

	public virtual bool LocateInGround()
	{
		return true;
	}

	public virtual bool ConnectGround()
	{
		return true;
	}

	public virtual int GetMultiMapId()
	{
		return 0;
	}

	public virtual bool ShowSecondaryUiMultiMapIcon()
	{
		if (IsMultiMap())
		{
			return !LocateInGround();
		}
		return false;
	}

	public virtual bool GetIsSelectThisFloor()
	{
		if (IsMultiMap())
		{
			int multiMapId = GetMultiMapId();
			if (MapType == EMapType.MiniMap)
			{
				return InMultiMapArea(multiMapId);
			}
			return WorldMapModel.Instance.WorldMapCurrentMultiMapId == multiMapId;
		}
		return false;
	}

	protected bool InMultiMapArea(int multiMapId)
	{
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		return MapConfig.Instance.IsAreaInSubMap(multiMapId, currentAreaId);
	}

	private double VectorSquareDistance(Vector vector3D, Vector2D vector2D)
	{
		return Math.Pow(vector3D.X - vector2D.X, 2.0) + Math.Pow(vector3D.Y - vector2D.Y, 2.0);
	}

	public void UpdateCustomMapMarkPosition(Vector hitResult)
	{
		if (MarkType == EMarkType.Custom)
		{
			Vector position = Vector.Create(hitResult.X, 0.0 - hitResult.Y, hitResult.Z);
			Vector markPos = Vector.Create(hitResult.X, hitResult.Y, hitResult.Z);
			Vector val = MapUtil.UiPosition2WorldPosition(position);
			TrackTarget = new TTrackTarget_Vector(val);
			MapController.Instance.UpdateCustomMapMarkPosition(MarkId, markPos);
			Vector val2 = Vector.Create();
			val.Multiply(0.009999999776482582, val2);
			MapModel.Instance.UpdateCustomMarkInfo(MarkId, val2);
			TrackModel.Instance.UpdateTrackData(TrackSourceInner, MarkId, TrackTarget);
		}
	}

	public MarkItem(UUIItem parent, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		MapType = mapType;
		MarkScale = markScale;
		InnerViewRoot = parent;
		TrackSourceInner = trackSource;
		UiPositionVector = null;
		WorldPositionVector = Vector.Create();
	}

	public void OnLoad()
	{
	}

	public void OnUnload()
	{
	}

	public Vector2D GetPreloadThreshold()
	{
		return PreloadThreshold;
	}

	public Vector GetUiPosition()
	{
		return UiPosition;
	}

	public void Initialize()
	{
		IsOutOfBound = false;
		IsInAoiRange = false;
		ShowMarkView = false;
		ShowMarkViewDirty = true;
		int instanceDungeonOrMapConfigId = InstanceDungeonOrMapConfigId;
		CachedDungeonMapConfigId = MapModel.Instance.GetDungeonMapConfigId(instanceDungeonOrMapConfigId);
		CachedDungeonLocateWorldMapId = MapModel.Instance.GetDungeonLocateWorldMapId(instanceDungeonOrMapConfigId);
		CachedIsBelongWorld = WorldMapConfig.Instance?.IsMapInWorld(instanceDungeonOrMapConfigId) ?? false;
		OnInitialize();
	}

	protected virtual void OnInitialize()
	{
	}

	public void SetTrackData(TTrackTarget trackTarget)
	{
		TrackTarget = trackTarget;
	}

	public void LogicUpdate(Vector playerLocation)
	{
		OnUpdate(playerLocation);
		UpdateVisibleRelativeState();
	}

	[AsyncStateMachine(typeof(_003CViewUpdateAsync_003Ed__127))]
	public UniTask ViewUpdateAsync(Vector playerLocation, bool bDragging = false, bool bIsScale = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CViewUpdateAsync_003Ed__127 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playerLocation = playerLocation;
		obj.bDragging = bDragging;
		obj.bIsScale = bIsScale;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CViewUpdateAsync_003Ed__127>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Destroy(bool recycleToPoolImmediately = true)
	{
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("markType", MarkType);
		buffer[1] = ("MarkId", MarkId);
		buffer[2] = ("InstanceDungeonId", InstanceDungeonId);
		buffer[3] = ("MapId", MapId);
		MapLogger.Debug((ELogAuthor)64, "标记系统->MarkItem.Destroy", buffer);
		IsDestroy = true;
		OnDestroy();
		RecycleView(recycleToPoolImmediately);
		InnerViewRoot = null;
	}

	protected abstract CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView CreateView();

	protected abstract EMarkItemViewType GetMarkItemViewType();

	private void ShowView()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (View == null)
		{
			EMarkItemViewType markItemViewType = GetMarkItemViewType();
			CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView markItemView = MarkItemViewPoolFactory.Get<CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView>(MapType, markItemViewType);
			if (markItemView != null)
			{
				View = markItemView;
				InitInnerView();
			}
			else
			{
				View = CreateView();
				CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView view = View;
				InitInnerViewAsync(view);
			}
		}
		else
		{
			InitInnerView();
		}
	}

	[AsyncStateMachine(typeof(_003CInitInnerViewAsync_003Ed__136))]
	private UniTask InitInnerViewAsync(CSharpScript.Game.Module.Map.Marks.MarkItemView.MarkItemView view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInitInnerViewAsync_003Ed__136 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitInnerViewAsync_003Ed__136>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitInnerView()
	{
		if (View != null && View.LoadingPromise == null && !IsDestroy && !View.IsDestroyOrDestroying)
		{
			View.InitializeData(this);
			View.InitializeView();
			View.RefreshView();
		}
	}

	private void RecycleView(bool recycleToPoolImmediately = false)
	{
		if (View == null)
		{
			return;
		}
		EMarkItemViewType markItemViewType = GetMarkItemViewType();
		if (!View.ViewInitialized)
		{
			View.RecycleToPool();
			View = null;
			return;
		}
		View.RecycleView(recycleToPoolImmediately);
		if (!recycleToPoolImmediately)
		{
			MarkItemViewPoolFactory.Recycle(MapType, markItemViewType, View);
		}
		View = null;
	}

	public int GetWorldMapAreaId()
	{
		int valueOrDefault = TrackAreaId.GetValueOrDefault();
		int mapId = MapId;
		if (valueOrDefault != 0 || mapId != 912)
		{
			return valueOrDefault;
		}
		MapModel instance = MapModel.Instance;
		valueOrDefault = instance.GetMarkAreaId(MarkId, MarkType);
		return instance.ResolveWorldMapMarkAreaId(mapId, valueOrDefault, TrackTarget);
	}

	protected virtual void UpdateVisibleRelativeState()
	{
		EMapType mapType = MapType;
		bool flag = !IsInConsistentDistrict();
		bool isSelected = IsSelected;
		bool flag2 = IsTracking();
		bool flag3 = CheckCanShowInGravityLayer(flag2);
		bool flag4 = CheckCanShowInMultiMap();
		bool flag5 = ((CheckCanShowView() & flag4) | isSelected | flag2) & flag3;
		bool flag6 = (flag & flag5) && CheckCanShowInBoxArea();
		if (MarkItemType != EMarkItemType.Config)
		{
			flag6 &= IsTempMapMarkShow();
		}
		if (MarkType != EMarkType.AreaMark && MarkType != EMarkType.Quest && MapHelper.IsRecallContextMismatched(MarkId))
		{
			flag6 = false;
		}
		IsCanShowView = flag6;
		IsTracked = flag2;
		int markId = MarkId;
		if (markId > 0)
		{
			IsAutoPilotTracked = AutoPilotModel.Instance.GetIsTracking(markId);
		}
		bool showMarkView;
		if (!flag6 || !flag)
		{
			showMarkView = false;
		}
		else
		{
			if ((mapType != EMapType.MiniMap) | flag2)
			{
				IsInAoiRange = true;
			}
			showMarkView = flag2 || IsInAoiRange;
		}
		showMarkView = CheckExtraUiMarkVisible(showMarkView, mapType, markId);
		SetShowMarkView(showMarkView);
	}

	private bool CheckExtraUiMarkVisible(bool showMarkView, EMapType mapType, int markId)
	{
		MapModel instance = MapModel.Instance;
		bool flag = showMarkView;
		if (instance.HasExtraUiMarkType(mapType))
		{
			flag = instance.IsExtraUiMarkType(mapType, MarkType);
		}
		if (markId != 0 && instance.HasExtraUiMarkId(mapType))
		{
			flag = flag || instance.IsExtraUiMarkId(mapType, markId);
		}
		flag = flag && CheckCanShowViewInExtraUi();
		if (flag && IsTracked && mapType == EMapType.WorldMap && !WorldMapModel.Instance.CanShowTrackedMark)
		{
			flag = false;
		}
		if (instance.HasExtraUiTileRange(mapType))
		{
			flag = flag && instance.IsInExtraUiTileRange(mapType, UiPosition);
		}
		return flag;
	}

	public void CreateOrCycleView()
	{
		if (ShowMarkViewDirty)
		{
			bool showMarkView = ShowMarkView;
			CleanShowMarkViewDirty();
			if (showMarkView)
			{
				ShowView();
			}
			else
			{
				RecycleView();
			}
		}
	}

	protected virtual bool IsTempMapMarkShow()
	{
		if (MapType == EMapType.MiniMap && IsTempMapMark)
		{
			return IsTracked;
		}
		return true;
	}

	protected virtual bool IsTracking()
	{
		return TrackModel.Instance.IsTracking(TrackSource, MarkId);
	}

	protected virtual void OnUpdate(Vector playerLocation)
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public void SetShowMarkView(bool value)
	{
		if (ShowMarkView != value)
		{
			ShowMarkView = value;
			ShowMarkViewDirty = true;
		}
	}

	private void CleanShowMarkViewDirty()
	{
		ShowMarkViewDirty = false;
	}

	public void SetOutOfBoundDirection(Vector2D direction)
	{
		OutOfBoundDirection = direction;
		IsOutOfBoundDirectionDirty = true;
	}

	public void SetSelected(bool value)
	{
		if (IsSelected != value)
		{
			IsSelected = value;
			if (View != null && !IsDestroy)
			{
				View.NotifySelectedChanged(value);
			}
		}
	}

	public bool IsViewReady()
	{
		if (View != null)
		{
			return !View.IsCreating;
		}
		return false;
	}

	public UUIItem? GetRootItemSync()
	{
		if (IsViewReady())
		{
			return View?.GetRootItem();
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003CGetRootItemAsync_003Ed__211))]
	public UniTask<UUIItem?> GetRootItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetRootItemAsync_003Ed__211 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetRootItemAsync_003Ed__211>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual string? GetTitleText()
	{
		return null;
	}

	public virtual void SetTitleText(UUIText uiText)
	{
		string titleText = GetTitleText();
		if (!string.IsNullOrEmpty(titleText))
		{
			uiText.SetText(titleText, true);
		}
	}

	public virtual string? GetStateIconPath()
	{
		if (IsMultiMap() && (!LocateInGround() || !IsSelectThisFloor))
		{
			return UiResourceConfig.Instance.GetResourcePath(IsSelectThisFloor ? "SP_MarkMultiMapSelect" : "SP_MarkMultiMap") ?? string.Empty;
		}
		return null;
	}

	public virtual string? GetLocaleDesc()
	{
		return null;
	}

	protected void SetConfigScale(float scale)
	{
		ConfigScale = scale;
	}

	protected void SetCornerScale(float cornerScale)
	{
		CornerScale = cornerScale;
	}

	public virtual bool CheckCanShowView()
	{
		return MapType == EMapType.WorldMap;
	}

	protected virtual bool CheckCanShowInBoxArea()
	{
		if (MapType != EMapType.WorldMap)
		{
			return true;
		}
		if (MarkType == EMarkType.AreaMark)
		{
			return true;
		}
		WorldMapModel instance = WorldMapModel.Instance;
		int currentWorldMapConfigId = instance.CurrentWorldMapConfigId;
		int num = TrackAreaId.GetValueOrDefault();
		if (currentWorldMapConfigId != 912)
		{
			return instance.IsAreaInDisplay(currentWorldMapConfigId, num);
		}
		if (num == 0)
		{
			num = MapModel.Instance.GetMarkAreaId(MarkId, MarkType);
		}
		if (num != 0)
		{
			return instance.IsAreaInDisplay(currentWorldMapConfigId, num);
		}
		TTrackTarget trackTarget = TrackTarget;
		Vector val;
		if (trackTarget is TTrackTarget_Vector tTrackTarget_Vector)
		{
			val = tTrackTarget_Vector.Value;
		}
		else
		{
			val = ((!(trackTarget is TTrackTarget_Vector2D tTrackTarget_Vector2D)) ? null : Vector.Create(tTrackTarget_Vector2D.Value.X, tTrackTarget_Vector2D.Value.Y, 0.0));
		}
		Vector val2 = val;
		if (val2 != null)
		{
			return instance.IsPositionInDisplay(currentWorldMapConfigId, val2);
		}
		return false;
	}

	public virtual bool CheckCanShowViewInExtraUi()
	{
		return true;
	}

	public bool IsInConsistentDistrict(bool strictMode = false)
	{
		EMapType mapType = MapType;
		bool flag = mapType == EMapType.MiniMap;
		int? num = ((strictMode | flag) ? new int?(CachedDungeonMapConfigId) : CachedDungeonLocateWorldMapId);
		WorldMapModel instance = WorldMapModel.Instance;
		if (num != instance.CurrentWorldMapConfigId)
		{
			return true;
		}
		bool flag2 = MarkType != EMarkType.AreaMark;
		bool flag3 = instance.IsPlayerInStoryInstanceDungeon();
		if (flag2 && !flag3 && !instance.IsPlayerInBigWorldInstanceDungeon() && instance.EnableInstanceDungeonFilterMark && MapModel.Instance.CurrentMapConfigId == num)
		{
			return IsInConsistentDungeonByActivityRule();
		}
		if (flag3 & flag2)
		{
			return IsInConsistentDungeonByStoryRule();
		}
		bool cachedIsBelongWorld = CachedIsBelongWorld;
		if (flag)
		{
			if (cachedIsBelongWorld)
			{
				return IsInConsistentBigWorldDungeon();
			}
			if (!InstanceDungeonId.HasValue)
			{
				return false;
			}
			return IsInConsistentDungeon();
		}
		if (instance.IsPlayerInWorldInstanceDungeon())
		{
			return IsInConsistentLocateBigWorldDungeon(cachedIsBelongWorld);
		}
		if (MarkType == EMarkType.Quest && mapType == EMapType.WorldMap && RecallQuestModel.Instance.IsInRecallInstance())
		{
			return CachedDungeonMapConfigId != instance.CurrentWorldMapConfigId;
		}
		return IsInConsistentBigWorldDungeon();
	}

	private bool IsInConsistentBigWorldDungeon()
	{
		if (InstanceDungeonId == 0 || !InstanceDungeonId.HasValue)
		{
			return false;
		}
		return InstanceDungeonId != WorldMapModel.Instance.CurrentWorldMapInstanceId;
	}

	private bool IsInConsistentLocateBigWorldDungeon(bool targetBelongWorld)
	{
		if (InstanceDungeonId == 0 || !InstanceDungeonId.HasValue)
		{
			return false;
		}
		return InstanceDungeonId != WorldMapModel.Instance.GetCurrentLocateWorldMapInstanceId(targetBelongWorld);
	}

	private bool IsInConsistentDungeon()
	{
		return InstanceDungeonId != WorldMapModel.Instance.CurrentWorldMapInstanceId;
	}

	private bool IsInConsistentDungeonByStoryRule()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(WorldMapModel.Instance.CurrentWorldMapInstanceId);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.MapMarkFilterRule;
		}
		switch (num)
		{
		case 1:
			return IsInConsistentDungeon();
		default:
			return false;
		case 0:
			if (MarkType == EMarkType.Quest && MapType == EMapType.WorldMap)
			{
				return false;
			}
			if (MapType == EMapType.MiniMap)
			{
				return IsInConsistentDungeon();
			}
			return IsInConsistentBigWorldDungeon();
		}
	}

	private bool IsInConsistentDungeonByActivityRule()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(WorldMapModel.Instance.CurrentWorldMapInstanceId);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.MapMarkFilterRule;
		}
		int num2 = num;
		if (num2 != 0 && num2 == 1)
		{
			return IsInConsistentDungeon();
		}
		if (!InstanceDungeonId.HasValue)
		{
			return true;
		}
		return IsInConsistentDungeon();
	}

	protected bool CheckCanShowInGravityLayer(bool isTracking)
	{
		if (isTracking || MarkDefine.PermanentShowInGravityLayerTypeSet.Contains(MarkType))
		{
			return true;
		}
		return WorldMapModel.Instance.IsMarkInGravityLayer(MarkId, Gravity);
	}

	protected bool CheckCanShowInMultiMap()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (MapType == EMapType.MiniMap)
		{
			return true;
		}
		if (MarkDefine.AllFloorShowMarkTypeSet.Contains(MarkType))
		{
			return true;
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkId);
		if (configMark.HasValue)
		{
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			if (valueOrDefault.MultiFloorShowCondition == 0)
			{
				return true;
			}
		}
		if (!IsMultiMap())
		{
			int? worldMapCurrentMultiMapId = WorldMapModel.Instance.WorldMapCurrentMultiMapId;
			if (!worldMapCurrentMultiMapId.HasValue)
			{
				return true;
			}
			Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(worldMapCurrentMultiMapId.Value);
			if (!subMapConfigById.HasValue)
			{
				return true;
			}
			MultiMap value = subMapConfigById.Value;
			return value.Floor == 0;
		}
		return GetIsSelectThisFloor();
	}

	public virtual float GetShowScale()
	{
		float currentMapShowScale = GetCurrentMapShowScale();
		return Math.Max(0f, currentMapShowScale);
	}

	protected virtual float GetCurrentMapShowScale()
	{
		return WorldMapModel.Instance.MapScale * 100f - 100f;
	}

	public void OnLevelSequenceStart(string sequenceName)
	{
		if (sequenceName == "ShowView" || sequenceName == "HideView")
		{
			IsCanShowViewFinally = true;
		}
	}

	public void OnLevelSequenceStop(string sequenceName)
	{
		if (sequenceName == "ShowView" || sequenceName == "HideView")
		{
			IsCanShowViewFinally = false;
		}
	}

	public virtual bool GetInteractiveFlag()
	{
		if (MapType == EMapType.WorldMap && ActivityGeographModel.Instance.IsGeographMapOpen && MarkType != EMarkType.GeographAnswer)
		{
			return false;
		}
		return IsCanShowView;
	}

	public virtual bool GamePlayIsDiscover()
	{
		return false;
	}

	protected virtual bool IsGamePlayFinishRaw()
	{
		return false;
	}

	public virtual bool IsMarkDisabled()
	{
		return false;
	}

	public virtual string? GetMarkHideReason()
	{
		return MapModel.Instance.GetMarkHideReason(MapId, EntityId.GetValueOrDefault());
	}

	protected virtual bool IsGamePlayFinish()
	{
		return IsGamePlayFinishWithReward;
	}

	public virtual ESecondaryPanel GetSecondaryUiType()
	{
		return WorldMapSecondaryUiDefine.MarkPanelTypeMap.GetValueOrDefault(MarkType, ESecondaryPanel.GeneralPanel);
	}

	public bool GetIsStrictConfigMark()
	{
		return this is ConfigMarkItem;
	}
}
