namespace CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

public interface ICardDetailPassiveSkillFieldData
{
	ICardDetailConditionOutData OutData { get; set; }

	ICardDetailConditionInData InData { get; set; }
}
