using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Utils;

public class Switcher(bool defaultActive, Action<bool>? cb = null)
{
	private readonly HashSet<object> Handlers = new HashSet<object>();

	public bool Active => Handlers.Count > 0 != defaultActive;

	public void SetActive(object handler, bool active)
	{
		bool active2 = Active;
		if (defaultActive != active)
		{
			Handlers.Add(handler);
		}
		else
		{
			Handlers.Remove(handler);
		}
		if (active2 != Active)
		{
			cb?.Invoke(Active);
		}
	}
}
