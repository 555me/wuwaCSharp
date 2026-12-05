using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkItem_UnionUnion
{
	public ITalkItem_Union Type { get; set; }

	public object Value { get; set; }

	public ITalkItem_UnionUnion()
	{
		Type = ITalkItem_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITalkItemT AsITalkItem()
	{
		return As<ITalkItemT>();
	}

	public static ITalkItem_UnionUnion FromITalkItem(ITalkItemT _italkitem)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItem,
			Value = _italkitem
		};
	}

	public ITalkItemDialogT AsITalkItemDialog()
	{
		return As<ITalkItemDialogT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemDialog(ITalkItemDialogT _italkitemdialog)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemDialog,
			Value = _italkitemdialog
		};
	}

	public ITalkItemOptionT AsITalkItemOption()
	{
		return As<ITalkItemOptionT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemOption(ITalkItemOptionT _italkitemoption)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemOption,
			Value = _italkitemoption
		};
	}

	public ITalkItemSystemOptionT AsITalkItemSystemOption()
	{
		return As<ITalkItemSystemOptionT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemSystemOption(ITalkItemSystemOptionT _italkitemsystemoption)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemSystemOption,
			Value = _italkitemsystemoption
		};
	}

	public ITalkItemCenterTextT AsITalkItemCenterText()
	{
		return As<ITalkItemCenterTextT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemCenterText(ITalkItemCenterTextT _italkitemcentertext)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemCenterText,
			Value = _italkitemcentertext
		};
	}

	public ITalkItemQteT AsITalkItemQte()
	{
		return As<ITalkItemQteT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemQte(ITalkItemQteT _italkitemqte)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemQte,
			Value = _italkitemqte
		};
	}

	public ITalkItemNoTextItemT AsITalkItemNoTextItem()
	{
		return As<ITalkItemNoTextItemT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemNoTextItem(ITalkItemNoTextItemT _italkitemnotextitem)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemNoTextItem,
			Value = _italkitemnotextitem
		};
	}

	public ITalkItemPhoneMessageT AsITalkItemPhoneMessage()
	{
		return As<ITalkItemPhoneMessageT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemPhoneMessage(ITalkItemPhoneMessageT _italkitemphonemessage)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemPhoneMessage,
			Value = _italkitemphonemessage
		};
	}

	public ITalkItemAvgTalkT AsITalkItemAvgTalk()
	{
		return As<ITalkItemAvgTalkT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemAvgTalk(ITalkItemAvgTalkT _italkitemavgtalk)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemAvgTalk,
			Value = _italkitemavgtalk
		};
	}

	public ITalkItemAvgEnterT AsITalkItemAvgEnter()
	{
		return As<ITalkItemAvgEnterT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemAvgEnter(ITalkItemAvgEnterT _italkitemavgenter)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemAvgEnter,
			Value = _italkitemavgenter
		};
	}

	public ITalkItemAvgExitT AsITalkItemAvgExit()
	{
		return As<ITalkItemAvgExitT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemAvgExit(ITalkItemAvgExitT _italkitemavgexit)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemAvgExit,
			Value = _italkitemavgexit
		};
	}

	public ITalkItemAvgOptionT AsITalkItemAvgOption()
	{
		return As<ITalkItemAvgOptionT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemAvgOption(ITalkItemAvgOptionT _italkitemavgoption)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemAvgOption,
			Value = _italkitemavgoption
		};
	}

	public ITalkItemAvgNarrationT AsITalkItemAvgNarration()
	{
		return As<ITalkItemAvgNarrationT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemAvgNarration(ITalkItemAvgNarrationT _italkitemavgnarration)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemAvgNarration,
			Value = _italkitemavgnarration
		};
	}

	public ITalkItemAvgCenterTextT AsITalkItemAvgCenterText()
	{
		return As<ITalkItemAvgCenterTextT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemAvgCenterText(ITalkItemAvgCenterTextT _italkitemavgcentertext)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemAvgCenterText,
			Value = _italkitemavgcentertext
		};
	}

	public ITalkItemVisualNovelTalkT AsITalkItemVisualNovelTalk()
	{
		return As<ITalkItemVisualNovelTalkT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemVisualNovelTalk(ITalkItemVisualNovelTalkT _italkitemvisualnoveltalk)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemVisualNovelTalk,
			Value = _italkitemvisualnoveltalk
		};
	}

	public ITalkItemVisualNovelNoTextItemT AsITalkItemVisualNovelNoTextItem()
	{
		return As<ITalkItemVisualNovelNoTextItemT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemVisualNovelNoTextItem(ITalkItemVisualNovelNoTextItemT _italkitemvisualnovelnotextitem)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemVisualNovelNoTextItem,
			Value = _italkitemvisualnovelnotextitem
		};
	}

	public ITalkItemVisualNovelNarrationT AsITalkItemVisualNovelNarration()
	{
		return As<ITalkItemVisualNovelNarrationT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemVisualNovelNarration(ITalkItemVisualNovelNarrationT _italkitemvisualnovelnarration)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemVisualNovelNarration,
			Value = _italkitemvisualnovelnarration
		};
	}

	public ITalkItemVisualNovelOptionT AsITalkItemVisualNovelOption()
	{
		return As<ITalkItemVisualNovelOptionT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemVisualNovelOption(ITalkItemVisualNovelOptionT _italkitemvisualnoveloption)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemVisualNovelOption,
			Value = _italkitemvisualnoveloption
		};
	}

	public ITalkItemVisualNovelCenterTextT AsITalkItemVisualNovelCenterText()
	{
		return As<ITalkItemVisualNovelCenterTextT>();
	}

	public static ITalkItem_UnionUnion FromITalkItemVisualNovelCenterText(ITalkItemVisualNovelCenterTextT _italkitemvisualnovelcentertext)
	{
		return new ITalkItem_UnionUnion
		{
			Type = ITalkItem_Union.ITalkItemVisualNovelCenterText,
			Value = _italkitemvisualnovelcentertext
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITalkItem_UnionUnion _o)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITalkItem_Union.ITalkItem => ITalkItem.Pack(builder, _o.AsITalkItem()).Value, 
			ITalkItem_Union.ITalkItemDialog => ITalkItemDialog.Pack(builder, _o.AsITalkItemDialog()).Value, 
			ITalkItem_Union.ITalkItemOption => ITalkItemOption.Pack(builder, _o.AsITalkItemOption()).Value, 
			ITalkItem_Union.ITalkItemSystemOption => ITalkItemSystemOption.Pack(builder, _o.AsITalkItemSystemOption()).Value, 
			ITalkItem_Union.ITalkItemCenterText => ITalkItemCenterText.Pack(builder, _o.AsITalkItemCenterText()).Value, 
			ITalkItem_Union.ITalkItemQte => ITalkItemQte.Pack(builder, _o.AsITalkItemQte()).Value, 
			ITalkItem_Union.ITalkItemNoTextItem => ITalkItemNoTextItem.Pack(builder, _o.AsITalkItemNoTextItem()).Value, 
			ITalkItem_Union.ITalkItemPhoneMessage => ITalkItemPhoneMessage.Pack(builder, _o.AsITalkItemPhoneMessage()).Value, 
			ITalkItem_Union.ITalkItemAvgTalk => ITalkItemAvgTalk.Pack(builder, _o.AsITalkItemAvgTalk()).Value, 
			ITalkItem_Union.ITalkItemAvgEnter => ITalkItemAvgEnter.Pack(builder, _o.AsITalkItemAvgEnter()).Value, 
			ITalkItem_Union.ITalkItemAvgExit => ITalkItemAvgExit.Pack(builder, _o.AsITalkItemAvgExit()).Value, 
			ITalkItem_Union.ITalkItemAvgOption => ITalkItemAvgOption.Pack(builder, _o.AsITalkItemAvgOption()).Value, 
			ITalkItem_Union.ITalkItemAvgNarration => ITalkItemAvgNarration.Pack(builder, _o.AsITalkItemAvgNarration()).Value, 
			ITalkItem_Union.ITalkItemAvgCenterText => ITalkItemAvgCenterText.Pack(builder, _o.AsITalkItemAvgCenterText()).Value, 
			ITalkItem_Union.ITalkItemVisualNovelTalk => ITalkItemVisualNovelTalk.Pack(builder, _o.AsITalkItemVisualNovelTalk()).Value, 
			ITalkItem_Union.ITalkItemVisualNovelNoTextItem => ITalkItemVisualNovelNoTextItem.Pack(builder, _o.AsITalkItemVisualNovelNoTextItem()).Value, 
			ITalkItem_Union.ITalkItemVisualNovelNarration => ITalkItemVisualNovelNarration.Pack(builder, _o.AsITalkItemVisualNovelNarration()).Value, 
			ITalkItem_Union.ITalkItemVisualNovelOption => ITalkItemVisualNovelOption.Pack(builder, _o.AsITalkItemVisualNovelOption()).Value, 
			ITalkItem_Union.ITalkItemVisualNovelCenterText => ITalkItemVisualNovelCenterText.Pack(builder, _o.AsITalkItemVisualNovelCenterText()).Value, 
			_ => 0, 
		};
	}
}
