public class StateRef : IClear
{
	private string Group;

	private string _State;

	public string State
	{
		get
		{
			return _State;
		}
		set
		{
			if (_State != value)
			{
				_State = value;
				AudioSystem.Instance.SetState(Group, _State);
			}
		}
	}

	public StateRef(string group, string initState)
	{
		Group = group;
		_State = initState;
	}

	public bool ClearObject()
	{
		return true;
	}
}
