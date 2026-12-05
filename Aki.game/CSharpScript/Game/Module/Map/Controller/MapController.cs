using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.WorldMap;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Controller;

public class MapController : ControllerWithAssistantBase
{
	public enum EAssistantType
	{
		Mark,
		Teleport,
		Area
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestMapData_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapController mapController = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					val2 = mapController.GetAssistant<MarkAssistant>(EAssistantType.Mark).RequestTrackInfo();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestMapData_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_007d;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007d;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e1;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00e1:
					val.GetResult();
					val2 = mapController.GetAssistant<AreaAssistant>(EAssistantType.Area).RequestUnlockedAreaInfo();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestMapData_003Ed__16>(ref val, ref this);
						return;
					}
					break;
					IL_007d:
					val.GetResult();
					val2 = mapController.GetAssistant<TeleportAssistant>(EAssistantType.Teleport).RequestTeleportData();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRequestMapData_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00e1;
				}
				val.GetResult();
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
	private struct _003CWorldDoneRequest_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MapController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MapController mapController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = mapController.RequestMapData();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWorldDoneRequest_003Ed__15>(ref val2, ref this);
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
				EventSystem.Instance.Emit(EEventName.ModelReady);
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

	public const int SCALE_XY = 100;

	public const int SCALE_Z = 1000000;

	public const string PROFILE_KEY = "WorldMapView_CreateNewCustomMarkItem";

	private LineTraceSaver? LineTraceSaver;

	private static MapController? _Instance;

	public static MapController Instance => _Instance;

	protected override bool OnInit()
	{
		bool result = base.OnInit();
		LineTraceSaver = new LineTraceSaver();
		RegisterAssistant();
		return result;
	}

	protected override bool OnClear()
	{
		LineTraceSaver?.OnClear();
		LineTraceSaver = null;
		Assistants?.Clear();
		Assistants = null;
		return base.OnClear();
	}

	protected override void OnAddEvents()
	{
		base.OnAddEvents();
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Add(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.OnEnterOnlineWorld, (Action)OnEnterOnlineWorld);
		EventSystem.Instance.Remove(EEventName.OnLeaveOnlineWorld, (Action)OnLeaveOnlineWorld);
		base.OnRemoveEvents();
	}

	protected override void RegisterAssistant()
	{
		Assistants = new Dictionary<int, ControllerAssistantBase>();
		Assistants[0] = new MarkAssistant();
		Assistants[1] = new TeleportAssistant();
		Assistants[2] = new AreaAssistant();
	}

	private T? GetAssistant<T>(EAssistantType type) where T : ControllerAssistantBase
	{
		if (Assistants == null)
		{
			return null;
		}
		if (Assistants.TryGetValue((int)type, out ControllerAssistantBase value))
		{
			return value as T;
		}
		return null;
	}

	private void OnWorldDone()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		WorldDoneRequest();
	}

	private void ClearAllTrack()
	{
		TrackModel.Instance.ClearTrackData();
		MapModel.Instance.SetCurTrackMark(null);
	}

	private void OnEnterOnlineWorld()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ClearAllTrack();
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestTrackInfo();
	}

	private void OnLeaveOnlineWorld()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		ClearAllTrack();
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestTrackInfo();
	}

	[AsyncStateMachine(typeof(_003CWorldDoneRequest_003Ed__15))]
	private UniTask WorldDoneRequest()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWorldDoneRequest_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWorldDoneRequest_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestMapData_003Ed__16))]
	public UniTask RequestMapData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestMapData_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestMapData_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public Vector? GetMarkPosition(double x, double y)
	{
		return LineTraceSaver.GetMarkPosition(x, y);
	}

	public Nullable GetNewCustomMarkPosition(double x, double y)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Vector markPosition = GetMarkPosition(x, y);
		if (markPosition == null)
		{
			return OneOf<Vector, Vector2D>.op_Implicit(Vector2D.Create(x, 0.0 - y));
		}
		IReadOnlyList<int>? commonIntArray = WorldMapConfig.Instance.GetCommonIntArray("MarkCollisionRange");
		float num = commonIntArray[0];
		float num2 = commonIntArray[1];
		bool flag = markPosition.Z >= (double)num && markPosition.Z <= (double)num2;
		if (!flag)
		{
			return OneOf<Vector, Vector2D>.op_Implicit(Vector2D.Create(x, 0.0 - y));
		}
		if (!flag)
		{
			Log.Instance.Warn((ELogModule)57, (ELogAuthor)87, "MapController.GetNewCustomMarkPosition()", new ReadOnlySpan<(string, object)>(("自定义地图标记不在有效范围 Z轴坐标:", (object)markPosition.Z)));
		}
		return OneOf<Vector, Vector2D>.op_Implicit(markPosition);
	}

	public void RequestMapMarkReplace(int markId, int configId)
	{
		GetAssistant<MarkAssistant>(EAssistantType.Mark).RequestMapMarkReplace(markId, configId);
	}

	public void RequestCreateCustomMark(TTrackTarget trackPosition, int configId, Action<bool>? successCallBack = null)
	{
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestCreateCustomMark(trackPosition, configId, successCallBack);
	}

	public void RequestRemoveMapMarks(EMarkType markType, List<int> markIds)
	{
		TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
		foreach (int markId in markIds)
		{
			if (curTrackMark != null && curTrackMark.MarkType == markType && curTrackMark.MarkId == markId)
			{
				MapModel.Instance.SetCurTrackMark(null);
			}
		}
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestRemoveMapMarks(markType, markIds);
	}

	public void RequestTrackMapMark(TrackMapMarkParams @params, Action<ETrackMapMarkResultType, bool>? resultCallBack = null)
	{
		if (!@params.TrackMode.HasValue)
		{
			if (@params.MarkType == EMarkType.Custom || MapConfig.Instance.GetConfigMark(@params.MarkId).HasValue)
			{
				@params.TrackMode = ETrackMapMarkMode.Remote;
			}
			else
			{
				@params.TrackMode = ETrackMapMarkMode.Local;
			}
		}
		if (@params.Track)
		{
			HandleUnTrackCurrent(@params);
			if (@params.TrackMode == ETrackMapMarkMode.Remote)
			{
				HandleRemoteTrack(@params, resultCallBack);
			}
			else
			{
				HandleLocalTrack(@params, resultCallBack);
			}
		}
		else if (@params.TrackMode == ETrackMapMarkMode.Remote)
		{
			HandleRemoteUnTrack(@params, resultCallBack);
		}
		else
		{
			HandleLocalUnTrack(@params, resultCallBack);
		}
	}

	private void HandleUnTrackCurrent(TrackMapMarkParams newTrackParams)
	{
		TrackMapMarkParams curTrackMark = MapModel.Instance.GetCurTrackMark();
		if (curTrackMark != null && (curTrackMark.MarkType != newTrackParams.MarkType || curTrackMark.MarkId != newTrackParams.MarkId))
		{
			if (curTrackMark.TrackMode == ETrackMapMarkMode.Remote)
			{
				HandleRemoteUnTrack(curTrackMark);
			}
			else
			{
				HandleLocalUnTrack(curTrackMark);
			}
		}
	}

	private void HandleRemoteTrack(TrackMapMarkParams @params, Action<ETrackMapMarkResultType, bool>? resultCallBack = null)
	{
		GetAssistant<MarkAssistant>(EAssistantType.Mark).RequestTrackMapMark(@params.MarkType, @params.MarkId, resultCallBack);
		MapModel.Instance.SetCurTrackMark(@params);
	}

	private void HandleLocalTrack(TrackMapMarkParams @params, Action<ETrackMapMarkResultType, bool>? resultCallBack)
	{
		MapModel.Instance.SetCurTrackMark(@params);
		MapModel.Instance.SetTrackMark(@params.MarkType, @params.MarkId, @params.Track);
		resultCallBack?.Invoke(ETrackMapMarkResultType.Success, arg2: true);
	}

	private void HandleRemoteUnTrack(TrackMapMarkParams @params, Action<ETrackMapMarkResultType, bool>? resultCallBack = null)
	{
		MapModel.Instance.SetCurTrackMark(null);
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestCancelTrackMapMark(@params.MarkType, @params.MarkId, resultCallBack);
	}

	private void HandleLocalUnTrack(TrackMapMarkParams @params, Action<ETrackMapMarkResultType, bool>? resultCallBack = null)
	{
		MapModel.Instance.SetCurTrackMark(null);
		MapModel.Instance.SetTrackMark(@params.MarkType, @params.MarkId, value: false);
		resultCallBack?.Invoke(ETrackMapMarkResultType.Success, arg2: false);
	}

	public void UpdateCustomMapMarkPosition(int markId, Vector markPos)
	{
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.UpdateCustomMapMarkPosition(markId, markPos);
	}

	public void RequestTrackEnrichmentArea(int? itemId = null)
	{
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestTrackEnrichmentArea(itemId);
	}

	public void RequestTeleportToTargetByTemporaryTeleport(int teleportId, TOnTelSuccessCallBack? successAction = null)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Valid)
		{
			CharacterActorComponent component = ((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>();
			if (component != null)
			{
				GetAssistant<MarkAssistant>(EAssistantType.Mark)?.RequestTeleportToTargetByTemporaryTeleport(teleportId, Rotator.Create((IRotator)(object)component.ActorRotationProxy), successAction);
			}
		}
	}

	public void ForceSetMarkVisible(EMarkType markType, int markId, bool visible)
	{
		MapModel.Instance.ForceSetMarkVisible(markType, markId, visible);
		EventSystem.Instance.Emit(EEventName.MarkForceVisibleChanged, markType, markId, visible);
	}

	public void OpenMapViewAndFocusMark(EMarkType markType, int markId, Action<bool, int>? callback = null, bool isFocusTween = true, float startScale = 1f)
	{
		GetAssistant<MarkAssistant>(EAssistantType.Mark)?.OpenMapViewAndFocus(markType, markId, callback, isFocusTween, startScale);
	}

	public static MapController GetOrCreateInstance()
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
		_Instance = new MapController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
