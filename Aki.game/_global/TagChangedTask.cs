public class TagChangedTask : ITagTask
{
	private int TagId;

	private BaseTagComponent.TTagChangedCallback? Callback;

	private BaseTagComponent? TagComponent;

	public void StartTask(int tagId, BaseTagComponent.TTagChangedCallback callback, BaseTagComponent tagComponent, Stat? callbackStat = null)
	{
		TagId = tagId;
		Callback = callback;
		TagComponent = tagComponent;
		TagComponent?.AddTagChangedListener(TagId, Callback, callbackStat);
	}

	public void EndTask()
	{
		TagComponent?.RemoveTagChangedListener(TagId, Callback);
	}
}
