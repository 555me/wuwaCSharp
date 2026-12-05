using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.PathLine.FogLine;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapTile;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant;

public class MapTileMgr
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadMapBorder_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTileMgr _003C_003E4__this;

		private Awaiter<AActor[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTileMgr mapTileMgr = _003C_003E4__this;
			try
			{
				Awaiter<AActor[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0140;
				}
				List<UUIItem>.Enumerator enumerator = mapTileMgr.BorderItems.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						AActor owner = ((UActorComponent)enumerator.Current).GetOwner();
						if (owner != null)
						{
							owner.K2_DestroyActor();
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				mapTileMgr.BorderItems.Clear();
				Nullable curMapBorderConfig = MapModel.Instance.GetCurMapBorderConfig(mapTileMgr.MapId, mapTileMgr.InstanceDungeonId, mapTileMgr.MapType, mapTileMgr.MapGravity);
				if (curMapBorderConfig.HasValue)
				{
					List<UniTask<AActor>> list = new List<UniTask<AActor>>();
					MapBorder value = curMapBorderConfig.Value;
					string[] array = value.PrefabPaths();
					foreach (string path in array)
					{
						list.Add(LguiUtil.Instance.LoadPrefabByAsync(path, mapTileMgr.MapRootItem, null, (EResourceLoadPriority)100));
					}
					val = UniTask.WhenAll<AActor>((IEnumerable<UniTask<AActor>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor[]>, _003CLoadMapBorder_003Ed__100>(ref val, ref this);
						return;
					}
					goto IL_0140;
				}
				goto end_IL_000e;
				IL_0140:
				AActor[] result = val.GetResult();
				if (mapTileMgr.Destroy)
				{
					AActor[] array2 = result;
					foreach (AActor obj in array2)
					{
						if (obj != null)
						{
							obj.K2_DestroyActor();
						}
					}
				}
				else
				{
					AActor[] array2 = result;
					foreach (AActor obj2 in array2)
					{
						UActorComponent obj3 = ((obj2 != null) ? obj2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
						UUIItem val2 = (UUIItem)(object)((obj3 is UUIItem) ? obj3 : null);
						if (val2 != null)
						{
							val2.SetAnchorOffset(new FVector2D(0f, 0f));
							mapTileMgr.BorderItems.Add(val2);
						}
					}
				}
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
	private struct _003COnChangeTilesAsync_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTileMgr _003C_003E4__this;

		public int instanceId;

		public EMapGravityDirection gravity;

		public int mapId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTileMgr mapTileMgr = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_017f;
				}
				if (mapTileMgr.InstanceDungeonId != instanceId || mapTileMgr.MapGravity != gravity)
				{
					mapTileMgr.MapId = mapId;
					mapTileMgr.InstanceDungeonId = instanceId;
					mapTileMgr.MapGravity = gravity;
					UniTask val2 = mapTileMgr.RebuildTilesAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnChangeTilesAsync_003Ed__74>(ref val, ref this);
						return;
					}
					goto IL_017f;
				}
				_003C_003Ey__InlineArray5<(string, object)> buffer = default;
				buffer[0] = ("InstanceDungeonIdInner", mapTileMgr.InstanceDungeonId);
				buffer[1] = ("instanceId", instanceId);
				buffer[2] = ("MapId", mapId);
				buffer[3] = ("MapGravity", mapTileMgr.MapGravity);
				buffer[4] = ("gravity", gravity);
				MapLogger.Debug((ELogAuthor)87, "地图系统->切换地图地块失败，地图参数没有发生变化", buffer);
				goto end_IL_000e;
				IL_017f:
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
	private struct _003CRebuildTilesAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapTileMgr _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapTileMgr mapTileMgr = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mapTileMgr.RecycleMapTiles();
					mapTileMgr.ResetRefs();
					mapTileMgr.OnCreate();
					mapTileMgr.OnMapSetUp();
					UniTask val = mapTileMgr.LoadMapBorder();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRebuildTilesAsync_003Ed__75>(ref val2, ref this);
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

	private const int FAKE_TILE_COUNT = 3;

	private const string MAP_TILE_COMMON = "T_CommonDefault_UI";

	private const int MAX_COLOR = 255;

	private static readonly FName FOG_TEXTURE_NAME = new FName("FogTexture");

	private static readonly FName HD_TEXTURE_NAME = new FName("HDTexture");

	private static readonly FName HD_SCALAR_NAME = new FName("UseHDPicture");

	private static readonly FName FOG_MASK_1 = new FName("FogMask");

	private static readonly FName FOG_MASK_2 = new FName("FogMask2");

	private static readonly FName FOG_TEXTURE_1 = FOG_TEXTURE_NAME;

	private static readonly FName FOG_TEXTURE_2 = new FName("FogTexture2");

	private static readonly FName FOG_UNLOCK_CENTERX_NAME = new FName("CenterX");

	private static readonly FName FOG_UNLOCK_CENTERY_NAME = new FName("CenterY");

	private const string DTPATH_AREA_ID_TO_MASK_CODE = "/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode";

	private const string DTPATH_FOG_AREA_ID = "/Game/Aki/Data/PathLine/FogLine/DT_FogToArea.DT_FogToArea";

	private const string V2FogPath = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2";

	private const string V2FogMiniPath = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2Mini";

	private List<UUITextureBase>? MapTiles;

	private readonly List<UUITextureBase> MapTilePool = new List<UUITextureBase>();

	private List<MapTileItem>? MapTileItems;

	private List<UUITextureBase>? SubMapTiles;

	private List<UUITextureBase>? SubMapFadeInTiles;

	private readonly List<UUIItem> BorderItems = new List<UUIItem>();

	private ConditionPassCallback? ConditionCallBack;

	private readonly Dictionary<string, UTexture> PreloadMapTiles = new Dictionary<string, UTexture>();

	private List<Dictionary<string, string>>? TextureAssets;

	public HashSet<int>? OpenFogSet;

	private int ToHandleUnlockFogId = -1;

	private ITileNum TileNum;

	private int CurrentColumnNum;

	private readonly UUIItem MapRootItem;

	private readonly UUIItem TileContainer;

	private readonly UUITexture TileTexture;

	private readonly UUIItem? SubMapContainer;

	private bool SubMapContainerActive;

	private readonly UUITexture? SubMapTexture;

	private readonly UUIItem? SubMapMask;

	private ULGUIPlayTweenComponent? SubMapContainerTween;

	private readonly float SubMapContainerOriginalAlpha;

	private readonly EMapType MapType = EMapType.WorldMap;

	private int MapId;

	private int InstanceDungeonId;

	private readonly FColor FogDefaultColor = new FColor((byte)0, (byte)0, (byte)0, byte.MaxValue);

	private readonly FColor TransparentColor = new FColor((byte)0, (byte)0, (byte)0, (byte)0);

	private readonly Dictionary<string, MultiMapAreaConfig> MultiMapAreaConfigCache = new Dictionary<string, MultiMapAreaConfig>();

	private readonly Dictionary<int, int> MultiMapAreaCache = new Dictionary<int, int>();

	private int MiniMapShowMultiMapId = -1;

	public Vector4 MapOffset;

	public float FakeOffset;

	private int CurrentFocusRow = int.MaxValue;

	private int CurrentFocusColumn = int.MaxValue;

	private double CurrentFocusPosU = double.MaxValue;

	private double CurrentFocusPosV = double.MaxValue;

	private FLTweenFloatSetterDynamic? FogOpenDelegate;

	private List<FogOpenParams>? FogOpenParamList;

	private ULTweener? FogOpenTweener;

	private bool IsTileShow;

	private TArray<UUIItem>? LineTraceItemList;

	private FLGUIDelegateHandleWrapper? SubMapContainerPlayEndCbWrapper;

	private readonly int MapVersion = 1;

	private readonly UDataTable? DtAreaIDToMaskCode;

	private readonly UDataTable? DtFogAreaID;

	private readonly MapTileMgrParams MapTileParams;

	private bool Destroy;

	private EMapGravityDirection MapGravity = EMapGravityDirection.Down;

	private List<int> MiniMapTileIndexes = new List<int>();

	private TSubMapTweenOnComplete? SubMapTweenDelegate;

	public Vector2D TotalTileSize = Vector2D.Create();

	private bool UpdateCurrentAreaMapGroupIdSwitch = true;

	private Dictionary<string, int[]> MiniMapMultiMapTexToArea = new Dictionary<string, int[]>();

	private readonly Dictionary<UUITextureBase, string> SubMapTileResourceIds = new Dictionary<UUITextureBase, string>();

	private Vector2D? OverrideMapSize;

	private Vector2D? ContentCenterOffset;

	public MapTileMgr(MapTileMgrParams tileMgrParams)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		MapVersion = tileMgrParams.MapVersion;
		if (MapVersion == 2)
		{
			DtAreaIDToMaskCode = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode", "Ui.MapUi");
			DtFogAreaID = ResourceSystem.Instance.Load<UDataTable>("/Game/Aki/Data/PathLine/FogLine/DT_FogToArea.DT_FogToArea", "Ui.MapUi");
		}
		MapRootItem = tileMgrParams.MapRootItem;
		TArray<UUIItem> val = new TArray<UUIItem>();
		val.Add(MapRootItem);
		LineTraceItemList = val;
		TileContainer = tileMgrParams.TileContainer;
		TileTexture = tileMgrParams.TileTexture;
		SubMapContainer = tileMgrParams.SubMapContainer;
		SubMapContainerActive = false;
		SubMapTexture = tileMgrParams.SubMapTexture;
		UUIItem? subMapContainer = tileMgrParams.SubMapContainer;
		object obj;
		if (subMapContainer == null)
		{
			obj = null;
		}
		else
		{
			AActor owner = ((UActorComponent)subMapContainer).GetOwner();
			obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		}
		SubMapContainerTween = (ULGUIPlayTweenComponent?)((obj is ULGUIPlayTweenComponent) ? obj : null);
		UUIItem? subMapContainer2 = tileMgrParams.SubMapContainer;
		object obj2;
		if (subMapContainer2 == null)
		{
			obj2 = null;
		}
		else
		{
			AActor owner2 = ((UActorComponent)subMapContainer2).GetOwner();
			obj2 = ((owner2 != null) ? owner2.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISprite.StaticClass())) : null);
		}
		object obj3 = ((obj2 is UUISprite) ? obj2 : null);
		SubMapContainerOriginalAlpha = ((obj3 != null) ? ((UUIItem)obj3).GetAlpha() : 0f);
		SubMapMask = tileMgrParams.SubMapMask;
		UUIItem? subMapMask = SubMapMask;
		if (subMapMask != null)
		{
			subMapMask.SetWidth(850f);
		}
		UUIItem? subMapMask2 = SubMapMask;
		if (subMapMask2 != null)
		{
			subMapMask2.SetHeight(850f);
		}
		((UUIItem)TileTexture).SetColor(FogDefaultColor);
		MapType = tileMgrParams.MapType;
		MapId = tileMgrParams.MapId;
		InstanceDungeonId = tileMgrParams.InstanceDungeonId;
		if (tileMgrParams.PreloadTiles != null)
		{
			PreloadMapTiles = tileMgrParams.PreloadTiles;
		}
		MapGravity = tileMgrParams.Gravity ?? EMapGravityDirection.Down;
		MapTileParams = tileMgrParams;
	}

	private void OnCreate()
	{
		MapTiles = new List<UUITextureBase>();
		MapTileItems = new List<MapTileItem>();
		SubMapTiles = new List<UUITextureBase>();
		SubMapFadeInTiles = new List<UUITextureBase>();
		TextureAssets = new List<Dictionary<string, string>>();
		MapOffset = new Vector4(0f, 0f, 0f, 0f);
		FakeOffset = 0f;
		CreateMiniMapMultiMapTexToArea();
	}

	public void Initialize()
	{
		OnCreate();
		AddEventListener();
	}

	private void CreateMiniMapMultiMapTexToArea()
	{
		MiniMapMultiMapTexToArea.Clear();
		MapConfig.Instance.GetAllSubMapConfig().ForEach((MultiMap config) =>
		{
			foreach (string item in config.MiniMapTilePathIter())
			{
				MiniMapMultiMapTexToArea[item] = NoLinq.SelectToArray<int, int>((IEnumerable<int>)config.GetAreaArray(), (Func<int, int>)((int areaId) =>
				{
					//IL_0013: Unknown result type (might be due to invalid IL or missing references)
					Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
					return AreaModel.Instance.GetAreaId(areaInfo.Value, EAreaLevel.FirstLevel);
				}));
			}
		});
	}

	[AsyncStateMachine(typeof(_003COnChangeTilesAsync_003Ed__74))]
	public UniTask OnChangeTilesAsync(int mapId, int instanceId, EMapGravityDirection gravity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COnChangeTilesAsync_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.instanceId = instanceId;
		obj.gravity = gravity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnChangeTilesAsync_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRebuildTilesAsync_003Ed__75))]
	public UniTask RebuildTilesAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildTilesAsync_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildTilesAsync_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RecycleMapTiles()
	{
		MapTiles?.ForEach((UUITextureBase textureCom) =>
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			textureCom.SetTexture((UTexture)null);
			if (MapVersion == 2)
			{
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialTextureParameter(FOG_TEXTURE_1, (UTexture)null);
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialTextureParameter(FOG_TEXTURE_2, (UTexture)null);
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialTextureParameter(HD_TEXTURE_NAME, (UTexture)null);
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialVectorParameter(FOG_MASK_1, new FLinearColor(0f, 0f, 0f, 0f));
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialVectorParameter(FOG_MASK_2, new FLinearColor(0f, 0f, 0f, 0f));
			}
			else
			{
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialTextureParameter(FOG_TEXTURE_NAME, (UTexture)null);
				((UUIBatchGeometryRenderable)textureCom).SetCustomMaterialTextureParameter(HD_TEXTURE_NAME, (UTexture)null);
			}
			if ((object)TileTexture != textureCom)
			{
				RecycleMapTile(textureCom);
			}
		});
		MapTiles = null;
	}

	private void RecycleMapTile(UUITextureBase mapTile)
	{
		((UUIItem)mapTile).SetUIActive(false);
		MapTilePool.Add(mapTile);
	}

	private UUITextureBase GetOrCreateMapTile()
	{
		if (MapTilePool.Count > 0)
		{
			UUITextureBase val = MapTilePool[0];
			MapTilePool.RemoveAt(0);
			((UUIItem)val).SetUIActive(true);
			return val;
		}
		UUIItem val2 = LguiUtil.Instance.CopyItem((UUIItem)(object)TileTexture, (USceneComponent?)(object)TileContainer);
		return (UUITextureBase)(object)((val2 is UUITextureBase) ? val2 : null);
	}

	private void ResetRefs()
	{
		if (TextureAssets != null)
		{
			TextureAssets.Clear();
			TextureAssets = null;
		}
		UnregisterSubMapEndCb();
		MapTileItems?.ForEach((MapTileItem mapTileItem) =>
		{
			mapTileItem.ReleaseLoadHandle();
		});
		MapTileItems?.Clear();
		UUIItem? subMapContainer = SubMapContainer;
		if (subMapContainer != null)
		{
			subMapContainer.SetAlpha(SubMapContainerOriginalAlpha);
		}
		UUIItem? subMapContainer2 = SubMapContainer;
		if (subMapContainer2 != null)
		{
			subMapContainer2.SetUIActive(false);
		}
		SubMapContainerActive = false;
		BorderItems.ForEach((UUIItem borderItem) =>
		{
			AActor owner = ((UActorComponent)borderItem).GetOwner();
			if (owner != null)
			{
				owner.K2_DestroyActor();
			}
		});
		BorderItems.Clear();
		ToHandleUnlockFogId = -1;
	}

	public void Dispose()
	{
		RemoveEventListener();
		ResetRefs();
		RecycleMapTiles();
		MapTilePool?.ForEach((UUITextureBase textureCom) =>
		{
			if ((object)TileTexture != textureCom)
			{
				AActor owner = ((UActorComponent)textureCom).GetOwner();
				if (owner != null)
				{
					owner.K2_DestroyActor();
				}
			}
		});
		SubMapTiles?.ForEach((UUITextureBase textureCom) =>
		{
			textureCom.SetTexture((UTexture)null);
			if ((object)SubMapTexture != textureCom)
			{
				AActor owner = ((UActorComponent)textureCom).GetOwner();
				if (owner != null)
				{
					owner.K2_DestroyActor();
				}
			}
		});
		RegionalTerminalModel.Instance.CurrentAreaMapGroupId = 0;
		MapTilePool?.Clear();
		MapTiles = null;
		MapTileItems = null;
		SubMapTiles = null;
		SubMapTileResourceIds.Clear();
		SubMapFadeInTiles = null;
		Destroy = true;
	}

	private void AddEventListener()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add<int>(EEventName.MapOpenFogChange, OnMapOpenFogChange);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, bool>>(EEventName.MapOpenFogFullUpdate, OnMapFogFullUpdate);
		if (MapType == EMapType.MiniMap)
		{
			EventSystem.Instance.Add(EEventName.MiniMapForceUpdate, (Action)ForceUpdateMiniMapTiles);
			EventSystem.Instance.Add(EEventName.MultiMapUnlockChanged, (Action)OnMultiMapUnlockChanged);
		}
		ConditionCallBack = new ConditionPassCallback(RefreshMapBorder);
		IReadOnlyList<MapBorder> mapBorderConfigList = MapConfig.Instance.GetMapBorderConfigList();
		if (mapBorderConfigList == null)
		{
			return;
		}
		foreach (MapBorder item in mapBorderConfigList)
		{
			MapBorder current = item;
			int conditionId = current.ConditionId;
			if (conditionId > 0)
			{
				LevelConditionRegistry.Instance.RegisterConditionGroup(conditionId, ConditionCallBack);
			}
		}
	}

	private void RemoveEventListener()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Remove(EEventName.MapOpenFogChange, (Delegate)new Action<int>(OnMapOpenFogChange));
		EventSystem.Instance.Remove(EEventName.MapOpenFogFullUpdate, (Delegate)new Action<IReadOnlyDictionary<int, bool>>(OnMapFogFullUpdate));
		if (MapType == EMapType.MiniMap)
		{
			EventSystem.Instance.Remove(EEventName.MiniMapForceUpdate, (Action)ForceUpdateMiniMapTiles);
			EventSystem.Instance.Remove(EEventName.MultiMapUnlockChanged, (Action)OnMultiMapUnlockChanged);
		}
		IReadOnlyList<MapBorder> mapBorderConfigList = MapConfig.Instance.GetMapBorderConfigList();
		if (mapBorderConfigList == null || ConditionCallBack == null)
		{
			return;
		}
		foreach (MapBorder item in mapBorderConfigList)
		{
			MapBorder current = item;
			int conditionId = current.ConditionId;
			if (conditionId > 0)
			{
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(conditionId, ConditionCallBack);
			}
		}
	}

	public List<UUITextureBase>? GetMapTiles()
	{
		return MapTiles;
	}

	public List<MapTileItem>? GetMapTileItems()
	{
		return MapTileItems;
	}

	public void OnMapSetUp()
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (MapType == EMapType.MiniMap && !WorldMapConfig.Instance.IsMapInWorld(MapId))
		{
			IsTileShow = false;
			return;
		}
		IsTileShow = true;
		SetUpFog();
		CreateMapTile();
		IReadOnlyList<MultiMapAreaConfig> multiMapAreaConfigList = MapConfig.Instance.GetMultiMapAreaConfigList();
		MultiMapAreaConfigCache.Clear();
		if (multiMapAreaConfigList != null)
		{
			foreach (MultiMapAreaConfig item in multiMapAreaConfigList)
			{
				MultiMapAreaConfig current = item;
				if (current.MapConfigId == MapId && current.GravityFlip == (int)MapGravity)
				{
					MultiMapAreaConfigCache[current.Block] = current;
				}
			}
		}
		List<MultiMap> allSubMapConfig = MapConfig.Instance.GetAllSubMapConfig();
		MultiMapAreaCache.Clear();
		foreach (MultiMap item2 in allSubMapConfig)
		{
			MultiMap current2 = item2;
			if (current2.MapId == MapId)
			{
				Span<int> areaBytes = current2.GetAreaBytes();
				for (int i = 0; i < areaBytes.Length; i++)
				{
					int key = areaBytes[i];
					MultiMapAreaCache[key] = current2.Id;
				}
			}
		}
		CurrentFocusRow = int.MaxValue;
		CurrentFocusColumn = int.MaxValue;
		Nullable akiMapConfig = WorldMapConfig.Instance.GetAkiMapConfig(MapId);
		if (akiMapConfig.HasValue)
		{
			AkiMap valueOrDefault = akiMapConfig.GetValueOrDefault();
			float num = 150 / valueOrDefault.LittleMapDefaultScale;
			UUIItem? subMapMask = SubMapMask;
			if (subMapMask != null)
			{
				subMapMask.SetWidth(850f * num);
			}
			UUIItem? subMapMask2 = SubMapMask;
			if (subMapMask2 != null)
			{
				subMapMask2.SetHeight(850f * num);
			}
		}
		int? areaMapGroupIdByInstanceId = RegionalTerminalModel.Instance.GetAreaMapGroupIdByInstanceId(InstanceDungeonId);
		if (areaMapGroupIdByInstanceId.HasValue)
		{
			RegionalTerminalModel.Instance.CurrentAreaMapGroupId = areaMapGroupIdByInstanceId.Value;
			UpdateCurrentAreaMapGroupIdSwitch = false;
		}
		else
		{
			RegionalTerminalModel.Instance.CurrentAreaMapGroupId = 0;
			UpdateCurrentAreaMapGroupIdSwitch = true;
		}
	}

	private string TryTransformTilePath(string inPath, string targetPath)
	{
		if (MapType == EMapType.MiniMap)
		{
			return targetPath;
		}
		return inPath;
	}

	private void SetUpFog()
	{
		OpenFogSet = new HashSet<int>();
		Dictionary<int, bool> allUnlockedFogs = MapModel.Instance.GetAllUnlockedFogs();
		if (allUnlockedFogs == null)
		{
			return;
		}
		foreach (var (item, _) in allUnlockedFogs)
		{
			OpenFogSet.Add(item);
		}
	}

	public static bool ShouldLoadTileByFilter(int[]? tileAreaList, IReadOnlyList<int>? displayAreaList)
	{
		if (displayAreaList == null || tileAreaList == null || tileAreaList.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < tileAreaList.Length; i++)
		{
			for (int j = 0; j < displayAreaList.Count; j++)
			{
				if (tileAreaList[i] == displayAreaList[j])
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnCreateTextureAssets()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FogTextureConfig> allTileConfigByMapId = MapConfig.Instance.GetAllTileConfigByMapId(MapId);
		TextureAssets?.Clear();
		TextureAssets = new List<Dictionary<string, string>>();
		IReadOnlyList<int> displayAreaList = ((MapType == EMapType.WorldMap) ? WorldMapModel.Instance.GetDisplayAreaList(MapId) : null);
		if (allTileConfigByMapId == null)
		{
			return;
		}
		foreach (FogTextureConfig item in allTileConfigByMapId)
		{
			FogTextureConfig current = item;
			if (StringUtils.IsEmpty(current.MapTilePath) || MapGravity != (EMapGravityDirection)current.GravityFlip || !ShouldLoadTileByFilter(current.GetTileLoadFilterByAreaArray(), displayAreaList))
			{
				continue;
			}
			int num = MapModel.Instance.CheckUnlockMapBlockIds(current.Block, MapGravity, MapId);
			string value = current.MapTilePath.Split('/')[^1];
			string inPath = "";
			string targetPath = "";
			if (num != 0)
			{
				Nullable unlockMapTileConfigById = MapConfig.Instance.GetUnlockMapTileConfigById(num);
				if (unlockMapTileConfigById.HasValue)
				{
					MapConfig instance = MapConfig.Instance;
					BlockSwitch value2 = unlockMapTileConfigById.Value;
					inPath = instance.GetUiResourcePathById(value2.MapTilePath);
					MapConfig instance2 = MapConfig.Instance;
					value2 = unlockMapTileConfigById.Value;
					targetPath = instance2.GetUiResourcePathById(value2.MiniMapTilePath);
				}
			}
			else
			{
				inPath = MapConfig.Instance.GetUiResourcePathById(current.MapTilePath);
				targetPath = MapConfig.Instance.GetUiResourcePathById(current.MiniMapTilePath);
			}
			string uiResourcePathById = MapConfig.Instance.GetUiResourcePathById(current.HdMapTilePath);
			string value3 = TryTransformTilePath(inPath, targetPath);
			string uiResourcePathById2 = MapConfig.Instance.GetUiResourcePathById(current.FogTilePath);
			string uiResourcePathById3 = MapConfig.Instance.GetUiResourcePathById(current.MiniFogTilePath);
			string value4 = TryTransformTilePath(uiResourcePathById2, uiResourcePathById3);
			TextureAssets.Add(new Dictionary<string, string>
			{
				["MapTilePath"] = value3,
				["HdMapTilePath"] = uiResourcePathById,
				["FogTilePath"] = value4,
				["MapTileName"] = value
			});
		}
	}

	private (int, int) OnCalculateTileNum()
	{
		OnCalTotalTileNum();
		int num = 0;
		int num2;
		int index;
		Span<UUITextureBase> span;
		int num3;
		if (MapType == EMapType.MiniMap)
		{
			num2 = 4;
			SubMapTiles?.Clear();
			num3 = 1;
			List<UUITextureBase> list = new List<UUITextureBase>(num3);
			CollectionsMarshal.SetCount(list, num3);
			span = CollectionsMarshal.AsSpan(list);
			index = 0;
			span[index] = (UUITextureBase)(object)SubMapTexture;
			SubMapTiles = list;
			for (int i = 1; i < num2; i++)
			{
				UUIItem val = LguiUtil.Instance.CopyItem((UUIItem)(object)SubMapTexture, (USceneComponent?)(object)SubMapContainer);
				SubMapTiles.Add((UUITextureBase)(object)((val is UUITextureBase) ? val : null));
			}
		}
		else
		{
			num = TileNum.MaxX - TileNum.MinX + 1 + 6;
			int num4 = TileNum.MaxY - TileNum.MinY + 1 + 6;
			num2 = num * num4;
		}
		MapTiles?.Clear();
		((UUIItem)TileTexture).SetUIActive(true);
		index = 1;
		List<UUITextureBase> list2 = new List<UUITextureBase>(index);
		CollectionsMarshal.SetCount(list2, index);
		span = CollectionsMarshal.AsSpan(list2);
		num3 = 0;
		span[num3] = (UUITextureBase)(object)TileTexture;
		MapTiles = list2;
		MapTileItems?.Clear();
		MapTileItems = new List<MapTileItem>();
		for (int j = 1; j < num2; j++)
		{
			UUITextureBase orCreateMapTile = GetOrCreateMapTile();
			MapTiles.Add(orCreateMapTile);
		}
		return (num2, num);
	}

	private static (int Positive, int Negative) OriginAnchoredCount(int max, int min)
	{
		return (Positive: Math.Max(max, -1), Negative: 1 - Math.Min(min, 1));
	}

	private void OnSetupDraggableParams(ITileNum tileNum)
	{
		(int Positive, int Negative) tuple = OriginAnchoredCount(tileNum.MaxX, tileNum.MinX);
		int item = tuple.Positive;
		int item2 = tuple.Negative;
		(int Positive, int Negative) tuple2 = OriginAnchoredCount(tileNum.MaxY, tileNum.MinY);
		int item3 = tuple2.Positive;
		int item4 = tuple2.Negative;
		int num = Math.Max(item, item2);
		int num2 = Math.Max(item3, item4);
		MapRootItem.SetWidth((float)(num * 2 * 850));
		MapRootItem.SetHeight((float)(num2 * 2 * 850));
		MapOffset = new Vector4(Math.Max(0, item - item2) * 850 * 2, Math.Max(0, item2 - item) * 850 * 2, Math.Max(0, item4 - item3) * 850 * 2, Math.Max(0, item3 - item4) * 850 * 2);
		FakeOffset = 2550f;
		if (MapType == EMapType.WorldMap && WorldMapModel.Instance.GetDisplayAreaList(MapId) != null)
		{
			UpdateDraggableParams(tileNum);
		}
	}

	private void CreateMapTile()
	{
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		OnCreateTextureAssets();
		int item = OnCalculateTileNum().Item2;
		CurrentColumnNum = item;
		Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
		int currentMapId = MapId;
		foreach (Dictionary<string, string> textureAsset in TextureAssets)
		{
			(int, int) positionKeyByTileName = GetPositionKeyByTileName(textureAsset["MapTileName"]);
			if (MapVersion == 2)
			{
				string rowName = $"{currentMapId}_{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}";
				S_FogToAreaIDs dataTableRow = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, rowName);
				string value = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2";
				if (MapType == EMapType.MiniMap)
				{
					value = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2Mini";
				}
				if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
				{
					if (dataTableRow.IsFogP1)
					{
						textureAsset["FogTilePath"] = $"{value}/T_FogTiles_{currentMapId}_{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}_UI_p1.T_FogTiles_{currentMapId}_{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}_UI_p1";
					}
					if (dataTableRow.IsFogP2)
					{
						textureAsset["FogTilePath2"] = $"{value}/T_FogTiles_{currentMapId}_{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}_UI_p2.T_FogTiles_{currentMapId}_{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}_UI_p2";
					}
				}
			}
			dictionary[$"{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}"] = textureAsset;
		}
		Vector2D val = Vector2D.Create();
		for (int i = 0; i < MapTiles.Count; i++)
		{
			UUITextureBase mapTile = MapTiles[i];
			((UUIItem)mapTile).SetWidth(850f);
			((UUIItem)mapTile).SetHeight(850f);
			if (MapVersion == 2)
			{
				((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialVectorParameter(FOG_MASK_1, new FLinearColor(0f, 0f, 0f, 0f));
				((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialVectorParameter(FOG_MASK_2, new FLinearColor(0f, 0f, 0f, 0f));
			}
			if (MapType == EMapType.MiniMap)
			{
				UpdateSingleTileOpenArea(mapTile);
				continue;
			}
			var (x, y) = GetTilePositionByIndex(i);
			val.Set((double)(((float)x - 0.5f) * 850f), (double)(((float)y - 0.5f) * 850f));
			((UUIItem)mapTile).SetAnchorOffset(val.ToUeVector2D(false));
			if (dictionary.TryGetValue($"{x}_{y}", out Dictionary<string, string> assetData))
			{
				((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialScalarParameter(HD_SCALAR_NAME, 0f);
				MapTileItem item2 = new MapTileItem(new MapTileCreateParam
				{
					TileX = x,
					TileY = y,
					AnchorOffset = val,
					LoadMapTileCallBack = LoadCallback,
					AssetData = assetData,
					FogDefaultColor = FogDefaultColor,
					MapType = MapType,
					MapTile = mapTile,
					MapId = currentMapId
				});
				MapTileItems.Add(item2);
			}
			void LoadCallback(UTexture textureObject)
			{
				//IL_0202: Unknown result type (might be due to invalid IL or missing references)
				mapTile.SetTexture(textureObject);
				if (MapVersion == 2)
				{
					string rowName2 = $"{currentMapId}_{x}_{y}";
					S_FogToAreaIDs dataTableRow2 = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, rowName2);
					if ((UnrealScriptStructProxy)(object)dataTableRow2 != (UnrealScriptStructProxy)null)
					{
						if (dataTableRow2.IsFogP1)
						{
							LoadSingleFogTileV2(mapTile, assetData["FogTilePath"], 1);
						}
						if (dataTableRow2.IsFogP2)
						{
							LoadSingleFogTileV2(mapTile, assetData["FogTilePath2"], 2);
						}
					}
				}
				else if (!StringUtils.IsEmpty(assetData["FogTilePath"]))
				{
					if (textureObject == null)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("MapId", currentMapId);
						buffer[1] = ("TileX", x);
						buffer[2] = ("TileY", y);
						buffer[3] = ("assetData", assetData);
						instance.Error((ELogModule)57, (ELogAuthor)87, "[地图系统]->loadCallback 切块贴图为空", (ReadOnlySpan<(string, object)>)buffer);
					}
					LoadSingleFogTile(mapTile, assetData["FogTilePath"]);
				}
				else
				{
					((UUIItem)mapTile).SetColor(FogDefaultColor);
				}
			}
		}
		if (MapType != EMapType.MiniMap)
		{
			OnSetupDraggableParams(TileNum);
		}
	}

	private (int, int) GetTilePositionByIndex(int index)
	{
		int num = (int)Math.Ceiling((double)(index + 1) / (double)CurrentColumnNum);
		int item = index - (num - 1) * CurrentColumnNum + TileNum.MinX - 3;
		num = -(num - 1) + TileNum.MaxY + 3;
		return (item, num);
	}

	private (int X, int Y) GetPositionKeyByTileName(string textureName)
	{
		string[] array = textureName.Split('_');
		int item = UKismetStringLibrary.Conv_StringToInt(array[2]);
		int item2 = UKismetStringLibrary.Conv_StringToInt(array[3]);
		return (X: item, Y: item2);
	}

	private void LoadSingleFogTile(UUITextureBase mapTileItem, string fogTilePath, TSingleTileLoadedCallBack? singleTileLoadedCallback = null)
	{
		LoadAndSetSingleFogTile(fogTilePath, LoadCallback);
		void LoadCallback(UTexture? textureObject, string assetPath)
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (textureObject != null)
			{
				UpdateSingleTileOpenArea(mapTileItem, textureObject);
			}
			else
			{
				((UUIItem)mapTileItem).SetColor(FogDefaultColor);
			}
			singleTileLoadedCallback?.Invoke();
		}
	}

	private void LoadSingleFogTileV2(UUITextureBase mapTileItem, string fogTilePath, int part, TSingleTileLoadedCallBack? singleTileLoadedCallback = null)
	{
		LoadAndSetSingleFogTile(fogTilePath, LoadCallback);
		void LoadCallback(UTexture? textureObject, string FTopLevelAssetPath)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (textureObject != null)
			{
				UpdateSingleTileOpenArea(mapTileItem, textureObject, part);
			}
			else
			{
				((UUIItem)mapTileItem).SetColor(FogDefaultColor);
			}
			singleTileLoadedCallback?.Invoke();
		}
	}

	private void LoadMultiMapSingleFogTile(UUITextureBase mapTileItem, string fogTilePath, TSingleTileLoadedCallBack? singleTileLoadedCallback = null, int part = 1)
	{
		LoadAndSetSingleFogTile(fogTilePath, LoadCallback);
		void LoadCallback(UTexture? textureObject, string assetPath)
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (textureObject != null)
			{
				UpdateMultiMapSingleTileOpenArea(mapTileItem, textureObject, part);
			}
			else
			{
				((UUIItem)mapTileItem).SetColor(TransparentColor);
			}
			singleTileLoadedCallback?.Invoke();
		}
	}

	private void LoadAndSetSingleFogTile(string fogTilePath, Action<UTexture?, string> loadCallback)
	{
		if (PreloadMapTiles.TryGetValue(fogTilePath, out UTexture value))
		{
			loadCallback(value, fogTilePath);
		}
		else
		{
			ResourceSystem.Instance.LoadAsync<UTexture>(fogTilePath, loadCallback, 102, "Ui.MapUi");
		}
	}

	[AsyncStateMachine(typeof(_003CLoadMapBorder_003Ed__100))]
	public UniTask LoadMapBorder()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMapBorder_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMapBorder_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMapBorder(object[]? param)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		foreach (UUIItem borderItem in BorderItems)
		{
			AActor owner = ((UActorComponent)borderItem).GetOwner();
			if (owner != null)
			{
				owner.K2_DestroyActor();
			}
		}
		BorderItems.Clear();
		UniTaskExtensions.Forget(LoadMapBorder());
	}

	public void UpdateMinimapTiles(Vector position)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		if (MapType != EMapType.MiniMap || !IsTileShow)
		{
			return;
		}
		ITilePosition tilePosition = MapUtil.GetTilePosition(position, 0.5f);
		int x = tilePosition.X;
		int y = tilePosition.Y;
		int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
		int num = (MultiMapAreaCache.ContainsKey(currentAreaId) ? MultiMapAreaCache[currentAreaId] : 0);
		bool flag = MiniMapShowMultiMapId != num;
		if (Math.Abs(CurrentFocusPosU - position.X) < 2000.0 && Math.Abs(CurrentFocusPosV - position.Y) < 2000.0 && CurrentFocusRow == x && CurrentFocusColumn == y && !flag)
		{
			return;
		}
		MiniMapTileIndexes = new List<int>
		{
			x,
			y,
			x - 1,
			y,
			x,
			y - 1,
			x - 1,
			y - 1
		};
		List<FLinearColor> list = CalculateTileScaleBiasByPosition(position, x, y);
		UpdateTilesTransformAndUv(MapTiles, MiniMapTileIndexes, list);
		bool flag2 = num != 0 && SubMapContainer != null && MapModel.Instance.CheckUnlockMultiMapIds(num);
		if (flag2)
		{
			UpdateTilesTransformAndUv(SubMapTiles, MiniMapTileIndexes, list);
			for (int i = 0; i < SubMapTiles.Count; i++)
			{
				int num2 = MiniMapTileIndexes[i * 2];
				int num3 = MiniMapTileIndexes[i * 2 + 1];
				if (list[i].R > 0f)
				{
					float num4 = ((float)num2 - 0.5f - 0.5f + list[i].B + list[i].R / 2f) * 850f;
					float num5 = ((float)num3 - 0.5f + 0.5f - list[i].A - list[i].G / 2f) * 850f;
					UUIItem? subMapMask = SubMapMask;
					if (subMapMask != null)
					{
						subMapMask.SetAnchorOffset(new FVector2D(num4, num5));
					}
					break;
				}
			}
		}
		UUIItem? subMapContainer = SubMapContainer;
		if (subMapContainer != null)
		{
			subMapContainer.SetUIActive(flag2);
		}
		SubMapContainerActive = flag2;
		if (CurrentFocusRow == x && CurrentFocusColumn == y && !flag)
		{
			return;
		}
		CurrentFocusRow = x;
		CurrentFocusColumn = y;
		for (int j = 0; j < MapTiles.Count; j++)
		{
			int x2 = MiniMapTileIndexes[j * 2];
			int y2 = MiniMapTileIndexes[j * 2 + 1];
			if (flag2)
			{
				UpdateMiniMapSingleMultiFloorTile(SubMapTiles[j], x2, y2, num, currentAreaId);
			}
			UpdateMiniMapSingleBaseTiles(MapTiles[j], x2, y2);
		}
		if (flag2)
		{
			EventSystem.Instance.Emit(EEventName.WorldMapSubMapChanged, num);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.WorldMapSubMapChanged, 0);
		}
		MiniMapShowMultiMapId = num;
	}

	private void ForceUpdateMiniMapTiles()
	{
		int num = (MapTiles.Count - 1) * 2 + 1;
		if (MiniMapTileIndexes.Count > num)
		{
			for (int i = 0; i < MapTiles.Count; i++)
			{
				int x = MiniMapTileIndexes[i * 2];
				int y = MiniMapTileIndexes[i * 2 + 1];
				UpdateMiniMapSingleBaseTiles(MapTiles[i], x, y);
			}
		}
	}

	private void OnMultiMapUnlockChanged()
	{
		MiniMapShowMultiMapId = -1;
	}

	private void UpdateMiniMapSingleMultiFloorTile(UUITextureBase tile, int x, int y, int multiMapId, int areaId)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		SubMapTileResourceIds.Remove(tile);
		Nullable tileConfig = MapConfig.Instance.GetTileConfig($"{x}_{y}", MapId, MapGravity);
		if (tileConfig.HasValue)
		{
			FogTextureConfig value = tileConfig.Value;
			if (!StringUtils.IsEmpty(value.MapTilePath))
			{
				Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(multiMapId);
				if (!subMapConfigById.HasValue)
				{
					UUITextureBase val = tile;
					if (val != null)
					{
						((UUIItem)val).SetColor(TransparentColor);
					}
					return;
				}
				if (!MapModel.Instance.CheckUnlockMultiMapIds(multiMapId))
				{
					UUITextureBase val2 = tile;
					if (val2 != null)
					{
						((UUIItem)val2).SetColor(TransparentColor);
					}
					return;
				}
				string text = null;
				int num = 0;
				while (true)
				{
					int num2 = num;
					MultiMap value2 = subMapConfigById.Value;
					if (num2 >= value2.MiniMapTilePathLength)
					{
						break;
					}
					value2 = subMapConfigById.Value;
					string text2 = value2.MiniMapTilePath(num);
					if (text2.Contains($"{x}_{y}"))
					{
						text = text2;
						break;
					}
					num++;
				}
				if (string.IsNullOrEmpty(text))
				{
					UUITextureBase val3 = tile;
					if (val3 != null)
					{
						((UUIItem)val3).SetColor(TransparentColor);
					}
					return;
				}
				SubMapTileResourceIds[tile] = text;
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
				if (StringUtils.IsEmpty(resourcePath))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer = default;
					buffer[0] = ("x", x);
					buffer[1] = ("y", y);
					buffer[2] = ("MultiMapId", multiMapId);
					buffer[3] = ("AreaId", areaId);
					instance.Error((ELogModule)57, (ELogAuthor)35, "UpdateMinimapTiles 多层地图小地图获取地图块资源为空", (ReadOnlySpan<(string, object)>)buffer);
					UUITextureBase val4 = tile;
					if (val4 != null)
					{
						((UUIItem)val4).SetColor(TransparentColor);
					}
					return;
				}
				if (MapVersion == 2)
				{
					string rowName = $"{MapId}_{x}_{y}";
					S_FogToAreaIDs fogTileData = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, rowName);
					ResourceSystem.Instance.LoadAsync<UTexture>(resourcePath, (Action<UTexture, string>)((UTexture? textureObject, string assetPath) =>
					{
						//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
						//IL_005b: Unknown result type (might be due to invalid IL or missing references)
						if (textureObject != null)
						{
							tile.SetTexture(textureObject);
							if ((UnrealScriptStructProxy)(object)fogTileData != (UnrealScriptStructProxy)null && (fogTileData.IsFogP1 || fogTileData.IsFogP2))
							{
								((UUIItem)tile).SetColor(FogDefaultColor);
								string value3 = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2";
								if (MapType == EMapType.MiniMap)
								{
									value3 = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2Mini";
								}
								if (fogTileData.IsFogP1)
								{
									string fogTilePath2 = $"{value3}/T_FogTiles_{MapId}_{x}_{y}_UI_p1.T_FogTiles_{MapId}_{x}_{y}_UI_p1";
									LoadMultiMapSingleFogTile(tile, fogTilePath2);
								}
								if (fogTileData.IsFogP2)
								{
									string fogTilePath3 = $"{value3}/T_FogTiles_{MapId}_{x}_{y}_UI_p2.T_FogTiles_{MapId}_{x}_{y}_UI_p2";
									LoadMultiMapSingleFogTile(tile, fogTilePath3, null, 2);
								}
							}
							else
							{
								((UUIItem)tile).SetColor(FogDefaultColor);
							}
						}
					}), 100, "Ui.MapUi");
					return;
				}
				MapConfig instance2 = MapConfig.Instance;
				value = tileConfig.Value;
				string uiResourcePathById = instance2.GetUiResourcePathById(value.MiniFogTilePath);
				MapConfig instance3 = MapConfig.Instance;
				value = tileConfig.Value;
				string uiResourcePathById2 = instance3.GetUiResourcePathById(value.FogTilePath);
				string fogTilePath = TryTransformTilePath(uiResourcePathById2, uiResourcePathById);
				ResourceSystem.Instance.LoadAsync<UTexture>(resourcePath, (Action<UTexture, string>)((UTexture? textureObject, string assetPath) =>
				{
					//IL_005b: Unknown result type (might be due to invalid IL or missing references)
					if (textureObject != null)
					{
						tile.SetTexture(textureObject);
						if (!StringUtils.IsEmpty(fogTilePath))
						{
							LoadMultiMapSingleFogTile(tile, fogTilePath);
						}
						else
						{
							((UUIItem)tile).SetColor(FogDefaultColor);
						}
					}
				}), 100, "Ui.MapUi");
				return;
			}
		}
		UUITextureBase val5 = tile;
		if (val5 != null)
		{
			((UUIItem)val5).SetColor(TransparentColor);
		}
	}

	private void UpdateMiniMapSingleBaseTiles(UUITextureBase tile, int x, int y)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		Nullable tileConfig = MapConfig.Instance.GetTileConfig($"{x}_{y}", MapId, MapGravity);
		if (!tileConfig.HasValue)
		{
			return;
		}
		FogTextureConfig value = tileConfig.Value;
		if (StringUtils.IsEmpty(value.MapTilePath))
		{
			return;
		}
		MapModel instance = MapModel.Instance;
		value = tileConfig.Value;
		int num = instance.CheckUnlockMapBlockIds(value.Block, MapGravity, MapId);
		string inPath = "";
		string targetPath = "";
		if (num != 0)
		{
			Nullable unlockMapTileConfigById = MapConfig.Instance.GetUnlockMapTileConfigById(num);
			if (unlockMapTileConfigById.HasValue)
			{
				MapConfig instance2 = MapConfig.Instance;
				BlockSwitch value2 = unlockMapTileConfigById.Value;
				inPath = instance2.GetUiResourcePathById(value2.MapTilePath);
				MapConfig instance3 = MapConfig.Instance;
				value2 = unlockMapTileConfigById.Value;
				targetPath = instance3.GetUiResourcePathById(value2.MiniMapTilePath);
			}
		}
		else
		{
			MapConfig instance4 = MapConfig.Instance;
			value = tileConfig.Value;
			inPath = instance4.GetUiResourcePathById(value.MapTilePath);
			MapConfig instance5 = MapConfig.Instance;
			value = tileConfig.Value;
			targetPath = instance5.GetUiResourcePathById(value.MiniMapTilePath);
		}
		string text = TryTransformTilePath(inPath, targetPath);
		if (MapVersion == 2)
		{
			string rowName = $"{MapId}_{x}_{y}";
			S_FogToAreaIDs fogTileData = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, rowName);
			ResourceSystem.Instance.LoadAsync<UTexture>(text, (Action<UTexture, string>)((UTexture? textureObject, string assetPath) =>
			{
				if (textureObject != null && ((UnrealObject)textureObject).IsValid())
				{
					tile.SetTexture(textureObject);
					if (!((UnrealScriptStructProxy)(object)fogTileData == (UnrealScriptStructProxy)null))
					{
						string value3 = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2";
						if (MapType == EMapType.MiniMap)
						{
							value3 = "/Game/Aki/UI/UIResources/UIWorldMap/Image/FogTilesV2Mini";
						}
						if (fogTileData.IsFogP1)
						{
							string fogTilePath2 = $"{value3}/T_FogTiles_{MapId}_{x}_{y}_UI_p1.T_FogTiles_{MapId}_{x}_{y}_UI_p1";
							LoadSingleFogTileV2(tile, fogTilePath2, 1);
						}
						if (fogTileData.IsFogP2)
						{
							string fogTilePath3 = $"{value3}/T_FogTiles_{MapId}_{x}_{y}_UI_p2.T_FogTiles_{MapId}_{x}_{y}_UI_p2";
							LoadSingleFogTileV2(tile, fogTilePath3, 2);
						}
					}
				}
			}), 100, "Ui.MapUi");
			return;
		}
		MapConfig instance6 = MapConfig.Instance;
		value = tileConfig.Value;
		string uiResourcePathById = instance6.GetUiResourcePathById(value.FogTilePath);
		MapConfig instance7 = MapConfig.Instance;
		value = tileConfig.Value;
		string uiResourcePathById2 = instance7.GetUiResourcePathById(value.MiniFogTilePath);
		string fogTilePath = TryTransformTilePath(uiResourcePathById, uiResourcePathById2);
		ResourceSystem.Instance.LoadAsync<UTexture>(text, (Action<UTexture, string>)((UTexture? textureObject, string _) =>
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			if (textureObject != null && ((UnrealObject)textureObject).IsValid())
			{
				tile.SetTexture(textureObject);
				if (!StringUtils.IsEmpty(fogTilePath))
				{
					LoadSingleFogTile(tile, fogTilePath);
				}
				else
				{
					((UUIItem)tile).SetColor(FogDefaultColor);
				}
			}
		}), (EResourceLoadPriority)100, "Ui.MapUi");
	}

	private List<FLinearColor> CalculateTileScaleBiasByPosition(Vector position, int row, int column)
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create((IVector2D)(object)position);
		val.DivisionEqual(85000.0);
		double num = val.X - (double)row + 1.0;
		double num2 = val.Y + (double)column;
		CurrentFocusPosU = position.X;
		CurrentFocusPosV = position.Y;
		float num3 = 60f / 255f;
		float num4 = (float)Math.Min(num + (double)num3, 1.0);
		float num5 = (float)Math.Max(num - (double)num3, 0.0);
		float num6 = (float)Math.Min(num2 + (double)num3, 1.0);
		float num7 = (float)Math.Max(num2 - (double)num3, 0.0);
		FLinearColor val2 = new FLinearColor(num4 - num5, num6 - num7, num5, num7);
		FLinearColor val3 = new FLinearColor(num3 * 2f - val2.R, val2.G, (float)Math.Min((double)(1f - num3) + num, 1.0), num7);
		FLinearColor val4 = new FLinearColor(val2.R, num3 * 2f - val2.G, num5, (float)Math.Max(num2 - (double)num3 - 1.0, 0.0));
		FLinearColor val5 = new FLinearColor(val3.R, val4.G, val3.B, val4.A);
		int num8 = 4;
		List<FLinearColor> list = new List<FLinearColor>(num8);
		CollectionsMarshal.SetCount(list, num8);
		Span<FLinearColor> span = CollectionsMarshal.AsSpan(list);
		int num9 = 0;
		span[num9] = val2;
		num9++;
		span[num9] = val3;
		num9++;
		span[num9] = val4;
		num9++;
		span[num9] = val5;
		return list;
	}

	private void UpdateTilesTransformAndUv(List<UUITextureBase> tiles, List<int> indexes, List<FLinearColor> scaleBias)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create();
		for (int i = 0; i < tiles.Count; i++)
		{
			UUITextureBase val2 = tiles[i];
			((UUIItem)val2).SetWidth(Math.Max(scaleBias[i].R * 850f, 0f));
			((UUIItem)val2).SetHeight(Math.Max(scaleBias[i].G * 850f, 0f));
			int num = indexes[i * 2];
			int num2 = indexes[i * 2 + 1];
			val.X = ((float)num - 0.5f - 0.5f + scaleBias[i].B + scaleBias[i].R / 2f) * 850f;
			val.Y = ((float)num2 - 0.5f + 0.5f - scaleBias[i].A - scaleBias[i].G / 2f) * 850f;
			((UUIItem)val2).SetAnchorOffset(val.ToUeVector2D(false));
			((UUIBatchGeometryRenderable)val2).SetCustomMaterialVectorParameter(new FName("UVCorrect"), scaleBias[i]);
		}
	}

	public void ShowSubMapByPosition(int groupId, int layer, bool fastTween = false)
	{
		if (MapType != EMapType.MiniMap && groupId != 0)
		{
			bool subMapContainerActive = SubMapContainerActive;
			CreateSubMapTile(groupId, -layer, subMapContainerActive);
			UUIItem? subMapContainer = SubMapContainer;
			if (subMapContainer != null)
			{
				subMapContainer.SetUIActive(true);
			}
			SubMapContainerActive = true;
			if (!subMapContainerActive)
			{
				PlaySubMapTween(reverse: false, null, fastTween);
			}
		}
	}

	public void HideSubMap()
	{
		if (SubMapContainerActive)
		{
			SubMapFadeInTiles?.ForEach((UUITextureBase item) =>
			{
				PlaySubMapItemFadeTween(item, fadeIn: false);
			});
			PlaySubMapTween(reverse: true, () =>
			{
				UUIItem? subMapContainer2 = SubMapContainer;
				if (subMapContainer2 != null)
				{
					subMapContainer2.SetUIActive(false);
				}
			});
			SubMapContainerActive = false;
		}
		else
		{
			UUIItem? subMapContainer = SubMapContainer;
			if (subMapContainer != null)
			{
				subMapContainer.SetUIActive(false);
			}
			SubMapContainerActive = false;
		}
	}

	private void PlaySubMapTween(bool reverse = false, Action? onComplete = null, bool fastTween = false)
	{
		ULGUIPlayTweenComponent? subMapContainerTween = SubMapContainerTween;
		ULGUIPlayTween obj = ((subMapContainerTween != null) ? subMapContainerTween.GetPlayTween() : null);
		ULGUIPlayTween_Float val = (ULGUIPlayTween_Float)(object)((obj is ULGUIPlayTween_Float) ? obj : null);
		if (val == null)
		{
			return;
		}
		UnregisterSubMapEndCb();
		SubMapContainerTween.Stop();
		val.from = ((!reverse) ? 0f : SubMapContainerOriginalAlpha);
		val.to = ((!reverse) ? SubMapContainerOriginalAlpha : 0f);
		((ULGUIPlayTween)val).duration = (fastTween ? 0f : 0.2f);
		if (onComplete != null)
		{
			SubMapTweenDelegate = () =>
			{
				onComplete();
				ReleaseSubMapTweenDelegate();
			};
			FLGUIPlayTweenCompleteDynamicDelegate val2 = DelegateUtils.ToManualReleaseDelegate<FLGUIPlayTweenCompleteDynamicDelegate>((Delegate)SubMapTweenDelegate);
			SubMapContainerPlayEndCbWrapper = ((ULGUIPlayTween)val).RegisterOnComplete(ref val2);
		}
		SubMapContainerTween.Play();
	}

	private void ReleaseSubMapTweenDelegate()
	{
		if (SubMapTweenDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)SubMapTweenDelegate);
			SubMapTweenDelegate = null;
		}
	}

	private void UnregisterSubMapEndCb()
	{
		if ((UnrealScriptStructProxy)(object)SubMapContainerPlayEndCbWrapper != (UnrealScriptStructProxy)null)
		{
			ULGUIPlayTweenComponent? subMapContainerTween = SubMapContainerTween;
			ULGUIPlayTween obj = ((subMapContainerTween != null) ? subMapContainerTween.GetPlayTween() : null);
			ULGUIPlayTween obj2 = ((obj is ULGUIPlayTween_Float) ? obj : null);
			if (obj2 != null)
			{
				obj2.UnregisterOnComplete(ref SubMapContainerPlayEndCbWrapper);
			}
			SubMapContainerPlayEndCbWrapper = null;
		}
		ReleaseSubMapTweenDelegate();
	}

	private void PlaySubMapItemFadeTween(UUITextureBase item, bool fadeIn = true)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPlayTweenComponent? subMapContainerTween = SubMapContainerTween;
		ULGUIPlayTween obj = ((subMapContainerTween != null) ? subMapContainerTween.GetPlayTween() : null);
		ULGUIPlayTween_Float val = (ULGUIPlayTween_Float)(object)((obj is ULGUIPlayTween_Float) ? obj : null);
		if (val != null)
		{
			AActor owner = ((UActorComponent)item).GetOwner();
			UActorComponent obj2 = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
			UActorComponent obj3 = ((obj2 is ULGUIPlayTweenComponent) ? obj2 : null);
			ULGUIPlayTween obj4 = ((obj3 != null) ? ((ULGUIPlayTweenComponent)obj3).GetPlayTween() : null);
			ULGUIPlayTween_Float val2 = (ULGUIPlayTween_Float)(object)((obj4 is ULGUIPlayTween_Float) ? obj4 : null);
			if (obj3 != null)
			{
				((ULGUIPlayTweenComponent)obj3).Stop();
			}
			float num = 0.25f;
			((ULGUIPlayTween)val2).duration = ((ULGUIPlayTween)val).duration - ((ULGUIPlayTween)val).duration * num;
			val2.from = (fadeIn ? 0f : ((UUIItem)item).GetAlpha());
			val2.to = (fadeIn ? ((UUIItem)item).GetAlpha() : 0f);
			if (obj3 != null)
			{
				((ULGUIPlayTweenComponent)obj3).Play();
			}
		}
	}

	private void PlaySubMapItemSwitchTween(UUITextureBase item, bool switchShow = true)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)item).GetOwner();
		UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUIPlayTweenComponent.StaticClass())) : null);
		UActorComponent obj2 = ((obj is ULGUIPlayTweenComponent) ? obj : null);
		ULGUIPlayTween obj3 = ((obj2 != null) ? ((ULGUIPlayTweenComponent)obj2).GetPlayTween() : null);
		ULGUIPlayTween_Float val = (ULGUIPlayTween_Float)(object)((obj3 is ULGUIPlayTween_Float) ? obj3 : null);
		if (obj2 != null)
		{
			((ULGUIPlayTweenComponent)obj2).Stop();
		}
		float num = 0.3f;
		float num2 = 0.15f;
		((ULGUIPlayTween)val).duration = (switchShow ? num : num2);
		if (switchShow)
		{
			val.from = ((UUIItem)item).GetAlpha();
			val.to = 1f;
		}
		else
		{
			val.to = ((UUIItem)item).GetAlpha();
		}
		if (obj2 != null)
		{
			((ULGUIPlayTweenComponent)obj2).Play();
		}
	}

	public int GetMultiMapAreaIdByPosition(Vector position)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int subMapGroupByPosition = GetSubMapGroupByPosition(position);
		List<MultiMap> subMapConfigByGroupId = MapConfig.Instance.GetSubMapConfigByGroupId(subMapGroupByPosition);
		if (subMapConfigByGroupId.Count > 0)
		{
			MultiMap val = subMapConfigByGroupId.Find((MultiMap element) => element.Floor == -1);
			if (val.GetAreaBytes().Length > 0)
			{
				return val.Area(0);
			}
		}
		return 0;
	}

	public Vector? GetWorldMapCenterPosition()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		ULGUIPointerEventData val = ULGUIBPLibrary.SimulationLineTraceOnCenterScreen((UObject)(object)GlobalData.World, ref LineTraceItemList);
		if (val == null)
		{
			return null;
		}
		if (val.enterComponent == null)
		{
			return null;
		}
		return Vector.Create((IVector)(object)val.GetLocalPointInPlane());
	}

	public int GetSubMapGroupByPosition(Vector position)
	{
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		UUIItem mapRootItem = MapRootItem;
		float num = ((mapRootItem != null) ? mapRootItem.GetWidth() : 0f);
		UUIItem mapRootItem2 = MapRootItem;
		float num2 = ((mapRootItem2 != null) ? mapRootItem2.GetHeight() : 0f);
		ITilePosition tilePositionByUiPosition = MapUtil.GetTilePositionByUiPosition(position);
		int x = tilePositionByUiPosition.X;
		int y = tilePositionByUiPosition.Y;
		double num3 = (position.X + (double)(num / 2f)) % 850.0;
		double num4 = (position.Y + (double)(num2 / 2f)) % 850.0;
		if (!MultiMapAreaConfigCache.TryGetValue($"{x}_{y}", out var value))
		{
			return 0;
		}
		for (int i = 0; i < value.MultiMapRangeListLength; i++)
		{
			Nullable val = value.MultiMapRangeList(i);
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				IntArray value2 = val.Value;
				if (num6 >= value2.ArrayIntLength)
				{
					break;
				}
				value2 = val.Value;
				int num7 = value2.ArrayInt(num5);
				value2 = val.Value;
				int num8 = value2.ArrayInt(num5 + 1);
				value2 = val.Value;
				int num9 = value2.ArrayInt(num5 + 2);
				value2 = val.Value;
				int num10 = value2.ArrayInt(num5 + 3);
				if (num3 >= (double)num7 && num3 <= (double)num9 && num4 >= (double)num8 && num4 <= (double)num10)
				{
					return value.GetMultiMapListBytes()[i];
				}
				num5 += 4;
			}
		}
		return 0;
	}

	public void CreateSubMapTile(int groupId, int layer, bool switchLayer = false)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		SubMapFadeInTiles = new List<UUITextureBase>();
		List<MultiMap> list = ConfigCommon.ToList<MultiMap>((IReadOnlyList<MultiMap>)MapConfig.Instance.GetSubMapConfigByGroupId(groupId));
		if (list == null)
		{
			return;
		}
		List<MultiMap> list2 = new List<MultiMap>();
		foreach (MultiMap item in list)
		{
			MultiMap current = item;
			if (MapModel.Instance.CheckUnlockMultiMapIds(current.Id))
			{
				list2.Add(current);
			}
		}
		int num = 0;
		int num2 = 0;
		list2.Sort((MultiMap a, MultiMap b) =>
		{
			if (a.Floor == layer && b.Floor != layer)
			{
				return 1;
			}
			return (a.Floor != layer && b.Floor == layer) ? (-1) : (a.Floor - b.Floor);
		});
		foreach (MultiMap item2 in list2)
		{
			MultiMap floorData = item2;
			num2++;
			string[] array = floorData.MapTilePath();
			foreach (string text in array)
			{
				if (SubMapTiles != null && SubMapTiles.Count <= num)
				{
					UUIItem val = LguiUtil.Instance.CopyItem((UUIItem)(object)SubMapTexture, (USceneComponent?)(object)SubMapContainer);
					SubMapTiles.Add((UUITextureBase)(object)((val is UUITextureBase) ? val : null));
				}
				num++;
				string[] array2 = text.Split('_');
				int num4 = int.Parse(array2[2]);
				int num5 = int.Parse(array2[3]);
				UUITextureBase subItem = SubMapTiles[num - 1];
				SubMapTileResourceIds[subItem] = text;
				if (switchLayer)
				{
					((UUIItem)subItem).SetColor(TransparentColor);
				}
				((UUIItem)subItem).SetAnchorOffsetX(((float)num4 - 0.5f) * 850f);
				((UUIItem)subItem).SetAnchorOffsetY(((float)num5 - 0.5f) * 850f);
				((UUIItem)subItem).SetHierarchyIndex(num);
				((UUIItem)subItem).SetWidth(850f);
				((UUIItem)subItem).SetHeight(850f);
				string text2 = UiResourceConfig.Instance.GetResourcePath(text) ?? "";
				byte color = (byte)((layer == floorData.Floor) ? 255u : ((uint)(20 + 20 * num2)));
				ResourceSystem.Instance.LoadAsync<UTexture>(text2, (Action<UTexture, string>)((UTexture? textureObject, string _) =>
				{
					//IL_004e: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Unknown result type (might be due to invalid IL or missing references)
					if (textureObject != null)
					{
						subItem.SetTexture(textureObject);
						((UUIItem)subItem).SetColor(new FColor(color, color, color, byte.MaxValue));
					}
					else
					{
						((UUIItem)subItem).SetColor(FogDefaultColor);
					}
					((UUIItem)subItem).SetUIActive(true);
					if (switchLayer)
					{
						PlaySubMapItemSwitchTween(subItem, layer == floorData.Floor);
					}
					else
					{
						PlaySubMapItemFadeTween(subItem);
					}
					SubMapFadeInTiles.Add(subItem);
				}), (EResourceLoadPriority)100, "Ui.MapUi");
			}
		}
		for (int num6 = num; num6 < SubMapTiles?.Count; num6++)
		{
			((UUIItem)SubMapTiles[num6]).SetUIActive(false);
		}
	}

	public Vector2D ConvertUiPositionToMapTilePosition(Vector uiPosition)
	{
		return Vector2D.Create();
	}

	public void UpdateCurrentAreaMapGroupId(Vector position)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!UpdateCurrentAreaMapGroupIdSwitch)
		{
			return;
		}
		ITilePosition tilePositionByUiPosition = MapUtil.GetTilePositionByUiPosition(position);
		int x = tilePositionByUiPosition.X;
		int y = tilePositionByUiPosition.Y;
		IReadOnlyList<AreaMapGroup> allAreaMapGroup = RegionalTerminalConfig.Instance.GetAllAreaMapGroup();
		if (allAreaMapGroup != null)
		{
			foreach (AreaMapGroup item in allAreaMapGroup)
			{
				AreaMapGroup current = item;
				if (MapId != current.MapId)
				{
					continue;
				}
				PosRectangle[] array = current.BlockBorder();
				for (int i = 0; i < array.Length; i++)
				{
					PosRectangle val = array[i];
					if (x >= val.XMin && x <= val.XMax && y >= val.YMin && y <= val.YMax)
					{
						RegionalTerminalModel.Instance.CurrentAreaMapGroupId = current.Id;
						return;
					}
				}
			}
		}
		RegionalTerminalModel.Instance.CurrentAreaMapGroupId = 0;
	}

	private void OnMapOpenFogChange(int fogId)
	{
		if (OpenFogSet != null)
		{
			OpenFogSet.Add(fogId);
			UpdateOpenArea();
		}
	}

	private void OnMapFogFullUpdate(IReadOnlyDictionary<int, bool> unlockFogIds)
	{
		if (OpenFogSet == null)
		{
			return;
		}
		OpenFogSet.Clear();
		foreach (int key in unlockFogIds.Keys)
		{
			OpenFogSet.Add(key);
		}
		UpdateOpenArea();
	}

	public void UpdateOpenArea()
	{
		foreach (UUITextureBase mapTile in MapTiles)
		{
			UpdateSingleTileOpenArea(mapTile);
		}
		foreach (UUITextureBase subMapTile in SubMapTiles)
		{
			UpdateMultiMapSingleTileOpenArea(subMapTile);
		}
	}

	public void HandleFogAreaOpen(int fogId)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		FogOpenParamList = new List<FogOpenParams>();
		if (FogOpenDelegate == null)
		{
			FogOpenDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(SetFogTitleColor));
		}
		ToHandleUnlockFogId = fogId;
		if (MapVersion == 2)
		{
			if (!DataTableUtil.TryGetDataTableRowStruct<S_AreaIDToMaskVal>(DtAreaIDToMaskCode, fogId.ToString(), out S_AreaIDToMaskVal? value))
			{
				Log.Instance.Warn((ELogModule)57, (ELogAuthor)87, "fog data not found", new ReadOnlySpan<(string, object)>(("fogId", (object)fogId)));
				return;
			}
			int mask = value.Value.Mask;
			bool flag = false;
			for (int i = 0; i < MapTiles.Count; i++)
			{
				if (MapTiles[i] == null)
				{
					continue;
				}
				(int, int) tilePositionByIndex = GetTilePositionByIndex(i);
				int item = tilePositionByIndex.Item1;
				int item2 = tilePositionByIndex.Item2;
				string rowName = $"{MapId}_{item}_{item2}";
				S_FogToAreaIDs dataTableRow = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, rowName);
				if (!((UnrealScriptStructProxy)(object)dataTableRow == (UnrealScriptStructProxy)null) && dataTableRow.AreaFogIDs.Contains(fogId))
				{
					FogOpenParams fogOpenParams = new FogOpenParams();
					fogOpenParams.MapTileIndex = i;
					FogOpenParamList.Add(fogOpenParams);
					fogOpenParams.ChannelV2 = mask;
					if (!flag)
					{
						FVectorDouble unlockFogCenter = GetUnlockFogCenter(fogId);
						Vector p = Vector.Create(unlockFogCenter.X, unlockFogCenter.Y, unlockFogCenter.Z);
						EventSystem.Instance.Emit<Vector>(EEventName.MoveWorldMapToPosition, p);
						flag = true;
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < MapTiles.Count; j++)
			{
				UUITextureBase mapTile = MapTiles[j];
				EChannel? changedChannel = GetChangedChannel(mapTile, fogId);
				if (changedChannel.HasValue)
				{
					FogOpenParams fogOpenParams2 = new FogOpenParams();
					fogOpenParams2.MapTileIndex = j;
					fogOpenParams2.Channel = changedChannel.Value;
					FogOpenParamList.Add(fogOpenParams2);
				}
			}
		}
		SetFogTitleColor(0f);
	}

	private EChannel? GetChangedChannel(UUITextureBase mapTile, int fogId)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (mapTile.texture == null)
		{
			return null;
		}
		string name = ((UnrealUObject)mapTile.texture).GetName();
		if (name == "T_CommonDefault_UI")
		{
			return null;
		}
		(int, int) positionKeyByTileName = GetPositionKeyByTileName(name);
		string blockIndex = $"{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}";
		Nullable fogBlockConfig = MapConfig.Instance.GetFogBlockConfig(blockIndex, MapId);
		if (!fogBlockConfig.HasValue)
		{
			return null;
		}
		FogBlock value = fogBlockConfig.Value;
		if (fogId == value.R)
		{
			return EChannel.R;
		}
		value = fogBlockConfig.Value;
		if (fogId == value.G)
		{
			return EChannel.G;
		}
		value = fogBlockConfig.Value;
		if (fogId == value.B)
		{
			return EChannel.B;
		}
		value = fogBlockConfig.Value;
		if (fogId == value.Alpha)
		{
			return EChannel.A;
		}
		return null;
	}

	private void ChangeTileChannelColor(UUITextureBase title, EChannel channel, float value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		FColor color = ((UUIItem)title).GetColor();
		FLinearColor val = color.ReinterpretAsLinear();
		switch (channel)
		{
		case EChannel.R:
			val.R = value;
			break;
		case EChannel.G:
			val.G = value;
			break;
		case EChannel.B:
			val.B = value;
			break;
		case EChannel.A:
			val.A = value;
			break;
		}
		((UUIItem)title).SetColor(val.ToFColor(false));
	}

	private void ChangeTileChannelColorV2(UUITextureBase tile, int channel, float value)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if (channel < 4)
		{
			Nullable val = null;
			if (((UUIBatchGeometryRenderable)tile).CustomVectorParameterTMap.Contains(FOG_MASK_1))
			{
				val = ((UUIBatchGeometryRenderable)tile).CustomVectorParameterTMap.Get(FOG_MASK_1);
			}
			FLinearColor val2 = val ?? new FLinearColor(0f, 0f, 0f, 0f);
			switch (channel)
			{
			case 0:
				val2.R = value;
				break;
			case 1:
				val2.G = value;
				break;
			case 2:
				val2.B = value;
				break;
			case 3:
				val2.A = value;
				break;
			}
			((UUIBatchGeometryRenderable)tile).SetCustomMaterialVectorParameter(FOG_MASK_1, val2);
		}
		else
		{
			Nullable val3 = null;
			if (((UUIBatchGeometryRenderable)tile).CustomVectorParameterTMap.Contains(FOG_MASK_2))
			{
				val3 = ((UUIBatchGeometryRenderable)tile).CustomVectorParameterTMap.Get(FOG_MASK_2);
			}
			FLinearColor val4 = val3 ?? new FLinearColor(0f, 0f, 0f, 0f);
			switch (channel)
			{
			case 4:
				val4.R = value;
				break;
			case 5:
				val4.G = value;
				break;
			case 6:
				val4.B = value;
				break;
			case 7:
				val4.A = value;
				break;
			}
			((UUIBatchGeometryRenderable)tile).SetCustomMaterialVectorParameter(FOG_MASK_2, val4);
		}
	}

	private void SetFogTitleColor(float value)
	{
		if (FogOpenParamList == null || FogOpenParamList.Count == 0 || MapTiles == null)
		{
			return;
		}
		foreach (FogOpenParams fogOpenParam in FogOpenParamList)
		{
			int mapTileIndex = fogOpenParam.MapTileIndex;
			if (mapTileIndex >= 0 && mapTileIndex < MapTiles.Count)
			{
				UUITextureBase val = MapTiles[mapTileIndex];
				if (MapVersion == 2)
				{
					ChangeTileChannelColorV2(val, fogOpenParam.ChannelV2, value);
				}
				else
				{
					ChangeTileChannelColor(val, fogOpenParam.Channel, value);
				}
			}
		}
	}

	private void HandleUnlockFog()
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (MapVersion != 2 || FogOpenParamList == null || FogOpenParamList.Count == 0 || MapTiles == null)
		{
			return;
		}
		Vector2D val = null;
		foreach (FogOpenParams fogOpenParam in FogOpenParamList)
		{
			int mapTileIndex = fogOpenParam.MapTileIndex;
			if (val == null)
			{
				UUIItem? obj = MapTileParams?.FogUnlockItem;
				ULGUICanvas renderCanvas = UiLayer.Instance.UiRootItem.GetRenderCanvas();
				if (obj == null)
				{
					new FVector2D(0f, 0f);
				}
				else
				{
					obj.GetAnchorOffset();
				}
				FVector2D val2 = (FVector2D)((obj != null) ? obj.GetPositionInViewPort(true) : new FVector2D(0f, 0f));
				FIntPoint viewportSize = renderCanvas.GetViewportSize();
				val = new Vector2D((double)(val2.X / (float)viewportSize.X), (double)(val2.Y / (float)viewportSize.Y));
			}
			if (mapTileIndex >= 0 && mapTileIndex < MapTiles.Count)
			{
				UUITextureBase val3 = MapTiles[mapTileIndex];
				((UUIBatchGeometryRenderable)val3).SetCustomMaterialScalarParameter(FOG_UNLOCK_CENTERX_NAME, (float)(val?.X ?? 0.5));
				((UUIBatchGeometryRenderable)val3).SetCustomMaterialScalarParameter(FOG_UNLOCK_CENTERY_NAME, (float)(val?.Y ?? 0.5));
			}
		}
	}

	private FVectorDouble GetUnlockFogCenter(int fogId)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapFogConfig = WorldMapConfig.Instance.GetMapFogConfig(fogId);
		if (!mapFogConfig.HasValue)
		{
			MapLogger.Error((ELogAuthor)87, $"FogId {fogId} not found in config, can not unlock material effect", default(ReadOnlySpan<(string, object)>));
			return new FVectorDouble(0.0, 0.0, 0.0);
		}
		MapFog value = mapFogConfig.Value;
		int[] array = value.FogUnlockPosition();
		return new FVectorDouble((double)array[0], (double)array[1], (double)array[2]);
	}

	public void HandleDelegate()
	{
		if (FogOpenDelegate != null)
		{
			HandleUnlockFog();
			float num = ((float?)MapConfig.Instance.GetMapDissolveTime()) ?? 0f;
			ULTweener? fogOpenTweener = FogOpenTweener;
			if (fogOpenTweener != null && ((UnrealObject)fogOpenTweener).IsValid())
			{
				FogOpenTweener.Kill(false);
				FogOpenTweener = null;
			}
			FogOpenTweener = ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, FogOpenDelegate, 0f, 1f, num, 0f, (LTweenEase)5);
			ToHandleUnlockFogId = -1;
		}
	}

	public void UnBindDelegate()
	{
		if (FogOpenDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(SetFogTitleColor));
			FogOpenDelegate = null;
		}
		ULTweener? fogOpenTweener = FogOpenTweener;
		if (fogOpenTweener != null && ((UnrealObject)fogOpenTweener).IsValid())
		{
			FogOpenTweener.Kill(false);
			FogOpenTweener = null;
		}
	}

	private void UpdateSingleTileOpenArea(UUITextureBase mapTile, UTexture? textureObject = null, int part = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		UTexture texture = mapTile.texture;
		if (texture == null)
		{
			return;
		}
		string name = ((UnrealUObject)texture).GetName();
		if (name == "T_CommonDefault_UI")
		{
			((UUIItem)mapTile).SetColor(FogDefaultColor);
			return;
		}
		(int, int) positionKeyByTileName = GetPositionKeyByTileName(name);
		string blockIndex = $"{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}";
		if (MapVersion == 2)
		{
			if (textureObject != null && ((UnrealObject)textureObject).IsValid())
			{
				if (part == 1)
				{
					((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialTextureParameter(FOG_TEXTURE_1, textureObject);
				}
				else
				{
					((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialTextureParameter(FOG_TEXTURE_2, textureObject);
				}
			}
			SetSingleTileOpenArea(mapTile, blockIndex);
			return;
		}
		Nullable fogBlockConfig = MapConfig.Instance.GetFogBlockConfig(blockIndex, MapId);
		if (!fogBlockConfig.HasValue)
		{
			((UUIItem)mapTile).SetColor(FogDefaultColor);
			return;
		}
		if (textureObject != null && ((UnrealObject)textureObject).IsValid())
		{
			((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialTextureParameter(FOG_TEXTURE_NAME, textureObject);
		}
		FColor fogAreaStateColor = GetFogAreaStateColor(fogBlockConfig.Value);
		((UUIItem)mapTile).SetColor(fogAreaStateColor);
	}

	private void UpdateMultiMapSingleTileOpenArea(UUITextureBase mapTile, UTexture? textureObject = null, int part = 1)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		UTexture texture = mapTile.texture;
		if (texture == null)
		{
			return;
		}
		string name = ((UnrealUObject)texture).GetName();
		if (name == "T_CommonDefault_UI")
		{
			((UUIItem)mapTile).SetColor(TransparentColor);
			return;
		}
		Nullable configForBlockByTexName = GetConfigForBlockByTexName(name);
		if (MapVersion == 2)
		{
			if (!SubMapTileResourceIds.TryGetValue(mapTile, out string value) || !MiniMapMultiMapTexToArea.TryGetValue(value, out int[] value2))
			{
				return;
			}
			bool flag = false;
			for (int i = 0; i < value2.Length; i++)
			{
				if (flag)
				{
					break;
				}
				foreach (MapFog item in MapConfig.Instance.GetMapFogByAreaId(value2[i]) ?? Array.Empty<MapFog>())
				{
					MapFog current = item;
					HashSet<int>? openFogSet = OpenFogSet;
					if (openFogSet != null && openFogSet.Contains(current.Fog))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				((UUIItem)mapTile).SetColor(ColorUtils.ColorWhile);
			}
		}
		else if (!configForBlockByTexName.HasValue)
		{
			((UUIItem)mapTile).SetColor(TransparentColor);
		}
		else
		{
			if (textureObject != null && ((UnrealObject)textureObject).IsValid())
			{
				((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialTextureParameter(FOG_TEXTURE_NAME, textureObject);
			}
			FColor multiMapFogAreaStateColor = GetMultiMapFogAreaStateColor(configForBlockByTexName.Value);
			((UUIItem)mapTile).SetColor(multiMapFogAreaStateColor);
		}
	}

	private Nullable GetConfigForBlockByTexName(string texName)
	{
		(int, int) positionKeyByTileName = GetPositionKeyByTileName(texName);
		string blockIndex = $"{positionKeyByTileName.Item1}_{positionKeyByTileName.Item2}";
		return MapConfig.Instance.GetFogBlockConfig(blockIndex, MapId);
	}

	private void SetSingleTileOpenArea(UUITextureBase mapTile, string blockIndex)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		string text = $"{MapId}_{blockIndex}";
		float[] finalColor = GetFinalColor(text);
		FLinearColor val = new FLinearColor(finalColor[0], finalColor[1], finalColor[2], finalColor[3]);
		FLinearColor val2 = new FLinearColor(finalColor[4], finalColor[5], finalColor[6], finalColor[7]);
		S_FogToAreaIDs dataTableRow = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, text);
		if (OpenFogSet != null && (UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null)
		{
			TArray<int> areaFogIDs = dataTableRow.AreaFogIDs;
			for (int i = 0; i < areaFogIDs.Num(); i++)
			{
				int num = areaFogIDs.Get(i);
				if (ToHandleUnlockFogId != num && OpenFogSet.Contains(num) && DataTableUtil.TryGetDataTableRowStruct<S_AreaIDToMaskVal>(DtAreaIDToMaskCode, num.ToString(), out S_AreaIDToMaskVal? value))
				{
					switch (value.Value.Mask)
					{
					case 0:
						val.R = 1f;
						break;
					case 1:
						val.G = 1f;
						break;
					case 2:
						val.B = 1f;
						break;
					case 3:
						val.A = 1f;
						break;
					case 4:
						val2.R = 1f;
						break;
					case 5:
						val2.G = 1f;
						break;
					case 6:
						val2.B = 1f;
						break;
					case 7:
						val2.A = 1f;
						break;
					}
				}
			}
		}
		((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialVectorParameter(FOG_MASK_1, val);
		((UUIBatchGeometryRenderable)mapTile).SetCustomMaterialVectorParameter(FOG_MASK_2, val2);
	}

	private float[] GetFinalColor(string v2BlockIndex)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		S_FogToAreaIDs dataTableRow = DataTableUtil.GetDataTableRow<S_FogToAreaIDs>(DtFogAreaID, v2BlockIndex);
		float[] array = new float[8];
		if ((UnrealScriptStructProxy)(object)dataTableRow != (UnrealScriptStructProxy)null && OpenFogSet != null)
		{
			foreach (int item in OpenFogSet)
			{
				if (ToHandleUnlockFogId != item && dataTableRow.AreaFogIDs.Contains(item) && DataTableUtil.TryGetDataTableRowStruct<S_AreaIDToMaskVal>(DtAreaIDToMaskCode, item.ToString(), out S_AreaIDToMaskVal? value))
				{
					array[value.Value.Mask] = 1f;
				}
			}
		}
		if (!WorldMapConfig.Instance.IsMapInWorld(InstanceDungeonId))
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonId);
			if (config.HasValue)
			{
				InstanceDungeon valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.IsFogFullUnlock)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = 1f;
					}
				}
			}
		}
		return array;
	}

	private FColor GetFogAreaStateColor(FogBlock configFogBlock)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int>? openFogSet = OpenFogSet;
		byte b = (byte)((openFogSet != null && openFogSet.Contains(configFogBlock.R)) ? 255f : 0f);
		HashSet<int>? openFogSet2 = OpenFogSet;
		byte b2 = (byte)((openFogSet2 != null && openFogSet2.Contains(configFogBlock.G)) ? 255f : 0f);
		HashSet<int>? openFogSet3 = OpenFogSet;
		byte b3 = (byte)((openFogSet3 != null && openFogSet3.Contains(configFogBlock.B)) ? 255f : 0f);
		HashSet<int>? openFogSet4 = OpenFogSet;
		byte b4 = (byte)((openFogSet4 != null && openFogSet4.Contains(configFogBlock.Alpha)) ? 255f : 0f);
		return new FColor(b, b2, b3, b4);
	}

	private FColor GetMultiMapFogAreaStateColor(FogBlock configFogBlock)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int>? openFogSet = OpenFogSet;
		byte b = (byte)((openFogSet != null && openFogSet.Contains(configFogBlock.R)) ? 255f : 0f);
		HashSet<int>? openFogSet2 = OpenFogSet;
		byte b2 = (byte)((openFogSet2 != null && openFogSet2.Contains(configFogBlock.G)) ? 255f : 0f);
		HashSet<int>? openFogSet3 = OpenFogSet;
		byte b3 = (byte)((openFogSet3 != null && openFogSet3.Contains(configFogBlock.B)) ? 255f : 0f);
		HashSet<int>? openFogSet4 = OpenFogSet;
		byte b4 = (byte)((openFogSet4 != null && openFogSet4.Contains(configFogBlock.Alpha)) ? 255f : 0f);
		if ((float)Math.Abs(b - 255) < 1.1754944E-38f || (float)Math.Abs(b2 - 255) < 1.1754944E-38f || (float)Math.Abs(b3 - 255) < 1.1754944E-38f || (float)Math.Abs(b4 - 255) < 1.1754944E-38f)
		{
			return new FColor(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		return new FColor(b, b2, b3, b4);
	}

	public bool InValidTile(Vector worldPosition)
	{
		ITilePosition tilePosition = MapUtil.GetTilePosition(worldPosition);
		if (tilePosition.X >= TileNum.MinX && tilePosition.X <= TileNum.MaxX && tilePosition.Y >= TileNum.MinY)
		{
			return tilePosition.Y <= TileNum.MaxY;
		}
		return false;
	}

	public Vector2D? GetMapSizeOverride()
	{
		return OverrideMapSize;
	}

	public Vector2D? GetContentCenterOffset()
	{
		return ContentCenterOffset;
	}

	public void UpdateDraggableParams(ITileNum tileNum)
	{
		int num = tileNum.MaxX - tileNum.MinX + 1;
		int num2 = tileNum.MaxY - tileNum.MinY + 1;
		OverrideMapSize = Vector2D.Create((double)(num * 850), (double)(num2 * 850));
		float num3 = ((float)(tileNum.MaxX + tileNum.MinX) / 2f - 0.5f) * 850f;
		float num4 = ((float)(tileNum.MaxY + tileNum.MinY) / 2f - 0.5f) * 850f;
		ContentCenterOffset = Vector2D.Create((double)(0f - num3), (double)(0f - num4));
		MapOffset = new Vector4(0f, 0f, 0f, 0f);
		FakeOffset = 2550f;
	}

	public void ResetDraggableParams()
	{
		OverrideMapSize = null;
		ContentCenterOffset = null;
		OnSetupDraggableParams(TileNum);
	}

	public void OnCalTotalTileNum()
	{
		TileNum = ((TextureAssets.Count > 0) ? new TileNum
		{
			MaxX = int.MinValue,
			MinX = int.MaxValue,
			MaxY = int.MinValue,
			MinY = int.MaxValue
		} : new TileNum
		{
			MaxX = -1,
			MinX = 1,
			MaxY = -1,
			MinY = 1
		});
		foreach (Dictionary<string, string> textureAsset in TextureAssets)
		{
			var (val, val2) = GetPositionKeyByTileName(textureAsset["MapTileName"]);
			TileNum.MaxX = Math.Max(val, TileNum.MaxX);
			TileNum.MinX = Math.Min(val, TileNum.MinX);
			TileNum.MaxY = Math.Max(val2, TileNum.MaxY);
			TileNum.MinY = Math.Min(val2, TileNum.MinY);
		}
		(int Positive, int Negative) tuple2 = OriginAnchoredCount(TileNum.MaxX, TileNum.MinX);
		int item = tuple2.Positive;
		int item2 = tuple2.Negative;
		(int Positive, int Negative) tuple3 = OriginAnchoredCount(TileNum.MaxY, TileNum.MinY);
		int item3 = tuple3.Positive;
		int item4 = tuple3.Negative;
		int num = Math.Max(item, item2);
		int num2 = Math.Max(item3, item4);
		TotalTileSize.Set((double)(num * 2 * 850), (double)(num2 * 2 * 850));
	}

	static MapTileMgr()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
	}
}
