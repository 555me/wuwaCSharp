using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class ElementalFieldTagReaction : IElementalFieldReaction
{
	private readonly Dictionary<int, int> TargetToTagMap = new Dictionary<int, int>();

	public void ExecuteEnter(EntityHandle detector, EntityHandle target)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int id = target.Id;
		if (TargetToTagMap.ContainsKey(id))
		{
			return;
		}
		BaseTagComponent component = ((Entity)target.Entity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			return;
		}
		Nullable elementalType = GetElementalType(detector);
		if (elementalType.HasValue)
		{
			int? elementalTag = ElementalCasketHelper.GetElementalTag(elementalType.Value);
			if (elementalTag.HasValue)
			{
				component.AddTag(elementalTag);
				TargetToTagMap[id] = elementalTag.Value;
			}
		}
	}

	public void ExecuteLeave(EntityHandle detector, EntityHandle target)
	{
		int id = target.Id;
		if (TargetToTagMap.TryGetValue(id, out var value))
		{
			BaseTagComponent component = ((Entity)target.Entity).GetComponent<BaseTagComponent>();
			if (component != null)
			{
				component.RemoveTag(value);
				TargetToTagMap.Remove(id);
			}
		}
	}

	private Nullable GetElementalType(EntityHandle detector)
	{
		PlayerElementalCasketComponent component = ((Entity)detector.Entity).GetComponent<PlayerElementalCasketComponent>();
		if (component != null)
		{
			return component.FieldElementType;
		}
		return ((Entity)detector.Entity).GetComponent<SceneItemElementalFieldComponent>()?.GetElementalType();
	}
}
