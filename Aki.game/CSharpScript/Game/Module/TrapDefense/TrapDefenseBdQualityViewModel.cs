namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBdQualityViewModel
{
	public TrapDefenseModel Model;

	public TrapDefenseBdData? CurSelectBdData;

	public TrapDefenseBdBuffData? CurSelectBdBuffData;

	public bool IsNewQualityMode;

	public ETrapDefenseBdBuffQuality ShowQuality = ETrapDefenseBdBuffQuality.Gold;

	public static TrapDefenseBdQualityViewModel Create(TrapDefenseModel model)
	{
		return new TrapDefenseBdQualityViewModel
		{
			Model = model
		};
	}

	private TrapDefenseBdQualityViewModel()
	{
	}

	public void SetCurSelectBdData(TrapDefenseBdData bdData)
	{
		CurSelectBdData = bdData;
	}

	public void SetCurSelectBdBuffData(TrapDefenseBdBuffData? bdBuffData)
	{
		CurSelectBdBuffData = bdBuffData;
	}

	public void SetNewQualityMode(bool isNewQualityMode)
	{
		IsNewQualityMode = isNewQualityMode;
	}

	public void SetShowQuality(ETrapDefenseBdBuffQuality? quality)
	{
		ShowQuality = quality ?? ShowQuality;
	}

	public void OnViewClose()
	{
		CurSelectBdData = null;
		CurSelectBdBuffData = null;
	}
}
