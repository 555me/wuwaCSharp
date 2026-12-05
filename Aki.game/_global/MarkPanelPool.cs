public class MarkPanelPool : MarkItemViewPoolBase
{
	public const int MAX_PANEL_HANDLE_CACHE_TIME = 10000;

	protected override void OnTick()
	{
		for (int num = Handles.Count - 1; num >= 0; num--)
		{
			IMarkPoolHandle markPoolHandle = Handles[num];
			if (Time.Instance.ServerTimeStamp - markPoolHandle.RecycleTimeStamp > 10000.0)
			{
				markPoolHandle.Obj?.RecycleToPool();
				Handles.RemoveAt(num);
			}
		}
	}

	protected override void OnDispose()
	{
		foreach (IMarkPoolHandle handle in Handles)
		{
			handle.Obj?.RecycleToPool();
		}
		Handles.Clear();
	}
}
