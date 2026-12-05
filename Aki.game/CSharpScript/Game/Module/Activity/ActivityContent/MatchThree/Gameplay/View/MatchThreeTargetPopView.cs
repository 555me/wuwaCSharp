using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Goals;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;

public class MatchThreeTargetPopView : UiViewBase
{
	private enum EComponent
	{
		TxtTargetNum
	}

	private MatchThreeTargetPopParam? Parameter;

	public MatchThreeTargetPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Parameter = OpenParam as MatchThreeTargetPopParam;
		IReadOnlyList<LevelGoal> readOnlyList = Parameter?.Goals;
		LevelGoal levelGoal = ((readOnlyList != null && readOnlyList.Count > 0) ? readOnlyList[0] : null);
		UUIText text = GetText(0);
		if (levelGoal == null)
		{
			if (text != null)
			{
				text.ShowTextNew(EMatchThreeTextId.TargetNone.ToEnumString());
			}
		}
		else if (levelGoal is ReachScoreGoal)
		{
			LguiUtil.Instance.TrySetLocalTextNew(text, EMatchThreeTextId.TargetScore.ToEnumString(), new _003C_003Ez__ReadOnlySingleElementList<object>(levelGoal.Target));
		}
		else if (levelGoal is ClearTypeCountGoal)
		{
			EMatchThreeTextId value;
			switch (((ClearTypeCountGoal)levelGoal).TargetType)
			{
			case EPieceType.Charger:
				value = EMatchThreeTextId.TargetCharger;
				break;
			case EPieceType.Hourglass:
				value = EMatchThreeTextId.TargetHourglass;
				break;
			default:
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
				return;
			}
			LguiUtil.Instance.TrySetLocalTextNew(text, value.ToEnumString(), new _003C_003Ez__ReadOnlySingleElementList<object>(levelGoal.Target));
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	protected override void OnFinishShow()
	{
		CloseMe();
	}

	protected override void OnAfterDestroy()
	{
		Parameter?.OnClosed();
		Parameter = null;
	}
}
