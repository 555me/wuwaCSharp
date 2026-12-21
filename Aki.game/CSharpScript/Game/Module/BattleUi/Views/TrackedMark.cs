using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TrackedMark : UiPanelBase
{
	private enum ETrackedMark
	{
		Icon,
		Distance,
		Direction,
		TrackedButton,
		DistanceItem,
		WaveNiagara,
		PanelIcon,
		SpriteOverview,
		SpriteLightB,
		SpriteLightA,
		SpriteCircle,
		PanelCircle,
		SpiteDistance,
		SpriteStateDown,
		SpriteStateUp
	}

	private const string WAVE_COLOR_NEAR = "86FF83";

	private const string WAVE_COLOR_MIDDLE = "FFE683";

	private const string WAVE_COLOR_FAR = "FFFFFF";

	private const string VARNAME_WAVE_CYCLE_TIME = "LifeTime";

	private const string VARNAME_WAVE_NUM_SCALE = "Scale";

	private const string VARNAME_WAVE_COLOR = "Color";

	private const string VARNAME_WAVE_ROTATION = "Rotation";

	private const string TRACKA = "TrackA";

	private const string TRACKB = "TrackB";

	private const string TRACKC = "TrackC";

	private const int DELAY_TIME = 500;

	private const float SUB_SCALE = 0.8f;

	private const int QUEST_TRACK_MARK_INDEX = 999;

	public TTrackTarget? TrackTarget;

	private readonly int TrackInstanceId;

	protected readonly bool IsSubTrack;

	private readonly float? TrackAutoCancelDistance;

	private bool AlreadyCancelTrack;

	private bool IsOccupied;

	private bool IsOccupiedByInteractionSpot;

	private string IconPath = string.Empty;

	private readonly float LimitA;

	private readonly float LimitB;

	protected FVector2D ScreenPositionRef = new FVector2D();

	protected FVector2D PointTransport = new FVector2D(1f, -1f);

	protected readonly float? MarkHideDis = 0f;

	private readonly int? ShowGroupId = 0;

	private readonly int MarkId;

	private readonly EMarkType MarkType;

	private readonly ETrackSource TrackSource;

	private TimerHandle? DelayTrackSequenceTimerId;

	protected bool IsInTrackRange;

	protected Vector? TempTrackPosition;

	protected readonly Vector2D? ScreenPosition;

	protected readonly Vector2D? LastScreenPosition;

	protected bool InRange;

	protected readonly Rotator? TempRotator;

	private double TrackDistance;

	private int TrackDistanceDisplay = -1;

	public bool ShouldShowTrackMark = true;

	private LevelSequencePlayer? IconTextureLevelSequencePlayer;

	private readonly Vector Offset = Vector.Create();

	private readonly bool AutoHide;

	private readonly bool OnlyShowOffScreen;

	private const float MaxScreenEdgeMarginRatio = 0.49f;

	private readonly float ScreenEdgeMarginRatio;

	private FVector2D VisibilityScreenPosition;

	private bool HasVisibilityProjection;

	private bool VisibilityProjectionInFront;

	private int VisibilityViewportWidth;

	private int VisibilityViewportHeight;

	private bool FirstStartSequencePlaying;

	private UUIItem? DistanceComp;

	protected UUIItem? DirectionComp;

	private UUIItem? IconComp;

	private UUINiagara? WaveNiagara;

	protected bool NiagaraNeedActivateNextTick;

	private float NiagaraDuration;

	private float CurNiagaraShowTime;

	protected float CurShowTime;

	private readonly float ConfigShowTime;

	private readonly bool IsForceHideDistance;

	protected readonly bool IsForceHideDirection;

	private readonly bool IsForceHideIcon;

	private readonly bool IsForceNotPlayStartSeq;

	private readonly ETrackType TrackType;

	private readonly double AudioNearRadius;

	private readonly double AudioMiddleRadius;

	private readonly double AudioFarRadius;

	private TaskTrackedMarkItem? TaskTrackedMarkItem;

	private bool IsShowTrackingMarkCurrent;

	private readonly bool IsWeakTrackExpress;

	private readonly bool IsNewTrackExpress;

	private readonly string? MarkRingPic;

	private readonly string? MarkIconPic;

	private readonly string? MarkRingColor;

	private readonly string? SmallHaloColor;

	private readonly string? LargeHaloColor;

	private readonly ETrackSource[] TrackMarkSourceTypeList = new ETrackSource[3]
	{
		ETrackSource.Instance,
		ETrackSource.SceneGameplay,
		ETrackSource.NearbyTrack
	};

	public TrackedMark(ITrackData TrackData)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World == null)
		{
			return;
		}
		TrackSource = TrackData.TrackSource;
		TrackMarkViewConfig markViewConfig = TrackData.MarkViewConfig;
		TrackMarkViewConfig_Common trackMarkViewConfig_Common = markViewConfig as TrackMarkViewConfig_Common;
		IconPath = trackMarkViewConfig_Common?.IconPath ?? string.Empty;
		ShowGroupId = TrackData.ShowGroupId;
		MarkId = TrackData.Id;
		MarkType = TrackData.MarkType.GetValueOrDefault();
		if (trackMarkViewConfig_Common != null)
		{
			IsWeakTrackExpress = trackMarkViewConfig_Common.IsCustomIcon;
			if (trackMarkViewConfig_Common.TaskMarkConfigId.HasValue)
			{
				Nullable taskMarkConfig = MapConfig.Instance.GetTaskMarkConfig(trackMarkViewConfig_Common.TaskMarkConfigId.Value);
				if (taskMarkConfig.HasValue)
				{
					TaskMark valueOrDefault = taskMarkConfig.GetValueOrDefault();
					IsNewTrackExpress = true;
					MarkRingPic = valueOrDefault.MarkRingPic;
					MarkIconPic = valueOrDefault.MarkIcon;
					MarkRingColor = valueOrDefault.RingColor;
					SmallHaloColor = valueOrDefault.SmallHaloColor;
					LargeHaloColor = valueOrDefault.LargeHaloColor;
					IsNewTrackExpress = !string.IsNullOrEmpty(MarkRingPic) || !string.IsNullOrEmpty(MarkIconPic) || !string.IsNullOrEmpty(SmallHaloColor) || !string.IsNullOrEmpty(LargeHaloColor);
				}
			}
		}
		if (MapModel.Instance.GetDynamicMark(MarkId) is QuestMarkCreateInfo markPointInfo)
		{
			TaskTrackedMarkItem = new TaskTrackedMarkItem(markPointInfo, TrackSource);
		}
		if (markViewConfig.TrackAutoCancelDistance != -1f && markViewConfig.TrackAutoCancelDistance.HasValue)
		{
			TrackAutoCancelDistance = markViewConfig.TrackAutoCancelDistance.Value * 0.01f;
		}
		AlreadyCancelTrack = false;
		MarkHideDis = TrackData.TrackHideDis;
		TrackTarget = TrackData.TrackTarget;
		int? trackInstanceId = TrackData.TrackInstanceId;
		int trackInstanceId2;
		if (!trackInstanceId.HasValue)
		{
			InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
			trackInstanceId2 = value.Id;
		}
		else
		{
			trackInstanceId2 = trackInstanceId.GetValueOrDefault();
		}
		TrackInstanceId = trackInstanceId2;
		IsInTrackRange = markViewConfig.IsInTrackRange == true;
		AutoHide = markViewConfig.AutoHideTrack == true;
		OnlyShowOffScreen = markViewConfig.OnlyShowOffScreen;
		ScreenEdgeMarginRatio = (float.IsNaN(markViewConfig.ScreenEdgeMarginRatio) ? 0f : Math.Clamp(markViewConfig.ScreenEdgeMarginRatio, 0f, 0.49f));
		ConfigShowTime = ConfigCommonParamById.GetIntConfig("QuestMarkTrackStayTime") ?? 10;
		Offset = markViewConfig.Offset ?? Vector.Create();
		NiagaraDuration = 0f;
		CurNiagaraShowTime = 0f;
		NiagaraNeedActivateNextTick = false;
		IsSubTrack = markViewConfig.IsSubTrack == true;
		TrackType = markViewConfig.TrackType.GetValueOrDefault();
		if (TrackType == ETrackType.AudioHint)
		{
			IsForceHideDistance = true;
			IsForceHideDirection = true;
			IsForceNotPlayStartSeq = true;
			IsForceHideIcon = true;
			EntityHandle? entityById = CreatureModel.Instance.GetEntityById(MarkId);
			object obj;
			if (entityById == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityById.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemNearbyTrackingComponent>() : null);
			}
			SceneItemNearbyTrackingComponent sceneItemNearbyTrackingComponent = (SceneItemNearbyTrackingComponent)obj;
			AudioNearRadius = (sceneItemNearbyTrackingComponent?.AudioPointNearRadius).GetValueOrDefault() * 0.01f;
			AudioMiddleRadius = (sceneItemNearbyTrackingComponent?.AudioPointMiddleRadius).GetValueOrDefault() * 0.01f;
			AudioFarRadius = (sceneItemNearbyTrackingComponent?.AudioPointFarRadius).GetValueOrDefault() * 0.01f;
		}
		else
		{
			IsForceHideDistance = false;
			IsForceHideDirection = false;
			IsForceNotPlayStartSeq = false;
			IsForceHideIcon = false;
		}
		IsForceNotPlayStartSeq |= OnlyShowOffScreen;
		TempTrackPosition = Vector.Create();
		ScreenPosition = Vector2D.Create();
		LastScreenPosition = Vector2D.Create();
		TempRotator = Rotator.Create();
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		LimitA = Math.Min(1176f, (((uiRootItem != null) ? uiRootItem.GetWidth() : 0f) - 1008f) / 2f);
		LimitB = Math.Min(712.5f, (((uiRootItem != null) ? uiRootItem.GetHeight() : 0f) - 495f) / 2f);
		EventSystem.Instance.Add<ETrackSource, long, int, int, bool>(EEventName.TaskRangeTrackStateChange, OnTaskRangeTrackStateChange);
	}

	public virtual void Initialize(UUIItem parent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_TrackedMarkMain", parent, usePool: true));
	}

	public void CreateMark()
	{
		FirstStartSequencePlaying = true;
		PlayTrackStartSequence();
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUINiagara));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickedTrackedButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		DistanceComp = GetItem(4);
		DirectionComp = GetItem(2);
		IconComp = GetItem(6);
		DistanceComp.SetUIActive(false);
		DirectionComp.SetUIActive(!IsInTrackRange && !IsForceHideDirection);
		IconComp.SetUIActive(false);
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite sprite2 = GetSprite(10);
		UUISprite sprite3 = GetSprite(8);
		UUISprite sprite4 = GetSprite(9);
		UUIItem item = GetItem(11);
		if (IsNewTrackExpress)
		{
			bool flag = string.IsNullOrEmpty(MarkRingPic);
			((UUIItem)sprite2).SetUIActive(!flag);
			item.SetUIActive(!flag);
			if (!flag)
			{
				SetSpriteByPath(MarkRingPic, sprite2, setSize: false);
			}
			if (!string.IsNullOrEmpty(MarkRingColor))
			{
				FColor color = FColor.FromHex(MarkRingColor);
				((UUIItem)sprite2).SetColor(color);
				item.SetColor(color);
			}
			bool flag2 = string.IsNullOrEmpty(LargeHaloColor);
			((UUIItem)sprite3).SetUIActive(!flag2);
			if (!flag2)
			{
				((UUIItem)sprite3).SetColor(FColor.FromHex(LargeHaloColor));
			}
			bool flag3 = string.IsNullOrEmpty(SmallHaloColor);
			((UUIItem)sprite4).SetUIActive(!flag3);
			if (!flag3)
			{
				((UUIItem)sprite4).SetColor(FColor.FromHex(SmallHaloColor));
			}
		}
		else
		{
			((UUIItem)sprite3).SetUIActive(false);
			((UUIItem)sprite4).SetUIActive(false);
			((UUIItem)sprite2).SetUIActive(false);
			item.SetUIActive(false);
		}
		IconTextureLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		IconTextureLevelSequencePlayer.BindSequenceCloseEvent(SequenceEvent);
		WaveNiagara = GetUiNiagara(5);
		((UUIItem)WaveNiagara).SetUIActive(false);
		UpdateIcon(force: true);
		IconComp.SetUIActive(!IsInTrackRange && !IsForceHideIcon);
		if (TrackSource == ETrackSource.Quest)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetHierarchyIndex(999);
			}
		}
		CreateMark();
		OnUiShow();
	}

	protected override void OnAfterShow()
	{
		base.OnAfterShow();
		if (OnlyShowOffScreen)
		{
			UpdateTrackDistance();
			Update(0f);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TrackTarget = null;
		TaskTrackedMarkItem = null;
		IconTextureLevelSequencePlayer?.Clear();
		IconTextureLevelSequencePlayer = null;
		if (TimerSystem.Instance.Has(DelayTrackSequenceTimerId))
		{
			TimerSystem.Instance.Remove(DelayTrackSequenceTimerId);
		}
		if (EventSystem.Instance.Has(EEventName.TaskRangeTrackStateChange, (Delegate)new Action<ETrackSource, long, int, int, bool>(OnTaskRangeTrackStateChange)))
		{
			EventSystem.Instance.Remove(EEventName.TaskRangeTrackStateChange, (Delegate)new Action<ETrackSource, long, int, int, bool>(OnTaskRangeTrackStateChange));
		}
		if (EventSystem.Instance.Has(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnOnLogicTreeNodeStatusChange)))
		{
			EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnOnLogicTreeNodeStatusChange));
		}
		if (EventSystem.Instance.Has(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnQuestTrackUpdate)))
		{
			EventSystem.Instance.Remove(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnQuestTrackUpdate));
		}
	}

	public virtual void OnUiShow()
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (TrackType == ETrackType.AudioHint)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(MarkId);
			if (entityById != null && !EventSystem.Instance.HasWithTarget((object)entityById.Entity, EEventName.PlaySoundTrackEffect, (Delegate)new Action<float>(OnPlaySoundTrackEffect)))
			{
				EventSystem.Instance.AddWithTarget((object)entityById.Entity, EEventName.PlaySoundTrackEffect, (Delegate)new Action<float>(OnPlaySoundTrackEffect));
			}
		}
		DelayTrackSequenceTimerId = TimerSystem.Instance.Delay((TTimerAction)PlayTrackStartSequence, 500f, (Stat)null, (string)null, true, 1f);
		if (!EventSystem.Instance.Has(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnOnLogicTreeNodeStatusChange)))
		{
			EventSystem.Instance.Add<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(EEventName.OnLogicTreeNodeStatusChange, OnOnLogicTreeNodeStatusChange);
		}
		if (!EventSystem.Instance.Has(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnQuestTrackUpdate)))
		{
			EventSystem.Instance.Add<BtType, long?>(EEventName.OnLogicTreeTrackUpdate, OnQuestTrackUpdate);
		}
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			((USceneComponent)rootItem).SetRelativeScale3D(IsSubTrack ? new FVector(0.8f, 0.8f, 0.8f) : new FVector(1f, 1f, 1f));
		}
		UpdateUpStateSprite();
		UpdateDownStateSprite();
		UpdateGravity();
	}

	public virtual void OnUiHide()
	{
		if (TrackType == ETrackType.AudioHint)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(MarkId);
			if (entityById != null && EventSystem.Instance.HasWithTarget((object)entityById.Entity, EEventName.PlaySoundTrackEffect, (Delegate)new Action<float>(OnPlaySoundTrackEffect)))
			{
				EventSystem.Instance.RemoveWithTarget((object)entityById.Entity, EEventName.PlaySoundTrackEffect, (Delegate)new Action<float>(OnPlaySoundTrackEffect));
			}
		}
		if (EventSystem.Instance.Has(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnOnLogicTreeNodeStatusChange)))
		{
			EventSystem.Instance.Remove(EEventName.OnLogicTreeNodeStatusChange, (Delegate)new Action<GeneralContext, NodeStatus, NodeStatus, ENodeStatusUpdateReason>(OnOnLogicTreeNodeStatusChange));
		}
		if (EventSystem.Instance.Has(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnQuestTrackUpdate)))
		{
			EventSystem.Instance.Remove(EEventName.OnLogicTreeTrackUpdate, (Delegate)new Action<BtType, long?>(OnQuestTrackUpdate));
		}
	}

	private void OnClickedTrackedButton()
	{
		if (!TrackModel.Instance.IsForceCloseTracked())
		{
			Vector trackPositionByTrackTarget = MapUtil.GetTrackPositionByTrackTarget(TrackTarget, addHalfCapsule: true);
			if (trackPositionByTrackTarget != null)
			{
				BattleUiControl.Instance.FocusToTargetLocation(trackPositionByTrackTarget);
			}
		}
	}

	private void SequenceEvent(string sequenceName)
	{
		if (sequenceName == "Start")
		{
			FirstStartSequencePlaying = false;
		}
		else if (sequenceName == "Close")
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(false);
			}
		}
	}

	public void UpdateTrackTarget(in TTrackTarget trackTarget)
	{
		TrackTarget = trackTarget;
	}

	private void UpdateIcon(bool force = false)
	{
		string text = ((IsNewTrackExpress && !string.IsNullOrEmpty(MarkIconPic)) ? MarkIconPic : IconPath);
		bool num = force || text != IconPath;
		IconPath = text;
		if (num && !string.IsNullOrEmpty(IconPath))
		{
			SetSpriteByPath(IconPath, GetSprite(0), setSize: false);
		}
	}

	public void UpdateUpStateSprite()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(14);
		bool flag = (int)MapModel.Instance.GetMarkExtraShowState(MarkId).ShowFlag == 2;
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num;
		if (!instanceDungeon.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.MapConfigId;
		}
		int? num2 = num;
		int? relativeId = GetRelativeId();
		int? relativeDungeonId = GetRelativeDungeonId();
		bool flag2 = false;
		if (num2.HasValue && TrackTarget is TTrackTarget_Int tTrackTarget_Int)
		{
			flag2 = MapModel.Instance.IsMarkHideByServer(num2.Value, tTrackTarget_Int.Value);
		}
		if (relativeId.HasValue && relativeDungeonId.HasValue)
		{
			flag2 |= LevelPlayReportModel.Instance.IsCommonLevelPlayHide(relativeDungeonId.Value, relativeId.Value);
		}
		bool isDisable = flag | flag2;
		bool isGameplayFinish = MarkType == EMarkType.CommonGamePlay && MarkItemDataUtil.IsCommonGamePlayMarkComplete(MarkId);
		string markTopRightIconPath = MarkItemDataUtil.GetMarkTopRightIconPath(MarkId, MarkType, isDisable, isGameplayFinish);
		if (!string.IsNullOrEmpty(markTopRightIconPath))
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
			}
			if (sprite != null)
			{
				SetSpriteByPath(markTopRightIconPath, sprite, setSize: false);
			}
		}
		else if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
	}

	private int? GetRelativeId()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkId);
		if (configMark.HasValue)
		{
			MapMark value = configMark.Value;
			return value.RelativeId;
		}
		return null;
	}

	private int? GetRelativeDungeonId()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkId);
		if (configMark.HasValue)
		{
			MapMark value = configMark.Value;
			return value.RelativeDungeonId;
		}
		return null;
	}

	public void UpdateDownStateSprite()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		UUISprite sprite = GetSprite(13);
		Nullable configMark = MapConfig.Instance.GetConfigMark(MarkId);
		bool flag = false;
		object obj;
		MapMark val;
		if (!configMark.HasValue)
		{
			obj = null;
		}
		else
		{
			val = configMark.GetValueOrDefault();
			obj = val.GetConnetMultiMapFloorIdArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		int[] array = (int[])obj;
		int num;
		if (configMark.HasValue)
		{
			val = configMark.GetValueOrDefault();
			if (val.MultiMapFloorId == 0)
			{
				num = ((array.Length != 0) ? 1 : 0);
				goto IL_006b;
			}
		}
		num = 0;
		goto IL_006b;
		IL_006b:
		bool flag2 = (byte)num != 0;
		int num2 = 0;
		if (configMark.HasValue)
		{
			val = configMark.Value;
			if (val.MultiMapFloorId == 0 && array.Length != 0)
			{
				num2 = array[0];
			}
			else
			{
				val = configMark.Value;
				num2 = val.MultiMapFloorId;
			}
		}
		bool flag3 = false;
		if ((num2 != 0) | flag2)
		{
			flag = true;
			int currentAreaId = AreaModel.Instance.GetCurrentAreaId();
			Nullable subMapConfigById = MapConfig.Instance.GetSubMapConfigById(num2);
			if (subMapConfigById.HasValue)
			{
				MultiMap value = subMapConfigById.Value;
				if (Array.IndexOf(value.GetAreaArray(), currentAreaId) >= 0)
				{
					flag3 = true;
				}
			}
		}
		if (!flag)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(flag3 ? "SP_MarkMultiMapSelect" : "SP_MarkMultiMap");
		if (sprite != null)
		{
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
	}

	public void UpdateGravity()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num;
		if (!instanceDungeon.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.MapConfigId;
		}
		int? num2 = num;
		UUISprite sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		if (!num2.HasValue || !WorldMapModel.Instance.IsGravityMap(num2.Value))
		{
			return;
		}
		EMapGravityDirection markMapGravity = MapModel.Instance.GetMarkMapGravity(MarkId, MarkType);
		if (markMapGravity != EMapGravityDirection.All)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath((markMapGravity == EMapGravityDirection.Down) ? "SP_OverviewDown" : "SP_OverviewUp");
			bool flag = MapModel.Instance.CurrentPlayerGravity == markMapGravity;
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(true);
				SetSpriteByPath(resourcePath, sprite, setSize: false);
			}
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetAlpha(flag ? 1f : 0.4f);
			}
		}
	}

	public void SetVisibleByOccupied(bool bOccupied)
	{
		IsOccupied = bOccupied;
	}

	public void SetVisibleByInteractionSpotOccupied(bool bOccupied)
	{
		IsOccupiedByInteractionSpot = bOccupied;
	}

	public void UpdateTrackDistance()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Vector playerLocation = GeneralLogicTreeUtil.Instance.GetPlayerLocation();
		if (playerLocation == null)
		{
			return;
		}
		MapUtil.GetTrackPositionByTrackTarget(TrackTarget, addHalfCapsule: true, TempTrackPosition, TrackInstanceId);
		if (!Offset.Equals(Vector.ZeroVectorProxy, 9.999999747378752E-05))
		{
			FTransformDouble val2;
			if (TrackTarget is TTrackTarget_AActor tTrackTarget_AActor && ((UnrealObject)tTrackTarget_AActor.Value).IsValid())
			{
				Vector val = Vector.Create();
				val2 = tTrackTarget_AActor.Value.D_GetTransform();
				FVectorDouble val3 = Offset.ToUeVector(false);
				FVectorDouble val4 = val2.TransformPositionNoScale(ref val3);
				val.FromUeVector(ref val4);
				TempTrackPosition = val;
			}
			else if (TrackTarget is TTrackTarget_Int tTrackTarget_Int)
			{
				EntityHandle entityHandle = CreatureModel.Instance.GetEntityByPbDataId(tTrackTarget_Int.Value) ?? CreatureModel.Instance.GetEntityById(tTrackTarget_Int.Value);
				BaseActorComponent baseActorComponent = ((entityHandle == null) ? null : CharacterController.Instance.GetActorComponent(entityHandle));
				if (baseActorComponent != null)
				{
					Vector val5 = Vector.Create();
					val2 = baseActorComponent.ActorTransform;
					FVectorDouble val3 = Offset.ToUeVector(false);
					FVectorDouble val4 = val2.TransformPositionNoScale(ref val3);
					val5.FromUeVector(ref val4);
					TempTrackPosition = val5;
				}
			}
		}
		double trackDistance = (TrackDistance = Vector.Distance(playerLocation, TempTrackPosition) * 0.009999999776482582);
		TrackModel.Instance.UpdateGroupMinDistance(ShowGroupId ?? 0, trackDistance);
	}

	public virtual void Update(float delta)
	{
		HasVisibilityProjection = false;
		if (GlobalData.World == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "【疑难杂症】标记固定在屏幕中心，GameWorld为空", default(ReadOnlySpan<(string, object)>));
		}
		else if (UiLayer.Instance.UiRootItem == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "【疑难杂症】标记固定在屏幕中心，RootItem为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			if (RootItem == null)
			{
				return;
			}
			TaskTrackedMarkItem?.Update();
			double trackDistance = TrackDistance;
			if (!AlreadyCancelTrack && (double?)TrackAutoCancelDistance >= trackDistance)
			{
				if (MarkType != EMarkType.None)
				{
					MapController.Instance.RequestTrackMapMark(new TrackMapMarkParams
					{
						MarkType = MarkType,
						MarkId = MarkId,
						Track = false
					}, ResultFunction);
					AlreadyCancelTrack = true;
				}
				else
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("MarkType", MarkType);
					buffer[1] = ("MarkId", MarkId);
					instance.Error((ELogModule)59, (ELogAuthor)87, "[追踪标记]->自动取消标记追踪失败，请检查配置或是否逻辑漏传参数", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			CurShowTime += delta / 1000f;
			bool flag = IsShowTrackingMark();
			if (OnlyShowOffScreen)
			{
				flag = flag && IsTargetOutsideHideRegion();
			}
			bool flag2 = flag != IsShowTrackingMarkCurrent;
			IsShowTrackingMarkCurrent = flag;
			if (!IsShowTrackingMarkCurrent)
			{
				if (OnlyShowOffScreen)
				{
					RootItem.SetUIActive(false);
				}
				else
				{
					SetRootItemState(bActive: false);
				}
				return;
			}
			if (flag2)
			{
				UpdateIcon();
			}
			if (trackDistance < (double?)MarkHideDis && !FirstStartSequencePlaying)
			{
				RootItem.SetUIActive(false);
				if (TrackType == ETrackType.AudioHint)
				{
					StopWaveNiagara();
				}
				return;
			}
			if (OnlyShowOffScreen)
			{
				RootItem.SetUIActive(true);
			}
			else
			{
				SetRootItemState(bActive: true);
			}
			UpdatePositionAndRotation(delta);
			UUIItem item = GetItem(4);
			if (InRange && !IsInTrackRange && !IsForceHideDistance)
			{
				int num = (int)Math.Round(trackDistance);
				if (TrackDistanceDisplay != num)
				{
					TrackDistanceDisplay = num;
					LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_Meter_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(TrackDistanceDisplay.ToString()));
				}
				if (item != null)
				{
					item.SetUIActive(true);
				}
				UUISprite? sprite = GetSprite(12);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(AutoPilotModel.Instance.GetIsTracking(MarkId));
				}
			}
			else
			{
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUISprite? sprite2 = GetSprite(12);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(false);
				}
			}
			if (TrackType == ETrackType.AudioHint)
			{
				UpdateAudioHintDisplay(delta);
			}
			UUIItem? item2 = GetItem(6);
			if (item2 != null)
			{
				item2.SetUIActive(!IsInTrackRange && !IsForceHideIcon);
			}
		}
		static void ResultFunction(ETrackMapMarkResultType result, bool track)
		{
			if (result == ETrackMapMarkResultType.Success)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MapTrackingCanceled_Text");
			}
		}
	}

	protected virtual void UpdatePositionAndRotation(float delta)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		FVectorDouble val = TempTrackPosition.ToUeVector(false);
		bool flag;
		if (HasVisibilityProjection)
		{
			flag = VisibilityProjectionInFront;
			if (flag)
			{
				ScreenPositionRef.X = VisibilityScreenPosition.X;
				ScreenPositionRef.Y = VisibilityScreenPosition.Y;
			}
			HasVisibilityProjection = false;
		}
		else
		{
			flag = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
		}
		if (!flag)
		{
			FTransformDouble value = CameraModel.Instance.MainModel.CameraTransform.Value;
			FVectorDouble val2 = value.InverseTransformPositionNoScale(ref val);
			val2.X = 0.0 - val2.X;
			FVectorDouble val3 = value.TransformPositionNoScale(ref val2);
			UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val3, ref ScreenPositionRef, false);
		}
		FVector2D screenPositionRef = ScreenPositionRef;
		ScreenPosition.Set((double)screenPositionRef.X, (double)screenPositionRef.Y);
		if (!OnlyShowOffScreen && LastScreenPosition.Equals(ScreenPosition, 1.0) && !NiagaraNeedActivateNextTick)
		{
			return;
		}
		LastScreenPosition.DeepCopy(ScreenPosition);
		BattleUiModel instance = BattleUiModel.Instance;
		ScreenPosition.MultiplyEqual((double)instance.ScreenPositionScale).AdditionEqual(instance.ScreenPositionOffset).MultiplyEqual(PointTransport);
		InRange = ClampToEllipse(ScreenPosition, flag);
		Vector2D val4 = ScreenPosition.AdditionEqual(TrackDefine.center);
		RootItem.SetAnchorOffset(val4.ToUeVector2D(false));
		UUIItem item = GetItem(2);
		if (!InRange && !IsInTrackRange && !IsForceHideDirection)
		{
			TempRotator.Reset();
			TempRotator.Yaw = (float)(Math.Atan2(ScreenPosition.Y, ScreenPosition.X) * 57.2957763671875);
			if (item != null)
			{
				FRotator val5 = TempRotator.ToUeRotator();
				item.SetUIRelativeRotation(ref val5);
			}
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		else if (item != null)
		{
			item.SetUIActive(false);
		}
		UUINiagara uiNiagara = GetUiNiagara(5);
		if (!InRange && TrackType == ETrackType.AudioHint)
		{
			float num = (float)(Math.Atan2(ScreenPosition.Y, ScreenPosition.X) / (Math.PI * 2.0));
			if (uiNiagara != null)
			{
				uiNiagara.SetNiagaraVarFloat("Rotation", num);
			}
		}
		else if (uiNiagara != null)
		{
			uiNiagara.SetNiagaraVarFloat("Rotation", 0.25f);
		}
	}

	public Vector2D MoveTowards(Vector2D current, Vector2D target, float speed)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		double num = target.X - current.X;
		double num2 = target.Y - current.Y;
		float num3 = (float)Math.Sqrt(num * num + num2 * num2);
		float num4 = (float)Math.Atan2(num2, num);
		float num5 = speed * Math.Abs(num3) / (num3 + 1f);
		return new Vector2D(current.X + (double)(num5 * (float)Math.Cos(num4)), current.Y + (double)(num5 * (float)Math.Sin(num4)));
	}

	private bool IsTargetOutsideHideRegion()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null || TempTrackPosition == null)
		{
			return false;
		}
		((APlayerController)characterController).GetViewportSize(ref VisibilityViewportWidth, ref VisibilityViewportHeight);
		if (VisibilityViewportWidth <= 0 || VisibilityViewportHeight <= 0)
		{
			return false;
		}
		FVectorDouble val = TempTrackPosition.ToUeVector(false);
		VisibilityProjectionInFront = UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref VisibilityScreenPosition, false);
		HasVisibilityProjection = true;
		if (!VisibilityProjectionInFront)
		{
			return true;
		}
		float num = (float)Math.Min(VisibilityViewportWidth, VisibilityViewportHeight) * ScreenEdgeMarginRatio;
		if (!(VisibilityScreenPosition.X < num) && !(VisibilityScreenPosition.X > (float)VisibilityViewportWidth - num) && !(VisibilityScreenPosition.Y < num))
		{
			return VisibilityScreenPosition.Y > (float)VisibilityViewportHeight - num;
		}
		return true;
	}

	protected bool IsShowTrackingMark()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			Nullable val = TaskTrackedMarkItem?.BtType;
			if ((int)val.GetValueOrDefault() == 1)
			{
				return false;
			}
			if ((TrackSource == ETrackSource.MapMark || TrackSource == ETrackSource.Instance) && (int)val.GetValueOrDefault() != 5 && TrackInstanceId != CreatureModel.Instance.GetInstanceId())
			{
				return false;
			}
		}
		Vector? tempTrackPosition = TempTrackPosition;
		if (tempTrackPosition != null && tempTrackPosition.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		if (IsOccupied || IsOccupiedByInteractionSpot)
		{
			return false;
		}
		if (AutoHide && CurShowTime > ConfigShowTime)
		{
			return false;
		}
		if (TaskTrackedMarkItem != null && TaskTrackedMarkItem.TargetInDiffWorld())
		{
			return false;
		}
		if (!TrackModel.Instance.CanShowInGroup(ShowGroupId ?? 0, TrackDistance) || !ShouldShowTrackMark)
		{
			return false;
		}
		if (TrackTarget is TTrackTarget_Int tTrackTarget_Int && !CreatureModel.Instance.CheckEntityVisible(tTrackTarget_Int.Value))
		{
			return false;
		}
		if (TrackSource == ETrackSource.PathEffect)
		{
			return TrackModel.Instance.IsTracking(TrackSource, MarkId);
		}
		if (GameModeController.Instance.IsInInstance() && !RecallQuestModel.Instance.IsInRecallInstance())
		{
			bool flag = false;
			ETrackSource[] trackMarkSourceTypeList = TrackMarkSourceTypeList;
			foreach (ETrackSource type in trackMarkSourceTypeList)
			{
				flag = flag || TrackModel.Instance.IsTracking(type, MarkId);
				if (flag)
				{
					break;
				}
			}
			return flag;
		}
		return TrackModel.Instance.IsTracking(TrackSource, MarkId);
	}

	protected bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		double x = vector.X;
		double y = vector.Y;
		float limitA = LimitA;
		float limitB = LimitB;
		if (inFront && x * x / (double)(limitA * limitA) + y * y / (double)(limitB * limitB) <= 1.0)
		{
			return true;
		}
		if (OnlyShowOffScreen && Math.Abs(x) + Math.Abs(y) < 0.001)
		{
			vector.Set(0.0, (double)(0f - limitB));
			return false;
		}
		float num = limitA * limitB / (float)Math.Sqrt((double)(limitB * limitB) * x * x + (double)(limitA * limitA) * y * y);
		vector.MultiplyEqual((double)num);
		return false;
	}

	private void OnQuestTrackUpdate(BtType contextType, long? _)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if (((int)contextType == 1 || (int)contextType == 5) && !IsInTrackRange)
		{
			PlayTrackStartSequence();
		}
	}

	private void OnOnLogicTreeNodeStatusChange(GeneralContext context, NodeStatus oldStatus, NodeStatus newStatus, ENodeStatusUpdateReason reason)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (context is GeneralLogicTreeContext generalLogicTreeContext && ((int)generalLogicTreeContext.BtType == 1 || (int)generalLogicTreeContext.BtType == 5))
		{
			PlayTrackStartSequence();
		}
	}

	private void OnPlaySoundTrackEffect(float effectDuration)
	{
		if (TrackType == ETrackType.AudioHint && !(effectDuration <= 0f) && RootItem.IsUIActiveSelf())
		{
			StopWaveNiagara();
			NiagaraDuration = effectDuration / 1000f;
			CurNiagaraShowTime = 0f;
			NiagaraNeedActivateNextTick = true;
		}
	}

	private void PlayTrackStartSequence(float _ = 0f)
	{
		if (IconTextureLevelSequencePlayer == null)
		{
			return;
		}
		string text = (IsWeakTrackExpress ? "TrackB" : "TrackA");
		if (!IsNewTrackExpress)
		{
			text = "TrackC";
		}
		string currentSequence = IconTextureLevelSequencePlayer.GetCurrentSequence();
		if (IsForceNotPlayStartSeq)
		{
			if (currentSequence == text)
			{
				IconTextureLevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
				return;
			}
			IconTextureLevelSequencePlayer.PlayLevelSequenceByName(text);
			IconTextureLevelSequencePlayer.StopCurrentSequence(needEvent: true, toLastFrame: true);
		}
		else if (!(currentSequence == text) && IconComp.bIsUIActive)
		{
			CurShowTime = 0f;
			IconTextureLevelSequencePlayer.PlayLevelSequenceByName(text);
		}
	}

	private void OnTaskRangeTrackStateChange(ETrackSource trackSource, long treeIncId, int behaviorId, int markId, bool rangeImageActive)
	{
		if (trackSource == TrackSource && markId == MarkId)
		{
			IsInTrackRange = rangeImageActive;
			UUIItem? iconComp = IconComp;
			if (iconComp != null)
			{
				iconComp.SetUIActive(!rangeImageActive);
			}
		}
	}

	private void UpdateAudioHintDisplay(float delta)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (TrackType != ETrackType.AudioHint || (!((UUIItem)WaveNiagara).IsUIActiveSelf() && !NiagaraNeedActivateNextTick))
		{
			return;
		}
		if (NiagaraNeedActivateNextTick)
		{
			NiagaraNeedActivateNextTick = false;
			WaveNiagara.SetNiagaraVarFloat("LifeTime", NiagaraDuration);
			if (TrackDistance <= AudioNearRadius)
			{
				WaveNiagara.SetNiagaraVarFloat("Scale", 1f);
				UUINiagara? waveNiagara = WaveNiagara;
				FColor val = FColor.FromHex("86FF83");
				waveNiagara.SetNiagaraVarLinearColor("Color", new FLinearColor(ref val));
			}
			else if (TrackDistance > AudioNearRadius && TrackDistance <= AudioMiddleRadius)
			{
				WaveNiagara.SetNiagaraVarFloat("Scale", 2f / 3f);
				UUINiagara? waveNiagara2 = WaveNiagara;
				FColor val = FColor.FromHex("FFE683");
				waveNiagara2.SetNiagaraVarLinearColor("Color", new FLinearColor(ref val));
			}
			else if (TrackDistance > AudioMiddleRadius && TrackDistance <= AudioFarRadius)
			{
				WaveNiagara.SetNiagaraVarFloat("Scale", 1f / 3f);
				UUINiagara? waveNiagara3 = WaveNiagara;
				FColor val = FColor.FromHex("FFFFFF");
				waveNiagara3.SetNiagaraVarLinearColor("Color", new FLinearColor(ref val));
			}
			((UUIItem)WaveNiagara).SetUIActive(true);
		}
		if (CurNiagaraShowTime >= NiagaraDuration)
		{
			StopWaveNiagara();
		}
		else
		{
			CurNiagaraShowTime += delta / 1000f;
		}
	}

	private void StopWaveNiagara()
	{
		((UUIItem)WaveNiagara).SetUIActive(false);
		NiagaraDuration = 0f;
		CurNiagaraShowTime = 0f;
		NiagaraNeedActivateNextTick = false;
	}

	private void SetRootItemState(bool bActive)
	{
		if (RootItem != null && RootItem.IsUIActiveSelf() != bActive)
		{
			if (bActive)
			{
				RootItem.SetUIActive(true);
				PlayTrackStartSequence();
			}
			else if (TrackDistanceDisplay < 0)
			{
				RootItem.SetUIActive(false);
			}
			else
			{
				IconTextureLevelSequencePlayer?.PlayLevelSequenceByName("Close");
			}
		}
	}
}
