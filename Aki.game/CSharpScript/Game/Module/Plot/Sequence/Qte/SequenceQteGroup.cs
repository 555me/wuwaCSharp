using System.Collections.Generic;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class SequenceQteGroup : SequenceQteHandleBase<CommonQteGroupContext>
{
	private const int PAUSED_TIME_BUFFER = 50;

	private readonly Dictionary<int, MovieSceneSubQteParamsProxy> SubQteParamsMap = new Dictionary<int, MovieSceneSubQteParamsProxy>();

	private int PauseTimeCheck = 50;

	private readonly Dictionary<int, double> CacheIntervalCheckProgressMap = new Dictionary<int, double>();

	public SequenceQteGroup(SequenceQteManager qteManager, CommonQteGroupContext context)
		: base(qteManager, context)
	{
		if (Context.ContextMap == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CommonQteContextBase> item in Context.ContextMap)
		{
			CommonQteContextBase value = item.Value;
			value.SuccessCallback = OnSubQteSucceed;
			value.FailCallback = OnSubQteFailed;
		}
	}

	public override void OnBegin()
	{
		base.OnBegin();
		MarkSequenceQtePending = true;
	}

	public override void OnFinish()
	{
		base.OnFinish();
		CacheIntervalCheckProgressMap.Clear();
	}

	protected override void OnReceiveTick(float delta)
	{
		if (Context.ContextMap == null || Context.MainQteContext == null || Context.ContextMap.Count == 0)
		{
			return;
		}
		PauseTimeCheck += (int)delta;
		bool flag = PauseTimeCheck >= 50;
		if (flag)
		{
			PauseTimeCheck = 0;
		}
		double num = 0.0;
		foreach (KeyValuePair<int, CommonQteContextBase> item in Context.ContextMap)
		{
			CommonQteContextBase value = item.Value;
			if (value.Type == ECommonQteContextType.SingleButtonContinuousClick)
			{
				if (flag)
				{
					CacheIntervalCheckProgressMap[value.HandleId] = value.GetProgress();
					num += (double)value.GetProgress();
				}
				else
				{
					num += (CacheIntervalCheckProgressMap.TryGetValue(value.HandleId, out var value2) ? value2 : 0.0);
				}
			}
			else
			{
				num = ((value.Type != ECommonQteContextType.SingleButtonLongPress) ? (num + (double)(value.IsSuccess() ? 100 : 0)) : (num + (double)value.GetProgress()));
			}
		}
		Progress = (float)MathUtils.Instance.Clamp(num / (double)Context.ContextMap.Count * 0.009999999776482582, 0.0, 1.0);
	}

	public void SetSubQteParams(List<MovieSceneSubQteParamsProxy>? parameters)
	{
		if (parameters == null)
		{
			return;
		}
		foreach (MovieSceneSubQteParamsProxy parameter in parameters)
		{
			SubQteParamsMap[parameter.SubQteId] = parameter;
		}
	}

	private void OnSubQteSucceed(CommonQteContextBase? context)
	{
		PlaySubResultSpine(context, isSuccess: true);
	}

	private void OnSubQteFailed(CommonQteContextBase? context)
	{
		PlaySubResultSpine(context, isSuccess: false);
	}

	private void PlaySubResultSpine(CommonQteContextBase? context, bool isSuccess)
	{
		if (context != null && SubQteParamsMap.TryGetValue(context.QteId, out MovieSceneSubQteParamsProxy value))
		{
			QteSpineInfoProxy spineInfo = value.SpineInfo;
			if (spineInfo != null)
			{
				PlayResultSpine(isSuccess, spineInfo);
			}
		}
	}
}
