public class TagSwitchedTask : ITagTask
{
	private int TagId;

	private BaseTagComponent.TTagSwitchedCallback? Callback;

	private BaseTagComponent? TagComponent;

	public void StartTask(int tagId, BaseTagComponent.TTagSwitchedCallback callback, BaseTagComponent tagComponent, Stat? callbackStat = null)
	{
		TagId = tagId;
		Callback = callback;
		TagComponent = tagComponent;
		TagComponent?.AddTagAddOrRemoveListener(TagId, callback, callbackStat);
	}

	public void EndTask()
	{
		TagComponent?.RemoveTagAddOrRemoveListener(TagId, Callback);
	}
}
