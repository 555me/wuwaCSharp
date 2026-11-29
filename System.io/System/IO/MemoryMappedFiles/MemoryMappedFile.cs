using System.Runtime.Versioning;
using Microsoft.Win32.SafeHandles;

namespace System.IO.MemoryMappedFiles;

public class MemoryMappedFile : IDisposable
{
	private readonly SafeMemoryMappedFileHandle _handle;

	private readonly bool _leaveOpen;

	private readonly SafeFileHandle _fileHandle;

	public SafeMemoryMappedFileHandle SafeMemoryMappedFileHandle => _handle;

	private MemoryMappedFile(SafeMemoryMappedFileHandle handle)
	{
		_handle = handle;
		_leaveOpen = true;
	}

	private MemoryMappedFile(SafeMemoryMappedFileHandle handle, SafeFileHandle fileHandle, bool leaveOpen)
	{
		_handle = handle;
		_fileHandle = fileHandle;
		_leaveOpen = leaveOpen;
	}

	[SupportedOSPlatform("windows")]
	public static MemoryMappedFile OpenExisting(string mapName)
	{
		return OpenExisting(mapName, MemoryMappedFileRights.ReadWrite, HandleInheritability.None);
	}

	[SupportedOSPlatform("windows")]
	public static MemoryMappedFile OpenExisting(string mapName, MemoryMappedFileRights desiredAccessRights)
	{
		return OpenExisting(mapName, desiredAccessRights, HandleInheritability.None);
	}

	[SupportedOSPlatform("windows")]
	public static MemoryMappedFile OpenExisting(string mapName, MemoryMappedFileRights desiredAccessRights, HandleInheritability inheritability)
	{
		ArgumentException.ThrowIfNullOrEmpty(mapName, "mapName");
		if (inheritability < HandleInheritability.None || inheritability > HandleInheritability.Inheritable)
		{
			throw new ArgumentOutOfRangeException("inheritability");
		}
		if ((desiredAccessRights & ~(MemoryMappedFileRights.FullControl | MemoryMappedFileRights.AccessSystemSecurity)) != 0)
		{
			throw new ArgumentOutOfRangeException("desiredAccessRights");
		}
		return new MemoryMappedFile(OpenCore(mapName, inheritability, desiredAccessRights, createOrOpen: false));
	}

	public static MemoryMappedFile CreateFromFile(string path)
	{
		return CreateFromFile(path, FileMode.Open, null, 0L, MemoryMappedFileAccess.ReadWrite);
	}

	public static MemoryMappedFile CreateFromFile(string path, FileMode mode)
	{
		return CreateFromFile(path, mode, null, 0L, MemoryMappedFileAccess.ReadWrite);
	}

	public static MemoryMappedFile CreateFromFile(string path, FileMode mode, string? mapName)
	{
		return CreateFromFile(path, mode, mapName, 0L, MemoryMappedFileAccess.ReadWrite);
	}

	public static MemoryMappedFile CreateFromFile(string path, FileMode mode, string? mapName, long capacity)
	{
		return CreateFromFile(path, mode, mapName, capacity, MemoryMappedFileAccess.ReadWrite);
	}

	public static MemoryMappedFile CreateFromFile(string path, FileMode mode, string? mapName, long capacity, MemoryMappedFileAccess access)
	{
		ArgumentNullException.ThrowIfNull(path, "path");
		ValidateCreateFile(mapName, capacity, access);
		bool existed = mode switch
		{
			FileMode.Append => throw new ArgumentException(SR.Argument_NewMMFAppendModeNotAllowed, "mode"), 
			FileMode.Truncate => throw new ArgumentException(SR.Argument_NewMMFTruncateModeNotAllowed, "mode"), 
			FileMode.Open => true, 
			FileMode.CreateNew => false, 
			_ => File.Exists(path), 
		};
		SafeFileHandle safeFileHandle = File.OpenHandle(path, mode, GetFileAccess(access), FileShare.Read, FileOptions.None, 0L);
		long num = 0L;
		if ((uint)(mode - 1) > 1u)
		{
			try
			{
				num = RandomAccess.GetLength(safeFileHandle);
			}
			catch
			{
				safeFileHandle.Dispose();
				throw;
			}
		}
		if (capacity == 0L && num == 0L)
		{
			CleanupFile(safeFileHandle, existed, path);
			throw new ArgumentException(SR.Argument_EmptyFile);
		}
		if (capacity == 0L)
		{
			capacity = num;
		}
		SafeMemoryMappedFileHandle handle;
		try
		{
			handle = CreateCore(safeFileHandle, mapName, HandleInheritability.None, access, MemoryMappedFileOptions.None, capacity, num);
		}
		catch
		{
			CleanupFile(safeFileHandle, existed, path);
			throw;
		}
		return new MemoryMappedFile(handle, safeFileHandle, leaveOpen: false);
	}

	public static MemoryMappedFile CreateFromFile(SafeFileHandle fileHandle, string? mapName, long capacity, MemoryMappedFileAccess access, HandleInheritability inheritability, bool leaveOpen)
	{
		ArgumentNullException.ThrowIfNull(fileHandle, "fileHandle");
		ValidateCreateFile(mapName, capacity, access);
		long length = RandomAccess.GetLength(fileHandle);
		if (capacity == 0L && length == 0L)
		{
			throw new ArgumentException(SR.Argument_EmptyFile);
		}
		if (inheritability < HandleInheritability.None || inheritability > HandleInheritability.Inheritable)
		{
			throw new ArgumentOutOfRangeException("inheritability");
		}
		if (capacity == 0L)
		{
			capacity = length;
		}
		return new MemoryMappedFile(CreateCore(fileHandle, mapName, inheritability, access, MemoryMappedFileOptions.None, capacity, length), fileHandle, leaveOpen);
	}

	public static MemoryMappedFile CreateFromFile(FileStream fileStream, string? mapName, long capacity, MemoryMappedFileAccess access, HandleInheritability inheritability, bool leaveOpen)
	{
		ArgumentNullException.ThrowIfNull(fileStream, "fileStream");
		ValidateCreateFile(mapName, capacity, access);
		long length = fileStream.Length;
		if (capacity == 0L && length == 0L)
		{
			throw new ArgumentException(SR.Argument_EmptyFile);
		}
		if (inheritability < HandleInheritability.None || inheritability > HandleInheritability.Inheritable)
		{
			throw new ArgumentOutOfRangeException("inheritability");
		}
		fileStream.Flush();
		if (capacity == 0L)
		{
			capacity = length;
		}
		SafeFileHandle safeFileHandle = fileStream.SafeFileHandle;
		return new MemoryMappedFile(CreateCore(safeFileHandle, mapName, inheritability, access, MemoryMappedFileOptions.None, capacity, length), safeFileHandle, leaveOpen);
	}

	public static MemoryMappedFile CreateNew(string? mapName, long capacity)
	{
		return CreateNew(mapName, capacity, MemoryMappedFileAccess.ReadWrite, MemoryMappedFileOptions.None, HandleInheritability.None);
	}

	public static MemoryMappedFile CreateNew(string? mapName, long capacity, MemoryMappedFileAccess access)
	{
		return CreateNew(mapName, capacity, access, MemoryMappedFileOptions.None, HandleInheritability.None);
	}

	public static MemoryMappedFile CreateNew(string? mapName, long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options, HandleInheritability inheritability)
	{
		if (mapName != null && mapName.Length == 0)
		{
			throw new ArgumentException(SR.Argument_MapNameEmptyString);
		}
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity, "capacity");
		if (IntPtr.Size == 4 && capacity > uint.MaxValue)
		{
			throw new ArgumentOutOfRangeException("capacity", SR.ArgumentOutOfRange_CapacityLargerThanLogicalAddressSpaceNotAllowed);
		}
		switch (access)
		{
		default:
			throw new ArgumentOutOfRangeException("access");
		case MemoryMappedFileAccess.Write:
			throw new ArgumentException(SR.Argument_NewMMFWriteAccessNotAllowed, "access");
		case MemoryMappedFileAccess.ReadWrite:
		case MemoryMappedFileAccess.Read:
		case MemoryMappedFileAccess.CopyOnWrite:
		case MemoryMappedFileAccess.ReadExecute:
		case MemoryMappedFileAccess.ReadWriteExecute:
			if ((options & ~MemoryMappedFileOptions.DelayAllocatePages) != 0)
			{
				throw new ArgumentOutOfRangeException("options");
			}
			if (inheritability < HandleInheritability.None || inheritability > HandleInheritability.Inheritable)
			{
				throw new ArgumentOutOfRangeException("inheritability");
			}
			return new MemoryMappedFile(CreateCore(null, mapName, inheritability, access, options, capacity, -1L));
		}
	}

	[SupportedOSPlatform("windows")]
	public static MemoryMappedFile CreateOrOpen(string mapName, long capacity)
	{
		return CreateOrOpen(mapName, capacity, MemoryMappedFileAccess.ReadWrite, MemoryMappedFileOptions.None, HandleInheritability.None);
	}

	[SupportedOSPlatform("windows")]
	public static MemoryMappedFile CreateOrOpen(string mapName, long capacity, MemoryMappedFileAccess access)
	{
		return CreateOrOpen(mapName, capacity, access, MemoryMappedFileOptions.None, HandleInheritability.None);
	}

	[SupportedOSPlatform("windows")]
	public static MemoryMappedFile CreateOrOpen(string mapName, long capacity, MemoryMappedFileAccess access, MemoryMappedFileOptions options, HandleInheritability inheritability)
	{
		ArgumentException.ThrowIfNullOrEmpty(mapName, "mapName");
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity, "capacity");
		if (IntPtr.Size == 4 && capacity > uint.MaxValue)
		{
			throw new ArgumentOutOfRangeException("capacity", SR.ArgumentOutOfRange_CapacityLargerThanLogicalAddressSpaceNotAllowed);
		}
		if (access < MemoryMappedFileAccess.ReadWrite || access > MemoryMappedFileAccess.ReadWriteExecute)
		{
			throw new ArgumentOutOfRangeException("access");
		}
		if ((options & ~MemoryMappedFileOptions.DelayAllocatePages) != 0)
		{
			throw new ArgumentOutOfRangeException("options");
		}
		if (inheritability < HandleInheritability.None || inheritability > HandleInheritability.Inheritable)
		{
			throw new ArgumentOutOfRangeException("inheritability");
		}
		SafeMemoryMappedFileHandle handle = ((access != MemoryMappedFileAccess.Write) ? CreateOrOpenCore(mapName, inheritability, access, options, capacity) : OpenCore(mapName, inheritability, access, createOrOpen: true));
		return new MemoryMappedFile(handle);
	}

	public MemoryMappedViewStream CreateViewStream()
	{
		return CreateViewStream(0L, 0L, MemoryMappedFileAccess.ReadWrite);
	}

	public MemoryMappedViewStream CreateViewStream(long offset, long size)
	{
		return CreateViewStream(offset, size, MemoryMappedFileAccess.ReadWrite);
	}

	public MemoryMappedViewStream CreateViewStream(long offset, long size, MemoryMappedFileAccess access)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(offset, "offset");
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size", SR.ArgumentOutOfRange_PositiveOrDefaultSizeRequired);
		}
		if (access < MemoryMappedFileAccess.ReadWrite || access > MemoryMappedFileAccess.ReadWriteExecute)
		{
			throw new ArgumentOutOfRangeException("access");
		}
		if (IntPtr.Size == 4 && size > uint.MaxValue)
		{
			throw new ArgumentOutOfRangeException("size", SR.ArgumentOutOfRange_CapacityLargerThanLogicalAddressSpaceNotAllowed);
		}
		return new MemoryMappedViewStream(MemoryMappedView.CreateView(_handle, access, offset, size));
	}

	public MemoryMappedViewAccessor CreateViewAccessor()
	{
		return CreateViewAccessor(0L, 0L, MemoryMappedFileAccess.ReadWrite);
	}

	public MemoryMappedViewAccessor CreateViewAccessor(long offset, long size)
	{
		return CreateViewAccessor(offset, size, MemoryMappedFileAccess.ReadWrite);
	}

	public MemoryMappedViewAccessor CreateViewAccessor(long offset, long size, MemoryMappedFileAccess access)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(offset, "offset");
		if (size < 0)
		{
			throw new ArgumentOutOfRangeException("size", SR.ArgumentOutOfRange_PositiveOrDefaultSizeRequired);
		}
		if (access < MemoryMappedFileAccess.ReadWrite || access > MemoryMappedFileAccess.ReadWriteExecute)
		{
			throw new ArgumentOutOfRangeException("access");
		}
		if (IntPtr.Size == 4 && size > uint.MaxValue)
		{
			throw new ArgumentOutOfRangeException("size", SR.ArgumentOutOfRange_CapacityLargerThanLogicalAddressSpaceNotAllowed);
		}
		return new MemoryMappedViewAccessor(MemoryMappedView.CreateView(_handle, access, offset, size));
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		try
		{
			if (!_handle.IsClosed)
			{
				_handle.Dispose();
			}
		}
		finally
		{
			if (!_leaveOpen)
			{
				_fileHandle?.Dispose();
			}
		}
	}

	internal static FileAccess GetFileAccess(MemoryMappedFileAccess access)
	{
		switch (access)
		{
		case MemoryMappedFileAccess.Read:
		case MemoryMappedFileAccess.ReadExecute:
			return FileAccess.Read;
		case MemoryMappedFileAccess.ReadWrite:
		case MemoryMappedFileAccess.CopyOnWrite:
		case MemoryMappedFileAccess.ReadWriteExecute:
			return FileAccess.ReadWrite;
		default:
			return FileAccess.Write;
		}
	}

	private static void CleanupFile(SafeFileHandle fileHandle, bool existed, string path)
	{
		fileHandle.Dispose();
		if (!existed)
		{
			File.Delete(path);
		}
	}

	private static void ValidateCreateFile(string mapName, long capacity, MemoryMappedFileAccess access)
	{
		if (mapName != null && mapName.Length == 0)
		{
			throw new ArgumentException(SR.Argument_MapNameEmptyString);
		}
		if (capacity < 0)
		{
			throw new ArgumentOutOfRangeException("capacity", SR.ArgumentOutOfRange_PositiveOrDefaultCapacityRequired);
		}
		switch (access)
		{
		default:
			throw new ArgumentOutOfRangeException("access");
		case MemoryMappedFileAccess.Write:
			throw new ArgumentException(SR.Argument_NewMMFWriteAccessNotAllowed, "access");
		case MemoryMappedFileAccess.ReadWrite:
		case MemoryMappedFileAccess.Read:
		case MemoryMappedFileAccess.CopyOnWrite:
		case MemoryMappedFileAccess.ReadExecute:
		case MemoryMappedFileAccess.ReadWriteExecute:
			break;
		}
	}

	private static void VerifyMemoryMappedFileAccess(MemoryMappedFileAccess access, long capacity, SafeFileHandle fileHandle, long fileSize, out bool isRegularFile)
	{
		isRegularFile = fileHandle != null && (fileSize > 0 || IsRegularFile(fileHandle));
		if (isRegularFile)
		{
			if (access == MemoryMappedFileAccess.Read && capacity > fileSize)
			{
				throw new ArgumentException(SR.Argument_ReadAccessWithLargeCapacity);
			}
			if (fileSize > capacity)
			{
				throw new ArgumentOutOfRangeException("capacity", SR.ArgumentOutOfRange_CapacityGEFileSizeRequired);
			}
			if (access == MemoryMappedFileAccess.Write)
			{
				throw new ArgumentException(SR.Argument_NewMMFWriteAccessNotAllowed, "access");
			}
		}
		static bool IsRegularFile(SafeFileHandle fd)
		{
			Interop.CheckIo(Interop.Sys.FStat(fd, out var output));
			return (output.Mode & 0x8000) != 0;
		}
	}

	private static SafeMemoryMappedFileHandle CreateCore(SafeFileHandle fileHandle, string mapName, HandleInheritability inheritability, MemoryMappedFileAccess access, MemoryMappedFileOptions options, long capacity, long fileSize)
	{
		VerifyMemoryMappedFileAccess(access, capacity, fileHandle, fileSize, out var isRegularFile);
		if (mapName != null)
		{
			throw CreateNamedMapsNotSupportedException();
		}
		bool ownsFileHandle = false;
		if (fileHandle != null)
		{
			if (isRegularFile && fileSize >= 0 && capacity > fileSize)
			{
				try
				{
					Interop.CheckIo(Interop.Sys.FTruncate(fileHandle, capacity));
				}
				catch (ArgumentException ex)
				{
					throw new IOException(ex.Message, ex);
				}
			}
		}
		else
		{
			Interop.Sys.MemoryMappedProtections protections = MemoryMappedView.GetProtections(access, forVerification: false);
			if ((protections & Interop.Sys.MemoryMappedProtections.PROT_WRITE) != 0 && capacity > 0)
			{
				ownsFileHandle = true;
				fileHandle = CreateSharedBackingObject(protections, capacity, inheritability);
			}
		}
		return new SafeMemoryMappedFileHandle(fileHandle, ownsFileHandle, inheritability, access, options, capacity);
	}

	private static SafeMemoryMappedFileHandle CreateOrOpenCore(string mapName, HandleInheritability inheritability, MemoryMappedFileAccess access, MemoryMappedFileOptions options, long capacity)
	{
		return CreateCore(null, mapName, inheritability, access, options, capacity, -1L);
	}

	private static SafeMemoryMappedFileHandle OpenCore(string mapName, HandleInheritability inheritability, MemoryMappedFileAccess access, bool createOrOpen)
	{
		throw CreateNamedMapsNotSupportedException();
	}

	private static SafeMemoryMappedFileHandle OpenCore(string mapName, HandleInheritability inheritability, MemoryMappedFileRights rights, bool createOrOpen)
	{
		throw CreateNamedMapsNotSupportedException();
	}

	private static PlatformNotSupportedException CreateNamedMapsNotSupportedException()
	{
		return new PlatformNotSupportedException(SR.PlatformNotSupported_NamedMaps);
	}

	private static FileAccess TranslateProtectionsToFileAccess(Interop.Sys.MemoryMappedProtections protections)
	{
		if ((protections & (Interop.Sys.MemoryMappedProtections.PROT_READ | Interop.Sys.MemoryMappedProtections.PROT_WRITE)) == 0)
		{
			if ((protections & Interop.Sys.MemoryMappedProtections.PROT_WRITE) == 0)
			{
				return FileAccess.Read;
			}
			return FileAccess.Write;
		}
		return FileAccess.ReadWrite;
	}

	private static SafeFileHandle CreateSharedBackingObject(Interop.Sys.MemoryMappedProtections protections, long capacity, HandleInheritability inheritability)
	{
		return CreateSharedBackingObjectUsingMemory(protections, capacity, inheritability) ?? CreateSharedBackingObjectUsingFile(protections, capacity, inheritability);
	}

	private static SafeFileHandle CreateSharedBackingObjectUsingMemory(Interop.Sys.MemoryMappedProtections protections, long capacity, HandleInheritability inheritability)
	{
		Interop.Sys.OpenFlags openFlags = (((protections & Interop.Sys.MemoryMappedProtections.PROT_WRITE) != 0) ? Interop.Sys.OpenFlags.O_RDWR : Interop.Sys.OpenFlags.O_RDONLY);
		openFlags |= Interop.Sys.OpenFlags.O_CREAT | Interop.Sys.OpenFlags.O_EXCL;
		UnixFileMode unixFileMode = UnixFileMode.None;
		if ((protections & Interop.Sys.MemoryMappedProtections.PROT_READ) != 0)
		{
			unixFileMode |= UnixFileMode.UserRead;
		}
		if ((protections & Interop.Sys.MemoryMappedProtections.PROT_WRITE) != 0)
		{
			unixFileMode |= UnixFileMode.UserWrite;
		}
		if ((protections & Interop.Sys.MemoryMappedProtections.PROT_EXEC) != 0)
		{
			unixFileMode |= UnixFileMode.UserExecute;
		}
		string name;
		SafeFileHandle safeFileHandle;
		do
		{
			name = GenerateMapName();
			safeFileHandle = Interop.Sys.ShmOpen(name, openFlags, (int)unixFileMode);
			if (safeFileHandle.IsInvalid)
			{
				Interop.ErrorInfo lastErrorInfo = Interop.Sys.GetLastErrorInfo();
				safeFileHandle.Dispose();
				if (lastErrorInfo.Error == Interop.Error.ENOTSUP)
				{
					return null;
				}
				if (lastErrorInfo.Error == Interop.Error.ENAMETOOLONG)
				{
					return null;
				}
				if (lastErrorInfo.Error != Interop.Error.EEXIST)
				{
					throw Interop.GetExceptionForIoErrno(lastErrorInfo);
				}
			}
		}
		while (safeFileHandle.IsInvalid);
		try
		{
			Interop.CheckIo(Interop.Sys.ShmUnlink(name));
			Interop.CheckIo(Interop.Sys.FTruncate(safeFileHandle, capacity));
			if (inheritability == HandleInheritability.Inheritable && Interop.Sys.Fcntl.SetFD(safeFileHandle, 0) == -1)
			{
				throw Interop.GetExceptionForIoErrno(Interop.Sys.GetLastErrorInfo());
			}
			return safeFileHandle;
		}
		catch
		{
			safeFileHandle.Dispose();
			throw;
		}
		static string GenerateMapName()
		{
			return string.Create(30, 0, (Span<char> span, int state) =>
			{
				Span<char> destination = stackalloc char[32];
				Guid.NewGuid().TryFormat(destination, out var _, "N");
				"/dotnet_".CopyTo(span);
				destination.Slice(0, 30 - "/dotnet_".Length).CopyTo(span.Slice("/dotnet_".Length));
			});
		}
	}

	private static SafeFileHandle CreateSharedBackingObjectUsingFile(Interop.Sys.MemoryMappedProtections protections, long capacity, HandleInheritability inheritability)
	{
		string text = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
		FileShare share = ((inheritability == HandleInheritability.None) ? FileShare.ReadWrite : (FileShare.ReadWrite | FileShare.Inheritable));
		SafeFileHandle safeFileHandle = File.OpenHandle(text, FileMode.CreateNew, TranslateProtectionsToFileAccess(protections), share, FileOptions.None, 0L);
		try
		{
			Interop.CheckIo(Interop.Sys.Unlink(text));
			Interop.CheckIo(Interop.Sys.FTruncate(safeFileHandle, capacity), text);
			return safeFileHandle;
		}
		catch
		{
			safeFileHandle.Dispose();
			throw;
		}
	}
}
