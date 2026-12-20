using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot;

public class PlotRenderConfigAssistant
{
	private const string SEQ_POST_END_PATH = "/Game/Aki/Sequence/TAAssets/DataAsset/DA_SeqPost_End.DA_SeqPost_End";

	private string CurrentPath = "/Game/Aki/Sequence/TAAssets/DataAsset/DA_SeqPost_End.DA_SeqPost_End";

	private readonly Dictionary<string, UKuroSeqPostParameter> CachedParameters = new Dictionary<string, UKuroSeqPostParameter>();

	public void Init()
	{
		CurrentPath = "/Game/Aki/Sequence/TAAssets/DataAsset/DA_SeqPost_End.DA_SeqPost_End";
	}

	public void OnPlotModeChanged(EPlotLevel? plotLevel, IPlotRenderConfig? renderConfig)
	{
		bool flag;
		if (plotLevel.HasValue)
		{
			EPlotLevel valueOrDefault = plotLevel.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 1u)
			{
				flag = true;
				goto IL_001d;
			}
		}
		flag = false;
		goto IL_001d;
		IL_001d:
		string text;
		if (flag)
		{
			text = ((renderConfig != null) ? renderConfig.RenderDa : null);
		}
		else
		{
			text = null;
		}
		ApplyPath(string.IsNullOrEmpty(text) ? "/Game/Aki/Sequence/TAAssets/DataAsset/DA_SeqPost_End.DA_SeqPost_End" : text);
	}

	public void OnPlotEnd()
	{
		ApplyPath("/Game/Aki/Sequence/TAAssets/DataAsset/DA_SeqPost_End.DA_SeqPost_End");
	}

	public void Clear()
	{
		CurrentPath = string.Empty;
		CachedParameters.Clear();
	}

	private void ApplyPath(string desiredPath)
	{
		if (!(CurrentPath == string.Empty) && !(desiredPath == CurrentPath))
		{
			CurrentPath = desiredPath;
			TryApplySeqPost(desiredPath);
		}
	}

	private void TryApplySeqPost(string path)
	{
		if (CachedParameters.TryGetValue(path, out UKuroSeqPostParameter value) && ((UnrealObject)value).IsValid())
		{
			ApplySeqPost(value, path);
			return;
		}
		CachedParameters.Remove(path);
		ResourceSystem.Instance.LoadAsync<UKuroSeqPostParameter>(path, (Action<UKuroSeqPostParameter, string>)((UKuroSeqPostParameter? seqPostParameter, string loadedPath) =>
		{
			if (seqPostParameter == null || !((UnrealObject)seqPostParameter).IsValid())
			{
				Log.Instance.Error((ELogModule)115, (ELogAuthor)120, "加载剧情SeqPost参数失败", new ReadOnlySpan<(string, object)>(("path", (object)loadedPath)));
			}
			else
			{
				CachedParameters[path] = seqPostParameter;
				if (!(path != CurrentPath))
				{
					ApplySeqPost(seqPostParameter, path);
				}
			}
		}), 100, "js_undefined");
	}

	private void ApplySeqPost(UKuroSeqPostParameter seqPostParameter, string path)
	{
		UWorld world = GlobalData.World;
		if (world == null || !((UnrealObject)world).IsValid())
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)120, "World无效，跳过SetKuroSeqPost", new ReadOnlySpan<(string, object)>(("path", (object)path)));
			return;
		}
		UKuroGISystem.SetKuroSeqPost(world, seqPostParameter);
		Log.Instance.Info((ELogModule)115, (ELogAuthor)120, "执行SetKuroSeqPost成功", new ReadOnlySpan<(string, object)>(("path", (object)path)));
	}
}
