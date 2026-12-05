using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Choose;

public class ChooseCardPanelData : IChooseCardPanelData
{
	public Func<List<int>, UniTask> ConfirmFunc { get; set; }

	public int LimitCount { get; set; }

	public List<PhantomCardData> CardDataList { get; set; }

	public Nullable GuideType { get; set; }
}
