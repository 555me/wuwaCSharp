using System.Runtime.InteropServices;

public static class KuroPlayerPerceptionInterface
{
	public static void OnEnter(nint gcHandlePtr)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is PlayerPerceptionEvent playerPerceptionEvent)
		{
			playerPerceptionEvent.ExecuteOnEnter();
		}
	}

	public static void OnLeave(nint gcHandlePtr)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is PlayerPerceptionEvent playerPerceptionEvent)
		{
			playerPerceptionEvent.ExecuteOnLeave();
		}
	}

	public unsafe static void EnterCondition(nint gcHandlePtr, void** resultPtr)
	{
		bool* ptr = (bool*)(*resultPtr);
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is PlayerPerceptionEvent playerPerceptionEvent)
		{
			*ptr = playerPerceptionEvent.ExecuteEnterCondition();
		}
	}

	public static void OnDestroy(nint gcHandlePtr)
	{
		if (GCHandle.FromIntPtr(gcHandlePtr).Target is PlayerPerceptionEvent playerPerceptionEvent)
		{
			playerPerceptionEvent.ExecuteOnDestroy();
		}
	}
}
