using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;

namespace CSharpScript.Game.Module.PhantomArena;

public class CardDetailItemData
{
	public required string Name;

	public ICardAttributeData? AttributeData;

	public ICardDescriptionData? CardDescriptionData;

	public List<CardDetailFactorDescItemData>? FactorDataList;

	public string? BgDescription;

	public ICardDetailTaskData? TaskData;

	public ICardDetailActiveSkillData? ActiveSkillData;

	public ICardDetailPassiveSkillData? PassiveSkillData;

	public ICardDetailLockData? LockData;

	public ICardDetailDurationData? DurationData;

	public ICardDetailRemainRoundData? RemainRoundData;
}
