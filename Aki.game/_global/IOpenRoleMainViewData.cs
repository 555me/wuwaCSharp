using System.Collections.Generic;
using CSharpScript.Game.Ui;

public interface IOpenRoleMainViewData
{
	ERoleAgentType AgentType { get; set; }

	int? SelectRoleId { get; set; }

	List<int>? RoleIdList { get; set; }

	EUiTabViewName? OpenTabView { get; set; }

	TOpenViewCallBack? FinishCallback { get; set; }

	ETeamPositionType? TeamPositionType { get; set; }

	ERoleViewSource? Source { get; set; }

	bool UseMainViewSort { get; set; }
}
