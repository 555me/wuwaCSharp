using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStreamingRenderConfigT
{
	public TPortalViewDistanceConfigUnion ViewDistance { get; set; }

	public List<IActorRefT> ForceRenderActors { get; set; }

	public List<IRenderFlagT> SetRenderFlags { get; set; }

	public IStreamingRtEffectRefT RtEffectRef { get; set; }

	public IRtSizeT RtData { get; set; }

	public string FallbackCubeMapTexturePath { get; set; }

	public string FallbackCubeMapKey { get; set; }

	public byte NullMask { get; set; }

	public IStreamingRenderConfigT()
	{
		ViewDistance = null;
		ForceRenderActors = null;
		SetRenderFlags = null;
		RtEffectRef = null;
		RtData = null;
		FallbackCubeMapTexturePath = null;
		FallbackCubeMapKey = null;
		NullMask = 0;
	}
}
