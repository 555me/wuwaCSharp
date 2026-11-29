using System.Collections.Generic;

public class GuessJokerGroupAction : GuessJokerActionBase
{
	private readonly List<GuessJokerActionBase> Actions = new List<GuessJokerActionBase>();

	public GuessJokerGroupAction(GuessJokerActionBase[] actions)
	{
		Actions.AddRange(actions);
	}

	protected override void OnStart()
	{
		if (Actions.Count == 0)
		{
			Done = true;
			return;
		}
		for (int i = 0; i < Actions.Count; i++)
		{
			Actions[i].Start();
		}
	}

	protected override void OnTick(float delta)
	{
		for (int i = 0; i < Actions.Count; i++)
		{
			Actions[i].Tick(delta);
		}
		bool flag = true;
		for (int j = 0; j < Actions.Count; j++)
		{
			if (!Actions[j].IsDone())
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			Done = true;
		}
	}

	protected override void OnFinish()
	{
		for (int i = 0; i < Actions.Count; i++)
		{
			Actions[i].Finish();
		}
	}
}
