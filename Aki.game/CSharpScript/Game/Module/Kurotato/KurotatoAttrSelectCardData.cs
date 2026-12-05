namespace CSharpScript.Game.Module.Kurotato;

public class KurotatoAttrSelectCardData : IKurotatoAttrSelectCardData
{
	public int ItemId { get; set; }

	public int SelectionId { get; set; }

	public bool IsRecommend { get; set; }

	public EKurotatoAttrSelectType SelectType { get; set; }
}
