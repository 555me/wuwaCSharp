using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

internal class MonsterHandBookMonsterItem : LoopScrollMediumItemGrid<int>
{
	public int HandBookId;

	private bool IsLock = true;

	public Action<UUIExtendToggle, int, bool>? OnClickCallBack;

	protected override void OnStart()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	protected override void OnRefresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		HandBookId = data;
		SetSelected(isSelected);
		Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(HandBookId);
		if (!monsterInfoConfig.HasValue)
		{
			return;
		}
		Nullable monsterHandBookConfigById = HandBookConfig.Instance.GetMonsterHandBookConfigById(HandBookId);
		MonsterInfo value;
		if (monsterHandBookConfigById.HasValue)
		{
			MonsterHandBook valueOrDefault = monsterHandBookConfigById.GetValueOrDefault();
			if (valueOrDefault.DefaultUnlock)
			{
				IsLock = false;
				PhantomMediumItemGrid phantomMediumItemGrid = new PhantomMediumItemGrid
				{
					Data = HandBookId
				};
				value = monsterInfoConfig.Value;
				phantomMediumItemGrid.MonsterId = value.Id;
				value = monsterInfoConfig.Value;
				phantomMediumItemGrid.BottomTextId = value.Name;
				PhantomMediumItemGrid parameters = phantomMediumItemGrid;
				Apply(parameters);
				return;
			}
		}
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Monster, HandBookId);
		bool flag = !(handBookInfo?.IsRead ?? false);
		IsLock = handBookInfo == null;
		PhantomMediumItemGrid phantomMediumItemGrid2 = new PhantomMediumItemGrid
		{
			Data = HandBookId
		};
		int? monsterId;
		if (!IsLock)
		{
			value = monsterInfoConfig.Value;
			monsterId = value.Id;
		}
		else
		{
			monsterId = null;
		}
		phantomMediumItemGrid2.MonsterId = monsterId;
		phantomMediumItemGrid2.IsNewVisible = !IsLock && flag;
		phantomMediumItemGrid2.IsPhantomLock = IsLock;
		string bottomTextId;
		if (!IsLock)
		{
			value = monsterInfoConfig.Value;
			bottomTextId = value.Name;
		}
		else
		{
			bottomTextId = "Text_UnDiscovered_Text";
		}
		phantomMediumItemGrid2.BottomTextId = bottomTextId;
		PhantomMediumItemGrid parameters2 = phantomMediumItemGrid2;
		Apply(parameters2);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
		if (fireEvent)
		{
			OnExtendToggleStateChanged((EToggleState)1);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickCallBack?.Invoke(GetItemGridExtendToggle(), HandBookId, IsLock);
		}
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		if (type == EHandBookTabType.Monster && id == HandBookId)
		{
			SetNewVisible(false);
		}
	}
}
