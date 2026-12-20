using System;
using System.Collections.Generic;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace Aki.Game.LevelGamePlay.SceneInteractHook;

public sealed class HookInteractionRuntimeState(GrapplingHookPointComponent backend)
{
	private readonly Dictionary<object, EHookPointState> VisualStateRequests = new Dictionary<object, EHookPointState>();

	private long HookProtocolLeaseToken;

	public GrapplingHookPointComponent Backend { get; } = backend;

	public void InitializeVisualState()
	{
		if (((EntityComponent)Backend).Valid)
		{
			Backend.ChangeHookPointState(EHookPointState.Normal);
		}
	}

	public bool TryAcquireProtocolLease(long token)
	{
		if (HookProtocolLeaseToken != 0L && HookProtocolLeaseToken != token)
		{
			return false;
		}
		HookProtocolLeaseToken = token;
		return true;
	}

	public bool TryTransferProtocolLease(long fromToken, long toToken)
	{
		if (HookProtocolLeaseToken != fromToken)
		{
			return false;
		}
		HookProtocolLeaseToken = toToken;
		return true;
	}

	public void ReleaseProtocolLease(long token)
	{
		if (HookProtocolLeaseToken == token)
		{
			HookProtocolLeaseToken = 0L;
		}
	}

	public void ApplyVisualState(object owner, EHookPointState state)
	{
		if (((EntityComponent)Backend).Valid)
		{
			VisualStateRequests[owner] = state;
			RefreshVisualState();
		}
	}

	public void ClearVisualState(object owner)
	{
		if (VisualStateRequests.Remove(owner))
		{
			RefreshVisualState();
		}
	}

	private void RefreshVisualState()
	{
		if (!((EntityComponent)Backend).Valid)
		{
			return;
		}
		EHookPointState state = EHookPointState.Normal;
		foreach (EHookPointState item in NoLinq.Where<EHookPointState>((IEnumerable<EHookPointState>)VisualStateRequests.Values, (Func<EHookPointState, bool>)((EHookPointState requestedState) => GetVisualStatePriority(requestedState) > GetVisualStatePriority(state))))
		{
			state = item;
		}
		Backend.ChangeHookPointState(state);
	}

	private static int GetVisualStatePriority(EHookPointState state)
	{
		return state switch
		{
			EHookPointState.Interacting => 3, 
			EHookPointState.Interactive => 2, 
			EHookPointState.NonInteractive => 1, 
			_ => 0, 
		};
	}
}
