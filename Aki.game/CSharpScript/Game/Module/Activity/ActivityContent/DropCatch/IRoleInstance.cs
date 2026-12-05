using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public interface IRoleInstance
{
	void Init(IDropCatchRoleParams @params);

	void OnReadyTick(float deltaTime);

	void OnTick(float deltaTime);

	IDropCatchBounds GetBowlBounds();

	IDropCatchBounds GetRoleBounds();

	Vector2D GetRoleSize();

	Vector2D GetBowlSize();

	void AddEnergy(float energy, bool isCalRate);

	void FullEnergy();

	void UseSkill();

	void AddShield(float time);

	void RemoveShield();

	bool IsInShield();

	EDropCatchRoleSkillState GetSkillState();

	int GetRoleId();

	float GetEnergy();

	float GetMaxEnergy();

	Vector2D GetRolePos();

	EDropCatchRoleAnimState GetAnimState();

	DropCatchGameplayAttribute GetSpeedAttr();

	Vector2D GetFloatEffPos();

	float GetEnergyGetRate();

	float GetEnergySelfRecover();

	float GetSkillReduceEnergy();

	float GetSkillReduceEnergyRateInterval();

	float GetSkillReduceEnergyRate();

	float GetShieldTime();
}
