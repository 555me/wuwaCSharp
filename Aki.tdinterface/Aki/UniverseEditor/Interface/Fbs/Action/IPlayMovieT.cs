using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayMovieT
{
	public string VideoName { get; set; }

	public IMovieBackgroundFadeDataT BackgroundFade { get; set; }

	public IMp4UiReplaceMaterialT ProgramSpecialConfig { get; set; }

	public float Mp4FadeOutTime { get; set; }

	public float Mp4FadeInTime { get; set; }

	public float BlackBorderFadeOutTime { get; set; }

	public List<IMp4FrameEventT> Mp4FrameEvents { get; set; }

	public ISetBlendAnimT Mp4BlendAnim { get; set; }

	public byte NullMask { get; set; }

	public IPlayMovieT()
	{
		VideoName = null;
		BackgroundFade = new IMovieBackgroundFadeDataT();
		ProgramSpecialConfig = null;
		Mp4FadeOutTime = 0f;
		Mp4FadeInTime = 0f;
		BlackBorderFadeOutTime = 0f;
		Mp4FrameEvents = null;
		Mp4BlendAnim = null;
		NullMask = 0;
	}
}
