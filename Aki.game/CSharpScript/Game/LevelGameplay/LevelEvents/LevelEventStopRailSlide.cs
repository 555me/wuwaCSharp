using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.Character.Common.Controller;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventStopRailSlide : LevelEventBase
{
	public LevelEventStopRailSlide(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Invalid comparison between Unknown and I4
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		int valueOrDefault = ((val == null) ? ((int?)null) : val.GetComponent<CreatureDataComponent>()?.GetPbDataId()).GetValueOrDefault();
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStopRailSlide 参数配置错误", new ReadOnlySpan<(string, object)>(("PbDataId", (object)valueOrDefault)));
			return;
		}
		SlideRailEnd val2 = (SlideRailEnd)(object)((inParams is SlideRailEnd) ? inParams : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStopRailSlide 参数类型错误", new ReadOnlySpan<(string, object)>(("PbDataId", (object)valueOrDefault)));
			return;
		}
		ISlideRailEndType endTarget = val2.EndTarget;
		ESlideRailEndType type = endTarget.Type;
		if ((int)type != 0)
		{
			if ((int)type == 1)
			{
				int aiEntityId = ((IAiFollowerSlideRailEnd)endTarget).AiEntityId;
				CharacterRailSlideController.Instance.RemoveActiveFollower(aiEntityId);
				WorldEntity worldEntity = CreatureModel.Instance.GetEntityByPbDataId(aiEntityId)?.Entity;
				if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
				{
					CharacterRailSlideComponent component = ((Entity)worldEntity).GetComponent<CharacterRailSlideComponent>();
					if (component == null)
					{
						Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStopRailSlide 执行失败，AiFollower缺少滑轨组件", new ReadOnlySpan<(string, object)>(("PbDataId", (object)aiEntityId)));
					}
					else
					{
						component.ForceExitSplineRailSlide("LevelEventStopRailSlide");
					}
				}
			}
			else
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStopRailSlide 未知的EndTarget类型", new ReadOnlySpan<(string, object)>(("PbDataId", (object)0)));
			}
		}
		else if (val == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStopRailSlide 执行失败，玩家实体不存在", new ReadOnlySpan<(string, object)>(("PbDataId", (object)valueOrDefault)));
		}
		else
		{
			CharacterRailSlideComponent component2 = val.GetComponent<CharacterRailSlideComponent>();
			if (component2 == null)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventStopRailSlide 执行失败，玩家缺少滑轨组件", new ReadOnlySpan<(string, object)>(("PbDataId", (object)valueOrDefault)));
			}
			else
			{
				component2.ForceExitSplineRailSlide("LevelEventStopRailSlide");
			}
		}
	}
}
