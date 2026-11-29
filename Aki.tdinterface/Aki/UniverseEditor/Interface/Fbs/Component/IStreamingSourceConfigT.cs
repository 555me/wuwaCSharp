namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStreamingSourceConfigT
{
	public int StreamingSourceTargetEntityId { get; set; }

	public bool IsNoRenderStreaming { get; set; }

	public byte NullMask { get; set; }

	public IStreamingSourceConfigT()
	{
		StreamingSourceTargetEntityId = 0;
		IsNoRenderStreaming = false;
		NullMask = 0;
	}
}
