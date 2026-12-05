using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffMainConclusionInfo : GridProxyAbstract<int>
{
	private static class EDefine
	{
		public const int TxtTitle = 0;

		public const int TxtInfo = 1;

		public const int PanelHorizontal = 2;

		public const int ClueItem = 3;
	}

	protected SheriffMainProxy Proxy;

	private GenericLayout<SheriffConclusionClueInfo, int>? ClueLayout;

	public SheriffMainConclusionInfo(SheriffMainProxy proxy)
	{
		Proxy = proxy;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ClueLayout = new GenericLayout<SheriffConclusionClueInfo, int>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateClueInfoItem);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		SheriffQuestionCsv value = SheriffConfig.Instance.GetQuestionById(data).Value;
		string conclusionKey = Proxy.GetConclusionKey(data);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey($"ReasoningQuestion_{value.Id}_QuestionDesc");
		int num = Proxy.GetQuestionList().IndexOf(data);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), $"Inference_Desc_{27 + num}", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), conclusionKey);
		List<int> clueRecords = Proxy.GetClueRecords(num);
		ClueLayout.RefreshByData(clueRecords, null, playGridAnim: true);
	}

	private SheriffConclusionClueInfo CreateClueInfoItem()
	{
		return new SheriffConclusionClueInfo();
	}
}
