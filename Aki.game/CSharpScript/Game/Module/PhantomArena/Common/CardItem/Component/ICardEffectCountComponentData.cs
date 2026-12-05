namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;

public interface ICardEffectCountComponentData
{
	int EffectCount { get; set; }

	int EffectCountMax { get; set; }

	bool InFight { get; set; }
}
