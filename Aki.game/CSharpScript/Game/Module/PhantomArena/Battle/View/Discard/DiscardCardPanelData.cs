using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Discard;

public class DiscardCardPanelData : IDiscardCardPanelData
{
	public Func<List<int>, UniTask> ConfirmFunc { get; set; }

	public int LimitCount { get; set; }

	public List<PhantomCardData> CardDataList { get; set; }

	public string TitleTips { get; set; }

	public string SelectedTips { get; set; }

	public Nullable GuideType { get; set; }
}
