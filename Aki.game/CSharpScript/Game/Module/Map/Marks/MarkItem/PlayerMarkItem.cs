using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;
using CSharpScript.Game.Module.WorldMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItem;

public class PlayerMarkItem : MarkItem
{
	public int PlayerId;

	public int PlayerIndex;

	public Vector? PlayerStartPosition;

	public bool IsHide = true;

	private readonly PlayerMarkCreateInfo? PlayerInfo;

	private EMapGravityDirection _gravityInner;

	public override int MarkId
	{
		get
		{
			return PlayerId;
		}
		set
		{
			PlayerId = value;
		}
	}

	public override EMarkType MarkType => EMarkType.OtherPlayers;

	public override int MapId => PlayerInfo.MapId;

	public override EMapGravityDirection Gravity => _gravityInner;

	public override int? TrackAreaId => MapModel.Instance.GetPlayerMarkAreaId(PlayerId);

	public PlayerMarkItem(UUIItem parent, PlayerMarkCreateInfo playerInfo, EMapType mapType, float markScale, ETrackSource trackSource = ETrackSource.MapMark)
		: base(parent, mapType, markScale, trackSource)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		PlayerId = playerInfo.PlayerId;
		PlayerIndex = playerInfo.PlayerIndex;
		PlayerStartPosition = Vector.Create((IVector)(object)playerInfo.Position);
		PlayerInfo = playerInfo;
	}

	protected override void OnInitialize()
	{
		if (MapType == EMapType.MiniMap)
		{
			float configScale = 0.8f;
			SetConfigScale(configScale);
		}
		string resourceId = WorldMapDefine.OnlinePlayerIconPathList[PlayerIndex - 1];
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		IconPath = resourcePath;
		BindEvent();
		SetTrackData(PlayerStartPosition);
		UpdatePlayerGravity();
		UpdateVisibleRelativeState();
		IsHide = false;
	}

	public override void Destroy(bool recycleToPoolImmediately = true)
	{
		UnBindEvent();
		base.Destroy(recycleToPoolImmediately);
	}

	protected override EMarkItemViewType GetMarkItemViewType()
	{
		return EMarkItemViewType.PlayerMarkItemView;
	}

	protected override PlayerMarkItemView CreateView()
	{
		return new PlayerMarkItemView(this);
	}

	protected override void UpdateVisibleRelativeState()
	{
		bool flag = !IsInConsistentDistrict();
		bool flag2 = CheckCanShowInGravityLayer(IsTracking());
		flag &= flag2;
		IsCanShowView = flag && CheckCanShowView() && CheckCanShowInBoxArea() && !IsHide;
		SetShowMarkView(IsCanShowView);
	}

	private void BindEvent()
	{
		EventSystem.Instance.Add<int, Vector>(EEventName.ScenePlayerLocationChanged, OnPositionChanged);
		EventSystem.Instance.Add<int, bool>(EEventName.ScenePlayerMarkItemStateChange, OnMarkItemStateChange);
	}

	private void UnBindEvent()
	{
		if (EventSystem.Instance.Has<int, Vector>(EEventName.ScenePlayerLocationChanged, OnPositionChanged))
		{
			EventSystem.Instance.Remove<int, Vector>(EEventName.ScenePlayerLocationChanged, OnPositionChanged);
		}
		if (EventSystem.Instance.Has<int, bool>(EEventName.ScenePlayerMarkItemStateChange, OnMarkItemStateChange))
		{
			EventSystem.Instance.Remove<int, bool>(EEventName.ScenePlayerMarkItemStateChange, OnMarkItemStateChange);
		}
	}

	private void OnMarkItemStateChange(int playerId, bool isShow)
	{
		if (PlayerId == playerId)
		{
			IsHide = true;
		}
	}

	private void OnPositionChanged(int playerId, Vector location)
	{
		if (PlayerId == playerId)
		{
			SetTrackData(location);
			UpdatePlayerGravity();
			if (IsHide)
			{
				IsHide = false;
			}
		}
	}

	private void UpdatePlayerGravity()
	{
		long? num = SceneTeamModel.Instance.GetTeamPlayerData(PlayerId)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId;
		if (!num.HasValue)
		{
			bool flag = WorldMapModel.Instance.IsGravityMap(MapId);
			_gravityInner = (flag ? EMapGravityDirection.Down : EMapGravityDirection.All);
			return;
		}
		EntityHandle? entity = CreatureModel.Instance.GetEntity(num.Value);
		bool? flag2;
		if (entity == null)
		{
			flag2 = null;
		}
		else
		{
			WorldEntity? entity2 = entity.Entity;
			flag2 = ((entity2 == null) ? ((bool?)null) : ((Entity)entity2).GetComponent<BaseMoveComponent>()?.IsStandardGravity);
		}
		bool? flag3 = flag2;
		_gravityInner = ((flag3 == true) ? EMapGravityDirection.Down : EMapGravityDirection.Up);
	}

	public override bool CheckCanShowView()
	{
		return true;
	}

	public override bool GetInteractiveFlag()
	{
		return false;
	}

	public override void SetTitleText(UUIText uiText)
	{
		string text = OnlineModel.Instance.GetWorldTeamPlayerFightInfo(PlayerId)?.Name ?? PlayerId.ToString();
		uiText.SetText(text, true);
	}

	public override bool IsMultiMap()
	{
		return GetMultiMapId() != 0;
	}

	public override int GetMultiMapId()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		ScenePlayerData scenePlayerData = CreatureModel.Instance.GetScenePlayerData(PlayerId);
		MultiMap valueOrDefault;
		if (scenePlayerData != null)
		{
			Nullable subMapConfigByAreaId = MapConfig.Instance.GetSubMapConfigByAreaId(scenePlayerData.GetAreaId());
			if (!subMapConfigByAreaId.HasValue)
			{
				return 0;
			}
			valueOrDefault = subMapConfigByAreaId.GetValueOrDefault();
			return valueOrDefault.Id;
		}
		OtherScenePlayerData otherScenePlayerDataByPlayerId = OnlineModel.Instance.GetOtherScenePlayerDataByPlayerId(PlayerId);
		if (otherScenePlayerDataByPlayerId != null)
		{
			Nullable subMapConfigByAreaId2 = MapConfig.Instance.GetSubMapConfigByAreaId(otherScenePlayerDataByPlayerId.Area);
			if (!subMapConfigByAreaId2.HasValue)
			{
				return 0;
			}
			valueOrDefault = subMapConfigByAreaId2.GetValueOrDefault();
			return valueOrDefault.Id;
		}
		return 0;
	}

	public override bool LocateInGround()
	{
		return GetMultiMapId() == 0;
	}
}
