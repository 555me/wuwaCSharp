using System;
using System.Buffers;
using System.IO;
using System.IO.Strategies;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks.Sources;

namespace Microsoft.Win32.SafeHandles;

public sealed class SafeFileHandle : SafeHandleZeroOrMinusOneIsInvalid
{
	internal sealed class OverlappedValueTaskSource : IValueTaskSource<int>, IValueTaskSource
	{
		internal unsafe static readonly IOCompletionCallback s_ioCallback = IOCallback;

		internal readonly PreAllocatedOverlapped _preallocatedOverlapped;

		internal readonly SafeFileHandle _fileHandle;

		private OSFileStreamStrategy _strategy;

		internal MemoryHandle _memoryHandle;

		private int _bufferSize;

		internal ManualResetValueTaskSourceCore<int> _source;

		private unsafe NativeOverlapped* _overlapped;

		private CancellationTokenRegistration _cancellationRegistration;

		internal ulong _result;

		internal short Version => _source.Version;

		internal OverlappedValueTaskSource(SafeFileHandle fileHandle)
		{
			_fileHandle = fileHandle;
			_source.RunContinuationsAsynchronously = true;
			_preallocatedOverlapped = PreAllocatedOverlapped.UnsafeCreate(s_ioCallback, this, null);
		}

		internal void Dispose()
		{
			ReleaseResources();
			_preallocatedOverlapped.Dispose();
		}

		internal static Exception GetIOError(int errorCode, string path)
		{
			if (errorCode != 38)
			{
				return Win32Marshal.GetExceptionForWin32Error(errorCode, path);
			}
			return ThrowHelper.CreateEndOfFileException();
		}

		internal unsafe NativeOverlapped* PrepareForOperation(ReadOnlyMemory<byte> memory, long fileOffset, OSFileStreamStrategy strategy = null)
		{
			_result = 0uL;
			_strategy = strategy;
			_bufferSize = memory.Length;
			_memoryHandle = memory.Pin();
			_overlapped = _fileHandle.ThreadPoolBinding.AllocateNativeOverlapped(_preallocatedOverlapped);
			if (_fileHandle.CanSeek)
			{
				_overlapped->OffsetLow = (int)fileOffset;
				_overlapped->OffsetHigh = (int)(fileOffset >> 32);
			}
			return _overlapped;
		}

		public ValueTaskSourceStatus GetStatus(short token)
		{
			return _source.GetStatus(token);
		}

		public void OnCompleted(Action<object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags)
		{
			_source.OnCompleted(continuation, state, token, flags);
		}

		void IValueTaskSource.GetResult(short token)
		{
			GetResult(token);
		}

		public int GetResult(short token)
		{
			try
			{
				return _source.GetResult(token);
			}
			finally
			{
				_fileHandle.TryToReuse(this);
			}
		}

		internal unsafe void RegisterForCancellation(CancellationToken cancellationToken)
		{
			if (!cancellationToken.CanBeCanceled)
			{
				return;
			}
			try
			{
				_cancellationRegistration = cancellationToken.UnsafeRegister((object s, CancellationToken token) =>
				{
					OverlappedValueTaskSource overlappedValueTaskSource = (OverlappedValueTaskSource)s;
					if (!overlappedValueTaskSource._fileHandle.IsInvalid)
					{
						try
						{
							Interop.Kernel32.CancelIoEx(overlappedValueTaskSource._fileHandle, overlappedValueTaskSource._overlapped);
						}
						catch (ObjectDisposedException)
						{
						}
					}
				}, this);
			}
			catch (OutOfMemoryException)
			{
			}
		}

		private unsafe void ReleaseResources()
		{
			_strategy = null;
			_cancellationRegistration.Dispose();
			_memoryHandle.Dispose();
			if (_overlapped != null)
			{
				_fileHandle.ThreadPoolBinding.FreeNativeOverlapped(_overlapped);
				_overlapped = null;
			}
		}

		internal void FinishedScheduling()
		{
			ulong num = Interlocked.Exchange(ref _result, 1uL);
			if (num != 0L)
			{
				Complete((uint)num, (uint)((int)(num >> 32) & 0x7FFFFFFF));
			}
		}

		private unsafe static void IOCallback(uint errorCode, uint numBytes, NativeOverlapped* pOverlapped)
		{
			OverlappedValueTaskSource overlappedValueTaskSource = (OverlappedValueTaskSource)ThreadPoolBoundHandle.GetNativeOverlappedState(pOverlapped);
			if (Interlocked.Exchange(ref overlappedValueTaskSource._result, 0x8000000000000000uL | ((ulong)numBytes << 32) | errorCode) != 0L)
			{
				overlappedValueTaskSource.Complete(errorCode, numBytes);
			}
		}

		internal void Complete(uint errorCode, uint numBytes)
		{
			OSFileStreamStrategy strategy = _strategy;
			ReleaseResources();
			switch (errorCode)
			{
			case 0u:
			case 38u:
			case 109u:
			case 232u:
				if (_bufferSize != numBytes)
				{
					strategy?.OnIncompleteOperation(_bufferSize, (int)numBytes);
				}
				_source.SetResult((int)numBytes);
				break;
			case 995u:
			{
				strategy?.OnIncompleteOperation(_bufferSize, 0);
				CancellationToken token = _cancellationRegistration.Token;
				_source.SetException(token.IsCancellationRequested ? new OperationCanceledException(token) : new OperationCanceledException());
				break;
			}
			default:
				strategy?.OnIncompleteOperation(_bufferSize, 0);
				_source.SetException(Win32Marshal.GetExceptionForWin32Error((int)errorCode));
				break;
			}
		}
	}

	private string _path;

	private long _length = -1L;

	private bool _lengthCanBeCached;

	private volatile FileOptions _fileOptions = (FileOptions)(-1);

	private volatile int _fileType = -1;

	private OverlappedValueTaskSource _reusableOverlappedValueTaskSource;

	internal string? Path => _path;

	public bool IsAsync => (GetFileOptions() & FileOptions.Asynchronous) != 0;

	internal bool IsNoBuffering => (GetFileOptions() & (FileOptions)0x20000000) != 0;

	internal bool CanSeek
	{
		get
		{
			if (!IsClosed)
			{
				return GetFileType() == 1;
			}
			return false;
		}
	}

	internal ThreadPoolBoundHandle? ThreadPoolBinding { get; set; }

	public SafeFileHandle(nint preexistingHandle, bool ownsHandle)
		: base(ownsHandle)
	{
		SetHandle(preexistingHandle);
	}

	public SafeFileHandle()
		: base(ownsHandle: true)
	{
	}

	internal bool TryGetCachedLength(out long cachedLength)
	{
		cachedLength = _length;
		if (_lengthCanBeCached)
		{
			return cachedLength >= 0;
		}
		return false;
	}

	internal static SafeFileHandle Open(string fullPath, FileMode mode, FileAccess access, FileShare share, FileOptions options, long preallocationSize, UnixFileMode? unixCreateMode = null)
	{
		using (DisableMediaInsertionPrompt.Create())
		{
			SafeFileHandle safeFileHandle = CreateFile(fullPath, mode, access, share, options);
			if (preallocationSize > 0)
			{
				Preallocate(fullPath, preallocationSize, safeFileHandle);
			}
			if ((options & FileOptions.Asynchronous) != 0)
			{
				safeFileHandle.InitThreadPoolBinding();
			}
			return safeFileHandle;
		}
	}

	private unsafe static SafeFileHandle CreateFile(string fullPath, FileMode mode, FileAccess access, FileShare share, FileOptions options)
	{
		Interop.Kernel32.SECURITY_ATTRIBUTES sECURITY_ATTRIBUTES = default;
		if ((share & FileShare.Inheritable) != 0)
		{
			sECURITY_ATTRIBUTES = new Interop.Kernel32.SECURITY_ATTRIBUTES
			{
				nLength = (uint)sizeof(Interop.Kernel32.SECURITY_ATTRIBUTES),
				bInheritHandle = Interop.BOOL.TRUE
			};
		}
		int dwDesiredAccess = (((access & FileAccess.Read) == FileAccess.Read) ? int.MinValue : 0) | (((access & FileAccess.Write) == FileAccess.Write) ? 1073741824 : 0);
		share &= ~FileShare.Inheritable;
		if (mode == FileMode.Append)
		{
			mode = FileMode.OpenOrCreate;
		}
		int num = (int)options;
		num |= 0x100000;
		SafeFileHandle safeFileHandle = Interop.Kernel32.CreateFile(fullPath, dwDesiredAccess, share, &sECURITY_ATTRIBUTES, mode, num, IntPtr.Zero);
		if (safeFileHandle.IsInvalid)
		{
			int num2 = Marshal.GetLastPInvokeError();
			if (num2 == 3 && fullPath.Length == PathInternal.GetRootLength(fullPath))
			{
				num2 = 5;
			}
			safeFileHandle.Dispose();
			throw Win32Marshal.GetExceptionForWin32Error(num2, fullPath);
		}
		safeFileHandle._path = fullPath;
		safeFileHandle._fileOptions = options;
		safeFileHandle._lengthCanBeCached = (share & FileShare.Write) == 0 && (access & FileAccess.Write) == 0;
		return safeFileHandle;
	}

	private unsafe static void Preallocate(string fullPath, long preallocationSize, SafeFileHandle fileHandle)
	{
		Interop.Kernel32.FILE_ALLOCATION_INFO fILE_ALLOCATION_INFO = new Interop.Kernel32.FILE_ALLOCATION_INFO
		{
			AllocationSize = preallocationSize
		};
		if (!Interop.Kernel32.SetFileInformationByHandle(fileHandle, 5, &fILE_ALLOCATION_INFO, (uint)sizeof(Interop.Kernel32.FILE_ALLOCATION_INFO)))
		{
			int lastPInvokeError = Marshal.GetLastPInvokeError();
			if (lastPInvokeError == 112 || lastPInvokeError == 223)
			{
				fileHandle.Dispose();
				Interop.Kernel32.DeleteFile(fullPath);
				throw new IOException(SR.Format((lastPInvokeError == 112) ? SR.IO_DiskFull_Path_AllocationSize : SR.IO_FileTooLarge_Path_AllocationSize, fullPath, preallocationSize));
			}
		}
	}

	internal void EnsureThreadPoolBindingInitialized()
	{
		if (IsAsync && ThreadPoolBinding == null)
		{
			Init();
		}
		void Init()
		{
			lock (this)
			{
				if (ThreadPoolBinding == null)
				{
					InitThreadPoolBinding();
				}
			}
		}
	}

	private void InitThreadPoolBinding()
	{
		try
		{
			ThreadPoolBinding = ThreadPoolBoundHandle.BindHandle(this);
		}
		catch (ArgumentException innerException)
		{
			if (OwnsHandle)
			{
				Dispose();
			}
			throw new IOException(SR.IO_BindHandleFailed, innerException);
		}
	}

	internal unsafe FileOptions GetFileOptions()
	{
		FileOptions fileOptions = _fileOptions;
		if (fileOptions != (FileOptions)(-1))
		{
			return fileOptions;
		}
		Unsafe.SkipInit(out Interop.NtDll.CreateOptions createOptions);
		int num = Interop.NtDll.NtQueryInformationFile(this, out var _, &createOptions, 4u, 16u);
		if (num != 0L)
		{
			throw Win32Marshal.GetExceptionForWin32Error((int)Interop.NtDll.RtlNtStatusToDosError(num));
		}
		FileOptions fileOptions2 = FileOptions.None;
		if ((createOptions & (Interop.NtDll.CreateOptions)0x30u) == 0)
		{
			fileOptions2 |= FileOptions.Asynchronous;
		}
		if ((createOptions & Interop.NtDll.CreateOptions.FILE_WRITE_THROUGH) != 0)
		{
			fileOptions2 |= FileOptions.WriteThrough;
		}
		if ((createOptions & Interop.NtDll.CreateOptions.FILE_RANDOM_ACCESS) != 0)
		{
			fileOptions2 |= FileOptions.RandomAccess;
		}
		if ((createOptions & Interop.NtDll.CreateOptions.FILE_SEQUENTIAL_ONLY) != 0)
		{
			fileOptions2 |= FileOptions.SequentialScan;
		}
		if ((createOptions & Interop.NtDll.CreateOptions.FILE_DELETE_ON_CLOSE) != 0)
		{
			fileOptions2 |= FileOptions.DeleteOnClose;
		}
		if ((createOptions & Interop.NtDll.CreateOptions.FILE_NO_INTERMEDIATE_BUFFERING) != 0)
		{
			fileOptions2 |= (FileOptions)0x20000000;
		}
		return _fileOptions = fileOptions2;
	}

	internal int GetFileType()
	{
		int num = _fileType;
		if (num == -1)
		{
			num = (_fileType = Interop.Kernel32.GetFileType(this));
		}
		return num;
	}

	internal long GetFileLength()
	{
		if (!_lengthCanBeCached)
		{
			return GetFileLengthCore();
		}
		if (_length < 0)
		{
			_length = GetFileLengthCore();
		}
		return _length;
		unsafe long GetFileLengthCore()
		{
			Unsafe.SkipInit(out Interop.Kernel32.FILE_STANDARD_INFO fILE_STANDARD_INFO);
			if (Interop.Kernel32.GetFileInformationByHandleEx(this, 1, &fILE_STANDARD_INFO, (uint)sizeof(Interop.Kernel32.FILE_STANDARD_INFO)))
			{
				return fILE_STANDARD_INFO.EndOfFile;
			}
			int lastPInvokeError = Marshal.GetLastPInvokeError();
			if (Path == null || !PathInternal.IsDevice(Path))
			{
				throw Win32Marshal.GetExceptionForWin32Error(lastPInvokeError, Path);
			}
			Unsafe.SkipInit(out Interop.Kernel32.STORAGE_READ_CAPACITY sTORAGE_READ_CAPACITY);
			if (!Interop.Kernel32.DeviceIoControl(this, 2969920u, null, 0u, &sTORAGE_READ_CAPACITY, (uint)sizeof(Interop.Kernel32.STORAGE_READ_CAPACITY), out var lpBytesReturned, IntPtr.Zero))
			{
				throw Win32Marshal.GetExceptionForLastWin32Error(Path);
			}
			if (lpBytesReturned != sizeof(Interop.Kernel32.STORAGE_READ_CAPACITY))
			{
				throw Win32Marshal.GetExceptionForWin32Error(lastPInvokeError, Path);
			}
			return sTORAGE_READ_CAPACITY.DiskLength;
		}
	}

	internal OverlappedValueTaskSource GetOverlappedValueTaskSource()
	{
		return Interlocked.Exchange(ref _reusableOverlappedValueTaskSource, null) ?? new OverlappedValueTaskSource(this);
	}

	protected override bool ReleaseHandle()
	{
		bool result = Interop.Kernel32.CloseHandle(handle);
		OverlappedValueTaskSource overlappedValueTaskSource = Interlocked.Exchange(ref _reusableOverlappedValueTaskSource, null);
		if (overlappedValueTaskSource != null)
		{
			overlappedValueTaskSource.Dispose();
			return result;
		}
		return result;
	}

	private void TryToReuse(OverlappedValueTaskSource source)
	{
		source._source.Reset();
		if (Interlocked.CompareExchange(ref _reusableOverlappedValueTaskSource, source, null) != null)
		{
			source._preallocatedOverlapped.Dispose();
		}
	}
}
