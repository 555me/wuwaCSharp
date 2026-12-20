using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.RoleUi;

internal sealed class RoleViewMipPreload
{
	private readonly Func<string, TargetMipRequest?> CreateRequest;

	private readonly Dictionary<string, TargetMipRequest> ResidentRequests = new Dictionary<string, TargetMipRequest>();

	private readonly HashSet<string> AttemptedTabs = new HashSet<string>();

	private TargetMipRequest? ActiveRequest;

	private string? ActiveTab;

	private string? PriorityTab;

	private float IdleMs;

	public RoleViewMipPreload(Func<string, TargetMipRequest?> createRequest)
	{
		CreateRequest = createRequest;
	}

	public void Request(string tabName)
	{
		if (ActiveTab == tabName)
		{
			PriorityTab = null;
			return;
		}
		if (ResidentRequests.Remove(tabName, out TargetMipRequest value))
		{
			value.Release();
		}
		AttemptedTabs.Remove(tabName);
		PriorityTab = tabName;
	}

	public void Tick(float deltaMs, IReadOnlyList<string> tabs)
	{
		IdleMs += Math.Max(0f, deltaMs);
		if (PriorityTab != null && ActiveTab != PriorityTab)
		{
			if (ActiveTab != null)
			{
				AttemptedTabs.Remove(ActiveTab);
			}
			ReleaseActive();
		}
		if (ActiveRequest == null && PriorityTab != null)
		{
			string priorityTab = PriorityTab;
			PriorityTab = null;
			Start(priorityTab);
		}
		if (ActiveRequest == null && IdleMs >= 300f)
		{
			foreach (string tab in tabs)
			{
				if (!AttemptedTabs.Contains(tab))
				{
					Start(tab);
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
				ResidentRequests.Add(ActiveTab, ActiveRequest);
				ActiveRequest = null;
				ActiveTab = null;
			}
		}
	}

	private void Start(string tab)
	{
		AttemptedTabs.Add(tab);
		ActiveRequest = CreateRequest(tab);
		ActiveTab = ((ActiveRequest != null) ? tab : null);
	}

	private void ReleaseActive()
	{
		TargetMipRequest? activeRequest = ActiveRequest;
		ActiveRequest = null;
		ActiveTab = null;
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
		AttemptedTabs.Clear();
		PriorityTab = null;
		IdleMs = 0f;
	}
}
