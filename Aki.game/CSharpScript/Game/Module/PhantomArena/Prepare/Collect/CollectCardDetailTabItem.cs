using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectCardDetailTabItem : GridProxyAbstract<CollectCardDetailViewTabData>
{
	private static class ETabComponents
	{
		public const int ItemToggle = 0;

		public const int NameText = 1;
	}

	private CollectCardDetailViewTabData Data;

	public Action<ECollectCardDetailViewTab> CallbackOnClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnItemToggleStateChange)) };
	}

	private void OnItemToggleStateChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			CallbackOnClick?.Invoke(Data.Index);
		}
	}

	public override void Refresh(CollectCardDetailViewTabData data, bool isSelected, int gridIndex)
	{
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameId);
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

	public override object GetKey(CollectCardDetailViewTabData data, int displayIndex)
	{
		return data.Index;
	}
}
