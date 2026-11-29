using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;

public class SurvivorsRogueCommandEvolve : SurvivorsRogueCommandBase
{
	public SurvivorsRogueCommandEvolve(ESurvivorsRogueCommandType type)
		: base(type)
	{
	}

	public override string ToString()
	{
		return $"[Evolve] Count: {GetEvolveData().Count}";
	}

	protected override void OnStartExecute()
	{
		OpenView(EUiViewName.SurvivorsRogueEvolveView, isMultipleView: true);
	}

	private IList<SurvivorsGainData> GetEvolveData()
	{
		return (IList<SurvivorsGainData>)Data.EvolveView.SurvivorsGainDatas;
	}

	protected override void OnUpdate()
	{
	}

	protected override void Back2Fore()
	{
	}

	protected override void Fore2Back()
	{
	}

	protected override void OnExecute()
	{
	}

	protected override void OnFinish()
	{
		RequestCommand(new int[1]);
	}

	protected override void OnDelete()
	{
	}

	public List<SurvivorsEvolveViewInfo> GetViewInfoList()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		List<SurvivorsEvolveViewInfo> list = new List<SurvivorsEvolveViewInfo>();
		IList<SurvivorsGainData> evolveData = GetEvolveData();
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>();
		foreach (SurvivorsGainData item in evolveData)
		{
			SurvivorsEvolveViewInfo survivorsEvolveViewInfo = null;
			string text = ((object)item.DataCase/*cast due to constrained. prefix*/).ToString();
			if (!(text == "Proto_SurvivorsRoleEvolve"))
			{
				if (text == "Proto_SurvivorsWeaponEvolve")
				{
					SurvivorsWeaponEvolve survivorsWeaponEvolve = item.SurvivorsWeaponEvolve;
					bool flag = survivorsWeaponEvolve.WeaponBondId > 0;
					survivorsEvolveViewInfo = new SurvivorsEvolveViewInfo
					{
						SourceType = ESurvivorsRogueItemType.Weapon,
						SourceId = survivorsWeaponEvolve.WeaponId,
						TitleId = (flag ? "SurvivorsWeaponEvolution_SuperTitle" : "SurvivorsWeaponEvolution_Title"),
						EvolveId = item.ConfigId,
						BondType = ESurvivorsRogueItemType.Weapon,
						BondId = survivorsWeaponEvolve.WeaponBondId
					};
					if (!dictionary.TryGetValue(survivorsWeaponEvolve.WeaponId, out var value))
					{
						value = new List<int>();
						dictionary[survivorsWeaponEvolve.WeaponId] = value;
					}
					value.Add(item.ConfigId);
				}
			}
			else
			{
				SurvivorsRoleEvolve survivorsRoleEvolve = item.SurvivorsRoleEvolve;
				survivorsEvolveViewInfo = new SurvivorsEvolveViewInfo
				{
					SourceType = ESurvivorsRogueItemType.Character,
					SourceId = survivorsRoleEvolve.RoleId,
					TitleId = "SurvivorsRoleEvolution_Title",
					EvolveId = item.ConfigId
				};
			}
			if (survivorsEvolveViewInfo != null)
			{
				list.Add(survivorsEvolveViewInfo);
			}
		}
		list.Sort((SurvivorsEvolveViewInfo a, SurvivorsEvolveViewInfo b) =>
		{
			if (a.SourceType != b.SourceType)
			{
				return b.SourceType - a.SourceType;
			}
			return (a.SourceId != b.SourceId) ? (a.SourceId - b.SourceId) : (a.EvolveId - b.EvolveId);
		});
		for (int num = 0; num < list.Count; num++)
		{
			SurvivorsEvolveViewInfo survivorsEvolveViewInfo2 = list[num];
			SurvivorsEvolveViewInfo survivorsEvolveViewInfo3 = ((num + 1 < list.Count) ? list[num + 1] : null);
			if (survivorsEvolveViewInfo2.SourceType == ESurvivorsRogueItemType.Weapon && (num == list.Count - 1 || survivorsEvolveViewInfo2.SourceId != survivorsEvolveViewInfo3?.SourceId))
			{
				survivorsEvolveViewInfo2.WeaponEvolveIds = (dictionary.TryGetValue(survivorsEvolveViewInfo2.SourceId, out var value2) ? value2.ToArray() : null);
				survivorsEvolveViewInfo2.PlayTween = true;
			}
		}
		return list;
	}
}
