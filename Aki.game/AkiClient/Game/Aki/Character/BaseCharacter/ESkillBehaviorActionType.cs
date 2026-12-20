using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UEnum(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/ESkillBehaviorActionType.ESkillBehaviorActionType")]
public enum ESkillBehaviorActionType : byte
{
	设置位置,
	设置朝向,
	播放特效,
	创建子弹,
	镜头效果,
	特写镜头,
	设置移动状态,
	设置碰撞,
	伴生物使用技能,
	Buff增删,
	Tag增删,
	退出脆弱,
	播放蒙太奇,
	更新自定义数据,
	批量生成子弹,
	召唤或遣散伴生物,
	ESkillBehaviorActionType_MAX
}
