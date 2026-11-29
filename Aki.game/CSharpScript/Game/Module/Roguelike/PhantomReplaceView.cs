using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Roguelike;

public class PhantomReplaceView : PhantomSelectView
{
	public PhantomReplaceView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void ConfirmBtn(int _)
	{
		RogueGainEntry rogueGainEntry = ((RoguelikeChooseData.RogueGainEntryList.Count > 0) ? RoguelikeChooseData.RogueGainEntryList[0] : null);
		if (rogueGainEntry == null)
		{
			Log.Instance.Error((ELogModule)220, (ELogAuthor)8, "当前没有选中的声骸", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RoguelikeModel.Instance.CurrentRogueGainEntry = rogueGainEntry;
		RoguelikeController.Instance.RogueChooseDataResultRequest(EPerkType.Phantom);
	}

	protected void GiveUpBtn()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RoguelikeController.Instance.RoguelikeGiveUpGainRequest(RoguelikeChooseData.Index));
	}

	protected override void OnStart()
	{
		base.OnStart();
		IsShowChooseTips = true;
	}

	protected override void RefreshTopPanel()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		TopPanel.RefreshTitle("RoguelikeView_1_Text");
		RogueGainEntry[] rogueGainEntryList = GetRogueGainEntryList();
		Nullable roguePhantomConfig = RoguelikeConfig.Instance.GetRoguePhantomConfig(rogueGainEntryList[0].ConfigId);
		Nullable roguePhantomConfig2 = RoguelikeConfig.Instance.GetRoguePhantomConfig(rogueGainEntryList[1].ConfigId);
		TopPanel? topPanel = TopPanel;
		object[] array = new object[3];
		object textKey;
		RoguePokemon valueOrDefault;
		if (!roguePhantomConfig.HasValue)
		{
			textKey = null;
		}
		else
		{
			valueOrDefault = roguePhantomConfig.GetValueOrDefault();
			textKey = valueOrDefault.PokemonName;
		}
		array[0] = new TableTextArgNew((string?)textKey);
		object textKey2;
		if (!roguePhantomConfig2.HasValue)
		{
			textKey2 = null;
		}
		else
		{
			valueOrDefault = roguePhantomConfig2.GetValueOrDefault();
			textKey2 = valueOrDefault.PokemonName;
		}
		array[1] = new TableTextArgNew((string?)textKey2);
		array[2] = true;
		topPanel.RefreshSelectTipsText("RoguelikeView_2_Text", isUseTypeB: true, array);
	}

	protected override void RefreshBtnEnableClick()
	{
	}

	private RogueGainEntry[] GetRogueGainEntryList()
	{
		List<RogueGainEntry> list = new List<RogueGainEntry>();
		RogueGainEntry phantomEntry = RoguelikeModel.Instance.RogueInfo.PhantomEntry;
		if (phantomEntry != null)
		{
			list.Add(phantomEntry);
		}
		if (RoguelikeChooseData.RogueGainEntryList.Count > 0)
		{
			list.Add(RoguelikeChooseData.RogueGainEntryList[0]);
		}
		return list.ToArray();
	}
}
