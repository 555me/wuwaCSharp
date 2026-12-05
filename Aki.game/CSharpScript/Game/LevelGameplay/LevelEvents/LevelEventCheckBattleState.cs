using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCheckBattleState : LevelEventBase
{
	private bool GetResult;

	private EntityHandle? EntityHandle;

	private IDetectBattleTag? StateOption;

	private Nullable CheckType;

	private IDetectBattleMonsterOnGround? BattleOption;

	private const int CheckInterval = 5;

	private int CurInterval;

	private float MaxWaitTime;

	public LevelEventCheckBattleState(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		GetResult = false;
		WaitBattleCondition val = (WaitBattleCondition)(object)((inParams is WaitBattleCondition) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)34, "参数不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
			return;
		}
		StateOption = val.StateOption;
		if (StateOption == null || StateOption.TagOption == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)34, "StateOption不合法", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else
		{
			BattleOption = StateOption.TagOption;
			CreateWaitEntityTask(StateOption.EntityId);
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		MaxWaitTime = StateOption.MaxWaitTime * (float)TimeUtil.Instance.InverseMillisecond;
		EntityHandle = CreatureModel.Instance.GetEntityByPbDataId(StateOption.EntityId);
		CheckType = ((IDetectBattleStateType)StateOption).Type;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		float num = ((BaseContext != null) ? (deltaTime * (LevelGamePlayUtils.GetCustomTimeDilationByContext(BaseContext) ?? 1f)) : deltaTime);
		if (MaxWaitTime > 0f)
		{
			MaxWaitTime -= num;
			if (MaxWaitTime <= 0f)
			{
				FinishExecute(value: true);
			}
		}
		CurInterval++;
		if (CurInterval >= 5)
		{
			CurInterval = 0;
			Nullable checkType = CheckType;
			if (checkType.HasValue && (int)checkType.GetValueOrDefault() == 0)
			{
				GetResult = GetGameplayTag();
			}
			if (GetResult)
			{
				FinishExecute(value: true);
			}
		}
	}

	private bool GetGameplayTag()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)34, "目标实体不存在，action视为执行成功", new ReadOnlySpan<(string, object)>(("EntityId", (object)StateOption.EntityId)));
			return true;
		}
		string text = EDetectBattleTagTypeExtensions.ToEnumString(((IDetectBattleTagType)BattleOption).Type);
		return ((Entity)EntityHandle.Entity).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagUtils.GetTagIdByName(text)) ?? false;
	}

	public override void Release()
	{
		base.Release();
		EntityHandle = null;
	}
}
