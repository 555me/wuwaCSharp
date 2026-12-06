using System.Collections.Concurrent;

namespace System.Threading;

internal sealed class ThreadPoolTypedWorkItemQueue<T, TCallback> : IThreadPoolWorkItem where T : struct where TCallback : struct, IThreadPoolTypedWorkItemQueueCallback<T>
{
	private enum QueueProcessingStage
	{
		NotScheduled,
		Determining,
		Scheduled
	}

	private QueueProcessingStage _queueProcessingStage;

	private readonly ConcurrentQueue<T> _workItems = new ConcurrentQueue<T>();

	public void BatchEnqueue(T workItem)
	{
		_workItems.Enqueue(workItem);
	}

	public void CompleteBatchEnqueue()
	{
		if (Interlocked.Exchange(ref _queueProcessingStage, QueueProcessingStage.Scheduled) == QueueProcessingStage.NotScheduled)
		{
			ThreadPool.UnsafeQueueHighPriorityWorkItemInternal(this);
		}
	}

	private void UpdateQueueProcessingStage(bool isQueueEmpty)
	{
		if (!isQueueEmpty)
		{
			_queueProcessingStage = QueueProcessingStage.Scheduled;
		}
		else if (Interlocked.CompareExchange(ref _queueProcessingStage, QueueProcessingStage.NotScheduled, QueueProcessingStage.Determining) == QueueProcessingStage.Determining)
		{
			return;
		}
		ThreadPool.UnsafeQueueHighPriorityWorkItemInternal(this);
	}

	void IThreadPoolWorkItem.Execute()
	{
		T result;
		while (true)
		{
			_queueProcessingStage = QueueProcessingStage.Determining;
			Interlocked.MemoryBarrier();
			if (_workItems.TryDequeue(out result))
			{
				break;
			}
			if (Interlocked.CompareExchange(ref _queueProcessingStage, QueueProcessingStage.NotScheduled, QueueProcessingStage.Determining) == QueueProcessingStage.Determining)
			{
				ThreadInt64PersistentCounter.Decrement(ThreadPoolWorkQueueThreadLocals.threadLocals.threadLocalCompletionCountObject);
				return;
			}
		}
		UpdateQueueProcessingStage(_workItems.IsEmpty);
		ThreadPoolWorkQueueThreadLocals threadLocals = ThreadPoolWorkQueueThreadLocals.threadLocals;
		Thread currentThread = threadLocals.currentThread;
		uint num = 0u;
		int tickCount = Environment.TickCount;
		while (true)
		{
			TCallback.Invoke(result);
			if (++num == uint.MaxValue || threadLocals.workStealingQueue.CanSteal || (uint)(Environment.TickCount - tickCount) >= 15u || !_workItems.TryDequeue(out result))
			{
				break;
			}
			ExecutionContext.ResetThreadPoolThread(currentThread);
			currentThread.ResetThreadPoolThread();
		}
		if (num > 1)
		{
			ThreadInt64PersistentCounter.Add(threadLocals.threadLocalCompletionCountObject, num - 1);
		}
	}
}
