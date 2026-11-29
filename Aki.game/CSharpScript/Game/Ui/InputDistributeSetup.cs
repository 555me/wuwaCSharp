using System.Collections.Generic;

namespace CSharpScript.Game.Ui;

public abstract class InputDistributeSetup
{
	public abstract bool OnRefresh();

	protected void SetInputDistributeTag(string tagName)
	{
		InputDistributeModel.Instance.SetInputDistributeTag(tagName);
	}

	protected void SetInputDistributeTags(IList<string> tagNames)
	{
		InputDistributeModel.Instance.SetInputDistributeTags(tagNames);
	}

	protected void AddInputDistributeTag(string tagName)
	{
		InputDistributeModel.Instance.AddInputDistributeTag(tagName);
	}

	protected void RemoveInputDistributeTag(string tagName, bool bRemoveChild = false)
	{
		InputDistributeModel.Instance.RemoveInputDistributeTag(tagName, bRemoveChild);
	}
}
