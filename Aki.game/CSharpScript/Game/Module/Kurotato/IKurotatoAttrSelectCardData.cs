namespace CSharpScript.Game.Module.Kurotato;

public interface IKurotatoAttrSelectCardData
{
	int ItemId { get; set; }

	int SelectionId { get; set; }

	bool IsRecommend { get; set; }

	EKurotatoAttrSelectType SelectType { get; set; }
}
