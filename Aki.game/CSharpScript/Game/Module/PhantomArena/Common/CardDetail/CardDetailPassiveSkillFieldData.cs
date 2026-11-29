namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public class CardDetailPassiveSkillFieldData : ICardDetailPassiveSkillFieldData
{
	public ICardDetailConditionOutData OutData { get; set; }

	public ICardDetailConditionInData InData { get; set; }
}
