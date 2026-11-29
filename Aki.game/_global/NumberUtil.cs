using Aki.Config;

public class NumberUtil
{
	public static string GetNumberLocalText(int num)
	{
		string id = "";
		switch (num)
		{
		case 1:
			id = "One";
			break;
		case 2:
			id = "Two";
			break;
		case 3:
			id = "Three";
			break;
		case 4:
			id = "Four";
			break;
		case 5:
			id = "Five";
			break;
		case 6:
			id = "Six";
			break;
		case 7:
			id = "Seven";
			break;
		case 8:
			id = "Eight";
			break;
		case 9:
			id = "Nine";
			break;
		case 10:
			id = "Ten";
			break;
		}
		return ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById(id), (string)null) ?? "";
	}
}
