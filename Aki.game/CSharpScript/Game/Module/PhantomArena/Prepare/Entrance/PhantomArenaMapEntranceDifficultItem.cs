using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

internal class PhantomArenaMapEntranceDifficultItem : GridProxyAbstract<int>
{
	private static class EComponents
	{
		public const int Toggle = 0;

		public const int TexRome = 1;

		public const int Done = 2;
	}

	private int Difficult;

	public Action<int>? SelectCallBack;

	public Func<int>? GetCurrentMapId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickItem)) };
	}

	private void OnClickItem(EToggleState toggleState)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GetExtendToggle(0).GetToggleState() != 0)
		{
			SelectCallBack?.Invoke(Difficult);
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
	}

	protected override void OnStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => ScrollViewDelegate?.GetSelectedGridIndex() != GridIndex));
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		Difficult = data;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(PhantomArenaDefine.difficultNumTextures[data]);
		TrySetTextureByPath(resourcePath, GetTexture(1));
		int? num = GetCurrentMapId?.Invoke();
		bool uIActive = num.HasValue && PhantomArenaModel.Instance.GetPermanentIsDifficultCompleted(num.Value, Difficult);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	public override object? GetKey(int data, int displayIndex)
	{
		return Difficult;
	}
}
