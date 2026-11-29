using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeGeneralObtainView(UiViewInfo info) : RoverlikeActionViewBase(info)
{
	private class EComponents
	{
		public const int BtnClose = 0;

		public const int TxtTitle = 1;

		public const int Layout = 2;

		public const int ItemBlessTemplate = 3;

		public const int ItemReinforcementTemplate = 4;

		public const int ItemPropTemplate = 5;

		public const int TexBg = 6;

		public const int SpriteDecoration1 = 7;

		public const int SpriteDecoration2 = 8;

		public const int SpriteDecoration3 = 9;
	}

	private enum ETemplateIndex
	{
		Bless,
		Prop,
		Reinforcement
	}

	private enum EObtainSequence
	{
		Get,
		Lose
	}

	private class AttributeGridData : MultiTemplateGridDataBase<IRoverlikeBlessingItemData, RoverlikeBlessingCardItem>
	{
		public override int GetTemplateIndex()
		{
			return 0;
		}

		public override RoverlikeBlessingCardItem CreateProxy()
		{
			return new RoverlikeBlessingCardItem();
		}
	}

	private class PropGridData : MultiTemplateGridDataBase<IRoverlikePropItemData, RoverlikePropCardItem>
	{
		public override int GetTemplateIndex()
		{
			return 1;
		}

		public override RoverlikePropCardItem CreateProxy()
		{
			return new RoverlikePropCardItem();
		}
	}

	private class ReinforcementGridData : MultiTemplateGridDataBase<IRoverlikeReinforcementItemData, RoverlikeReinforcementCardItem>
	{
		public override int GetTemplateIndex()
		{
			return 2;
		}

		public override RoverlikeReinforcementCardItem CreateProxy()
		{
			return new RoverlikeReinforcementCardItem();
		}
	}

	private MultiTemplateComponent? MultiList;

	private readonly List<IMultiTemplateGridData> ScrollDataList = new List<IMultiTemplateGridData>();

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnCloseClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Dictionary<int, UUIItem> templateItems = new Dictionary<int, UUIItem>
		{
			[0] = GetItem(3),
			[2] = GetItem(4),
			[1] = GetItem(5)
		};
		MultiList = new MultiTemplateComponent(GetItem(2), templateItems);
		RefreshObtainList(isFirst: false);
	}

	private List<IMultiTemplateGridData> BuildDataList(List<RoverlikeGainEntry> entries)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (RoverlikeGainEntry entry in entries)
		{
			RoverRogueGainDataType type = entry.Type;
			switch (type - 1)
			{
			case 0:
			{
				RoverlikeBlessingItemData data3 = new RoverlikeBlessingItemData
				{
					BlessId = entry.ConfigId,
					IncId = entry.IncId,
					AllowToggleInteract = false
				};
				AttributeGridData attributeGridData = new AttributeGridData();
				attributeGridData.Data = data3;
				list.Add(attributeGridData);
				break;
			}
			case 1:
			{
				RoverlikeReinforcementItemData data2 = new RoverlikeReinforcementItemData
				{
					ConfigId = entry.ConfigId,
					IncId = entry.IncId,
					AllowToggleInteract = false
				};
				ReinforcementGridData reinforcementGridData = new ReinforcementGridData();
				reinforcementGridData.Data = data2;
				list.Add(reinforcementGridData);
				break;
			}
			case 3:
			{
				RoverlikePropItemData data = new RoverlikePropItemData
				{
					ConfigId = entry.ConfigId,
					IncId = entry.IncId,
					IsInGame = true
				};
				PropGridData propGridData = new PropGridData();
				propGridData.Data = data;
				list.Add(propGridData);
				break;
			}
			default:
				Log.Instance.Error((ELogModule)342, (ELogAuthor)38, "[俯视角肉鸽] 通用获得界面不支持该类型Entry", new ReadOnlySpan<(string, object)>(("Type", (object)entry.Type)));
				break;
			}
		}
		return list;
	}

	public void RefreshObtainList(bool isFirst = true)
	{
		IRoverlikeGeneralObtainParam roverlikeGeneralObtainParam = RoverlikeModel.Instance.ActionData.PopObtainParam();
		if (roverlikeGeneralObtainParam == null)
		{
			CloseMe();
			return;
		}
		ScrollDataList.Clear();
		ScrollDataList.AddRange(BuildDataList(roverlikeGeneralObtainParam.Entries));
		RefreshAnim(roverlikeGeneralObtainParam.IsLose);
		MultiList?.RefreshByData(ScrollDataList, playGridAnim: true);
		RefreshStyle(roverlikeGeneralObtainParam.IsLose);
		RefreshTitle(roverlikeGeneralObtainParam.IsLose, roverlikeGeneralObtainParam.Entries);
		if (isFirst)
		{
			PlayObtainTransition(roverlikeGeneralObtainParam.IsLose);
		}
		else
		{
			UiViewSequence.StartSequenceName = (roverlikeGeneralObtainParam.IsLose ? "StartLose" : "StartGet");
		}
	}

	private void PlayObtainTransition(bool isLose)
	{
		PlayOrReplaySequence(isLose ? "Lose" : "Get");
	}

	private void RefreshStyle(bool isLose)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(6);
		bool flag = isLose;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		UUISprite sprite = GetSprite(7);
		bool flag2 = isLose;
		val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag2, ref val);
		UUISprite sprite2 = GetSprite(8);
		bool flag3 = isLose;
		val = ((UUIItem)sprite2).changeColor;
		((UUIItem)sprite2).SetChangeColor(flag3, ref val);
		UUISprite sprite3 = GetSprite(9);
		bool flag4 = isLose;
		val = ((UUIItem)sprite3).changeColor;
		((UUIItem)sprite3).SetChangeColor(flag4, ref val);
		UUIText text = GetText(1);
		bool flag5 = isLose;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag5, ref val);
	}

	private void RefreshTitle(bool isLose, List<RoverlikeGainEntry> entries)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		string textStringId = "";
		RoverRogueGainDataType type = entries[0].Type;
		switch (type - 1)
		{
		case 0:
			textStringId = (isLose ? "RoverRogue_HintLoseBlessing" : "RoverRogue_HintGetBlessing");
			break;
		case 1:
			textStringId = (isLose ? "RoverRogue_HintLoseHint" : "RoverRogue_HintGetHint");
			break;
		case 3:
			textStringId = (isLose ? "RoverRogue_HintLoseItem" : "RoverRogue_HintGetItem");
			break;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
	}

	private void RefreshAnim(bool isLose)
	{
		UUIInturnAnimController val = MultiList?.GetUiAnimController();
		if (val != null)
		{
			val.AnimName = (isLose ? "Start2" : "Start");
			val.PlayFromIndex = 0;
		}
	}

	private void OnBtnCloseClick()
	{
		RefreshObtainList();
	}
}
