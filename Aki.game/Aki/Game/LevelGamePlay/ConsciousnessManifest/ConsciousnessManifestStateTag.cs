namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public sealed class ConsciousnessManifestStateTag
{
	private BaseTagComponent? _component;

	private int _tagId;

	private int _revision;

	public void Set(Entity owner, int tagId)
	{
		BaseTagComponent component = owner.GetComponent<BaseTagComponent>();
		if (_component != component || _tagId != tagId)
		{
			int num = _revision + 1;
			Clear();
			if (_revision == num && component != null && ((EntityComponent)component).Valid && tagId != 0)
			{
				_component = component;
				_tagId = tagId;
				component.AddTag(tagId);
			}
		}
	}

	public void Clear()
	{
		_revision++;
		BaseTagComponent component = _component;
		int tagId = _tagId;
		_component = null;
		_tagId = 0;
		if (component != null && ((EntityComponent)component).Valid && tagId != 0)
		{
			component.RemoveTag(tagId);
		}
	}
}
