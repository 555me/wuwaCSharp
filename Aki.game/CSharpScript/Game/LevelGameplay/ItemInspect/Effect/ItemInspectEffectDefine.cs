using System;

namespace CSharpScript.Game.LevelGamePlay.ItemInspect.Effect;

public class ItemInspectEffectDefine
{
	private Func<ItemInspectEffectBase>? EffectClass;

	private bool Repeatable;

	public void Init(Func<ItemInspectEffectBase> effectClass, bool repeatable)
	{
		EffectClass = effectClass;
		Repeatable = repeatable;
	}

	public ItemInspectEffectBase GetEffect()
	{
		return EffectClass();
	}

	public bool IsRepeatable()
	{
		return Repeatable;
	}
}
