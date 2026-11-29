using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBenchItemData : DangoBrawlItemBase
{
	private readonly DangoBrawlBenchItemServerData ServerData;

	private Nullable DropLguiPos;

	private EDangoBrawlRotate Rotation;

	public DangoBrawlBenchItemServerData MyServerData => ServerData;

	public ItemSucAnchor? MyLastAnchor { get; set; }

	public Nullable MyDropLguiPos
	{
		get
		{
			return DropLguiPos;
		}
		set
		{
			DropLguiPos = value;
		}
	}

	public EDangoBrawlRotate MyRotation
	{
		get
		{
			return Rotation;
		}
		set
		{
			Rotation = value;
		}
	}

	public DangoBrawlBenchItemData(DangoBrawlBenchItemServerData server, EDangoBrawlRotate bagRotation = EDangoBrawlRotate.Direction0)
		: base(server.Uid, server.ConfigId)
	{
		ServerData = server;
		Rotation = DangoBrawlUtil.GetBenchDisplayRotate(server.ConfigId, bagRotation);
	}
}
