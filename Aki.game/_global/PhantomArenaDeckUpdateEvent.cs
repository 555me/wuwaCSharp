using System;
using CSharpScript.Game.Module.PhantomArena;

public class PhantomArenaDeckUpdateEvent : PlayerCommonLogData
{
	public int i_activity_id;

	public int i_deck_order;

	public string s_deck_name = "";

	public int i_operation;

	public PhantomArenaReportCardInfo[] o_deck_info = Array.Empty<PhantomArenaReportCardInfo>();

	public string o_build_click = "";

	public int i_build_id;

	public int i_deck_status;

	public int i_special_effect;

	public override string event_id { get; set; } = "1703";
}
