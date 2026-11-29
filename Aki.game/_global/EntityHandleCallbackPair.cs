using System;
using System.Collections.Generic;

public class EntityHandleCallbackPair
{
	private readonly List<Action<ELoadResultType>> Callbacks = new List<Action<ELoadResultType>>();

	public EntityHandle? Handle { get; set; }

	public long CreatureDataId { get; set; }

	public int PbDataId { get; set; }

	public float AngleRatio { get; set; }

	public float Priority { get; set; }

	public int Order { get; set; }

	public int Version { get; set; }

	public void AddCallback(Action<ELoadResultType>? callback)
	{
		if (callback != null)
		{
			Callbacks.Add(callback);
		}
	}

	public void ClearCallbacks()
	{
		Callbacks.Clear();
	}

	public void InvokeCallbacks(ELoadResultType result)
	{
		foreach (Action<ELoadResultType> callback in Callbacks)
		{
			try
			{
				callback(result);
			}
			catch (Exception ex)
			{
				Log.Instance.ErrorWithStack((ELogModule)25, (ELogAuthor)61, "预加载实体:加载回调异常", ex, new ReadOnlySpan<(string, object)>(("result", (object)result)));
			}
		}
	}
}
