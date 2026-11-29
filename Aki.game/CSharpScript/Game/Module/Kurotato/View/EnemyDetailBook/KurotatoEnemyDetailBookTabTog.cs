using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;

public class KurotatoEnemyDetailBookTabTog : GridProxyAbstract<EKurotatoEnemyDetailBookTabAllOrWave>
{
	private class ETabItemComponent
	{
		public const int TogSelf = 0;

		public const int TextTitle = 1;

		public const int RedDot = 2;
	}

	public EKurotatoEnemyDetailBookTabAllOrWave? Data;

	public Action<EKurotatoEnemyDetailBookTabAllOrWave>? OnTogClickCallBack;

	public Func<int, bool>? CanExecuteChangeFunc;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => CanExecuteChangeFunc == null || CanExecuteChangeFunc(GridIndex)));
	}

	private void OnTogClick(EToggleState state)
	{
		if (Data.HasValue)
		{
			OnTogClickCallBack?.Invoke(Data.Value);
		}
	}

	public override void Refresh(EKurotatoEnemyDetailBookTabAllOrWave data, bool isSelected, int gridIndex)
	{
		Data = data;
		string textStringId = ((data == EKurotatoEnemyDetailBookTabAllOrWave.All) ? "Survivor_Monster_Type" : "Survivor_Monster_Wave");
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}
}
