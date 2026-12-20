using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.LevelGamePlay.SceneInteract.View;
using Aki.Game.LevelGamePlay.SceneInteractEntityPart.Input;
using Aki.Game.NewWorld.Player.Component;
using Aki.Game.NewWorld.Player.Define;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart.View;

[Controller(0)]
[TickController(0)]
public class EntityPartMultiPointViewController : ControllerBase, ISceneInteractPointViewProvider
{
	private sealed class MarkerEntry
	{
		public required int PointId;

		public required IEntityPartInteractPoint Point;

		public required string ResourcePath;

		public EntityPartSceneInteractPointView? View;

		public int Generation;

		public bool Seen;

		public bool IsActive;

		public float LogTimer;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMarkerAsync_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EntityPartMultiPointViewController _003C_003E4__this;

		public int generation;

		public MarkerEntry entry;

		private EntityPartSceneInteractPointView _003Cview_003E5__2;

		private Awaiter<UUIItem> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntityPartMultiPointViewController entityPartMultiPointViewController = _003C_003E4__this;
			try
			{
				Awaiter<UUIItem> val;
				if (num != 0)
				{
					if (num == 1)
					{
						goto IL_00f1;
					}
					val = entityPartMultiPointViewController.GetMarkerParentItemAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CCreateMarkerAsync_003Ed__34>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UUIItem result = val.GetResult();
				if (entityPartMultiPointViewController.Generation == generation && entityPartMultiPointViewController.Markers.TryGetValue(entry.PointId, out MarkerEntry value) && value == entry)
				{
					Vector location = entry.Point.GetLocation();
					if (location != null)
					{
						_003Cview_003E5__2 = new EntityPartSceneInteractPointView();
						_003Cview_003E5__2.UpdateTargetLocation(location);
						goto IL_00f1;
					}
					entityPartMultiPointViewController.RemoveMarkerIfCurrent(entry);
				}
				goto end_IL_000e;
				IL_00f1:
				try
				{
					Awaiter val3;
					if (num != 1)
					{
						UniTask val2 = _003Cview_003E5__2.CreateThenShowByPathAsync(entry.ResourcePath, result, usePool: true);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMarkerAsync_003Ed__34>(ref val3, ref this);
							return;
						}
					}
					else
					{
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
					}
					val3.GetResult();
				}
				catch (Exception ex)
				{
					_003Cview_003E5__2.Destroy();
					entityPartMultiPointViewController.RemoveMarkerIfCurrent(entry);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("EntityId", entry.Point.GetEntityHandle().Id);
					buffer[1] = ("PointId", entry.PointId);
					buffer[2] = ("ResourcePath", entry.ResourcePath);
					buffer[3] = ("Error", ex.Message);
					instance.Error((ELogModule)17, (ELogAuthor)27, "EntityPart交互点View创建失败", (ReadOnlySpan<(string, object)>)buffer);
					goto end_IL_000e;
				}
				if (entityPartMultiPointViewController.Generation != generation || !entityPartMultiPointViewController.Markers.TryGetValue(entry.PointId, out MarkerEntry value2) || value2 != entry || value2.Generation != generation || value2.ResourcePath != entry.ResourcePath || !entityPartMultiPointViewController.ShouldShowPoint(entry.Point))
				{
					_003Cview_003E5__2.Destroy();
				}
				else
				{
					entry.View = _003Cview_003E5__2;
					Vector location2 = entry.Point.GetLocation();
					if (location2 != null)
					{
						_003Cview_003E5__2.UpdateTargetLocation(location2);
						_003Cview_003E5__2.RefreshPosition();
					}
					entry.IsActive = entityPartMultiPointViewController.IsActivePoint(entry.Point);
					_003Cview_003E5__2.SetActiveState(entry.IsActive);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CGetMarkerParentItemAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UUIItem> _003C_003Et__builder;

		public EntityPartMultiPointViewController _003C_003E4__this;

		private UUIItem _003ChudItem_003E5__2;

		private Awaiter<UUIItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntityPartMultiPointViewController entityPartMultiPointViewController = _003C_003E4__this;
			UUIItem result;
			try
			{
				Awaiter<UUIItem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				_003ChudItem_003E5__2 = UiLayer.Instance.GetBattleViewUnit(1);
				UUIItem markerRootItem = entityPartMultiPointViewController.MarkerRootItem;
				if (markerRootItem == null || !((UnrealObject)markerRootItem).IsValid() || entityPartMultiPointViewController.MarkerRootHudItem != _003ChudItem_003E5__2)
				{
					UniTaskCompletionSource<UUIItem> val2 = entityPartMultiPointViewController.MarkerRootLoading;
					if (val2 == null)
					{
						entityPartMultiPointViewController.DestroyMarkerRootActor();
						val2 = (entityPartMultiPointViewController.MarkerRootLoading = new UniTaskCompletionSource<UUIItem>());
						UniTaskExtensions.Forget(entityPartMultiPointViewController.LoadMarkerRootAsync(_003ChudItem_003E5__2, val2));
					}
					val = val2.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UUIItem>, _003CGetMarkerParentItemAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_00d9;
				}
				result = markerRootItem;
				goto end_IL_000e;
				IL_00d9:
				markerRootItem = val.GetResult();
				result = ((markerRootItem != null && ((UnrealObject)markerRootItem).IsValid()) ? markerRootItem : _003ChudItem_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChudItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChudItem_003E5__2 = null;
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
	private struct _003CLoadMarkerRootAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UUIItem hudItem;

		public EntityPartMultiPointViewController _003C_003E4__this;

		public UniTaskCompletionSource<UUIItem?> loading;

		private UUIItem _003CmarkerRootItem_003E5__2;

		private Awaiter<AActor?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntityPartMultiPointViewController entityPartMultiPointViewController = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CmarkerRootItem_003E5__2 = null;
				}
				try
				{
					Awaiter<AActor> val;
					if (num != 0)
					{
						val = LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_BattleViewUnitNode_Prefab", hudItem, null, (EResourceLoadPriority)100, "Ui").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor>, _003CLoadMarkerRootAsync_003Ed__36>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					AActor result = val.GetResult();
					if (entityPartMultiPointViewController.MarkerRootLoading != loading)
					{
						DestroyUiActor(result);
					}
					else
					{
						USceneComponent obj = ((result != null) ? result.RootComponent : null);
						UUIItem val2 = (UUIItem)(object)((obj is UUIItem) ? obj : null);
						UActorComponent obj2 = ((result != null) ? result.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass())) : null);
						ULGUICanvas val3 = (ULGUICanvas)(object)((obj2 is ULGUICanvas) ? obj2 : null);
						if (result == null || val2 == null || val3 == null)
						{
							Log.Instance.Error((ELogModule)17, (ELogAuthor)27, "EntityPart交互点Marker容器创建失败，本次退回挂Hud节点", new ReadOnlySpan<(string, object)>(("ResourceId", (object)"UiItem_BattleViewUnitNode_Prefab")));
							DestroyUiActor(result);
						}
						else
						{
							val3.bPostTickUpdate = true;
							LguiUtil.Instance.SetActorIsPermanent(result, isPermanent: true, hasChild: false);
							entityPartMultiPointViewController.MarkerRootActor = result;
							entityPartMultiPointViewController.MarkerRootItem = val2;
							entityPartMultiPointViewController.MarkerRootHudItem = hudItem;
							_003CmarkerRootItem_003E5__2 = val2;
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						if (entityPartMultiPointViewController.MarkerRootLoading == loading)
						{
							entityPartMultiPointViewController.MarkerRootLoading = null;
						}
						loading.TrySetResult(_003CmarkerRootItem_003E5__2);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmarkerRootItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmarkerRootItem_003E5__2 = null;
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

	private const string MARKER_ROOT_RESOURCE_ID = "UiItem_BattleViewUnitNode_Prefab";

	private const string MARKER_ROOT_NAME = "EntityPartMarkerRoot";

	private readonly Dictionary<int, MarkerEntry> Markers = new Dictionary<int, MarkerEntry>();

	private readonly Dictionary<string, string> ResourcePaths = new Dictionary<string, string>();

	private readonly HashSet<int> InvalidUiStylePointIds = new HashSet<int>();

	private EntityPartInteractionInputLayerHelper? InputLayerHelper;

	private int Generation;

	private bool IsInputLayerEnabled;

	private int? InteractingPointId;

	private IEntityPartInteractPoint? InteractingPoint;

	private PawnInteractNewComponent? InteractingComponent;

	private IEntityPartInteractPoint? ProvidedBestPoint;

	private Ticker? PostCameraTicker;

	private float BestLogTimer;

	private AActor? MarkerRootActor;

	private UUIItem? MarkerRootItem;

	private UUIItem? MarkerRootHudItem;

	private UniTaskCompletionSource<UUIItem?>? MarkerRootLoading;

	private static EntityPartMultiPointViewController? _Instance;

	public static EntityPartMultiPointViewController Instance => _Instance;

	public bool HasInteractionInput()
	{
		return IsInputLayerEnabled;
	}

	protected override bool OnInit()
	{
		InputLayerHelper = new EntityPartInteractionInputLayerHelper();
		if (!InputLayerHelper.Init(TryInteractBestPoint))
		{
			Log.Instance.Error((ELogModule)31, (ELogAuthor)27, "EntityPart交互输入层创建失败", default(ReadOnlySpan<(string, object)>));
			InputLayerHelper.Clear();
			InputLayerHelper = null;
			return false;
		}
		SceneInteractPointViewProviderRegistry.Register(ESceneInteractType.EntityPart, this);
		return true;
	}

	protected override void OnTick(float delta)
	{
		EnsurePostCameraTicker();
		RefreshInteractingPoint();
		bool flag = GetBestInteractPoint() is IEntityPartInteractPoint entityPartInteractPoint && entityPartInteractPoint.IsAvailable();
		bool flag2 = (InputLayerHelper?.GetInputLayer())?.IsCapturingInteract ?? false;
		RefreshInputLayer((flag | flag2) || InteractingPointId.HasValue);
		RefreshMarkers();
	}

	private void EnsurePostCameraTicker()
	{
		if (PostCameraTicker == null)
		{
			PostCameraTicker = TickSystem.Instance.Add((Action<float>)RefreshMarkerPositions, "EntityPartMarkerPosition", (ETickingGroup)5, true, 0, false);
		}
	}

	private void RemovePostCameraTicker()
	{
		if (PostCameraTicker != null)
		{
			TickSystem.Instance.Remove(PostCameraTicker.Id);
			PostCameraTicker = null;
		}
	}

	private void RefreshMarkerPositions(float delta)
	{
		(SceneInteractSearchStrategyRegistry.Instance.TryGetStrategyByType(ESceneInteractSearchStrategyType.EntityPartInteractPoint) as EntityPartInteractSearchStrategy)?.RefreshVisibilityAfterCamera();
		foreach (MarkerEntry value in Markers.Values)
		{
			EntityPartSceneInteractPointView view = value.View;
			if (view == null)
			{
				continue;
			}
			Vector location = value.Point.GetLocation();
			if (location != null)
			{
				if (SceneInteractDebugDraw.InteractDrawEnabled)
				{
					LogMarkerState(value, delta);
				}
				view.UpdateTargetLocation(location);
				view.RefreshPosition();
			}
		}
		if (SceneInteractDebugDraw.InteractDrawEnabled)
		{
			DrawBestPoint();
			LogBestState(delta);
		}
	}

	private void DrawBestPoint()
	{
		if (ProvidedBestPoint is EntityPartSceneInteractPoint entityPartSceneInteractPoint)
		{
			Vector location = entityPartSceneInteractPoint.GetLocation();
			if (location != null)
			{
				SceneInteractDebugDraw.DrawBestPoint(location, entityPartSceneInteractPoint.BuildDebugLabel());
			}
		}
	}

	private void LogMarkerState(MarkerEntry marker, float delta)
	{
		marker.LogTimer += delta;
		if (!(marker.LogTimer < 1000f))
		{
			marker.LogTimer = 0f;
			_ = marker.Point is EntityPartSceneInteractPoint;
		}
	}

	private void LogBestState(float delta)
	{
		BestLogTimer += delta;
		if (!(BestLogTimer < 1000f))
		{
			BestLogTimer = 0f;
			if (ProvidedBestPoint is EntityPartSceneInteractPoint point)
			{
				int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
				if (pointId.HasValue)
				{
					Markers.ContainsKey(pointId.Value);
				}
				else
					_ = 0;
			}
		}
	}

	protected override bool OnClear()
	{
		SceneInteractPointViewProviderRegistry.Unregister(ESceneInteractType.EntityPart, this);
		RemovePostCameraTicker();
		ClearRuntimeState();
		DestroyMarkerRoot();
		InputLayerHelper?.Clear();
		InputLayerHelper = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		RemovePostCameraTicker();
		ClearRuntimeState();
		return true;
	}

	private void ClearRuntimeState()
	{
		ProvidedBestPoint = null;
		ClearInteractingPoint();
		RefreshInputLayer(shouldEnable: false);
		Generation++;
		foreach (MarkerEntry value in Markers.Values)
		{
			value.Generation = -1;
			value.View?.Destroy();
		}
		Markers.Clear();
		ResourcePaths.Clear();
		InvalidUiStylePointIds.Clear();
	}

	public void UpdateBestPoint(ISceneInteractPoint point, EPlayerInteractType playerInteractType)
	{
		if (point is IEntityPartInteractPoint entityPartInteractPoint)
		{
			if (ProvidedBestPoint != entityPartInteractPoint)
			{
				IEntityPartInteractPoint providedBestPoint = ProvidedBestPoint;
				ProvidedBestPoint = entityPartInteractPoint;
				RefreshExistingMarkerState(providedBestPoint);
			}
			RefreshExistingMarkerState(entityPartInteractPoint);
		}
	}

	public void ClearBestPoint()
	{
		IEntityPartInteractPoint providedBestPoint = ProvidedBestPoint;
		ProvidedBestPoint = null;
		RefreshExistingMarkerState(providedBestPoint);
	}

	private void RefreshMarkers()
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		foreach (MarkerEntry value2 in Markers.Values)
		{
			value2.Seen = false;
		}
		foreach (var (num2, entityPartInteractPoint2) in SceneInteractPointManager.Instance.GetEntityPartPoints())
		{
			if (!ShouldShowPoint(entityPartInteractPoint2))
			{
				continue;
			}
			string text = ResolveResourcePath(num2, entityPartInteractPoint2);
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (!Markers.TryGetValue(num2, out MarkerEntry value) || value.Point != entityPartInteractPoint2 || value.ResourcePath != text)
			{
				if (value != null)
				{
					RemoveMarker(value);
				}
				value = new MarkerEntry
				{
					PointId = num2,
					Point = entityPartInteractPoint2,
					ResourcePath = text,
					Generation = Generation,
					IsActive = IsActivePoint(entityPartInteractPoint2)
				};
				Markers[num2] = value;
				UniTaskExtensions.Forget(CreateMarkerAsync(value, Generation));
			}
			value.Seen = true;
			bool flag = IsActivePoint(entityPartInteractPoint2);
			if (value.IsActive != flag)
			{
				value.IsActive = flag;
				value.View?.SetActiveState(flag);
			}
		}
		RemoveUnseenMarkers();
	}

	[AsyncStateMachine(typeof(_003CCreateMarkerAsync_003Ed__34))]
	private UniTask CreateMarkerAsync(MarkerEntry entry, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMarkerAsync_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entry = entry;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMarkerAsync_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetMarkerParentItemAsync_003Ed__35))]
	private UniTask<UUIItem> GetMarkerParentItemAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetMarkerParentItemAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UUIItem>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetMarkerParentItemAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadMarkerRootAsync_003Ed__36))]
	private UniTask LoadMarkerRootAsync(UUIItem hudItem, UniTaskCompletionSource<UUIItem?> loading)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMarkerRootAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.hudItem = hudItem;
		obj.loading = loading;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMarkerRootAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyMarkerRoot()
	{
		UniTaskCompletionSource<UUIItem?>? markerRootLoading = MarkerRootLoading;
		MarkerRootLoading = null;
		markerRootLoading?.TrySetResult((UUIItem)null);
		DestroyMarkerRootActor();
	}

	private void DestroyMarkerRootActor()
	{
		DestroyUiActor(MarkerRootActor);
		MarkerRootActor = null;
		MarkerRootItem = null;
		MarkerRootHudItem = null;
	}

	private static void DestroyUiActor(AActor? actor)
	{
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			ULGUIBPLibrary.DestroyActorWithHierarchy(actor, true);
		}
	}

	private bool TryInteractBestPoint()
	{
		if (InteractingPointId.HasValue)
		{
			return true;
		}
		if (!(GetBestInteractPoint() is IEntityPartInteractPoint entityPartInteractPoint) || !entityPartInteractPoint.IsAvailable())
		{
			return false;
		}
		WorldEntity? entity = entityPartInteractPoint.GetEntityHandle().Entity;
		PawnInteractNewComponent pawnInteractNewComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnInteractNewComponent>() : null);
		if (pawnInteractNewComponent == null)
		{
			return false;
		}
		PlayerSceneInteractComponent playerSceneInteractComponent = GetPlayerSceneInteractComponent();
		int? interactingPointId = playerSceneInteractComponent?.AddInteractingPoint(entityPartInteractPoint);
		if (!interactingPointId.HasValue)
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.EntityPartInteractAttempt, entityPartInteractPoint);
		pawnInteractNewComponent.InteractPawn(entityPartInteractPoint.GetOptionInstanceId());
		if (!pawnInteractNewComponent.GetIsExecutingInteract())
		{
			playerSceneInteractComponent.RemoveInteractingPoint(interactingPointId.Value);
			return true;
		}
		InteractingPointId = interactingPointId;
		InteractingPoint = entityPartInteractPoint;
		InteractingComponent = pawnInteractNewComponent;
		return true;
	}

	private static ISceneInteractPoint? GetBestInteractPoint()
	{
		return GetPlayerSceneInteractComponent()?.GetBestInteractPoint();
	}

	private static PlayerSceneInteractComponent? GetPlayerSceneInteractComponent()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		if (!id.HasValue)
		{
			return null;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(id.Value);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>();
	}

	private void RefreshInteractingPoint()
	{
		if (!InteractingPointId.HasValue)
		{
			return;
		}
		ISceneInteractPoint point = SceneInteractPointManager.Instance.GetPoint(InteractingPointId.Value);
		if (point != null && point == InteractingPoint)
		{
			IEntityPartInteractPoint? interactingPoint = InteractingPoint;
			if (interactingPoint != null)
			{
				WorldEntity? entity = interactingPoint.GetEntityHandle().Entity;
				if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true)
				{
					PawnInteractNewComponent? interactingComponent = InteractingComponent;
					if (interactingComponent != null && ((EntityComponent)interactingComponent).Valid && InteractingComponent.GetIsExecutingInteract())
					{
						return;
					}
				}
			}
		}
		ClearInteractingPoint();
	}

	private void ClearInteractingPoint()
	{
		if (InteractingPointId.HasValue)
		{
			GetPlayerSceneInteractComponent()?.RemoveInteractingPoint(InteractingPointId.Value);
		}
		InteractingPointId = null;
		InteractingPoint = null;
		InteractingComponent = null;
	}

	private bool ShouldShowPoint(IEntityPartInteractPoint point)
	{
		if (point.GetViewState() != EEntityPartPointViewState.Normal)
		{
			return IsActivePoint(point);
		}
		return true;
	}

	private bool IsActivePoint(IEntityPartInteractPoint point)
	{
		if (point == ProvidedBestPoint)
		{
			return point.GetViewState() == EEntityPartPointViewState.Active;
		}
		return false;
	}

	private void RefreshExistingMarkerState(IEntityPartInteractPoint? point)
	{
		if (point == null)
		{
			return;
		}
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (pointId.HasValue && Markers.TryGetValue(pointId.Value, out MarkerEntry value))
		{
			if (!ShouldShowPoint(point))
			{
				RemoveMarker(value);
				return;
			}
			value.IsActive = IsActivePoint(point);
			value.View?.SetActiveState(value.IsActive);
		}
	}

	private void RefreshInputLayer(bool shouldEnable)
	{
		if (InputLayerHelper != null)
		{
			if (!shouldEnable)
			{
				InputLayerHelper.GetInputLayer()?.ResetCapture();
			}
			if (IsInputLayerEnabled != shouldEnable)
			{
				IsInputLayerEnabled = shouldEnable;
				InputLayerHelper.SetEnabled(shouldEnable);
				InputDistributeController.Instance.RefreshInputTag();
			}
		}
	}

	private string ResolveResourcePath(int pointId, IEntityPartInteractPoint point)
	{
		string uiStyle = point.GetUiStyle();
		if (ResourcePaths.TryGetValue(uiStyle, out string value))
		{
			return value;
		}
		if (string.IsNullOrEmpty(uiStyle) || !UiResourceConfig.Instance.GetResourceConfig(uiStyle).HasValue)
		{
			if (InvalidUiStylePointIds.Add(pointId))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("EntityId", point.GetEntityHandle().Id);
				buffer[1] = ("PointId", pointId);
				buffer[2] = ("UiStyle", uiStyle);
				instance.Error((ELogModule)17, (ELogAuthor)27, "EntityPart交互点UiStyle未配置或资源不存在", (ReadOnlySpan<(string, object)>)buffer);
			}
			return "";
		}
		value = UiResourceConfig.Instance.GetResourcePath(uiStyle);
		ResourcePaths[uiStyle] = value;
		return value;
	}

	private void RemoveUnseenMarkers()
	{
		List<MarkerEntry> list = null;
		foreach (MarkerEntry value in Markers.Values)
		{
			if (!value.Seen)
			{
				if (list == null)
				{
					list = new List<MarkerEntry>();
				}
				list.Add(value);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (MarkerEntry item in list)
		{
			RemoveMarker(item);
		}
	}

	private void RemoveMarkerIfCurrent(MarkerEntry entry)
	{
		if (Markers.TryGetValue(entry.PointId, out MarkerEntry value) && value == entry)
		{
			RemoveMarker(entry);
		}
	}

	private void RemoveMarker(MarkerEntry entry)
	{
		Markers.Remove(entry.PointId);
		InvalidUiStylePointIds.Remove(entry.PointId);
		entry.Generation = -1;
		entry.View?.Destroy();
		entry.View = null;
	}

	public static EntityPartMultiPointViewController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new EntityPartMultiPointViewController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EntityPartMultiPointViewController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
