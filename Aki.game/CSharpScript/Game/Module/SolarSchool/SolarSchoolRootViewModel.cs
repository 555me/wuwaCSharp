using System;
using CSharpScript.Game.Module.ActivityCommonRootView;
using CSharpScript.Game.Module.VisualNovel;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRootViewModel : ICommonRootViewModel
{
	public Action<int, string?>? SetBackgroundByLocation;

	public Action<int>? SetBackgroundById;

	public Action<(string AtlasResourceId, string SkeletonDataResourceId)?>? ApplyBackgroundSpine;

	public Action<SolarSchoolRootUiParams>? ApplyRootUiParams;

	public Action<bool>? ApplyInvitationTag;

	public Action<SolarSchoolFestivalTipsParams?>? ApplyFestivalTips;

	public Action<int>? ApplyFatiguePreview;

	public Action? ApplyClearFatiguePreview;

	public Action<int>? ApplyHoldFatigueUntilSettled;

	public Action? ApplyLocationRole;

	public Action? RefreshDateVisible;

	public Func<VisualNovelDate, Action, bool>? PlayEndingTimeTransition;

	public Action? StopTimeSlotTransition;

	public Action<ESolarSchoolMapTimePhase>? SnapTimeSlotPhase;

	public Action? RefreshDate;

	public Action? SnapTimeDisplay;

	public Func<ESolarSchoolTimeTransition, Action, bool>? PlayDayTransition;

	public Action? StopDayTransition;

	public Action? FocusMapOnHome;

	public Action? PushDateToNextDay;

	public ESolarSchoolMapTimePhase? LastShownMapPhase;

	public bool LocationEnterPending;

	public int LocationRoleSpineId;

	public bool LocationRolePlayVoice;

	public int CurLocationId => SolarSchoolGamePlayModel.Instance.MapData.CurrentLocationId;

	public void RequestRootUi(SolarSchoolRootUiParams uiParams)
	{
		ApplyRootUiParams?.Invoke(uiParams);
	}

	public void RefreshInvitationTag()
	{
		ApplyInvitationTag?.Invoke(SolarSchoolGamePlayModel.Instance.ShouldShowInvitationTag());
	}

	public void RefreshFestivalTips()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		ApplyFestivalTips?.Invoke(instance.IsFestivalInstance ? new SolarSchoolFestivalTipsParams(instance.FestivalName) : null);
	}

	public void SetFatiguePreview(int fatigue)
	{
		ApplyFatiguePreview?.Invoke(fatigue);
	}

	public void ClearFatiguePreview()
	{
		ApplyClearFatiguePreview?.Invoke();
	}

	public void HoldFatigueUntilSettled(int fatigue)
	{
		ApplyHoldFatigueUntilSettled?.Invoke(fatigue);
	}

	public bool ConsumeLocationEnterPending()
	{
		bool locationEnterPending = LocationEnterPending;
		LocationEnterPending = false;
		return locationEnterPending;
	}

	public void RefreshLocationRole()
	{
		ApplyLocationRole?.Invoke();
		LocationRoleSpineId = 0;
		LocationRolePlayVoice = false;
	}

	public void ChangeLocationId(int locationId)
	{
		SolarSchoolGamePlayModel.Instance.MapData.SetCurrentLocation(locationId);
	}

	public void SetBackgroundByLocationId(int locationId, string? switchSequence = null)
	{
		SetBackgroundByLocation?.Invoke(locationId, switchSequence);
	}

	public void SetBackgroundSpine((string AtlasResourceId, string SkeletonDataResourceId)? resourceIds)
	{
		ApplyBackgroundSpine?.Invoke(resourceIds);
	}

	public void SetBackgroundByBackgroundId(int backgroundId)
	{
		SetBackgroundById?.Invoke(backgroundId);
	}
}
