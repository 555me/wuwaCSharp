using System.Collections.Generic;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class VideoVersionInfo : ResVersionInfo
{
	private readonly bool hasContent;

	public override string ManifestHash => "";

	public VideoVersionInfo(bool hasContent)
		: base("video", "video", new Dictionary<string, string>())
	{
		this.hasContent = hasContent;
	}

	public override void Init()
	{
	}

	public override string GetResType()
	{
		return "Video";
	}

	public override bool HasContentOnRemote()
	{
		return hasContent;
	}

	public override bool UpdateVersionRecord()
	{
		return true;
	}

	public override bool ClearVersionRecord()
	{
		return true;
	}
}
