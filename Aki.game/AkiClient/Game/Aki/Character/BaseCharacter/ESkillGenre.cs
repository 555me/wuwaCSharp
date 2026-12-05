using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillGenre.ESkillGenre")]
public enum ESkillGenre : byte
{
	普攻0,
	蓄力1,
	E技能2,
	大招3,
	QTE4,
	极限闪避反击5,
	地面闪避6,
	极限闪避7,
	被动技能8,
	战斗幻象技9,
	探索幻象技10,
	空中闪避11,
	退场技12,
	破弱技能13,
	无类别,
	ESkillGenre_MAX
}
