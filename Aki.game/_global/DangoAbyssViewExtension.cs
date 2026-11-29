using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class DangoAbyssViewExtension : IViewExtension
{
	private bool Active;

	private readonly Action RefreshEnter;

	public DangoAbyssViewExtension(Action refreshEnter)
	{
		RefreshEnter = refreshEnter;
	}

	public bool ShouldActivate()
	{
		return DangoAbyssModel.Instance.CheckInAbyssEditFormationState();
	}

	public void OnViewStart()
	{
		Active = true;
		EventSystem.Instance.Add<IReadOnlyDictionary<int, int[]>>(EEventName.OnAbyssDangoSelect, OnAbyssDangoSelect);
	}

	public void OnViewRefresh()
	{
	}

	public void OnDetach()
	{
		if (Active)
		{
			EventSystem.Instance.Remove(EEventName.OnAbyssDangoSelect, (Delegate)new Action<IReadOnlyDictionary<int, int[]>>(OnAbyssDangoSelect));
			Active = false;
		}
	}

	public IEnterGateResult ContributeEnterGate()
	{
		if (DangoAbyssModel.Instance.CheckInAbyssEditFormationState() && !DangoAbyssModel.Instance.CheckAllDangoReady())
		{
			return new IEnterGateResult
			{
				Ok = false
			};
		}
		return new IEnterGateResult
		{
			Ok = true
		};
	}

	private void OnAbyssDangoSelect(IReadOnlyDictionary<int, int[]> dataMap)
	{
		RefreshEnter();
	}
}
