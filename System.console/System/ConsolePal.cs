using System.IO;
using System.Text;

namespace System;

internal static class ConsolePal
{
	public static Encoding InputEncoding
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static Encoding OutputEncoding => Encoding.Unicode;

	public static bool NumberLock
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static bool CapsLock
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static bool TreatControlCAsInput
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static ConsoleColor BackgroundColor
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static ConsoleColor ForegroundColor
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int CursorSize
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static bool CursorVisible
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static string Title
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int BufferWidth
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int BufferHeight
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int LargestWindowWidth
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int LargestWindowHeight
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int WindowLeft
	{
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int WindowTop
	{
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int WindowWidth
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	public static int WindowHeight
	{
		get
		{
			throw new PlatformNotSupportedException();
		}
		set
		{
			throw new PlatformNotSupportedException();
		}
	}

	internal static void EnsureConsoleInitialized()
	{
	}

	public static Stream OpenStandardInput()
	{
		throw new PlatformNotSupportedException();
	}

	public static Stream OpenStandardOutput()
	{
		return new LogcatStream(OutputEncoding);
	}

	public static Stream OpenStandardError()
	{
		return new LogcatStream(OutputEncoding);
	}

	public static void SetConsoleInputEncoding(Encoding enc)
	{
		throw new PlatformNotSupportedException();
	}

	public static void SetConsoleOutputEncoding(Encoding enc)
	{
		throw new PlatformNotSupportedException();
	}

	internal static TextReader GetOrCreateReader()
	{
		throw new PlatformNotSupportedException();
	}

	public static ConsoleKeyInfo ReadKey(bool intercept)
	{
		throw new PlatformNotSupportedException();
	}

	public static void ResetColor()
	{
		throw new PlatformNotSupportedException();
	}

	public static (int Left, int Top) GetCursorPosition()
	{
		throw new PlatformNotSupportedException();
	}

	public static void Beep()
	{
		throw new PlatformNotSupportedException();
	}

	public static void Beep(int frequency, int duration)
	{
		throw new PlatformNotSupportedException();
	}

	public static void MoveBufferArea(int sourceLeft, int sourceTop, int sourceWidth, int sourceHeight, int targetLeft, int targetTop, char sourceChar, ConsoleColor sourceForeColor, ConsoleColor sourceBackColor)
	{
		throw new PlatformNotSupportedException();
	}

	public static void Clear()
	{
		throw new PlatformNotSupportedException();
	}

	public static void SetCursorPosition(int left, int top)
	{
		throw new PlatformNotSupportedException();
	}

	public static void SetBufferSize(int width, int height)
	{
		throw new PlatformNotSupportedException();
	}

	public static void SetWindowPosition(int left, int top)
	{
		throw new PlatformNotSupportedException();
	}

	public static void SetWindowSize(int width, int height)
	{
		throw new PlatformNotSupportedException();
	}
}
