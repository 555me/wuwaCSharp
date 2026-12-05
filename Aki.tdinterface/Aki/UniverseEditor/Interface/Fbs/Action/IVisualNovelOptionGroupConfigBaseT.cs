namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelOptionGroupConfigBaseT
{
	public EVisualNovelOptionGroupType Type { get; set; }

	public IVisualNovelOptionGroupConfigBaseT()
	{
		Type = EVisualNovelOptionGroupType.Normal;
	}
}
