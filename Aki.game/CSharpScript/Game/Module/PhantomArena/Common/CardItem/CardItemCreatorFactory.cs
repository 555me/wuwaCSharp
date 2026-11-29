using System;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Component.Bvb;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public class CardItemCreatorFactory : IStaticVariableResetter
{
	private static CommonCreatorFactory<ICardComponentBase> FactoryMap;

	static CardItemCreatorFactory()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FactoryMap = new CommonCreatorFactory<ICardComponentBase>();
		FactoryMap.RegisterWithKey<CommonBaseCardComponent>(ECardItemComponent.CommonBaseCardComponent);
		FactoryMap.RegisterWithKey<NewCommonBaseCardComponent>(ECardItemComponent.NewCommonBaseCardComponent);
		FactoryMap.RegisterWithKey<CardLockComponent>(ECardItemComponent.CardLockComponent);
		FactoryMap.RegisterWithKey<BattleCardComponent>(ECardItemComponent.BattleCardComponent);
		FactoryMap.RegisterWithKey<NewBattleCardComponent>(ECardItemComponent.NewBattleCardComponent);
		FactoryMap.RegisterWithKey<CardReplaceComponent>(ECardItemComponent.CardReplaceComponent);
		FactoryMap.RegisterWithKey<CardCommonComponent>(ECardItemComponent.CardChooseComponent);
		FactoryMap.RegisterWithKey<CardCheckComponent>(ECardItemComponent.CardCheckComponent);
		FactoryMap.RegisterWithKey<CardCommonComponent>(ECardItemComponent.CardSelectedComponent);
		FactoryMap.RegisterWithKey<CardSpineComponent>(ECardItemComponent.CardSpineComponent);
		FactoryMap.RegisterWithKey<CardAllInDeckComponent>(ECardItemComponent.CardAllInDeckComponent);
		FactoryMap.RegisterWithKey<CardDisabledComponent>(ECardItemComponent.CardDisabledComponent);
		FactoryMap.RegisterWithKey<CardSkillComponent>(ECardItemComponent.CardSkillComponent);
		FactoryMap.RegisterWithKey<CardEffectCountComponent>(ECardItemComponent.CardEffectCountComponent);
	}

	public static void ResetStaticDefaultValue()
	{
		FactoryMap = null;
	}

	public static T GetComponent<T>(ECardItemComponent name) where T : ICardComponentBase, new()
	{
		return FactoryMap.GetComponentWithKey<T>(name);
	}
}
