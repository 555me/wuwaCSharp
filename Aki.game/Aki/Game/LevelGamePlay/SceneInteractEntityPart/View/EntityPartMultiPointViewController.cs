using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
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
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateMarkerAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MarkerEntry entry;

		public EntityPartMultiPointViewController _003C_003E4__this;

		public int generation;

		private EntityPartSceneInteractPointView _003Cview_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EntityPartMultiPointViewController entityPartMultiPointViewController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0070;
				}
				Vector location = entry.Point.GetLocation();
				UUIItem battleViewUnit = default;
				if (location != null)
				{
					_003Cview_003E5__2 = new EntityPartSceneInteractPointView();
					_003Cview_003E5__2.UpdateTargetLocation(location);
					_003Cview_003E5__2.SetActiveState(entry.IsActive);
					battleViewUnit = UiLayer.Instance.GetBattleViewUnit(1);
					goto IL_0070;
				}
				entityPartMultiPointViewController.RemoveMarkerIfCurrent(entry);
				goto end_IL_000e;
				IL_0070:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = _003Cview_003E5__2.CreateThenShowByPathAsync(entry.ResourcePath, battleViewUnit, usePool: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateMarkerAsync_003Ed__20>(ref val2, ref this);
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
				if (entityPartMultiPointViewController.Generation != generation || !entityPartMultiPointViewController.Markers.TryGetValue(entry.PointId, out MarkerEntry value) || value != entry || value.Generation != generation || value.ResourcePath != entry.ResourcePath || !entityPartMultiPointViewController.ShouldShowPoint(entry.Point))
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
		RefreshInteractingPoint();
		bool flag = GetBestInteractPoint() is IEntityPartInteractPoint entityPartInteractPoint && entityPartInteractPoint.IsAvailable();
		bool flag2 = (InputLayerHelper?.GetInputLayer())?.IsCapturingInteract ?? false;
		RefreshInputLayer((flag | flag2) || InteractingPointId.HasValue);
		RefreshMarkers();
	}

	protected override bool OnClear()
	{
		SceneInteractPointViewProviderRegistry.Unregister(ESceneInteractType.EntityPart, this);
		ClearRuntimeState();
		InputLayerHelper?.Clear();
		InputLayerHelper = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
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
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		foreach (MarkerEntry value2 in Markers.Values)
		{
			value2.Seen = false;
		}
		foreach (var (num2, sceneInteractPoint2) in SceneInteractPointManager.Instance.GetStatePoints())
		{
			if (!(sceneInteractPoint2 is IEntityPartInteractPoint entityPartInteractPoint) || !ShouldShowPoint(entityPartInteractPoint))
			{
				continue;
			}
			string text = ResolveResourcePath(num2, entityPartInteractPoint);
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			if (!Markers.TryGetValue(num2, out MarkerEntry value) || value.Point != entityPartInteractPoint || value.ResourcePath != text)
			{
				if (value != null)
				{
					RemoveMarker(value);
				}
				value = new MarkerEntry
				{
					PointId = num2,
					Point = entityPartInteractPoint,
					ResourcePath = text,
					Generation = Generation,
					IsActive = IsActivePoint(entityPartInteractPoint)
				};
				Markers[num2] = value;
				UniTaskExtensions.Forget(CreateMarkerAsync(value, Generation));
			}
			value.Seen = true;
			bool flag = IsActivePoint(entityPartInteractPoint);
			if (value.IsActive != flag)
			{
				value.IsActive = flag;
				value.View?.SetActiveState(flag);
			}
			Vector location = entityPartInteractPoint.GetLocation();
			if (value.View != null && location != null)
			{
				value.View.UpdateTargetLocation(location);
				value.View.RefreshPosition();
			}
		}
		RemoveUnseenMarkers();
	}

	[AsyncStateMachine(typeof(_003CCreateMarkerAsync_003Ed__20))]
	private UniTask CreateMarkerAsync(MarkerEntry entry, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateMarkerAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.entry = entry;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateMarkerAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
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
