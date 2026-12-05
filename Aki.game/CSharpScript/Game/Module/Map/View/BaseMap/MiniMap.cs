using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapFrameTaskQueue;
using CSharpScript.Game.Module.Map.View.SubView;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap;

public class MiniMap : UiPanelBase
{
	public static class EChildComponentType
	{
		public const int MarkRoot = 0;

		public const int TileContainer = 1;

		public const int TileTexture = 2;

		public const int SubMapTileContainer = 3;

		public const int SubMapTileTexture = 4;

		public const int SubMapMask = 5;

		public const int TileTextureV2 = 6;

		public const int RoadWayContainer = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CChangeMapAsync_003Eb__40_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MiniMap _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MiniMap miniMap = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d3;
				}
				if (!miniMap.WaitToDestroy)
				{
					miniMap.MapRangePanel?.Destroy();
					miniMap.MapRangePanel = new MapRangePanel(OneOf<BaseMap, MiniMap>.op_Implicit(miniMap));
					miniMap.AutoPilotLine?.Destroy();
					miniMap.AutoPilotLine = new AutoPilotLine(OneOf<BaseMap, MiniMap>.op_Implicit(miniMap));
					UniTask val2 = miniMap.MapTileMgr.OnChangeTilesAsync(miniMap.MapId, miniMap.InstanceDungeonId, miniMap.MapGravity);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CChangeMapAsync_003Eb__40_0_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00d3;
				}
				goto end_IL_000e;
				IL_00d3:
				val.GetResult();
				miniMap.MapRangePanel.CheckExploreMarkRangeInfo();
				miniMap.AutoPilotLine?.CheckAutoPilotLineInfo();
				miniMap.MapMarkMgr?.OnChangeWorldMap(miniMap.MapId, miniMap.InstanceDungeonId, miniMap.MapGravity);
				miniMap.MapRoadWaysMgr?.OnChangeWorldMap(miniMap.MapId);
				end_IL_000e:;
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
	private struct _003CChangeMapAsync_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MiniMap _003C_003E4__this;

		public int mapId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MiniMap CS_0024_003C_003E8__locals5 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				if (CS_0024_003C_003E8__locals5.MapId != mapId)
				{
					int instanceDungeonId = (CS_0024_003C_003E8__locals5.InstanceDungeonId = MapModel.Instance.GetInstanceIdByWorldMapId(mapId));
					CS_0024_003C_003E8__locals5.MapId = MapModel.Instance.GetDungeonWorldMapConfigId(instanceDungeonId);
					UiAsyncTask task = new UiAsyncTask("Map.ChangeMapAsync", [AsyncStateMachine(typeof(_003C_003CChangeMapAsync_003Eb__40_0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CChangeMapAsync_003Eb__40_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CChangeMapAsync_003Eb__40_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					UniTask val2 = CS_0024_003C_003E8__locals5.RunAsyncTask(task);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAsync_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
				val.GetResult();
				end_IL_000e:;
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MiniMap _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MiniMap miniMap = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00e8;
					}
					if (!miniMap.MapMarkDisposeTask.HasValue)
					{
						goto IL_0094;
					}
					val2 = miniMap.MapMarkDisposeTask.Value;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__27>(ref val, ref this);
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
				miniMap.MapMarkDisposeTask = null;
				goto IL_0094;
				IL_00e8:
				val.GetResult();
				goto end_IL_000e;
				IL_0094:
				val2 = ((UiPanelBase)miniMap).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__27>(ref val, ref this);
					return;
				}
				goto IL_00e8;
				end_IL_000e:;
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

	public EMapType MapType;

	private MapMarkMgr? MapMarkMgr;

	public MapTileMgr? MapTileMgr;

	private MapSoundBoxSfxMgr? MapSoundBoxSfxMgr;

	private readonly Dictionary<string, UTexture> PreloadTiles;

	private readonly float MapDefaultScale = 1f;

	private readonly float MarkScale = 1f;

	private MapRangePanel? MapRangePanel;

	private AutoPilotLine? AutoPilotLine;

	private MapRoadWaysMgr? MapRoadWaysMgr;

	private readonly MapGamePlayRequestPreemptiveFrameQueue MapGamePlayRequestPreemptiveFrameQueue = new MapGamePlayRequestPreemptiveFrameQueue(200);

	private Nullable MapMarkDisposeTask;

	private readonly Vector2D CachedMarkItemUi2dPosition = Vector2D.Create();

	private readonly Vector2D CachedOffset = Vector2D.Create();

	public int MapId { get; set; }

	public int InstanceDungeonId { get; set; }

	public EMapGravityDirection MapGravity => MapModel.Instance.CurrentPlayerGravity;

	public MiniMap(EMapType mapType, int instanceId, float mapDefaultScale, float? markScale = null, Dictionary<string, UTexture> preloadTiles = null)
	{
		MapType = mapType;
		InstanceDungeonId = instanceId;
		MapId = MapModel.Instance.GetDungeonMapConfigId(instanceId);
		MapDefaultScale = mapDefaultScale;
		MarkScale = markScale ?? 1f;
		PreloadTiles = preloadTiles;
	}

	protected override void OnBeforeDestroy()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		UnBindEvents();
		MapMarkDisposeTask = MapMarkMgr?.DisposeAsync();
		MapMarkMgr = null;
		MapTileMgr?.Dispose();
		MapTileMgr = null;
		MapSoundBoxSfxMgr = null;
		MapRangePanel?.Destroy();
		MapRangePanel = null;
		AutoPilotLine?.Destroy();
		AutoPilotLine = null;
		MapRoadWaysMgr?.Dispose();
		MapRoadWaysMgr = null;
		MapGamePlayRequestPreemptiveFrameQueue.Dispose();
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__27))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		SetMapScale(MapDefaultScale);
		InitAssistants(MarkScale);
		BindEvents();
		RootItem.SetUIActive(false);
		RootItem.SetHierarchyIndex(0);
		MapRangePanel = new MapRangePanel(OneOf<BaseMap, MiniMap>.op_Implicit(this));
		MapRangePanel.CheckExploreMarkRangeInfo();
		AutoPilotLine = new AutoPilotLine(OneOf<BaseMap, MiniMap>.op_Implicit(this));
		AutoPilotLine?.CheckAutoPilotLineInfo();
	}

	private void InitAssistants(float markScale)
	{
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		UUITexture texture = GetTexture(2);
		UUIItem item3 = GetItem(3);
		UUITexture texture2 = GetTexture(4);
		((UUIItem)texture).SetUIActive(false);
		if (MiniMapStatic.Instance.MapMaterialVersion == 2)
		{
			texture = GetTexture(6);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
		}
		UUIItem item4 = GetItem(5);
		MapMarkMgrParams param = new MapMarkMgrParams
		{
			MapType = MapType,
			MapId = MapId,
			InstanceDungeonId = InstanceDungeonId,
			MarkContainer = item,
			MarkScale = markScale
		};
		MapMarkMgr = new MapMarkMgr(param);
		MapMarkMgr.Initialize();
		MapTileMgrParams tileMgrParams = new MapTileMgrParams
		{
			MapRootItem = RootItem,
			TileContainer = item2,
			TileTexture = texture,
			SubMapContainer = item3,
			SubMapTexture = texture2,
			MapType = MapType,
			MapId = MapId,
			InstanceDungeonId = InstanceDungeonId,
			MapVersion = MiniMapStatic.Instance.MapMaterialVersion,
			PreloadTiles = PreloadTiles,
			SubMapMask = item4
		};
		MapTileMgr = new MapTileMgr(tileMgrParams);
		MapTileMgr.Initialize();
		MapSoundBoxSfxMgr = new MapSoundBoxSfxMgr();
		MapRoadWaysMgr = new MapRoadWaysMgr(new MapRoadWaysMgrParams
		{
			MapId = MapId,
			InstanceDungeonId = InstanceDungeonId,
			Container = GetItem(7)
		});
	}

	private void BindEvents()
	{
		if (GameModeModel.Instance.WorldDone)
		{
			SetUp();
		}
		else
		{
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)SetUp);
		}
	}

	protected void UnBindEvents()
	{
		if (EventSystem.Instance.Has(EEventName.WorldDone, SetUp))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)SetUp);
		}
	}

	private void SetUp()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		MapTileMgr?.OnMapSetUp();
		MapTileMgr? mapTileMgr = MapTileMgr;
		if (mapTileMgr != null)
		{
			UniTaskExtensions.Forget(mapTileMgr.LoadMapBorder());
		}
		MapMarkMgr?.OnMapSetup();
		MapRoadWaysMgr?.OnMapSetup();
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	public void MiniMapUpdateMarkItems(Vector2D anchorOffset, float realScale, Vector playerLocation)
	{
		MapMarkMgr?.UpdateNearbyMarkItem(playerLocation, UpdateFunction, OnExitFunction);
		MapRangePanel?.MiniMapUpdate();
		void OnExitFunction(MarkItem markItem)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			markItem.IsInAoiRange = false;
			markItem.LogicUpdate(playerLocation);
			UniTaskExtensions.Forget(markItem.ViewUpdateAsync(playerLocation));
			MapSoundBoxSfxMgr?.OnMarkItemBecomeInvisible(markItem);
		}
		void UpdateFunction(MarkItem markItem)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			markItem.LogicUpdate(playerLocation);
			markItem.IsInAoiRange = true;
			UniTaskExtensions.Forget(markItem.ViewUpdateAsync(playerLocation));
			MapGamePlayRequestPreemptiveFrameQueue.TryAddMarkTask(markItem, skipIfCached: true);
			MapSoundBoxSfxMgr?.OnMarkItemBecomeVisible(markItem, playerLocation);
			Vector uiPosition = markItem.UiPosition;
			if (uiPosition != null)
			{
				UUIItem rootItemSync = markItem.GetRootItemSync();
				if (rootItemSync != null && ((UnrealObject)rootItemSync).IsValid() && markItem.ShowMarkView)
				{
					CachedMarkItemUi2dPosition.X = uiPosition.X;
					CachedMarkItemUi2dPosition.Y = uiPosition.Y;
					if (!markItem.CanOutOfBound)
					{
						SetMarkItemPosition(markItem, CachedMarkItemUi2dPosition);
					}
					else
					{
						CachedOffset.X = CachedMarkItemUi2dPosition.X;
						CachedOffset.Y = CachedMarkItemUi2dPosition.Y;
						CachedOffset.MultiplyEqual((double)realScale).Addition(anchorOffset, CachedOffset);
						bool flag = false;
						if (markItem is TaskMarkItem { View: TaskMarkItemView view })
						{
							flag = view.IsRangeImageActive();
						}
						if (CachedOffset.Size() > 130.0 && !flag)
						{
							CachedOffset.DivisionEqual(CachedOffset.Size()).MultiplyEqual(130.0).SubtractionEqual(anchorOffset)
								.DivisionEqual((double)realScale);
							SetMarkItemPosition(markItem, CachedOffset);
						}
						else
						{
							SetMarkItemPosition(markItem, CachedMarkItemUi2dPosition);
						}
					}
				}
			}
		}
	}

	private static void SetMarkItemPosition(MarkItem markItem, Vector2D position)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		MarkItemView view = markItem.View;
		if (view != null && !view.IsCreating)
		{
			UUIItem rootItem = view.GetRootItem();
			if (rootItem != null && ((UnrealObject)rootItem).IsValid() && markItem.ShowMarkView)
			{
				rootItem.SetAnchorOffset(position.ToUeVector2D(false));
			}
			return;
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<UUIItem>(markItem.GetRootItemAsync(), (Action<UUIItem>)((UUIItem markUiItem) =>
		{
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			if (markUiItem != null && ((UnrealObject)markUiItem).IsValid() && markItem.ShowMarkView)
			{
				markUiItem.SetAnchorOffset(position.ToUeVector2D(false));
			}
		})));
	}

	public void Tick()
	{
		MapMarkMgr?.Tick();
		MapGamePlayRequestPreemptiveFrameQueue.Process();
		AutoPilotLine?.OnMiniMapTick();
	}

	public void UpdateMinimapTiles(Vector position)
	{
		MapTileMgr?.UpdateMinimapTiles(position);
	}

	public void SetMapScale(float scale)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			((USceneComponent)rootItem).D_SetWorldScale3D(new FVectorDouble((double)scale, (double)scale, (double)scale));
		}
	}

	public MarkItem? GetMarkItem(EMarkType markType, int markId)
	{
		return MapMarkMgr?.GetMarkItem(markType, markId);
	}

	[AsyncStateMachine(typeof(_003CChangeMapAsync_003Ed__40))]
	public UniTask ChangeMapAsync(int mapId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAsync_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAsync_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public UUIItem MarkContainer()
	{
		return GetItem(0);
	}
}
