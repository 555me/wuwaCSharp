using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraActorTagHandleData : UiCameraReplaceActorHandleData
{
	public override bool Refresh(UiCameraModel model)
	{
		if (!RefreshConfigData(model))
		{
			return false;
		}
		return RefreshReplaceCameraData(FindReplaceCameraActor());
	}

	protected ACineCameraActor? FindReplaceCameraActor()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		string text = CameraSettings?.ReplaceCameraTag;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		TArray<AActor> val = new TArray<AActor>();
		UGameplayStatics.GetAllActorsOfClassWithTag((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(ACineCameraActor.StaticClass()), FNameUtil.GetDynamicFName(text).Value, ref val);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("HandleData", ToString());
		buffer[1] = ("ReplaceCameraTag", text);
		buffer[2] = ("CameraActorCount", val.Num());
		instance.Info((ELogModule)67, (ELogAuthor)59, "查找替换相机Actor", (ReadOnlySpan<(string, object)>)buffer);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i);
			ACineCameraActor val3 = (ACineCameraActor)(object)((val2 is ACineCameraActor) ? val2 : null);
			UCineCameraComponent val4 = ((val3 != null) ? val3.GetCineCameraComponent() : null);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
			buffer2[0] = ("Index", i);
			buffer2[1] = ("CameraActor", (val3 != null) ? ((UnrealUObject)val3).GetName() : null);
			buffer2[2] = ("FieldOfView", (val4 != null) ? new float?(((UCameraComponent)val4).FieldOfView) : ((float?)null));
			buffer2[3] = ("AspectRatio", (val4 != null) ? new float?(((UCameraComponent)val4).AspectRatio) : ((float?)null));
			buffer2[4] = ("FilmbackAspectRatio", (val4 != null) ? new float?(val4.Filmback.SensorAspectRatio) : ((float?)null));
			buffer2[5] = ("FocalLength", (val4 != null) ? new float?(val4.CurrentFocalLength) : ((float?)null));
			buffer2[6] = ("Aperture", (val4 != null) ? new float?(val4.CurrentAperture) : ((float?)null));
			instance2.Info((ELogModule)67, (ELogAuthor)59, "替换相机Actor候选", (ReadOnlySpan<(string, object)>)buffer2);
		}
		if (val.Num() <= 0)
		{
			return null;
		}
		AActor val5 = val.Get(0);
		return (ACineCameraActor?)(object)((val5 is ACineCameraActor) ? val5 : null);
	}
}
