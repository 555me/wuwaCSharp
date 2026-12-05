using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class FTpSafeProxy
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void SetUserInfo_Internal(int accountType, int worldId, string openId, int playerId);

	public static void SetUserInfo(int accountType, int worldId, string openId, int playerId)
	{
		SetUserInfo_Internal(accountType, worldId, openId, playerId);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FArrayBuffer GetAntiData_Internal();

	public static FArrayBuffer GetAntiData()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetAntiData_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FArrayBuffer GetAntiData2_Internal();

	public static FArrayBuffer GetAntiData2()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetAntiData2_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void RecvAntiData_Internal(in FArrayBuffer buffer);

	public static void RecvAntiData(in FArrayBuffer buffer)
	{
		RecvAntiData_Internal(in buffer);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Logout_Internal();

	public static void Logout()
	{
		Logout_Internal();
	}
}
