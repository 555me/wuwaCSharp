using System.Collections.Generic;

namespace CSharpScript.Game.Module.ActivityAction;

internal class ParallelAction : ActivityActionBase
{
	private readonly List<ActivityActionBase> Children = new List<ActivityActionBase>();

	public ParallelAction(params ActivityActionBase[] children)
	{
		if (children != null)
		{
			Children.AddRange(children);
		}
	}

	public ParallelAction(List<ActivityActionBase> children)
	{
		if (children != null)
		{
			Children.AddRange(children);
		}
	}

	public ParallelAction Add(ActivityActionBase child)
	{
		Children.Add(child);
		return this;
	}

	protected override void OnStart()
	{
		if (Children.Count == 0)
		{
			MarkDone();
			return;
		}
		foreach (ActivityActionBase child in Children)
		{
			child.Start();
		}
	}

	protected override void OnTick(float delta)
	{
		bool flag = true;
		bool flag2 = false;
		foreach (ActivityActionBase child in Children)
		{
			if (!child.IsDone())
			{
				child.Tick(delta);
				if (child.IsDone())
				{
					child.Finish();
				}
				else
				{
					flag = false;
				}
			}
			if (child.IsFailed())
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			foreach (ActivityActionBase child2 in Children)
			{
				if (!child2.IsDone())
				{
					child2.Delete();
				}
			}
			MarkFailed();
		}
		else if (flag)
		{
			MarkDone();
		}
	}

	protected override void OnPause()
	{
		foreach (ActivityActionBase child in Children)
		{
			child.Pause();
		}
	}

	protected override void OnResume()
	{
		foreach (ActivityActionBase child in Children)
		{
			child.Resume();
		}
	}

	protected override void OnDelete()
	{
		foreach (ActivityActionBase child in Children)
		{
			if (!child.IsDone())
			{
				child.Delete();
			}
		}
	}
}
