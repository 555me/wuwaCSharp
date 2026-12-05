using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.View.BaseMap.Assistant;

public class MapRoadWaysMgr
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAllMapRoadWays_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapRoadWaysMgr _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRoadWaysMgr mapRoadWaysMgr = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f9;
				}
				IReadOnlyList<MapRoadWays> readOnlyList = MapConfig.Instance?.GetMapRoadWaysByMapId(mapRoadWaysMgr.MapId);
				if (readOnlyList != null && readOnlyList.Count != 0)
				{
					List<UniTask> list = new List<UniTask>();
					IEnumerator<MapRoadWays> enumerator = readOnlyList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							MapRoadWays current = enumerator.Current;
							if (mapRoadWaysMgr.CheckRoadWayValid(current))
							{
								list.Add(mapRoadWaysMgr.LoadMapRoadWay(mapRoadWaysMgr.MapId, current.ResourcePath, current.UiPosition(), current.UiScale));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAllMapRoadWays_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_00f9;
				}
				goto end_IL_000e;
				IL_00f9:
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
	private struct _003CLoadMapRoadWay_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int mapId;

		public MapRoadWaysMgr _003C_003E4__this;

		public string roadWayTexPath;

		public float[] anchorOffset;

		public float scale;

		private MapRoadWayView _003CmapRoadWay_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapRoadWaysMgr mapRoadWaysMgr = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f1;
				}
				if (mapId == mapRoadWaysMgr.MapId)
				{
					_003CmapRoadWay_003E5__2 = null;
					if (mapRoadWaysMgr.RoadWaysPool.Count > 0)
					{
						_003CmapRoadWay_003E5__2 = mapRoadWaysMgr.RoadWaysPool[mapRoadWaysMgr.RoadWaysPool.Count - 1];
						mapRoadWaysMgr.RoadWaysPool.RemoveAt(mapRoadWaysMgr.RoadWaysPool.Count - 1);
					}
					if (_003CmapRoadWay_003E5__2 == null)
					{
						_003CmapRoadWay_003E5__2 = new MapRoadWayView();
						UniTask val2 = _003CmapRoadWay_003E5__2.CreateThenShowByPathAsync(mapRoadWaysMgr.RoadWayPrefabPath, mapRoadWaysMgr.Container);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadMapRoadWay_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00f1;
					}
					goto IL_0128;
				}
				goto end_IL_000e;
				IL_00f1:
				val.GetResult();
				if (mapId == mapRoadWaysMgr.MapId)
				{
					goto IL_0128;
				}
				_003CmapRoadWay_003E5__2.SetUiActive(visibility: false);
				mapRoadWaysMgr.RoadWaysPool.Add(_003CmapRoadWay_003E5__2);
				goto end_IL_000e;
				IL_0128:
				_003CmapRoadWay_003E5__2.SetUiActive(visibility: true);
				_003CmapRoadWay_003E5__2.SetTexture(roadWayTexPath);
				mapRoadWaysMgr.AnchorOffset.Set((double)anchorOffset[0], (double)anchorOffset[1]);
				_003CmapRoadWay_003E5__2.GetRootItem().SetAnchorOffset(mapRoadWaysMgr.AnchorOffset.ToUeVector2D(false));
				mapRoadWaysMgr.Scale.Set((double)scale, (double)scale, (double)scale);
				UUIItem? rootItem = _003CmapRoadWay_003E5__2.GetRootItem();
				FVectorDouble val3 = mapRoadWaysMgr.Scale.ToUeVector(false);
				rootItem.SetUIItemScale(FVectorDouble.op_Implicit(ref val3));
				mapRoadWaysMgr.RoadWays.Add(_003CmapRoadWay_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CmapRoadWay_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CmapRoadWay_003E5__2 = null;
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

	private int MapId;

	private readonly int InstanceDungeonId;

	private readonly UUIItem Container;

	private readonly List<MapRoadWayView> RoadWays = new List<MapRoadWayView>();

	private readonly List<MapRoadWayView> RoadWaysPool = new List<MapRoadWayView>();

	private readonly Vector2D AnchorOffset = Vector2D.Create();

	private readonly Vector Scale = Vector.Create();

	private readonly string RoadWayPrefabPath = "/Game/Aki/UI/UIResources/UiWorldMap/Prefabs/UiItem_MapRoadWay_Prefab.UiItem_MapRoadWay_Prefab";

	public MapRoadWaysMgr(MapRoadWaysMgrParams param)
	{
		MapId = param.MapId;
		InstanceDungeonId = param.InstanceDungeonId;
		Container = param.Container;
		EventSystem.Instance.Add(EEventName.InfrastructureRoadDataUpdate, (Action)OnMapSetup);
		EventSystem.Instance.Add<int>(EEventName.MapOpenFogChange, OnMapOpenFogChange);
		EventSystem.Instance.Add<IReadOnlyDictionary<int, bool>>(EEventName.MapOpenFogFullUpdate, OnMapOpenFogFullUpdate);
	}

	private void OnMapOpenFogChange(int i)
	{
		OnMapSetup();
	}

	private void OnMapOpenFogFullUpdate(IReadOnlyDictionary<int, bool> readOnlyDictionary)
	{
		OnMapSetup();
	}

	public void OnMapSetup()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		ClearRoadWays();
		UniTaskExtensions.Forget(LoadAllMapRoadWays());
	}

	private void ClearRoadWays()
	{
		foreach (MapRoadWayView roadWay in RoadWays)
		{
			roadWay.SetUiActive(visibility: false);
			RoadWaysPool.Add(roadWay);
		}
		RoadWays.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadAllMapRoadWays_003Ed__13))]
	private UniTask LoadAllMapRoadWays()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAllMapRoadWays_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAllMapRoadWays_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CheckRoadWayValid(MapRoadWays config)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (config.RoadBuildId > 0)
		{
			InfrastructureDefine.IInfrRoadData infrRoadData = InfrastructureModel.Instance?.GetRoadDataByRoadId(config.RoadBuildId);
			if (infrRoadData == null || (int)infrRoadData.Status != 2)
			{
				return false;
			}
		}
		Nullable config2 = InstanceDungeonConfig.Instance.GetConfig(InstanceDungeonId);
		int? num;
		if (!config2.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config2.GetValueOrDefault();
			num = valueOrDefault.MapConfigId;
		}
		if (num == MapId && !WorldMapConfig.Instance.IsMapInWorld(InstanceDungeonId) && !config.GetShowDungeonListBytes().Contains(InstanceDungeonId))
		{
			return false;
		}
		Span<int> fogIdArrayBytes = config.GetFogIdArrayBytes();
		for (int i = 0; i < fogIdArrayBytes.Length; i++)
		{
			int fogId = fogIdArrayBytes[i];
			if (!MapModel.Instance.CheckFogUnlocked(fogId))
			{
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CLoadMapRoadWay_003Ed__15))]
	private UniTask LoadMapRoadWay(int mapId, string roadWayTexPath, float[] anchorOffset, float scale)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadMapRoadWay_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.roadWayTexPath = roadWayTexPath;
		obj.anchorOffset = anchorOffset;
		obj.scale = scale;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadMapRoadWay_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnChangeWorldMap(int mapId)
	{
		MapId = mapId;
		OnMapSetup();
	}

	public void Dispose()
	{
		foreach (MapRoadWayView roadWay in RoadWays)
		{
			roadWay.Destroy();
		}
		RoadWays.Clear();
		foreach (MapRoadWayView item in RoadWaysPool)
		{
			item.Destroy();
		}
		RoadWaysPool.Clear();
		EventSystem.Instance.Remove(EEventName.InfrastructureRoadDataUpdate, (Action)OnMapSetup);
		EventSystem.Instance.Remove(EEventName.MapOpenFogChange, (Delegate)new Action<int>(OnMapOpenFogChange));
		EventSystem.Instance.Remove(EEventName.MapOpenFogFullUpdate, (Delegate)new Action<IReadOnlyDictionary<int, bool>>(OnMapOpenFogFullUpdate));
	}
}
