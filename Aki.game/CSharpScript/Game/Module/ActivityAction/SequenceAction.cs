using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityAction;

internal class SequenceAction : ActivityActionBase
{
	private readonly List<ActivityActionBase> Children = new List<ActivityActionBase>();

	private int Index = -1;

	public SequenceAction(params ActivityActionBase[] children)
	{
		if (children != null)
		{
			Children.AddRange(children);
		}
	}

	public SequenceAction(List<ActivityActionBase> children)
	{
		if (children != null)
		{
			Children.AddRange(children);
		}
	}

	public SequenceAction Add(ActivityActionBase child)
	{
		Children.Add(child);
		return this;
	}

	protected override void OnStart()
	{
		StartNext();
	}

	protected override void OnTick(float delta)
	{
		if (Index < 0 || Index >= Children.Count)
		{
			MarkDone();
			return;
		}
		ActivityActionBase activityActionBase = Children[Index];
		activityActionBase.Tick(delta);
		if (activityActionBase.IsFailed())
		{
			activityActionBase.Finish();
			MarkFailed();
		}
		else if (activityActionBase.IsDone())
		{
			activityActionBase.Finish();
			StartNext();
		}
	}

	private void StartNext()
	{
		Index++;
		if (Index >= Children.Count)
		{
			MarkDone();
		}
		else
		{
			Children[Index].Start();
		}
	}

	protected override void OnPause()
	{
		if (Index >= 0 && Index < Children.Count)
		{
			Children[Index].Pause();
		}
	}

	protected override void OnResume()
	{
		if (Index >= 0 && Index < Children.Count)
		{
			Children[Index].Resume();
		}
	}

	protected override void OnDelete()
	{
		if (Index >= 0 && Index < Children.Count)
		{
			ActivityActionBase activityActionBase = Children[Index];
			if (!activityActionBase.IsDone())
			{
				activityActionBase.Delete();
			}
		}
	}
}
