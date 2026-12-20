using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.View.BaseMap;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MiniMapView : BattleVisibleChildView
{
	private enum EChildComponentType
	{
		MiniMapRoot,
		PlayerItem,
		PlayerSight,
		MiniMapButton
	}

	private enum EVisibleReason
	{
		Default,
		Roguelike,
		BattleLink,
		ShipTower,
		RoleTower
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitializeAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MiniMapView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Expected Obj, but got Unknown
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MiniMapView miniMapView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					int currentMapConfigId = MapModel.Instance.CurrentMapConfigId;
					Nullable akiMapConfig = WorldMapConfig.Instance.GetAkiMapConfig(currentMapConfigId, log: false);
					UUIItem item = miniMapView.GetItem(0);
					float num2;
					if (!akiMapConfig.HasValue)
					{
						num2 = 1f;
					}
					else
					{
						AkiMap value = akiMapConfig.Value;
						num2 = (float)value.LittleMapDefaultScale / 100f;
					}
					float mapDefaultScale = num2;
					int instanceId = CreatureModel.Instance.GetInstanceId();
					miniMapView.MiniMap = new MiniMap(EMapType.MiniMap, instanceId, mapDefaultScale, ConfigCommonParamById.GetFloatConfig("MiniMap_Mark_Scale"));
					UniTask val = miniMapView.MiniMap.CreateThenShowByResourceIdAsync("UiItem_MiniMap_Prefab", item, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitializeAsync_003Ed__16>(ref val2, ref this);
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
				miniMapView.RealMinimapScale = miniMapView.MiniMap.GetRootActor().GetActorRelativeScale3D().X;
				miniMapView.MiniMap.GetRootItem().SetUIActive(InstanceDungeonConfig.Instance.IsMiniMapShow(CreatureModel.Instance.GetInstanceId()));
				miniMapView.IsInitFinished = true;
				miniMapView.LastTickFrame = -1;
				miniMapView.TimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)miniMapView.UpdateMarkItems, 100f, 1f, (Stat)null, (string)null, true);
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
	private struct _003COnDestroyAsyncImplementImplement_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MiniMapView _003C_003E4__this;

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
			MiniMapView miniMapView = _003C_003E4__this;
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
					if (!miniMapView.MiniMapDisposeTask.HasValue)
					{
						goto IL_0094;
					}
					val2 = miniMapView.MiniMapDisposeTask.Value;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__18>(ref val, ref this);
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
				miniMapView.MiniMapDisposeTask = null;
				goto IL_0094;
				IL_00e8:
				val.GetResult();
				goto end_IL_000e;
				IL_0094:
				val2 = ((UiPanelBase)miniMapView).OnDestroyAsyncImplementImplement();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnDestroyAsyncImplementImplement_003Ed__18>(ref val, ref this);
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

	private const float UPDATE_INTERVAL = 100f;

	private const float PLAYER_ROTATE_UPDATE_THRESHOLD = 10f;

	private MiniMap? MiniMap;

	private Nullable MiniMapDisposeTask;

	private float RealMinimapScale;

	private bool IsInitFinished;

	private TimerHandle? TimerId;

	private FRotator TempSightRotator = new FRotator(0f, 0f, 0f);

	private FRotator TempPlayerRotator = new FRotator(0f, 0f, 0f);

	[StaticVariableRuleIgnore]
	private static readonly Stat StatUpdateMarkItems = Stat.Create("MiniMapView.UpdateMarkItems", "", "");

	private int LastTickFrame = -1;

	private readonly Vector2D CachedPlayerLocation2D = Vector2D.Create();

	private readonly Vector2D CachedAnchorOffset = Vector2D.Create();

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		InitChildType(EBattleUiChild.MiniMap);
		IsInitFinished = false;
	}

	[AsyncStateMachine(typeof(_003CInitializeAsync_003Ed__16))]
	protected override UniTask InitializeAsync(object? param = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitializeAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitializeAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Reset()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (MiniMap != null)
		{
			MiniMap.Destroy();
			if (!MiniMap.DeadPromise.IsFulfilled)
			{
				MiniMapDisposeTask = MiniMap.DeadPromise.Promise;
			}
			MiniMap = null;
		}
		if (TimerId != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerId);
			TimerId = null;
		}
		base.Reset();
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__18))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OpenMapView));
		BtnBindInfo = list2;
	}

	private void OpenMapView()
	{
		WorldMapController.Instance.OpenView(EOpenMapType.Mouse, isBattleViewOpen: true);
	}

	public void RefreshShow()
	{
		if (!IsInitFinished)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return;
		}
		CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			UUIItem item = GetItem(1);
			UUISprite? sprite = GetSprite(2);
			int num = 90;
			float num2 = 0f - (component.ActorRotationProxy.Yaw + (float)num);
			if (Math.Abs(TempPlayerRotator.Yaw - num2) > 10f)
			{
				TempPlayerRotator.Yaw = num2;
				item.SetUIRelativeRotation(ref TempPlayerRotator);
			}
			float desiredYaw = 0f - (CameraModel.Instance.MainModel.CameraRotator.Yaw + (float)num);
			TempSightRotator.Yaw = ClampCameraYaw(desiredYaw);
			((UUIItem)sprite).SetUIRelativeRotation(ref TempSightRotator);
		}
	}

	private float ClampCameraYaw(float desiredYaw)
	{
		if (CameraModel.Instance.MainModel.CameraMode == ECustomCameraMode.LockOn && CameraModel.Instance.MainModel.FightCamera != null && CameraModel.Instance.MainModel.FightCamera.LogicComponent != null)
		{
			VirtualCamera currentCamera = CameraModel.Instance.MainModel.FightCamera.LogicComponent.CurrentCamera;
			float yawLimitMin = currentCamera.YawLimitMin;
			float num = (currentCamera.YawLimitMax - yawLimitMin) % 360f;
			if (MathUtils.Instance.IsNearlyZero((double)num, (double?)null) || MathUtils.Instance.IsNearlyEqual((double)num, 360.0, (double?)null))
			{
				return MathUtils.Instance.Clamp(MathUtils.Instance.WrapAngle(desiredYaw), currentCamera.WorldYawMin, currentCamera.WorldYawMax);
			}
		}
		return desiredYaw;
	}

	private void UpdateMarkItems(float _)
	{
		if (LastTickFrame != Time.Instance.Frame)
		{
			LastTickFrame = Time.Instance.Frame;
			UpdateMarkItemsForStat();
		}
	}

	private void UpdateMarkItemsForStat()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (IsUiActiveInHierarchy())
		{
			Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
			if (playerLocation != null && MiniMap != null)
			{
				MiniMap.Tick();
				CachedPlayerLocation2D.X = playerLocation.X;
				CachedPlayerLocation2D.Y = playerLocation.Y;
				MapUtil.WorldPosition2UiPosition2D(CachedPlayerLocation2D, CachedPlayerLocation2D);
				CachedPlayerLocation2D.MultiplyEqual((double)RealMinimapScale).UnaryNegation(CachedPlayerLocation2D);
				MiniMap.GetRootItem().SetAnchorOffset(CachedPlayerLocation2D.ToUeVector2D(false));
				MiniMap.UpdateMinimapTiles(playerLocation);
				CachedAnchorOffset.FromUeVector2D((IVector2D)(object)MiniMap.GetRootItem().GetAnchorOffset());
				float realMinimapScale = RealMinimapScale;
				MiniMap.MiniMapUpdateMarkItems(CachedAnchorOffset, realMinimapScale, playerLocation);
			}
		}
	}

	public void RefreshOnPlatformChanged()
	{
		EventSystem.Instance.Emit(EEventName.ModelReady);
	}

	public void SetRoguelikeVisible(bool visible)
	{
		SetVisible(1, visible);
	}

	public void SetBattleLinkVisible(bool visible)
	{
		SetVisible(2, visible);
	}

	public void SetShipTowerVisible(bool visible)
	{
		SetVisible(3, visible);
	}

	public void SetRoleTowerVisible(bool visible)
	{
		SetVisible(4, visible);
	}

	public void RefreshMiniMap()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		MiniMap?.ChangeMapAsync(MapModel.Instance.CurrentMapConfigId);
	}

	public MiniMapView()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
	}
}
