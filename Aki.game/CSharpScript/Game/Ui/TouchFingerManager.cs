using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class TouchFingerManager : Singleton
{
	private readonly Dictionary<EFingerIndex, TouchFingerData> TouchFingerDataMap = new Dictionary<EFingerIndex, TouchFingerData>();

	public int CurrentTouchFingerCount;

	private static TouchFingerManager? _instance;

	public static TouchFingerManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new TouchFingerManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Initialize()
	{
		foreach (EFingerIndex value in Enum.GetValues(typeof(EFingerIndex)))
		{
			NewTouchFingerData(value);
		}
	}

	private void NewTouchFingerData(EFingerIndex fingerIndex)
	{
		TouchFingerData value = new TouchFingerData(fingerIndex);
		TouchFingerDataMap[fingerIndex] = value;
	}

	public TouchFingerData? GetTouchFingerData(EFingerIndex fingerIndex)
	{
		if (TouchFingerDataMap.TryGetValue(fingerIndex, out TouchFingerData value))
		{
			return value;
		}
		return null;
	}

	public void StartTouch(EFingerIndex fingerIndex, FVector touchPosition)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		TouchFingerData touchFingerData = GetTouchFingerData(fingerIndex);
		if (touchFingerData != null && !touchFingerData.IsInTouch())
		{
			CurrentTouchFingerCount++;
			touchFingerData.StartTouch(touchPosition);
		}
	}

	public void EndTouch(EFingerIndex fingerIndex)
	{
		TouchFingerData touchFingerData = GetTouchFingerData(fingerIndex);
		if (touchFingerData != null && touchFingerData.IsInTouch())
		{
			CurrentTouchFingerCount = Math.Max(CurrentTouchFingerCount - 1, 0);
			touchFingerData.EndTouch();
		}
	}

	public void MoveTouch(EFingerIndex fingerIndex, FVector touchPosition)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		GetTouchFingerData(fingerIndex)?.MoveTouch(touchPosition);
	}

	public Nullable GetTouchPosition(EFingerIndex fingerIndex)
	{
		TouchFingerData touchFingerData = GetTouchFingerData(fingerIndex);
		if (touchFingerData == null)
		{
			return null;
		}
		if (!touchFingerData.IsInTouch())
		{
			return null;
		}
		return touchFingerData.GetTouchPosition();
	}

	public Nullable GetLastTouchPosition(EFingerIndex fingerIndex)
	{
		TouchFingerData touchFingerData = GetTouchFingerData(fingerIndex);
		if (touchFingerData == null)
		{
			return null;
		}
		if (!touchFingerData.IsInTouch())
		{
			return null;
		}
		return touchFingerData.GetLastTouchPosition();
	}

	public int GetTouchFingerCount()
	{
		return CurrentTouchFingerCount;
	}

	public float GetFingerExpandCloseValue(EFingerIndex aFingerIndex, EFingerIndex bFingerIndex)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		TouchFingerData touchFingerData = GetTouchFingerData(aFingerIndex);
		TouchFingerData touchFingerData2 = GetTouchFingerData(bFingerIndex);
		if (touchFingerData == null || touchFingerData2 == null)
		{
			return 0f;
		}
		if (!touchFingerData2.IsInTouch() || !touchFingerData.IsInTouch())
		{
			return 0f;
		}
		Nullable lastTouchPosition = touchFingerData.GetLastTouchPosition();
		Nullable lastTouchPosition2 = touchFingerData2.GetLastTouchPosition();
		if (!lastTouchPosition.HasValue || !lastTouchPosition2.HasValue)
		{
			return 0f;
		}
		Nullable touchPosition = touchFingerData.GetTouchPosition();
		Nullable touchPosition2 = touchFingerData2.GetTouchPosition();
		if (!touchPosition.HasValue || !touchPosition2.HasValue)
		{
			return 0f;
		}
		float num = touchPosition.Value.X - touchPosition2.Value.X;
		float num2 = touchPosition.Value.Y - touchPosition2.Value.Y;
		float num3 = touchPosition.Value.Z - touchPosition2.Value.Z;
		float num4 = lastTouchPosition.Value.X - lastTouchPosition2.Value.X;
		float num5 = lastTouchPosition.Value.Y - lastTouchPosition2.Value.Y;
		float num6 = lastTouchPosition.Value.Z - lastTouchPosition2.Value.Z;
		float num7 = num * num + num2 * num2 + num3 * num3;
		float num8 = num4 * num4 + num5 * num5 + num6 * num6;
		return num7 - num8;
	}

	public (EFingerExpandCloseType State, float ChangeRate) GetFingerExpandCloseType(EFingerIndex aFingerIndex, EFingerIndex bFingerIndex)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		EFingerExpandCloseType eFingerExpandCloseType = EFingerExpandCloseType.None;
		float item = 0f;
		TouchFingerData touchFingerData = GetTouchFingerData(aFingerIndex);
		TouchFingerData touchFingerData2 = GetTouchFingerData(bFingerIndex);
		if (touchFingerData == null || touchFingerData2 == null)
		{
			eFingerExpandCloseType = EFingerExpandCloseType.None;
			return (State: eFingerExpandCloseType, ChangeRate: item);
		}
		if (!touchFingerData2.IsInTouch() || !touchFingerData.IsInTouch())
		{
			eFingerExpandCloseType = EFingerExpandCloseType.None;
			return (State: eFingerExpandCloseType, ChangeRate: item);
		}
		Nullable lastTouchPosition = touchFingerData.GetLastTouchPosition();
		Nullable lastTouchPosition2 = touchFingerData2.GetLastTouchPosition();
		if (!lastTouchPosition.HasValue || !lastTouchPosition2.HasValue)
		{
			eFingerExpandCloseType = EFingerExpandCloseType.None;
			return (State: eFingerExpandCloseType, ChangeRate: item);
		}
		Nullable touchPosition = touchFingerData.GetTouchPosition();
		Nullable touchPosition2 = touchFingerData2.GetTouchPosition();
		if (!touchPosition.HasValue || !touchPosition2.HasValue)
		{
			eFingerExpandCloseType = EFingerExpandCloseType.None;
			return (State: eFingerExpandCloseType, ChangeRate: item);
		}
		float num = UKismetMathLibrary.Vector_DistanceSquared(touchPosition.Value, touchPosition2.Value);
		float num2 = UKismetMathLibrary.Vector_DistanceSquared(lastTouchPosition.Value, lastTouchPosition2.Value);
		item = (num - num2) / num2;
		eFingerExpandCloseType = ((!(Math.Abs(item) <= 0.001f)) ? ((item > 0f) ? EFingerExpandCloseType.Expand : EFingerExpandCloseType.Close) : EFingerExpandCloseType.None);
		return (State: eFingerExpandCloseType, ChangeRate: item);
	}

	public (float X, float Y)? GetFingerDirection(EFingerIndex fingerIndex)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		TouchFingerData touchFingerData = GetTouchFingerData(fingerIndex);
		if (touchFingerData == null)
		{
			return null;
		}
		if (!touchFingerData.IsInTouch())
		{
			return null;
		}
		Nullable lastTouchPosition = touchFingerData.GetLastTouchPosition();
		Nullable touchPosition = touchFingerData.GetTouchPosition();
		if (!lastTouchPosition.HasValue || !touchPosition.HasValue)
		{
			return (0f, 0f);
		}
		return (touchPosition.Value.X - lastTouchPosition.Value.X, touchPosition.Value.Y - lastTouchPosition.Value.Y);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TouchFingerManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static TouchFingerManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
