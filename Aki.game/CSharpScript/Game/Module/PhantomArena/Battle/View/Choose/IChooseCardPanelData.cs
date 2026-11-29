using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Battle.View.Choose;

public interface IChooseCardPanelData
{
	Func<List<int>, UniTask> ConfirmFunc { get; set; }

	int LimitCount { get; set; }

	List<PhantomCardData> CardDataList { get; set; }

	Nullable GuideType { get; set; }
}
