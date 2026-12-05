using System.Runtime.CompilerServices;

namespace System.Threading;

internal struct ThreadBlockingInfo
{
	public ref struct Scope
	{
		private object _object;

		private ThreadBlockingInfo _blockingInfo;

		public Scope(Lock lockObj, int timeoutMs)
			: this(lockObj, ObjectKind.Lock, timeoutMs)
		{
		}

		private unsafe Scope(object obj, ObjectKind objectKind, int timeoutMs)
		{
			_blockingInfo = default;
			_object = obj;
			_blockingInfo.Push(Unsafe.AsPointer(ref _object), objectKind, timeoutMs);
		}

		public void Dispose()
		{
			if (_object != null)
			{
				_blockingInfo.Pop();
				_object = null;
			}
		}
	}

	public enum ObjectKind
	{
		MonitorLock,
		MonitorWait,
		Lock,
		Condition
	}

	[ThreadStatic]
	private unsafe static ThreadBlockingInfo* t_first;

	private unsafe void* _objectPtr;

	private ObjectKind _objectKind;

	private int _timeoutMs;

	private unsafe ThreadBlockingInfo* _next;

	private unsafe void Push(void* objectPtr, ObjectKind objectKind, int timeoutMs)
	{
		_objectPtr = objectPtr;
		_objectKind = objectKind;
		_timeoutMs = timeoutMs;
		_next = t_first;
		t_first = (ThreadBlockingInfo*)Unsafe.AsPointer(ref this);
	}

	private unsafe void Pop()
	{
		t_first = _next;
		_objectPtr = null;
	}
}
