using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnrealEngine;

public class GamepadPsFeedbackData
{
	public class FeedbackInfo
	{
		public EGamepadPsFeedbackReason Reason { get; set; }

		public ETriggerEffectSide Mode
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public string Path { get; set; }

		public FeedbackInfo(EGamepadPsFeedbackReason reason, ETriggerEffectSide mode, string path)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Reason = reason;
			Mode = mode;
			Path = path;
		}
	}

	private readonly SortedDictionary<EGamepadPsFeedbackReason, FeedbackInfo> FeedbackReasonSet = new SortedDictionary<EGamepadPsFeedbackReason, FeedbackInfo>();

	public void AddFeedbackReason(EGamepadPsFeedbackReason reason, ETriggerEffectSide mode, string path)
	{
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		if (!FeedbackReasonSet.TryGetValue(reason, out FeedbackInfo value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("reason", reason.ToString());
			buffer[1] = ("mode", ((object)mode/*cast due to constrained. prefix*/).ToString());
			buffer[2] = ("path", path);
			instance.Info((ELogModule)286, (ELogAuthor)10, "添加Ps5手柄高级震动", (ReadOnlySpan<(string, object)>)buffer);
			value = new FeedbackInfo(reason, mode, path);
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("reason", reason.ToString());
			buffer2[1] = ("mode", ((object)mode/*cast due to constrained. prefix*/).ToString());
			buffer2[2] = ("path", path);
			instance2.Info((ELogModule)286, (ELogAuthor)10, "刷新Ps5手柄高级震动", (ReadOnlySpan<(string, object)>)buffer2);
			value.Mode = mode;
			value.Path = path;
		}
		FeedbackReasonSet[reason] = value;
	}

	public bool RemoveFeedbackReason(EGamepadPsFeedbackReason reason)
	{
		bool flag = FeedbackReasonSet.Remove(reason);
		if (flag)
		{
			Log.Instance.Info((ELogModule)286, (ELogAuthor)10, "移除Ps5手柄高级震动", new ReadOnlySpan<(string, object)>(("reason", (object)reason.ToString())));
		}
		return flag;
	}

	public void ClearFeedbackReason()
	{
		Log.Instance.Info((ELogModule)286, (ELogAuthor)10, "清除Ps5手柄高级震动", default(ReadOnlySpan<(string, object)>));
		FeedbackReasonSet.Clear();
	}

	public FeedbackInfo? GetLastFeedbackInfo()
	{
		if (FeedbackReasonSet.Count <= 0)
		{
			return null;
		}
		FeedbackInfo result = null;
		foreach (FeedbackInfo value in FeedbackReasonSet.Values)
		{
			result = value;
		}
		return result;
	}
}
