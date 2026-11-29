using System;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Module.SceneGuide;

public class SceneGuideScaleDriver
{
	private UUIItem? TargetItem;

	private SceneGuideOpenParam? Param;

	private int? TickerId;

	private readonly Vector UiLocation = Vector.Create();

	private float LastScale = float.NaN;

	public void Start(UUIItem? targetItem, SceneGuideOpenParam param)
	{
		Stop();
		TargetItem = targetItem;
		Param = param;
		if (TargetItem != null && ((UnrealObject)TargetItem).IsValid())
		{
			if (!IsScaleConfigValid(param))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MinDist", param.MinDist);
				buffer[1] = ("MaxDist", param.MaxDist);
				instance.Info((ELogModule)167, (ELogAuthor)75, "[SceneGuideScaleDriver]未配置有效缩放区间, 跳过距离缩放", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				UpdateScale(0f);
				TickerId = TickSystem.Instance.Add((Action<float>)UpdateScale, "SceneGuideScaleDriver", (ETickingGroup)5, false, 0, false)?.Id;
			}
		}
	}

	public void Stop()
	{
		if (TickerId.HasValue)
		{
			TickSystem.Instance.Remove(TickerId.Value);
			TickerId = null;
		}
		TargetItem = null;
		Param = null;
		LastScale = float.NaN;
	}

	private static bool IsScaleConfigValid(SceneGuideOpenParam param)
	{
		if (param.MaxDist > param.MinDist)
		{
			return param.MinDist >= 0;
		}
		return false;
	}

	private void UpdateScale(float delta)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		SceneGuideOpenParam param = Param;
		UUIItem targetItem = TargetItem;
		if (param == null || targetItem == null || !((UnrealObject)targetItem).IsValid())
		{
			Stop();
			return;
		}
		Vector val = CameraController.Instance.MainModel?.CameraLocation;
		if (val == null)
		{
			return;
		}
		AActor owner = ((UActorComponent)targetItem).GetOwner();
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			Stop();
			return;
		}
		Vector uiLocation = UiLocation;
		FVectorDouble val2 = owner.D_K2_GetActorLocation();
		uiLocation.FromUeVector(ref val2);
		float distance = (float)Vector.Distance(val, UiLocation);
		float num = CalcScale(param, distance);
		if (float.IsNaN(LastScale) || !(Math.Abs(num - LastScale) < 0.0001f))
		{
			LastScale = num;
			FVector val3 = new FVector(num, num, num);
			targetItem.SetUIRelativeScale3D(ref val3);
		}
	}

	private static float CalcScale(SceneGuideOpenParam param, float distance)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		float value = (distance - (float)param.MinDist) / (float)(param.MaxDist - param.MinDist);
		value = Math.Clamp(value, 0f, 1f);
		if ((int)param.ScaleType == 1)
		{
			return param.MaxScale + (param.MinScale - param.MaxScale) * value;
		}
		return param.MinScale + (param.MaxScale - param.MinScale) * value;
	}
}
