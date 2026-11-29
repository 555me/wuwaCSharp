namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITakePhoto2BeforeYourEyesModeT
{
	public ETakePhoto2Mode Type { get; set; }

	public TTakePhoto2SuccessCameraBehaviorUnion SuccessCameraBehavior { get; set; }

	public ITakePhoto2BeforeYourEyesModeT()
	{
		Type = ETakePhoto2Mode.BeforeYourEyes;
		SuccessCameraBehavior = null;
	}
}
