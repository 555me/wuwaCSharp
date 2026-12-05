using CSharpScript.Game.Camera;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PinballBattleHeadStateUiBase : UiPanelBase
{
	private FKSC_HeadHpContext? InitHeadHpContext;

	protected UCurveFloat? HeadStateScaleCurve;

	protected override void OnStart()
	{
		if ((UnrealScriptStructProxy)(object)InitHeadHpContext != (UnrealScriptStructProxy)null)
		{
			UpdateByHeadInfo(InitHeadHpContext);
			InitHeadHpContext = null;
		}
	}

	public void UpdateByHeadInfo(FKSC_HeadHpContext headInfo)
	{
		if (RootItem == null)
		{
			InitHeadHpContext = headInfo;
		}
		else
		{
			OnUpdateByHeadInfo(headInfo);
		}
	}

	protected virtual void OnUpdateByHeadInfo(FKSC_HeadHpContext headInfo)
	{
	}

	public void InitScaleCurve(UCurveFloat headStateScaleCurve)
	{
		HeadStateScaleCurve = headStateScaleCurve;
	}

	protected void UpdateHeadStateLocation(FVectorDouble location)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		commonTempVector.FromUeVector(ref location);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIRelativeLocation(commonTempVector.ToUeVectorOld());
		}
		float num = CalculateScaleByDistance(commonTempVector);
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetUIItemScale(new FVector(num, num, num));
		}
	}

	protected void UpdateHeadStateRotation()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Rotator cameraRotator = CameraController.Instance.MainModel.CameraRotator;
		Rotator commonTempRotator = MathUtils.Instance.CommonTempRotator;
		commonTempRotator.Yaw = cameraRotator.Yaw + 90f;
		commonTempRotator.Roll = cameraRotator.Pitch - 90f;
		commonTempRotator.Pitch = 0f;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			FRotator val = commonTempRotator.ToUeRotator();
			rootItem.SetUIRelativeRotation(ref val);
		}
	}

	protected float CalculateScaleByDistance(Vector worldLocation)
	{
		double num = Vector.DistSquared(CameraController.Instance.MainModel.CameraLocation, worldLocation);
		if (HeadStateScaleCurve == null)
		{
			return 1f;
		}
		return HeadStateScaleCurve.GetFloatValue((float)num);
	}
}
