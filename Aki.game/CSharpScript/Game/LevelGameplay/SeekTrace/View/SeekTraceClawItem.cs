using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace.View;

public class SeekTraceClawItem : UiPanelBase
{
	public enum EComponentType
	{
		Line1Texture,
		Line2Texture,
		IconTexture,
		BackgroundTexture
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		string resourceId = "TraceClawType3Icon";
		string resourceId2 = "TraceClawType3Bg";
		ETraceTracingImageType iconType = SeekTraceModel.Instance.IconType;
		if ((int)iconType != 1)
		{
			if ((int)iconType == 2)
			{
				resourceId = "TraceClawType2Icon";
				resourceId2 = "TraceClawType2Bg";
			}
		}
		else
		{
			resourceId = "TraceClawType1Icon";
			resourceId2 = "TraceClawType1Bg";
		}
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId), GetTexture(2));
		SetTextureByPath(UiResourceConfig.Instance.GetResourcePath(resourceId2), GetTexture(3));
	}
}
