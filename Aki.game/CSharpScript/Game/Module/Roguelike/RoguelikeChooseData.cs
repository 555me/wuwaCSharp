using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeChooseData
{
	public int Index;

	public Nullable RoguelikeGainDataType;

	public int? MaxTime;

	public int? UseTime;

	public int? EventId;

	public int? Layer;

	public bool? IsSelect;

	public List<RogueGainEntry> RogueGainEntryList;

	public IReadOnlyList<NumItem> CostCurrency;

	public Action? CallBack;

	public RoguelikeChooseData(RoguelikeChooseData roguelikeChooseData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Index = roguelikeChooseData.Index;
		RoguelikeGainDataType = roguelikeChooseData.Type;
		MaxTime = roguelikeChooseData.MaxTime;
		UseTime = roguelikeChooseData.UseTime;
		EventId = roguelikeChooseData.EventId;
		Layer = roguelikeChooseData.Layer;
		IsSelect = roguelikeChooseData.IsSelect;
		RogueGainEntryList = new List<RogueGainEntry>();
		if (roguelikeChooseData.RogueGainEntryList != null)
		{
			foreach (RogueGainEntry rogueGainEntry in roguelikeChooseData.RogueGainEntryList)
			{
				RogueGainEntryList.Add(new RogueGainEntry(rogueGainEntry, Index));
			}
		}
		CostCurrency = (IReadOnlyList<NumItem>)roguelikeChooseData.NumItems;
	}
}
