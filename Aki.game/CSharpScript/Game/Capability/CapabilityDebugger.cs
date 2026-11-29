using System.Collections.Generic;

namespace CSharpScript.Game.Capability;

public class CapabilityDebugger
{
	private bool Enabled = true;

	private readonly List<ICapabilityDebugRecord> Records = new List<ICapabilityDebugRecord>();

	private int MaxRecords = 5000;

	private readonly Dictionary<string, ICapabilityDebugActiveSpan> OpenSpans = new Dictionary<string, ICapabilityDebugActiveSpan>();

	private readonly List<ICapabilityDebugActiveSpan> ClosedSpans = new List<ICapabilityDebugActiveSpan>();

	private int NextSeq = 1;

	public void SetEnabled(bool enabled)
	{
		Enabled = enabled;
	}

	public bool IsEnabled()
	{
		return Enabled;
	}

	public void SetMaxRecords(int n)
	{
		if (n > 0)
		{
			MaxRecords = n;
		}
	}

	public void Clear()
	{
		Records.Clear();
		ClosedSpans.Clear();
		OpenSpans.Clear();
		NextSeq = 1;
	}

	public void LogEvent(double time, Capability cap, CapabilityCommonDefine.ECapabilityDebugEvent @event, string? detail = null, double? durationMs = null)
	{
		if (Enabled)
		{
			CapabilityDebugRecord item = new CapabilityDebugRecord
			{
				Seq = NextSeq++,
				Time = time,
				Event = @event,
				CapabilityId = cap.GetCapabilityId(),
				GameObjectId = (cap.OwnerGameObject?.GetId() ?? ""),
				ClassName = cap.GetType().Name,
				Detail = detail,
				DurationMs = durationMs
			};
			Records.Add(item);
			if (Records.Count > MaxRecords)
			{
				Records.RemoveAt(0);
			}
		}
	}

	public void BeginActiveSpan(double time, Capability cap)
	{
		if (Enabled)
		{
			string capabilityId = cap.GetCapabilityId();
			if (!OpenSpans.ContainsKey(capabilityId))
			{
				CapabilityDebugActiveSpan value = new CapabilityDebugActiveSpan
				{
					CapabilityId = capabilityId,
					GameObjectId = (cap.OwnerGameObject?.GetId() ?? ""),
					ClassName = cap.GetType().Name,
					StartTime = time,
					EndTime = -1.0
				};
				OpenSpans[capabilityId] = value;
			}
		}
	}

	public void EndActiveSpan(double time, Capability cap)
	{
		if (!Enabled)
		{
			return;
		}
		string capabilityId = cap.GetCapabilityId();
		if (OpenSpans.TryGetValue(capabilityId, out ICapabilityDebugActiveSpan value))
		{
			value.EndTime = time;
			ClosedSpans.Add(value);
			OpenSpans.Remove(capabilityId);
			if (ClosedSpans.Count > MaxRecords)
			{
				ClosedSpans.RemoveAt(0);
			}
		}
	}

	public IReadOnlyList<ICapabilityDebugRecord> GetRecords()
	{
		return Records;
	}

	public IReadOnlyList<ICapabilityDebugActiveSpan> GetClosedSpans()
	{
		return ClosedSpans;
	}

	public IEnumerable<ICapabilityDebugActiveSpan> GetOpenSpans()
	{
		return OpenSpans.Values;
	}

	public List<ICapabilityDebugActiveSpan> QuerySpansInRange(float startTime, float endTime)
	{
		List<ICapabilityDebugActiveSpan> list = new List<ICapabilityDebugActiveSpan>();
		foreach (ICapabilityDebugActiveSpan closedSpan in ClosedSpans)
		{
			if (!(closedSpan.EndTime < (double)startTime) && !(closedSpan.StartTime > (double)endTime))
			{
				list.Add(closedSpan);
			}
		}
		foreach (ICapabilityDebugActiveSpan value in OpenSpans.Values)
		{
			if (!(value.StartTime > (double)endTime))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<ICapabilityDebugRecord> QueryRecordsInRange(float startTime, float endTime)
	{
		List<ICapabilityDebugRecord> list = new List<ICapabilityDebugRecord>();
		foreach (ICapabilityDebugRecord record in Records)
		{
			if (!(record.Time < (double)startTime) && !(record.Time > (double)endTime))
			{
				list.Add(record);
			}
		}
		return list;
	}

	public List<string> CollectAllCapabilityIds()
	{
		HashSet<string> hashSet = new HashSet<string>();
		List<string> list = new List<string>();
		foreach (ICapabilityDebugActiveSpan closedSpan in ClosedSpans)
		{
			if (!hashSet.Contains(closedSpan.CapabilityId))
			{
				hashSet.Add(closedSpan.CapabilityId);
				list.Add(closedSpan.CapabilityId);
			}
		}
		foreach (ICapabilityDebugActiveSpan value in OpenSpans.Values)
		{
			if (!hashSet.Contains(value.CapabilityId))
			{
				hashSet.Add(value.CapabilityId);
				list.Add(value.CapabilityId);
			}
		}
		foreach (ICapabilityDebugRecord record in Records)
		{
			if (!hashSet.Contains(record.CapabilityId))
			{
				hashSet.Add(record.CapabilityId);
				list.Add(record.CapabilityId);
			}
		}
		return list;
	}
}
