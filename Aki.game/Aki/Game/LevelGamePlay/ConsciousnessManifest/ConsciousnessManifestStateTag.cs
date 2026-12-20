namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessManifestStateTag
{
	private BaseTagComponent? Component;

	private int TagId;

	private int Revision;

	public void Set(Entity owner, int tagId)
	{
		BaseTagComponent component = owner.GetComponent<BaseTagComponent>();
		if (Component != component || TagId != tagId)
		{
			int num = Revision + 1;
			Clear();
			if (Revision == num && component != null && ((EntityComponent)component).Valid && tagId != 0)
			{
				Component = component;
				TagId = tagId;
				component.AddTag(tagId);
			}
		}
	}

	public void Clear()
	{
		Revision++;
		BaseTagComponent component = Component;
		int tagId = TagId;
		Component = null;
		TagId = 0;
		if (component != null && ((EntityComponent)component).Valid && tagId != 0)
		{
			component.RemoveTag(tagId);
		}
	}
}
