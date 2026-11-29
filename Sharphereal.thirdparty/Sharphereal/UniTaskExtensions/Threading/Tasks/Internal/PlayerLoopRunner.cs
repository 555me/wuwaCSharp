using System;
using System.Threading;
using UnrealEngine.Utils;

namespace Sharphereal.UniTaskExtensions.Threading.Tasks.Internal;

internal sealed class PlayerLoopRunner
{
	private const int InitialSize = 16;

	private readonly PlayerLoopTiming timing;

	private readonly Lock runningAndQueueLock = new Lock();

	private readonly Lock arrayLock = new Lock();

	private readonly Action<Exception> unhandledExceptionCallback;

	private int tail;

	private bool running;

	private IPlayerLoopItem[] loopItems = new IPlayerLoopItem[16];

	private MinimumQueue<IPlayerLoopItem> waitQueue = new MinimumQueue<IPlayerLoopItem>(16);

	public PlayerLoopRunner(PlayerLoopTiming timing)
	{
		unhandledExceptionCallback = (Exception ex) =>
		{
			UnrealLogger.Info(ex.ToString());
		};
		this.timing = timing;
	}

	public void AddAction(IPlayerLoopItem item)
	{
		using (runningAndQueueLock.EnterScope())
		{
			if (running)
			{
				waitQueue.Enqueue(item);
				return;
			}
		}
		using (arrayLock.EnterScope())
		{
			if (loopItems.Length == tail)
			{
				Array.Resize(ref loopItems, checked(tail * 2));
			}
			loopItems[tail++] = item;
		}
	}

	public int Clear()
	{
		using (arrayLock.EnterScope())
		{
			int num = 0;
			for (int i = 0; i < loopItems.Length; i++)
			{
				if (loopItems[i] != null)
				{
					num++;
				}
				loopItems[i] = null;
			}
			tail = 0;
			return num;
		}
	}

	public void Run()
	{
		RunCore();
	}

	private void PrePhysics()
	{
		RunCore();
	}

	private void StartPhysics()
	{
		RunCore();
	}

	private void DuringPhysics()
	{
		RunCore();
	}

	private void EndPhysics()
	{
		RunCore();
	}

	private void PostPhysics()
	{
		RunCore();
	}

	private void PostUpdateWork()
	{
		RunCore();
	}

	private void LastDemotable()
	{
		RunCore();
	}

	private void RunCore()
	{
		using (runningAndQueueLock.EnterScope())
		{
			running = true;
		}
		using (arrayLock.EnterScope())
		{
			int num = tail - 1;
			for (int i = 0; i < loopItems.Length; i++)
			{
				IPlayerLoopItem playerLoopItem = loopItems[i];
				if (playerLoopItem != null)
				{
					try
					{
						if (!playerLoopItem.MoveNext())
						{
							loopItems[i] = null;
							goto IL_00ea;
						}
					}
					catch (Exception obj)
					{
						loopItems[i] = null;
						try
						{
							unhandledExceptionCallback(obj);
						}
						catch
						{
						}
						goto IL_00ea;
					}
					continue;
				}
				goto IL_00ea;
				IL_00ea:
				while (i < num)
				{
					IPlayerLoopItem playerLoopItem2 = loopItems[num];
					if (playerLoopItem2 != null)
					{
						try
						{
							if (!playerLoopItem2.MoveNext())
							{
								loopItems[num] = null;
								num--;
								continue;
							}
							loopItems[i] = playerLoopItem2;
							loopItems[num] = null;
							num--;
						}
						catch (Exception obj3)
						{
							loopItems[num] = null;
							num--;
							try
							{
								unhandledExceptionCallback(obj3);
							}
							catch
							{
							}
							continue;
						}
						goto IL_00f7;
					}
					num--;
				}
				tail = i;
				break;
				IL_00f7:;
			}
			using (runningAndQueueLock.EnterScope())
			{
				running = false;
				while (waitQueue.Count != 0)
				{
					if (loopItems.Length == tail)
					{
						Array.Resize(ref loopItems, checked(tail * 2));
					}
					loopItems[tail++] = waitQueue.Dequeue();
				}
			}
		}
	}
}
