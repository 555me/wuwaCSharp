using System;
using System.Collections.Generic;

public class LockOnDebug : IStaticVariableResetter
{
	public const float ARROW_SIZE = 15f;

	public const double DEBUG_TEXT_FALLBACK_Z_OFFSET = 120.0;

	public const double DEBUG_TEXT_EXTRA_Z_OFFSET = 50.0;

	public static bool IsShowDebugLine;

	private static Dictionary<LockOnInfo, LockOnDebugData>? _lockOnDataMap;

	private static Dictionary<LockOnInfo, LockOnDebugData> LockOnDataMap => _lockOnDataMap;

	static LockOnDebug()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void Clear()
	{
		LockOnDataMap.Clear();
	}

	public static void Push(LockOnInfo info)
	{
		if (IsShowDebugLine)
		{
			LockOnDebugData value = new LockOnDebugData(info);
			LockOnDataMap[info] = value;
		}
	}

	public static void SetDebugString(LockOnInfo info, float angle, float distance, Vector moveDir, Vector? actualDir)
	{
		if (IsShowDebugLine && LockOnDataMap.TryGetValue(info, out LockOnDebugData value))
		{
			value.ShowTip = "角度：" + FormatNumber(angle) + "\n距离：" + FormatNumber(distance) + "\n移动方向：" + FormatVector(moveDir);
			if (actualDir != null)
			{
				LockOnDebugData lockOnDebugData = value;
				lockOnDebugData.ShowTip = lockOnDebugData.ShowTip + "\n实际方向：" + FormatVector(actualDir);
			}
		}
	}

	public static void SetDebugArrow(LockOnInfo info, EColorType colorType)
	{
		if (IsShowDebugLine && LockOnDataMap.TryGetValue(info, out LockOnDebugData value))
		{
			value.ColorType = colorType;
		}
	}

	private static string FormatNumber(double value)
	{
		return value.ToString("F2");
	}

	private static string FormatVector(Vector vec)
	{
		return "X=" + FormatNumber(vec.X) + ", Y=" + FormatNumber(vec.Y) + ", Z=" + FormatNumber(vec.Z);
	}

	public static void Tick(Entity me)
	{
		if (!IsShowDebugLine)
		{
			return;
		}
		List<LockOnInfo> list = new List<LockOnInfo>();
		foreach (var (lockOnInfo2, lockOnDebugData2) in LockOnDataMap)
		{
			EntityHandle? entityHandle = lockOnInfo2.EntityHandle;
			if (entityHandle == null || !entityHandle.Valid)
			{
				list.Add(lockOnInfo2);
			}
			else
			{
				lockOnDebugData2.DrawDebug(me);
			}
		}
		foreach (LockOnInfo item in list)
		{
			LockOnDataMap.Remove(item);
		}
	}

	public static void CreateStaticDefaultValue()
	{
		IsShowDebugLine = false;
		_lockOnDataMap = new Dictionary<LockOnInfo, LockOnDebugData>();
	}

	public static void ResetStaticDefaultValue()
	{
		IsShowDebugLine = false;
		_lockOnDataMap = null;
	}
}
