using System.Collections.Generic;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SneakAlertMarkPresentation : IAlertMarkPresentation
{
	private readonly Dictionary<int, AlterMark> DirectionMarks = new Dictionary<int, AlterMark>();

	private readonly Dictionary<int, StalkAlertMark> AlertValueMarks = new Dictionary<int, StalkAlertMark>();

	private readonly IAlertMarkPresentationContext Context;

	public EAlertnessType AlertnessType => EAlertnessType.Sneak;

	public bool IsScreenSpace => true;

	public SneakAlertMarkPresentation(IAlertMarkPresentationContext context)
	{
		Context = context;
	}

	public EAlertMarkApplyResult Apply(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		BaseActorComponent baseActorComponent = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
		CharacterAiComponent characterAiComponent = ((val != null) ? val.GetComponent<CharacterAiComponent>() : null);
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid || characterAiComponent == null || !((EntityComponent)characterAiComponent).Valid)
		{
			return EAlertMarkApplyResult.Retry;
		}
		if (!DirectionMarks.ContainsKey(entityId))
		{
			DirectionMarks[entityId] = new AlterMark(Context.ParentItem, entityId);
		}
		if (!AlertValueMarks.ContainsKey(entityId))
		{
			AlertValueMarks[entityId] = new StalkAlertMark(Context.ParentItem, entityId);
		}
		return EAlertMarkApplyResult.Applied;
	}

	public void Remove(int entityId)
	{
		DirectionMarks.GetValueOrDefault(entityId)?.Destroy();
		DirectionMarks.Remove(entityId);
		AlertValueMarks.GetValueOrDefault(entityId)?.Destroy();
		AlertValueMarks.Remove(entityId);
	}

	public void Tick()
	{
		foreach (AlterMark value in DirectionMarks.Values)
		{
			value.Update();
		}
		foreach (StalkAlertMark value2 in AlertValueMarks.Values)
		{
			if (value2.CheckShowUiCondition())
			{
				value2.Update();
			}
		}
	}

	public bool HasMarks()
	{
		if (DirectionMarks.Count <= 0)
		{
			return AlertValueMarks.Count > 0;
		}
		return true;
	}

	public void Reset()
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int key in DirectionMarks.Keys)
		{
			hashSet.Add(key);
		}
		foreach (int key2 in AlertValueMarks.Keys)
		{
			hashSet.Add(key2);
		}
		foreach (int item in hashSet)
		{
			Remove(item);
		}
	}
}
