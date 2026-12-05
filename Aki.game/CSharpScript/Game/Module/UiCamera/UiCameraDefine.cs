namespace CSharpScript.Game.Module.UiCamera;

public static class UiCameraDefine
{
	public interface IFinishData
	{
		ECameraAnimationFinishType FinishType { get; }

		UiCameraHandleData FromHandleData { get; }

		UiCameraHandleData ToHandleData { get; }
	}

	public class FinishData : IFinishData
	{
		public ECameraAnimationFinishType FinishType { get; set; }

		public UiCameraHandleData FromHandleData { get; set; }

		public UiCameraHandleData ToHandleData { get; set; }
	}

	public const string DEFAULT_BLEND_NAME = "1001";
}
