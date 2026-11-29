using System;
using System.Collections.Generic;

namespace Aki.Game.NewWorld.MechaScore;

internal sealed class MultiplierBinder(MechaScoreMultiplierTracker tracker)
{
	private readonly List<ITagTask> TagTasks = new List<ITagTask>();

	private readonly MechaScoreMultiplierTracker Tracker = tracker;

	private Func<bool>? IsRunning;

	public void Bind(MechaScoreContext ctx)
	{
		IsRunning = ctx.IsRunning;
		WorldEntity worldEntity = ctx.OwnerEntityHandle?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			return;
		}
		BaseTagComponent component = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		foreach (int registeredTagId in Tracker.RegisteredTagIds)
		{
			ITagTask tagTask = component.ListenForTagAddOrRemove(registeredTagId, OnMultiplierTagSwitched);
			if (tagTask != null)
			{
				TagTasks.Add(tagTask);
			}
		}
		Log.Instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率Tag已创建监听", new ReadOnlySpan<(string, object)>(("倍率监听条数", (object)TagTasks.Count)));
		Tracker.InitFromSnapshot(component.HasTag);
	}

	public void Unbind()
	{
		int count = TagTasks.Count;
		foreach (ITagTask tagTask in TagTasks)
		{
			tagTask.EndTask();
		}
		if (count > 0)
		{
			Log.Instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:倍率Tag已移除监听", new ReadOnlySpan<(string, object)>(("倍率监听条数", (object)count)));
		}
		TagTasks.Clear();
	}

	private void OnMultiplierTagSwitched(int tagId, bool tagExist)
	{
		Func<bool>? isRunning = IsRunning;
		if (isRunning != null && isRunning())
		{
			Tracker.OnTagSwitched(tagId, tagExist);
		}
	}
}
