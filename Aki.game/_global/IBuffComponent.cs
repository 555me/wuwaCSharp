using System.Collections.Generic;

public interface IBuffComponent
{
	bool Valid { get; }

	ExtraEffectManager? BuffEffectManager { get; }

	void AddBuff(long buffId, AddBuffParam buffParams);

	int AddBuffLocal(long buffId, AddBuffParam buffParams);

	bool HasBuff(long buffId, bool excludeRequestRemove = false);

	void AddIterativeBuff(long buffId, IActiveBuff? preBuff, int? stackCount, bool isIterable, string reason, long? bulletMessageId = null, IBuffComponent? instigator = null);

	void RemoveBuff(long buffId, int stackCount, string reason, long? preMessageId = null, bool? isServerRequest = null, long? instigatorId = null);

	int RemoveBuffByHandle(int handle, int removeStackCount = -1, string? reason = null, long? preMessageId = null, bool? isServerRequest = null, long? instigatorId = null);

	void RemoveBuffWhenTimeout(ActiveBuffInternal buff);

	int? GetBuffLevel(long buffId);

	int GetBuffTotalStackById(long buffId, bool onlyActiveBuff = false);

	string GetDebugName();

	Entity? GetEntity();

	Entity? GetExactEntity();

	BaseAttributeComponent? GetAttributeComponent();

	BaseTagComponent? GetTagComponent();

	BaseSkillComponent? GetSkillComponent();

	CharacterPassiveSkillComponent? GetPassiveSkillComponent();

	BaseActorComponent? GetActorComponent();

	ActiveBuffInternal? GetBuffById(long buffId);

	IActiveBuff? GetBuffByHandle(int handleId);

	IActiveBuff? GetPendingBuffByHandle(int handleId);

	bool HasBuffAuthority();

	void RemoveTrigger(int handleId, EBuffTriggerType extraEffectType);

	void SetBuffEffectCd(long buffId, int index, float remainCd);

	void SetBuffEffectCdForTarget(long buffId, int index, int targetEntityId, float remainCd);

	double GetBuffEffectCd(long buffId, int index);

	string GetTargetCdDebugStr(long buffId, int index);

	double GetBuffEffectCdForTarget(long buffId, int index, int targetEntityId);

	void ApplyPeriodExecution(ActiveBuffInternal buff);

	void AddBuffStackModifier(long targetBuffId, int handle, int value, EBuffStackModifierType modifierType);

	int? CalculateBuffStackMax(long buffId);

	void RemoveBuffStackModifier(long targetBuffId, int handle);

	void AddBuffRoutineExpirationLock(long buffId);

	void RemoveBuffRoutineExpirationLock(long buffId);

	void AddBuffTimeModifier(long targetBuffId, int handle, float period, float duration, bool asInstigator);

	void RemoveBuffTimeModifier(long targetBuffId, int handle, bool asInstigator);

	void ChangeBuffStack(long buffId, EBuffStackDurationOverride StackDurationRefreshPolicy, EBuffStackPeriodResetOverride StackPeriodResetPolicy, int stackChange, string reason, long? instigatorId = null);

	HashSet<int> GetBuffHandleByEffectId(int effectId);

	IEnumerable<ActiveBuffInternal> GetAllBuffById(long buffId);

	float GetLogicTimeScale();

	IActiveBuff[] GetAllBuffs();

	bool AddReplaceBuff(long originBuffId, BuffReplace replaceBuffInfo);

	bool RemoveReplaceBuff(long originBuffId);
}
