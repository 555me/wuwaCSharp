namespace CSharpScript.Game.Module.PayShop;

public class RemainingData : IRemainingData
{
	public string TextId { get; set; }

	public int Count { get; set; }

	public RemainingData(string textId, int count)
	{
		TextId = textId;
		Count = count;
	}
}
