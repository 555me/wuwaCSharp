namespace CSharpScript.Game.Module.SolarSchool;

public readonly struct SolarSchoolCostCurrency(ESolarSchoolCostSource source, int id, int num)
{
	public readonly ESolarSchoolCostSource Source = source;

	public readonly int Id = id;

	public readonly int Num = num;

	public bool Valid
	{
		get
		{
			if (Id > 0)
			{
				return Num > 0;
			}
			return false;
		}
	}
}
