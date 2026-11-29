using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Qte;

public class QteSpineInfoProxy
{
	private const float PERCENT = 0.01f;

	private const float BLEND_OUT_TIME = 0.5f;

	public List<SpineDataProxy>? EndSpine;

	public List<SpineDataProxy>? FailSpine;

	public List<SpineDataProxy>? ProgressSpine;

	public List<QteProgressSpineSegmentProxy>? ProgressSpineSegments;

	public List<SpineDataProxy>? StartLoopSpines;

	public List<SpineDataProxy>? SuccessSpine;

	public List<string>? NiagaraParamNames;

	public bool WaitEndSpineFinish;

	private static List<SpineDataProxy> CreateSpineDataList(TArray<FSpineData>? config)
	{
		List<SpineDataProxy> list = new List<SpineDataProxy>();
		if (config == null)
		{
			return list;
		}
		for (int i = 0; i < config.Num(); i++)
		{
			FSpineData val = config.Get(i);
			SpineDataProxy spineDataProxy = new SpineDataProxy();
			spineDataProxy.Name = val.Name;
			spineDataProxy.NeedLoop = val.NeedLoop;
			list.Add(spineDataProxy);
		}
		return list;
	}

	private static List<QteProgressSpineSegmentProxy> CreateProgressSpineSegmentList(TArray<FQteProgressSpineSegment>? config)
	{
		List<QteProgressSpineSegmentProxy> list = new List<QteProgressSpineSegmentProxy>();
		if (config == null)
		{
			return list;
		}
		for (int i = 0; i < config.Num(); i++)
		{
			FQteProgressSpineSegment val = config.Get(i);
			QteProgressSpineSegmentProxy qteProgressSpineSegmentProxy = new QteProgressSpineSegmentProxy();
			qteProgressSpineSegmentProxy.Spines = CreateSpineDataList(val.Spines);
			if (qteProgressSpineSegmentProxy.Spines.Count != 0)
			{
				qteProgressSpineSegmentProxy.QteStartProgress = MathUtils.Instance.Clamp(val.QteStartPercent * 0.01f, 0f, 1f);
				qteProgressSpineSegmentProxy.QteEndProgress = MathUtils.Instance.Clamp(val.QteEndPercent * 0.01f, 0f, 1f);
				qteProgressSpineSegmentProxy.SpineStartProgress = MathUtils.Instance.Clamp(val.SpineStartPercent * 0.01f, 0f, 1f);
				qteProgressSpineSegmentProxy.SpineEndProgress = MathUtils.Instance.Clamp(val.SpineEndPercent * 0.01f, 0f, 1f);
				qteProgressSpineSegmentProxy.BlendInTime = Math.Max(val.BlendInTime, 0f);
				qteProgressSpineSegmentProxy.BlendOutTime = Math.Max(val.BlendOutTime, 0f);
				list.Add(qteProgressSpineSegmentProxy);
			}
		}
		return list;
	}

	public static QteSpineInfoProxy? CreateQteSpineInfo(FQteSpineInfo? config)
	{
		if ((UnrealScriptStructProxy)(object)config == (UnrealScriptStructProxy)null)
		{
			return null;
		}
		bool flag = false;
		QteSpineInfoProxy qteSpineInfoProxy = new QteSpineInfoProxy();
		qteSpineInfoProxy.StartLoopSpines = CreateSpineDataList(config.StartLoopSpines);
		if (qteSpineInfoProxy.StartLoopSpines.Count > 0)
		{
			flag = true;
		}
		qteSpineInfoProxy.ProgressSpine = CreateSpineDataList(config.ProgressSpine);
		if (qteSpineInfoProxy.ProgressSpine.Count > 0)
		{
			flag = true;
		}
		qteSpineInfoProxy.ProgressSpineSegments = CreateProgressSpineSegmentList(config.ProgressSpineSegments);
		if (qteSpineInfoProxy.ProgressSpineSegments.Count > 0)
		{
			flag = true;
		}
		else if (qteSpineInfoProxy.ProgressSpine.Count > 0)
		{
			int num = 1;
			List<QteProgressSpineSegmentProxy> list = new List<QteProgressSpineSegmentProxy>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<QteProgressSpineSegmentProxy> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = QteProgressSpineSegmentProxy.CreateLegacyProgressSegment(qteSpineInfoProxy.ProgressSpine);
			qteSpineInfoProxy.ProgressSpineSegments = list;
		}
		qteSpineInfoProxy.EndSpine = CreateSpineDataList(config.EndSpine);
		if (qteSpineInfoProxy.EndSpine.Count > 0)
		{
			flag = true;
		}
		qteSpineInfoProxy.SuccessSpine = CreateSpineDataList(config.SuccessSpine);
		if (qteSpineInfoProxy.SuccessSpine.Count > 0)
		{
			flag = true;
		}
		qteSpineInfoProxy.FailSpine = CreateSpineDataList(config.FailSpine);
		if (qteSpineInfoProxy.FailSpine.Count > 0)
		{
			flag = true;
		}
		qteSpineInfoProxy.WaitEndSpineFinish = config.WaitEndSpineFinish;
		qteSpineInfoProxy.NiagaraParamNames = new List<string>();
		for (int i = 0; i < config.NiagaraParamNames.Num(); i++)
		{
			string item = config.NiagaraParamNames.Get(i);
			qteSpineInfoProxy.NiagaraParamNames.Add(item);
			flag = true;
		}
		if (flag)
		{
			return qteSpineInfoProxy;
		}
		return null;
	}

	public List<SpineDataProxy>? GetProgressSpines()
	{
		List<SpineDataProxy> list = new List<SpineDataProxy>();
		if (ProgressSpine != null)
		{
			list.AddRange(ProgressSpine);
		}
		if (ProgressSpineSegments != null)
		{
			foreach (QteProgressSpineSegmentProxy progressSpineSegment in ProgressSpineSegments)
			{
				list.AddRange(progressSpineSegment.Spines);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list;
	}

	public List<SpineDataProxy>? GetSuccessResultSpine()
	{
		if (SuccessSpine != null && SuccessSpine.Count > 0)
		{
			return SuccessSpine;
		}
		if (EndSpine != null && EndSpine.Count > 0)
		{
			return EndSpine;
		}
		return null;
	}

	public List<SpineDataProxy>? GetFailResultSpine()
	{
		if (FailSpine != null && FailSpine.Count > 0)
		{
			return FailSpine;
		}
		if (EndSpine != null && EndSpine.Count > 0)
		{
			return EndSpine;
		}
		return null;
	}
}
