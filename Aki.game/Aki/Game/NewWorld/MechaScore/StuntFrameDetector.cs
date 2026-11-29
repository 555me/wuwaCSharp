using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.NewWorld.MechaScore;

internal sealed class StuntFrameDetector : IMechaScoreDetector
{
	private readonly MechaScoreConfigCache ConfigCache;

	private MechaScoreContext? Ctx;

	private bool IsBound;

	public bool IsDeclared { get; }

	public StuntFrameDetector(bool declared, MechaScoreConfigCache configCache)
	{
		IsDeclared = declared;
		ConfigCache = configCache;
	}

	public void Bind(MechaScoreContext ctx)
	{
		if (IsDeclared)
		{
			Ctx = ctx;
			if (ConfigCache.StuntRulesByFrameEventId.Count <= 0)
			{
				Log.Instance.Warn((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:已声明特技动作检测,但计分组下无任何特技帧事件行", new ReadOnlySpan<(string, object)>(("计分组Id", (object)ConfigCache.EffectiveGroupId)));
				return;
			}
			EventSystem.Instance.Add<int, int>(EEventName.OnMechaScoreFrameEvent, OnFrameEventTriggered);
			IsBound = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("计分组Id", ConfigCache.EffectiveGroupId);
			buffer[1] = ("特技帧事件行数", ConfigCache.StuntRulesByFrameEventId.Count);
			instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:特技帧事件检测已创建监听", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void Tick(long nowMs)
	{
	}

	public void Unbind()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnMechaScoreFrameEvent, OnFrameEventTriggered);
		if (IsBound)
		{
			IsBound = false;
			Log.Instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:特技帧事件检测已移除监听", default(ReadOnlySpan<(string, object)>));
		}
		Ctx = null;
	}

	private void OnFrameEventTriggered(int frameEventId, int triggerEntityId)
	{
		MechaScoreContext? ctx = Ctx;
		if (ctx == null || !ctx.IsRunning())
		{
			return;
		}
		int num = Ctx.OwnerEntityHandle?.Id ?? 0;
		if (num != 0 && triggerEntityId == num)
		{
			MechaScoreRule valueOrDefault = ConfigCache.StuntRulesByFrameEventId.GetValueOrDefault(frameEventId);
			if (valueOrDefault != null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("FrameEventId", frameEventId);
				buffer[1] = ("触发实体Id", triggerEntityId);
				buffer[2] = ("ScoreId", valueOrDefault.ScoreId);
				instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:特技帧事件命中计分", (ReadOnlySpan<(string, object)>)buffer);
				Ctx.ReportHit(valueOrDefault);
			}
		}
	}
}
