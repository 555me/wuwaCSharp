using System;
using System.Collections.Generic;
using Aki.Protocol;
using Google.Protobuf;

namespace Aki.Game.NewWorld.MechaScore;

internal sealed class MechaScoreReporter(long owningTreeIncId, int owningNodeId, int owningTreeOwnerId, Func<int> localEstimatedTotalGetter)
{
	private const int REPORT_MERGE_MAX_COUNT = 5;

	private const long REPORT_MERGE_WINDOW_MS = 500L;

	private readonly Func<int> LocalEstimatedTotalGetter = localEstimatedTotalGetter;

	private readonly int OwningNodeId = owningNodeId;

	private readonly long OwningTreeIncId = owningTreeIncId;

	private readonly int OwningTreeOwnerId = owningTreeOwnerId;

	private readonly List<MechaScoreHit> ReportQueue = new List<MechaScoreHit>();

	private long ReportWindowDeadlineMs;

	public void Enqueue(MechaScoreHit hit)
	{
		ReportQueue.Add(hit);
		if (ReportWindowDeadlineMs <= 0)
		{
			ReportWindowDeadlineMs = (long)Time.Instance.FlowTime + 500;
		}
		if (ReportQueue.Count >= 5)
		{
			Flush();
		}
	}

	public void Tick(long nowMs)
	{
		if (ReportWindowDeadlineMs > 0 && nowMs >= ReportWindowDeadlineMs)
		{
			Flush();
		}
	}

	public void Flush()
	{
		if (ReportQueue.Count <= 0)
		{
			ReportWindowDeadlineMs = 0L;
			return;
		}
		MechaScoreReportPush val = MechaScoreReportPush.Create();
		val.TreeOwnerId = OwningTreeOwnerId;
		val.TreeIncId = OwningTreeIncId;
		val.NodeId = OwningNodeId;
		foreach (MechaScoreHit item in ReportQueue)
		{
			MechaScoreGroupPb val2 = MechaScoreGroupPb.Create();
			val2.GroupId = item.GroupId;
			val2.Score = item.Score;
			val.ScoreGroupInfo.Add(val2);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("GroupId", item.GroupId);
			buffer[1] = ("Score", item.Score);
			instance.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:上报明细", (ReadOnlySpan<(string, object)>)buffer);
		}
		Net.Instance.Send((EPushMessageId)15896, (IMessage)(object)val);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
		buffer2[0] = ("TreeOwnerId", OwningTreeOwnerId);
		buffer2[1] = ("TreeIncId", OwningTreeIncId);
		buffer2[2] = ("NodeId", OwningNodeId);
		buffer2[3] = ("命中条数", ReportQueue.Count);
		buffer2[4] = ("本地累计分", LocalEstimatedTotalGetter());
		instance2.Info((ELogModule)357, (ELogAuthor)80, "[MechaScore]机甲赛道计分:上报队列已发送", (ReadOnlySpan<(string, object)>)buffer2);
		ReportQueue.Clear();
		ReportWindowDeadlineMs = 0L;
	}
}
