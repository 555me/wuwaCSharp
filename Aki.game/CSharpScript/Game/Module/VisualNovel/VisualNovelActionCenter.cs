using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.VisualNovel.Action;

namespace CSharpScript.Game.Module.VisualNovel;

public class VisualNovelActionCenter
{
	private readonly Dictionary<EVisualNovelPerformanceType, Func<VisualNovelContext, IVisualNovelPerformanceBase, VisualNovelAction>> ActionMap = new Dictionary<EVisualNovelPerformanceType, Func<VisualNovelContext, IVisualNovelPerformanceBase, VisualNovelAction>>();

	public VisualNovelActionCenter()
	{
		InitPerformances();
	}

	private void InitPerformances()
	{
		InitPerformance((EVisualNovelPerformanceType)0, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelCharacterEnterAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)1, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelCharacterExitAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)2, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelCharacterMoveAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)3, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelModifyCharacterAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)4, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelCharacterPortraitEffectAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)5, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelBackgroundMoveAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)6, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelCgMoveAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)7, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelEnterBlackScreenAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)8, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelLeaveBlackScreenAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)14, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelCharacterIntroductionAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)11, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelSendAudioEventAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)12, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelSwitchAudioStateAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)9, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelPlayScreenEffectAction(context, performance));
		InitPerformance((EVisualNovelPerformanceType)10, (VisualNovelContext context, IVisualNovelPerformanceBase performance) => new VisualNovelStopScreenEffectAction(context, performance));
	}

	public virtual VisualNovelAction? Create(VisualNovelContext context, VisualNovelItem item)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected I4, but got Unknown
		if (context.IsReady)
		{
			context.Scene.ResetCharacterCustomLayers();
		}
		ETalkItemType type = item.Type;
		return (type - 13) switch
		{
			0 => (VisualNovelAction?)new VisualNovelTextAction(context, item), 
			2 => new VisualNovelTextAction(context, item), 
			4 => new VisualNovelTextAction(context, item), 
			1 => new VisualNovelNoTextAction(context, item), 
			3 => new VisualNovelOptionAction(context, item), 
			_ => null, 
		};
	}

	public VisualNovelAction Create(VisualNovelContext context, VisualNovelItem item, bool isStart)
	{
		IReadOnlyList<IVisualNovelPerformanceBase> performances = (isStart ? item.StartPerformances : item.EndPerformances);
		List<VisualNovelAction> list = CreatePerformanceActions(context, performances);
		if (isStart && item.BackgroundConfig != null)
		{
			list.Insert(0, new VisualNovelBackgroundAction(context, item.BackgroundConfig));
		}
		return new VisualNovelParallelAction(context, list);
	}

	public VisualNovelAction Create(VisualNovelContext context, IReadOnlyList<IVisualNovelPerformanceBase>? performances)
	{
		List<VisualNovelAction> actions = CreatePerformanceActions(context, performances);
		return new VisualNovelParallelAction(context, actions);
	}

	private List<VisualNovelAction> CreatePerformanceActions(VisualNovelContext context, IReadOnlyList<IVisualNovelPerformanceBase>? performances)
	{
		List<VisualNovelAction> list = new List<VisualNovelAction>(performances?.Count ?? 0);
		if (performances != null)
		{
			foreach (IVisualNovelPerformanceBase performance in performances)
			{
				if (performance != null)
				{
					VisualNovelAction visualNovelAction = CreatePerformance(context, performance);
					if (visualNovelAction == null)
					{
						Log.Instance.Error((ELogModule)353, (ELogAuthor)44, "视觉小说遇到不支持的表现配置", new ReadOnlySpan<(string, object)>(("type", (object)((object)performance).GetType().Name)));
					}
					else
					{
						list.Add(AddStartDelay(context, performance, visualNovelAction));
					}
				}
			}
		}
		return list;
	}

	protected void InitPerformance(EVisualNovelPerformanceType type, Func<VisualNovelContext, IVisualNovelPerformanceBase, VisualNovelAction> actionFactory)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!ActionMap.ContainsKey(type))
		{
			ActionMap.Add(type, actionFactory);
		}
	}

	private VisualNovelAction? CreatePerformance(VisualNovelContext context, IVisualNovelPerformanceBase performance)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ActionMap.GetValueOrDefault(performance.Type)?.Invoke(context, performance);
	}

	private static VisualNovelAction AddStartDelay(VisualNovelContext context, IVisualNovelPerformanceBase performance, VisualNovelAction action)
	{
		float? startTime = performance.StartTime;
		if (!startTime.HasValue || !(startTime.GetValueOrDefault() > 0f))
		{
			return action;
		}
		return new VisualNovelSequenceAction(context, new VisualNovelAction[2]
		{
			new VisualNovelDelayAction(context, performance.StartTime.Value),
			action
		});
	}
}
