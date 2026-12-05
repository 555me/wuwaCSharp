using System;

public class ButtonItemData
{
	public Action<int> OnClickCallback = (int data) =>
	{
	};

	public string ButtonText = "";

	public int Index;

	public ERedDotName? RedDotName;
}
