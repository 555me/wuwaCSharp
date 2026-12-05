using System;
using System.Collections.Generic;

public class PerformGroup : IStaticVariableResetter
{
	private static int IdGenerator;

	public int Id = ++IdGenerator;

	public Entity? Entity;

	public string SwitchKey = "None";

	public List<PerformAction> ActionList = new List<PerformAction>();

	static PerformGroup()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void Register(Entity entity)
	{
		Entity = entity;
		foreach (PerformAction action in ActionList)
		{
			action.Register(entity);
		}
	}

	public void UnRegister()
	{
		foreach (PerformAction action in ActionList)
		{
			action.UnRegister();
		}
		Entity = null;
	}

	public void AddAction(PerformAction action)
	{
		ActionList.Add(action);
		if (Entity != null)
		{
			action.Register(Entity);
		}
	}

	public void Start()
	{
		foreach (PerformAction action in ActionList)
		{
			action.Begin();
		}
	}

	public void Tick(double delta)
	{
		foreach (PerformAction action in ActionList)
		{
			action.Tick(delta);
		}
	}

	public void Stop()
	{
		foreach (PerformAction action in ActionList)
		{
			action.End();
		}
	}

	public static void CreateStaticDefaultValue()
	{
		IdGenerator = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		IdGenerator = 0;
	}
}
