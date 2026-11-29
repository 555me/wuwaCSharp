using System;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.Interaction;

public class InteractNavigation
{
	private int TotalNumInternal;

	private int IndexInternal;

	private float LookUpValue;

	private float ZoomValue;

	private readonly float LookUpThreshold;

	private readonly float ZoomThreshold;

	private readonly bool AllowLoop;

	public int Index
	{
		get
		{
			return IndexInternal;
		}
		set
		{
			IndexInternal = value;
		}
	}

	public int TotalNum => TotalNumInternal;

	public InteractNavigation(float lookUpThreshold, float zoomThreshold, bool allowLoop)
	{
		if (lookUpThreshold < 0f || zoomThreshold < 0f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("lookUpThreshold", lookUpThreshold);
			buffer[1] = ("zoomThreshold", zoomThreshold);
			instance.Error((ELogModule)133, (ELogAuthor)8, "设置lookUp阈值和zoomThreshold阈值错误!", (ReadOnlySpan<(string, object)>)buffer);
		}
		LookUpThreshold = lookUpThreshold;
		ZoomThreshold = zoomThreshold;
		AllowLoop = allowLoop;
	}

	public bool UpdateValue(EInputAxis axisType, float value, int? totalNum = null)
	{
		int indexInternal = IndexInternal;
		if (IndexInternal != 0)
		{
			if (axisType == EInputAxis.LookUp)
			{
				if (LookUpValue * value < 0f)
				{
					LookUpValue = 0f;
				}
				LookUpValue += value;
				if (Math.Abs(LookUpValue) >= LookUpThreshold)
				{
					int num = ((value > 0f) ? 1 : (-1)) * (int)Math.Floor(Math.Abs(LookUpValue / LookUpThreshold));
					LookUpValue -= LookUpThreshold * (float)num;
					IndexInternal += num;
				}
			}
			else if (axisType == EInputAxis.Zoom)
			{
				float num2 = 0f - value;
				if (ZoomValue * num2 < 0f)
				{
					ZoomValue = 0f;
				}
				ZoomValue += num2;
				if (Math.Abs(ZoomValue) >= ZoomThreshold)
				{
					int num3 = ((num2 > 0f) ? 1 : (-1)) * (int)Math.Floor(Math.Abs(ZoomValue / ZoomThreshold));
					ZoomValue -= ZoomThreshold * (float)num3;
					IndexInternal += num3;
				}
			}
		}
		else
		{
			IndexInternal = 0;
		}
		UpdateIndexInternal(totalNum);
		return IndexInternal != indexInternal;
	}

	public bool UpdateIndex(int totalNum)
	{
		int indexInternal = IndexInternal;
		UpdateIndexInternal(totalNum);
		return IndexInternal != indexInternal;
	}

	private void UpdateIndexInternal(int? totalNum)
	{
		if (totalNum.HasValue)
		{
			TotalNumInternal = totalNum.Value;
		}
		if (TotalNumInternal == 0 || (IndexInternal >= 0 && IndexInternal < TotalNumInternal))
		{
			return;
		}
		if (!AllowLoop)
		{
			IndexInternal = Math.Max(0, Math.Min(IndexInternal, TotalNumInternal - 1));
			return;
		}
		IndexInternal %= TotalNumInternal;
		if (IndexInternal < 0)
		{
			IndexInternal = TotalNumInternal + IndexInternal;
		}
	}
}
