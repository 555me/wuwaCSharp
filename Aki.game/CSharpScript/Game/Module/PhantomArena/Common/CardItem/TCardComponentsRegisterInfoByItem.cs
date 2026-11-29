using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public class TCardComponentsRegisterInfoByItem
{
	public ECardItemComponent ComponentType { get; set; }

	public UUIItem Item { get; set; }

	public TCardComponentsRegisterInfoByItem(ECardItemComponent componentType, UUIItem item)
	{
		ComponentType = componentType;
		Item = item;
	}

	public void Deconstruct(out ECardItemComponent componentType, out UUIItem item)
	{
		componentType = ComponentType;
		item = Item;
	}
}
