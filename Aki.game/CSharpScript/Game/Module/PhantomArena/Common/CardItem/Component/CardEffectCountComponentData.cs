namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public class CardEffectCountComponentData : ICardEffectCountComponentData
{
	public int EffectCount { get; set; }

	public int EffectCountMax { get; set; }

	public bool InFight { get; set; }
}
