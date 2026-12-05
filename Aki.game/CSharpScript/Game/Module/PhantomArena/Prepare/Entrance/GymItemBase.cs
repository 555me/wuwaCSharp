using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class GymItemBase : UiPanelBase
{
	public int Level = -1;

	public int ActivityId;

	public Action<int>? CallbackOnClick;

	public Action<int>? CallbackOnHover;

	public Action<int>? CallbackOnFocus;

	public Action<int>? CallbackOnUnHover;

	protected UiSequencePlayer? SequencePlayer;

	protected void OnClickLevel()
	{
		if (Level > 0 && CallbackOnClick != null)
		{
			if (!PhantomArenaModel.Instance.IsGymLock(Level, ActivityId))
			{
				CallbackOnClick(Level);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattleGym_Locked");
			}
		}
	}

	public double GetAnchorOffsetX()
	{
		return RootItem.GetAnchorOffsetX();
	}

	public virtual void Refresh()
	{
	}

	protected void OnFocus()
	{
		if (Level > 0 && CallbackOnFocus != null)
		{
			CallbackOnFocus(Level);
		}
	}

	protected void OnHover()
	{
		if (Level > 0 && CallbackOnHover != null)
		{
			CallbackOnHover(Level);
		}
	}

	protected void OnUnHover()
	{
		if (Level > 0 && CallbackOnUnHover != null)
		{
			CallbackOnUnHover(Level);
		}
	}

	public void PlayUnlock()
	{
		if (Level > 0)
		{
			PhantomArenaModel instance = PhantomArenaModel.Instance;
			if (!instance.IsGymLock(Level, ActivityId) && !instance.IsGymUnlockChecked(Level, ActivityId))
			{
				PhantomArenaModel.Instance.SetGymUnlockChecked(Level, ActivityId);
				Refresh();
				SequencePlayer?.PlaySequence("Unlock");
			}
		}
	}

	protected bool GetRedDotState()
	{
		if (Level <= 0)
		{
			return false;
		}
		return PhantomArenaModel.Instance.GetGymRedDotById(Level, ActivityId);
	}

	public virtual void RefreshRedDot()
	{
	}
}
