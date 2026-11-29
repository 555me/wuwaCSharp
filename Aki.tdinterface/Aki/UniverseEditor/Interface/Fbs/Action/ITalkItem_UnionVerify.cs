using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITalkItem_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITalkItem_Union)typeId switch
		{
			ITalkItem_Union.ITalkItem => ITalkItemVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemDialog => ITalkItemDialogVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemOption => ITalkItemOptionVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemSystemOption => ITalkItemSystemOptionVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemCenterText => ITalkItemCenterTextVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemQte => ITalkItemQteVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemNoTextItem => ITalkItemNoTextItemVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemPhoneMessage => ITalkItemPhoneMessageVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemAvgTalk => ITalkItemAvgTalkVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemAvgEnter => ITalkItemAvgEnterVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemAvgExit => ITalkItemAvgExitVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemAvgOption => ITalkItemAvgOptionVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemAvgNarration => ITalkItemAvgNarrationVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemAvgCenterText => ITalkItemAvgCenterTextVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemVisualNovelTalk => ITalkItemVisualNovelTalkVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemVisualNovelNoTextItem => ITalkItemVisualNovelNoTextItemVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemVisualNovelNarration => ITalkItemVisualNovelNarrationVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemVisualNovelOption => ITalkItemVisualNovelOptionVerify.Verify(verifier, tablePos), 
			ITalkItem_Union.ITalkItemVisualNovelCenterText => ITalkItemVisualNovelCenterTextVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
