using UnrealEngine;

public class SwitchRef : IClear
{
	private AActor? Actor;

	private readonly string Group;

	private string StateInternal;

	public string State
	{
		get
		{
			return StateInternal;
		}
		set
		{
			AActor? actor = Actor;
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)57, "[Core.SwitchRef] 绑定对象无效", ("Group", (object)Group));
			}
			else if (StateInternal != value)
			{
				StateInternal = value;
				AudioSystem.Instance.SetSwitch(Group, State, Actor);
			}
		}
	}

	public SwitchRef(string group, string stateInternal)
	{
		Group = group;
		StateInternal = stateInternal;
	}

	public void Bind(AActor actor)
	{
		Actor = actor;
		AudioSystem.Instance.SetSwitch(Group, State, Actor);
	}

	public bool ClearObject()
	{
		Actor = null;
		return true;
	}
}
