namespace CSharpScript.Game.Ui;

public interface IUiProhibitRefreshData
{
	bool CheckCondition();

	string[] GetDistributeTags();
}
