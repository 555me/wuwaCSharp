using Aki.Protocol;

public class FloroRanchEvolveData
{
	public int CurExp;

	public int CurLevel;

	public int MaxLevel = 100;

	public int ExpPerLevel;

	public bool IsValid;

	public FloroRanchEvolveData(FREvolveData evolveData)
	{
		CurExp = evolveData.CurExp;
		CurLevel = evolveData.CurLevel;
		ExpPerLevel = evolveData.ExpPerLevel;
		IsValid = true;
	}

	public void Refresh(FREvolveData? evolveData)
	{
		if (evolveData != null)
		{
			CurExp = evolveData.CurExp;
			CurLevel = evolveData.CurLevel;
			ExpPerLevel = evolveData.ExpPerLevel;
			IsValid = true;
		}
		else
		{
			IsValid = false;
		}
	}
}
