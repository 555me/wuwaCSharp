using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.UiCameraAnimation.Struct;
using CSharpScript.Game.Module.UiCamera;
using UnrealEngine;

public sealed class Formation3DNearMipPreload
{
	private readonly Func<int, TargetMipRequest?> CreateRequest;

	private readonly Dictionary<int, TargetMipRequest> ResidentRequests = new Dictionary<int, TargetMipRequest>();

	private readonly HashSet<int> AttemptedPositions = new HashSet<int>();

	private TargetMipRequest? ActiveRequest;

	private int ActivePosition;

	private int PriorityPosition;

	private float IdleMs;

	public bool IsLoading => ActiveRequest != null;

	internal static bool IsTargetCameraVerified(UiCameraHandleData data)
	{
		SUiCameraAnimationSettings uiCameraAnimationConfig = data.GetUiCameraAnimationConfig();
		UiCameraNormalMode uiCameraNormalMode = UiCameraModel.Instance.UiCamera?.GetMode<UiCameraNormalMode>();
		if ((UnrealScriptStructProxy)(object)uiCameraAnimationConfig != (UnrealScriptStructProxy)null && !data.ShouldSkipApply() && !data.GetTargetArmCollisionTest() && uiCameraNormalMode != null && !uiCameraNormalMode.IsPlayingSequence && !uiCameraNormalMode.IsPlayingBlendInSequence && !uiCameraNormalMode.IsCameraOutputTakenOverBySequence())
		{
			TSoftObjectPtr<UObject> val = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)uiCameraAnimationConfig.BlendInCameraSequence);
			if (!UKismetSystemLibrary.IsValidSoftObjectReference(ref val))
			{
				TSoftObjectPtr<UObject> val2 = new TSoftObjectPtr<UObject>((FSoftObjectPtr)(object)uiCameraAnimationConfig.BlendInSequence);
				return !UKismetSystemLibrary.IsValidSoftObjectReference(ref val2);
			}
		}
		return false;
	}

	public Formation3DNearMipPreload(Func<int, TargetMipRequest?> createRequest)
	{
		CreateRequest = createRequest;
	}

	public void Request(int position)
	{
		if (position >= 1 && position <= 3 && (ActiveRequest == null || ActivePosition != position))
		{
			Reset(position);
			PriorityPosition = position;
		}
	}

	public void Tick(float deltaMs, bool foregroundBusy, bool allowBackground, int selectedPosition)
	{
		if (foregroundBusy)
		{
			int priorityPosition = ((PriorityPosition > 0) ? PriorityPosition : selectedPosition);
			Clear();
			PriorityPosition = priorityPosition;
			return;
		}
		IdleMs += Math.Max(0f, deltaMs);
		if (PriorityPosition > 0 && ActivePosition != PriorityPosition)
		{
			AttemptedPositions.Remove(ActivePosition);
			ReleaseActive();
		}
		if (ActiveRequest == null && PriorityPosition > 0)
		{
			int priorityPosition2 = PriorityPosition;
			PriorityPosition = 0;
			Start(priorityPosition2);
		}
		if (((ActiveRequest == null) & allowBackground) && selectedPosition == -1 && IdleMs >= 300f)
		{
			for (int i = 1; i <= 3; i++)
			{
				if (!AttemptedPositions.Contains(i))
				{
					Start(i);
					if (ActiveRequest != null)
					{
						break;
					}
				}
			}
		}
		if (ActiveRequest != null)
		{
			int num = ActiveRequest.Poll();
			if (num < 0)
			{
				ReleaseActive();
			}
			else if (num > 0)
			{
				ResidentRequests.Add(ActivePosition, ActiveRequest);
				ActiveRequest = null;
				ActivePosition = 0;
			}
		}
	}

	private void Start(int position)
	{
		ActiveRequest = CreateRequest(position);
		ActivePosition = ((ActiveRequest != null) ? position : 0);
		if (ActiveRequest != null)
		{
			AttemptedPositions.Add(position);
		}
	}

	public void Reset(int position)
	{
		if (ActivePosition == position)
		{
			ReleaseActive();
		}
		if (ResidentRequests.Remove(position, out TargetMipRequest value))
		{
			value.Release();
		}
		AttemptedPositions.Remove(position);
	}

	private void ReleaseActive()
	{
		TargetMipRequest? activeRequest = ActiveRequest;
		ActiveRequest = null;
		ActivePosition = 0;
		activeRequest?.Release();
	}

	public void Clear()
	{
		ReleaseActive();
		foreach (TargetMipRequest value in ResidentRequests.Values)
		{
			value.Release();
		}
		ResidentRequests.Clear();
		AttemptedPositions.Clear();
		PriorityPosition = 0;
		IdleMs = 0f;
	}
}
