using System;

public class DecoratorManager
{
	public static bool Init()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		MemoryStat val = new MemoryStat(MemoryStatTagDefine.kDecoratorInit);
		try
		{
			return true;
		}
		finally
		{
			((IDisposable)val/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
