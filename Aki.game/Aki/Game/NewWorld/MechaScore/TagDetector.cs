using System;
using System.Collections;
using System.Collections.Generic;

namespace Aki.Game.NewWorld.MechaScore;

internal sealed class TagDetector : IMechaScoreDetector
{
	private readonly List<MechaScoreRule> ActiveContinuousRules = new List<MechaScoreRule>();

	private readonly MechaScoreConfigCache ConfigCache;

	private readonly Dictionary<int, long> ContinuousNextTriggerMs = new Dictionary<int, long>();

	private readonly List<MechaScoreRule> ContinuousTickBuffer = new List<MechaScoreRule>();

	private readonly List<ITagTask> TagTasks = new List<ITagTask>();

	private MechaScoreContext? Ctx;

	public bool IsDeclared { get; }

	public TagDetector(bool declared, MechaScoreConfigCache configCache)
	{
		IsDeclared = declared;
		ConfigCache = configCache;
	}

	public void Bind(MechaScoreContext ctx)
	{
		if (!IsDeclared)
		{
			return;
		}
		Ctx = ctx;
		WorldEntity worldEntity = ctx.OwnerEntityHandle?.Entity;
		if (worldEntity == null || !((ObjectBase)worldEntity).Valid)
		{
			if (ConfigCache.TagRulesByTagId.Count > 0)
			{
				Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:本局玩家实体无效,Tag检测无法绑定", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		BaseTagComponent tagComponent = ((Entity)worldEntity).GetComponent<BaseTagComponent>();
		if (tagComponent == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:本局玩家实体缺少 BaseTagComponent,Tag检测无法绑定", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (ConfigCache.TagRulesByTagId.Count <= 0)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:已声明Tag检测,但计分组下无任何Tag检测行", new ReadOnlySpan<(string, object)>(("计分组Id", (object)ConfigCache.EffectiveGroupId)));
		}
		foreach (ITagTask item in NoLinq.OfType<ITagTask>((IEnumerable)NoLinq.Select<int, ITagTask>((IEnumerable<int>)ConfigCache.TagRulesByTagId.Keys, (Func<int, ITagTask>)((int tagId) => tagComponent.ListenForTagAddOrRemove(tagId, OnScoreTagSwitched)))))
		{
			TagTasks.Add(item);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("计分组Id", ConfigCache.EffectiveGroupId);
		buffer[1] = ("Tag监听条数", TagTasks.Count);
		instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:计分Tag检测已创建监听", (ReadOnlySpan<(string, object)>)buffer);
		CheckScoreTagSnapshot(tagComponent);
	}

	public void Tick(long nowMs)
	{
		TickContinuousRules(nowMs);
	}

	public void Unbind()
	{
		int count = TagTasks.Count;
		foreach (ITagTask tagTask in TagTasks)
		{
			tagTask.EndTask();
		}
		if (count > 0)
		{
			Log.Instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:计分Tag检测已移除监听", new ReadOnlySpan<(string, object)>(("Tag监听条数", (object)count)));
		}
		TagTasks.Clear();
		ActiveContinuousRules.Clear();
		ContinuousNextTriggerMs.Clear();
		ContinuousTickBuffer.Clear();
		Ctx = null;
	}

	private void CheckScoreTagSnapshot(BaseTagComponent tagComponent)
	{
		foreach (var (num2, list2) in ConfigCache.TagRulesByTagId)
		{
			if (!tagComponent.HasTag(num2))
			{
				continue;
			}
			foreach (MechaScoreRule item in list2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("ScoreId", item.ScoreId);
				buffer[1] = ("TagName", item.TagName ?? string.Empty);
				buffer[2] = ("TagId", num2);
				buffer[3] = ("加分类型", item.TagScoreType);
				instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:系统开启时玩家已持有计分Tag,计分Tag应由玩法过程中的行为产生", (ReadOnlySpan<(string, object)>)buffer);
				if (item.TagScoreType == EMechaScoreTagScoreType.Continuous)
				{
					UpdateContinuousRule(item, tagExist: true);
				}
			}
		}
	}

	private void OnScoreTagSwitched(int tagId, bool tagExist)
	{
		MechaScoreContext? ctx = Ctx;
		if (ctx == null || !ctx.IsRunning())
		{
			return;
		}
		List<MechaScoreRule> valueOrDefault = ConfigCache.TagRulesByTagId.GetValueOrDefault(tagId);
		if (valueOrDefault == null)
		{
			return;
		}
		foreach (MechaScoreRule item in valueOrDefault)
		{
			MechaScoreContext? ctx2 = Ctx;
			if (ctx2 == null || !ctx2.IsRunning())
			{
				break;
			}
			switch (item.TagScoreType)
			{
			case EMechaScoreTagScoreType.Once:
				if (tagExist)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("TagId", tagId);
					buffer2[1] = ("TagName", item.TagName ?? string.Empty);
					buffer2[2] = ("ScoreId", item.ScoreId);
					instance2.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:单次Tag命中计分", (ReadOnlySpan<(string, object)>)buffer2);
					Ctx.ReportHit(item);
					MechaScoreContext? ctx3 = Ctx;
					if (ctx3 == null || !ctx3.IsRunning())
					{
						return;
					}
				}
				break;
			case EMechaScoreTagScoreType.Continuous:
			{
				UpdateContinuousRule(item, tagExist);
				MechaScoreContext? ctx4 = Ctx;
				if (ctx4 == null || !ctx4.IsRunning())
				{
					return;
				}
				break;
			}
			default:
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ScoreId", item.ScoreId);
				buffer[1] = ("TagName", item.TagName ?? string.Empty);
				buffer[2] = ("加分类型", item.TagScoreType);
				instance.Error((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:错误的Tag计分类型", (ReadOnlySpan<(string, object)>)buffer);
				break;
			}
			}
		}
	}

	private void UpdateContinuousRule(MechaScoreRule rule, bool tagExist)
	{
		if (tagExist)
		{
			if (!ActiveContinuousRules.Contains(rule))
			{
				ActiveContinuousRules.Add(rule);
				ContinuousNextTriggerMs[rule.ScoreId] = (long)Time.Instance.FlowTime + rule.TriggerIntervalMs;
			}
		}
		else if (ActiveContinuousRules.Remove(rule))
		{
			ContinuousNextTriggerMs.Remove(rule.ScoreId);
			Ctx?.EndContinuousPerform(rule);
		}
	}

	private void TickContinuousRules(long nowMs)
	{
		if (ActiveContinuousRules.Count <= 0)
		{
			return;
		}
		ContinuousTickBuffer.Clear();
		ContinuousTickBuffer.AddRange(ActiveContinuousRules);
		for (int i = 0; i < ContinuousTickBuffer.Count; i++)
		{
			MechaScoreRule mechaScoreRule = ContinuousTickBuffer[i];
			MechaScoreContext? ctx = Ctx;
			if (ctx == null || !ctx.IsRunning())
			{
				return;
			}
			if (ActiveContinuousRules.Contains(mechaScoreRule) && ContinuousNextTriggerMs.TryGetValue(mechaScoreRule.ScoreId, out var value) && nowMs >= value)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("TagId", mechaScoreRule.TagId);
				buffer[1] = ("TagName", mechaScoreRule.TagName ?? string.Empty);
				buffer[2] = ("ScoreId", mechaScoreRule.ScoreId);
				instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:持续Tag命中计分", (ReadOnlySpan<(string, object)>)buffer);
				Ctx.ReportHit(mechaScoreRule);
				MechaScoreContext? ctx2 = Ctx;
				if (ctx2 == null || !ctx2.IsRunning())
				{
					return;
				}
				long num = value + mechaScoreRule.TriggerIntervalMs;
				if (num <= nowMs)
				{
					num = nowMs + mechaScoreRule.TriggerIntervalMs;
				}
				if (ActiveContinuousRules.Contains(mechaScoreRule))
				{
					ContinuousNextTriggerMs[mechaScoreRule.ScoreId] = num;
				}
			}
		}
		ContinuousTickBuffer.Clear();
	}
}
