using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Discard;

public interface IDiscardCardPanelData
{
	Func<List<int>, UniTask> ConfirmFunc { get; set; }

	int LimitCount { get; set; }

	List<PhantomCardData> CardDataList { get; set; }

	string TitleTips { get; set; }

	string SelectedTips { get; set; }

	Nullable GuideType { get; set; }
}
