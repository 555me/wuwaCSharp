using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class OpenRoleMainViewData : IOpenRoleMainViewData
{
	public ERoleAgentType AgentType { get; set; }

	public int? SelectRoleId { get; set; }

	public List<int>? RoleIdList { get; set; }

	public EUiTabViewName? OpenTabView { get; set; }

	public TOpenViewCallBack? FinishCallback { get; set; }

	public ETeamPositionType? TeamPositionType { get; set; }

	public ERoleViewSource? Source { get; set; }

	public bool UseMainViewSort { get; set; }
}
