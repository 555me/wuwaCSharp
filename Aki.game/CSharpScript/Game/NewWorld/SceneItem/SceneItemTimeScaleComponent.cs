using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemTimeScaleComponent : PawnTimeScaleComponent
{
	private static readonly int downsizeTag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.时间缩放.缩小"];

	private static readonly int upsizeTag = GameplayTagDefine.EGameplayTagId["关卡.Common.表现.时间缩放.放大"];

	private LevelTagComponent? TagComponent;

	private CreatureDataComponent? CreatureDataComp;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnInit()
	{
		if (!base.OnInit())
		{
			return false;
		}
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		if (TimeScaleList.Empty)
		{
			SetTimeScaleTicking(enable: false, "[SceneItemTimeScaleComponent] OnStart, 初始关闭时间缩放");
		}
		TagComponent = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		return true;
	}

	public override void SetTimeScaleTicking(bool enable, string? reason = null)
	{
		if (enable && DisableHandle.HasValue)
		{
			if (((EntityComponent)this).Enable((int?)DisableHandle.Value, reason ?? "[SceneItemTimeScaleComponent] 开启Tick"))
			{
				DisableHandle = null;
			}
		}
		else if (!enable && !DisableHandle.HasValue)
		{
			DisableHandle = ((EntityComponent)this).Disable(reason ?? "[SceneItemTimeScaleComponent] 关闭Tick");
			ClearTimeScaleTag();
		}
	}

	protected override void OnTick(float delta)
	{
		float num = 1f;
		float num2 = 1f;
		bool flag = false;
		while (!TimeScaleList.Empty)
		{
			TimeScale top = TimeScaleList.Top;
			if (top == null)
			{
				break;
			}
			if (IsTimescaleValid(top, delta))
			{
				num = top.CalculateTimeScale();
				flag = top.NeedAddSceneItemTag;
				if (top.EndTime - top.StartTime >= 0.800000011920929)
				{
					num2 = num;
				}
				break;
			}
			TimeScaleMap.Remove(top.Id);
			TimeScaleList.Pop();
		}
		FreezeTimeScaleInternal = num;
		float topForeverTimeScale = GetTopForeverTimeScale();
		num *= topForeverTimeScale;
		num2 *= topForeverTimeScale;
		if (num != TimeScaleInternal)
		{
			ClearTimeScaleTag();
			if (flag && num != 1f)
			{
				TagComponent?.AddTag((num > 1f) ? upsizeTag : downsizeTag);
			}
			TimeScaleInternal = num;
			((EntityComponent)this).Entity.SetTimeDilation(((EntityComponent)this).TimeDilation);
		}
		num2 *= ((EntityComponent)this).TimeDilation * (CharacterModel.Instance?.SelfCenteredTimeDilation ?? 1f);
		((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>()?.UpdateAkFinalTimeScale(num2);
		if (TimeScaleList.Empty)
		{
			SetTimeScaleTicking(enable: false, "[PawnTimeScaleComponent] 时间缩放结束");
		}
	}

	public override int SetTimeScale(int priority, float timeDilation, UCurveFloat? curve, float duration, ETimeScaleSourceType sourceType, bool needAddSceneItemTag = false, bool immuneSelfCenter = false)
	{
		int num = base.SetTimeScale(priority, timeDilation, curve, duration, sourceType, needAddSceneItemTag);
		if (num >= 0)
		{
			SetTimeScaleTicking(enable: true);
		}
		((EntityComponent)this).OnTick(0f);
		return num;
	}

	public override void RemoveTimeScale(int id)
	{
		base.RemoveTimeScale(id);
		((EntityComponent)this).OnTick(0f);
	}

	public override int SetForeverTimeScale(ETimeScaleSourceType type, float timeScale, int priority = 0, bool refreshImmediately = false)
	{
		int result = base.SetForeverTimeScale(type, timeScale, priority);
		((EntityComponent)this).OnTick(0f);
		return result;
	}

	public override void RemoveForeverTimeScale(int id, bool refreshImmediately = false)
	{
		base.RemoveForeverTimeScale(id);
		((EntityComponent)this).OnTick(0f);
	}

	private void ClearTimeScaleTag()
	{
		if (TagComponent != null)
		{
			TagComponent.RemoveTag(downsizeTag);
			TagComponent.RemoveTag(upsizeTag);
		}
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		((EntityComponent)this).OnChangeTimeDilation(timeDilation);
		if (CreatureDataComp != null && LevelGeneralNetworks.CheckEntityCanPushTimeDilation(CreatureDataComp.GetEntityTimeScaleModifyStrategy()))
		{
			float num = CurrentTimeScale * timeDilation;
			PawnSelfCenterComponent component = ((EntityComponent)this).Entity.GetComponent<PawnSelfCenterComponent>();
			if (component != null && component.ExtraTimeDilationInSelfCenteredMode != 0f)
			{
				num /= component.ExtraTimeDilationInSelfCenteredMode;
			}
			LevelGeneralNetworks.PushEntityTimeDilation(CreatureDataComp.GetCreatureDataId(), num);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemTimeScaleComponent sceneItemTimeScaleComponent = (SceneItemTimeScaleComponent)(object)componentTemplate;
		if (sceneItemTimeScaleComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (sceneItemTimeScaleComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		return true;
	}
}
