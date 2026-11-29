using System.Collections.Generic;
using CSharpScript.Game.Module.Map.Marks.MarkItemView;

public abstract class MarkItemViewPoolBase
{
	protected readonly List<IMarkPoolHandle> Handles = new List<IMarkPoolHandle>();

	public T? Get<T>() where T : MarkPanelBase
	{
		if (Handles.Count > 0)
		{
			IMarkPoolHandle markPoolHandle = Handles[0];
			Handles.RemoveAt(0);
			return markPoolHandle.Obj as T;
		}
		return null;
	}

	public void Recycle(MarkPanelBase poolObj)
	{
		MarkPoolHandle item = new MarkPoolHandle
		{
			RecycleTimeStamp = Time.Instance.ServerTimeStamp,
			Obj = poolObj
		};
		Handles.Add(item);
	}

	public void Tick()
	{
		OnTick();
	}

	protected virtual void OnTick()
	{
	}

	public void Dispose()
	{
		OnDispose();
	}

	public void CollectViews(List<MarkPanelBase> result)
	{
		foreach (IMarkPoolHandle handle in Handles)
		{
			result.Add(handle.Obj);
		}
	}

	protected virtual void OnDispose()
	{
	}
}
