using System.Collections.Generic;
using CSharpScript.Game.Ui;

public class AnsInstanceState
{
	public List<string> BoundActionNames = new List<string>();

	public List<int> ExternalInteractIds = new List<int>();

	public bool IsListening { get; set; }

	public TsBaseCharacter? Owner { get; set; }

	public bool IsGameplayOpened { get; set; }

	public double? StartServerTimeStamp { get; set; }

	public TInputHandle<InputDistributeDefine.EActionType>? OnActionCallback { get; set; }
}
