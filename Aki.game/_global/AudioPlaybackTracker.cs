using System;
using System.Collections.Generic;
using UnrealEngine;

internal sealed class AudioPlaybackTracker
{
	private enum ERequestPhase
	{
		Pending,
		Playing,
		Finished,
		Cancelled
	}

	private sealed class AudioPlaybackRequest(AActor targetActor, EAudioPlaybackLifetime lifetime)
	{
		public readonly AActor TargetActor = targetActor;

		public readonly EAudioPlaybackLifetime Lifetime = lifetime;

		public int? CoreHandle;

		public ERequestPhase Phase;
	}

	private CharacterAudioComponent? Owner;

	private readonly HashSet<AudioPlaybackRequest> ActiveRequests = new HashSet<AudioPlaybackRequest>();

	private bool IsClosed;

	public AudioPlaybackTracker(CharacterAudioComponent owner)
	{
		Owner = owner;
	}

	public void Post(string eventName, EAudioPlaybackLifetime lifetime)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		CharacterAudioComponent owner = Owner;
		if (!IsClosed && owner != null)
		{
			AudioPlaybackRequest request = new AudioPlaybackRequest(owner.GetAudioOwner(), lifetime);
			ActiveRequests.Add(request);
			int handle = AudioSystem.Instance.PostEvent(eventName, request.TargetActor, (Nullable)new PostEventArgs
			{
				StopWhenOwnerDestroyed = true,
				CanPost = () => CanPost(request),
				OnPostResult = (int coreHandle, EAudioPostResult result) =>
				{
					//IL_000d: Unknown result type (might be due to invalid IL or missing references)
					OnPostResult(request, coreHandle, result);
				},
				CallbackHandler = (EAkCallbackType type, UAkCallbackInfo? _) =>
				{
					//IL_000c: Unknown result type (might be due to invalid IL or missing references)
					OnPlaybackCallback(request, type);
				}
			});
			AttachCoreHandle(request, handle);
		}
	}

	private bool CanPost(AudioPlaybackRequest request)
	{
		string rejectReason;
		if (!IsClosed && request.Phase == ERequestPhase.Pending && ((UnrealObject)request.TargetActor).IsValid())
		{
			return Owner?.CanPostOwnedVoice(request.Lifetime, out rejectReason) ?? false;
		}
		return false;
	}

	private void AttachCoreHandle(AudioPlaybackRequest request, int handle)
	{
		if (handle == 0)
		{
			Finish(request, ERequestPhase.Finished);
		}
		else if (request.CoreHandle != handle)
		{
			request.CoreHandle = handle;
			if (request.Phase == ERequestPhase.Cancelled)
			{
				StopHandle(handle);
			}
		}
	}

	private void OnPostResult(AudioPlaybackRequest request, int handle, EAudioPostResult result)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		AttachCoreHandle(request, handle);
		if (ActiveRequests.Contains(request))
		{
			if ((int)result == 0)
			{
				request.Phase = ERequestPhase.Playing;
			}
			else
			{
				Finish(request, ((int)result == 2) ? ERequestPhase.Cancelled : ERequestPhase.Finished);
			}
		}
	}

	private void OnPlaybackCallback(AudioPlaybackRequest request, EAkCallbackType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)type == 0)
		{
			Finish(request, ERequestPhase.Finished);
		}
	}

	private void Finish(AudioPlaybackRequest request, ERequestPhase phase)
	{
		if (ActiveRequests.Remove(request))
		{
			request.Phase = phase;
		}
	}

	private void Cancel(AudioPlaybackRequest request)
	{
		Finish(request, ERequestPhase.Cancelled);
		int? coreHandle = request.CoreHandle;
		if (coreHandle.HasValue)
		{
			int valueOrDefault = coreHandle.GetValueOrDefault();
			StopHandle(valueOrDefault);
		}
	}

	private static void StopHandle(int handle)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		AudioSystem.Instance.ExecuteAction(handle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
		{
			TransitionDuration = 0
		});
	}

	public void OnControlLost()
	{
		foreach (AudioPlaybackRequest item in new List<AudioPlaybackRequest>(ActiveRequests))
		{
			if (item.Lifetime == EAudioPlaybackLifetime.WhileLocallyControlled)
			{
				Cancel(item);
			}
		}
	}

	public void StopAll()
	{
		foreach (AudioPlaybackRequest item in new List<AudioPlaybackRequest>(ActiveRequests))
		{
			Cancel(item);
		}
	}

	public void Close()
	{
		if (!IsClosed)
		{
			IsClosed = true;
			StopAll();
			Owner = null;
		}
	}
}
