using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem;

public class TCardComponentsRegisterInfoByResourceId
{
	public ECardItemComponent ComponentType { get; set; }

	public string ResourceId { get; set; }

	public UUIItem ParentItem { get; set; }

	public TCardComponentsRegisterInfoByResourceId(ECardItemComponent componentType, string resourceId, UUIItem parentItem)
	{
		ComponentType = componentType;
		ResourceId = resourceId;
		ParentItem = parentItem;
	}

	public void Deconstruct(out ECardItemComponent componentType, out string resourceId, out UUIItem parentItem)
	{
		componentType = ComponentType;
		resourceId = ResourceId;
		parentItem = ParentItem;
	}
}
