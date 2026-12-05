using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.View.BaseMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapAlterMapComponent : MapComponent
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CChangeMapAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapAlterMapComponent _003C_003E4__this;

		public EMapGravityDirection? gravity;

		public int mapId;

		public int navigateAreaId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapAlterMapComponent CS_0024_003C_003E8__locals10 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					BaseMap map = CS_0024_003C_003E8__locals10.WorldMapUiComponent.Map;
					map.UnBindMapTileDelegate();
					WorldMapController.Instance.ClearFocalMarkItem();
					CS_0024_003C_003E8__locals10.WorldMapUiComponent.CancelAllTasks();
					CS_0024_003C_003E8__locals10.WorldMapUiComponent.ReloadComponent<WorldMapStreamingComponent>(EMapComponent.WorldMapStreaming);
					if (gravity.HasValue && mapId == map.MapId && gravity != map.MapGravity)
					{
						UUIItem? inverseTowerCtrlRoot = CS_0024_003C_003E8__locals10.InverseTowerCtrlRoot;
						if (inverseTowerCtrlRoot != null)
						{
							inverseTowerCtrlRoot.SetUIActive(true);
						}
						CS_0024_003C_003E8__locals10.CancelWaitSequence();
						CS_0024_003C_003E8__locals10.WaitSequencePromise = new CustomPromise<bool>();
						if (CS_0024_003C_003E8__locals10.WorldMapViewPlaySequenceFunction != null)
						{
							UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(CS_0024_003C_003E8__locals10.WorldMapViewPlaySequenceFunction("InverTower", blockClick: true), (Action)(() =>
							{
								UUIItem? inverseTowerCtrlRoot2 = CS_0024_003C_003E8__locals10.InverseTowerCtrlRoot;
								if (inverseTowerCtrlRoot2 != null)
								{
									inverseTowerCtrlRoot2.SetUIActive(false);
								}
							})));
						}
					}
					UniTask val = CS_0024_003C_003E8__locals10.ResolveChangeMap(mapId, gravity, navigateAreaId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CChangeMapAsync_003Ed__11>(ref val2, ref this);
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
	private struct _003CResolveChangeMap_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WorldMapAlterMapComponent _003C_003E4__this;

		public int mapId;

		public EMapGravityDirection? gravity;

		public int navigateAreaId;

		private BaseMap _003Cmap_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WorldMapAlterMapComponent worldMapAlterMapComponent = _003C_003E4__this;
			try
			{
				Awaiter val;
				bool? flag;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a4;
					}
					if (worldMapAlterMapComponent.WaitSequencePromise == null)
					{
						flag = null;
						goto IL_0099;
					}
					val2 = worldMapAlterMapComponent.WaitSequencePromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CResolveChangeMap_003Ed__13>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val2.GetResult();
				flag = result;
				goto IL_0099;
				IL_01a4:
				val.GetResult();
				worldMapAlterMapComponent.WorldMapUiComponent.MapId = mapId;
				worldMapAlterMapComponent.WorldMapUiComponent.RecalculateMapSize();
				worldMapAlterMapComponent.WorldMapUiComponent.ReloadComponent<WorldMapInteractComponent>(EMapComponent.WorldMapInteract);
				worldMapAlterMapComponent.WorldMapUiComponent.MultiFloorComponent.Reset();
				worldMapAlterMapComponent.WorldMapUiComponent.Reset(!gravity.HasValue);
				worldMapAlterMapComponent.WorldMapUiComponent.WorldMapStreamingComponent.BindAll(_003Cmap_003E5__2.GetAllMapTileItems());
				worldMapAlterMapComponent.WorldMapUiComponent.WorldMapStreamingComponent.Update();
				goto end_IL_000e;
				IL_0099:
				if (flag != false)
				{
					_003Cmap_003E5__2 = worldMapAlterMapComponent.WorldMapUiComponent.Map;
					WorldMapModel.Instance.WorldMapId = mapId;
					WorldMapModel.Instance.SetWorldMapSelectedGravity(mapId, gravity);
					WorldMapModel.Instance.InitScaleTier(mapId, navigateAreaId);
					WorldMapModel.Instance.ResetMapScale(mapId);
					UniTask val3 = _003Cmap_003E5__2.ChangeMapAsync(mapId, WorldMapModel.Instance.WorldMapSelectGravity ?? EMapGravityDirection.Down);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResolveChangeMap_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01a4;
				}
				worldMapAlterMapComponent.WaitSequencePromise = null;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmap_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmap_003E5__2 = null;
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

	public TWorldMapPlaySequenceFunction? WorldMapViewPlaySequenceFunction;

	public UUIItem? InverseTowerCtrlRoot;

	private CustomPromise<bool>? WaitSequencePromise;

	public override EMapComponent ComponentType => EMapComponent.WorldMapAlterMap;

	private WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)64, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	public bool CanChangeMapGravity
	{
		get
		{
			int mapId = WorldMapUiComponent.Map.MapId;
			return WorldMapModel.Instance.IsGravityMap(mapId);
		}
	}

	public WorldMapAlterMapComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent)
		: base(parent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
	}

	protected override void OnEnable()
	{
		EventSystem.Instance.Add(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	protected override void OnDisable()
	{
		CancelWaitSequence();
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	private void CancelWaitSequence()
	{
		WaitSequencePromise?.SetResult(false);
		WaitSequencePromise = null;
	}

	[AsyncStateMachine(typeof(_003CChangeMapAsync_003Ed__11))]
	public UniTask ChangeMapAsync(int mapId, EMapGravityDirection? gravity = null, int navigateAreaId = 0)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CChangeMapAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.gravity = gravity;
		obj.navigateAreaId = navigateAreaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CChangeMapAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActivitySequenceEmitEvent(string param)
	{
		if (param == "Invert")
		{
			WaitSequencePromise?.SetResult(true);
			WaitSequencePromise = null;
		}
	}

	[AsyncStateMachine(typeof(_003CResolveChangeMap_003Ed__13))]
	private UniTask ResolveChangeMap(int mapId, EMapGravityDirection? gravity, int navigateAreaId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveChangeMap_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mapId = mapId;
		obj.gravity = gravity;
		obj.navigateAreaId = navigateAreaId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveChangeMap_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ChangeMapGravity()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		EMapGravityDirection worldMapGravity = WorldMapModel.Instance.WorldMapGravity;
		EMapGravityDirection eMapGravityDirection = worldMapGravity;
		switch (worldMapGravity)
		{
		default:
			return;
		case EMapGravityDirection.Down:
			eMapGravityDirection = EMapGravityDirection.Up;
			break;
		case EMapGravityDirection.Up:
			eMapGravityDirection = EMapGravityDirection.Down;
			break;
		}
		WorldMapModel.Instance.WorldMapSelectGravity = eMapGravityDirection;
		BaseMap map = WorldMapUiComponent.Map;
		UniTaskExtensions.Forget(ChangeMapAsync(map.MapId, WorldMapModel.Instance.WorldMapGravity));
	}

	protected override void OnRemove()
	{
		WorldMapModel.Instance.WorldMapSelectGravity = null;
	}
}
