using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IInformationViewType_UnionUnion
{
	public IInformationViewType_Union Type { get; set; }

	public object Value { get; set; }

	public IInformationViewType_UnionUnion()
	{
		Type = IInformationViewType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInformationViewTypeT AsIInformationViewType()
	{
		return As<IInformationViewTypeT>();
	}

	public static IInformationViewType_UnionUnion FromIInformationViewType(IInformationViewTypeT _iinformationviewtype)
	{
		return new IInformationViewType_UnionUnion
		{
			Type = IInformationViewType_Union.IInformationViewType,
			Value = _iinformationviewtype
		};
	}

	public ILevelPlayInformationViewT AsILevelPlayInformationView()
	{
		return As<ILevelPlayInformationViewT>();
	}

	public static IInformationViewType_UnionUnion FromILevelPlayInformationView(ILevelPlayInformationViewT _ilevelplayinformationview)
	{
		return new IInformationViewType_UnionUnion
		{
			Type = IInformationViewType_Union.ILevelPlayInformationView,
			Value = _ilevelplayinformationview
		};
	}

	public IBossRushBuffInfoViewT AsIBossRushBuffInfoView()
	{
		return As<IBossRushBuffInfoViewT>();
	}

	public static IInformationViewType_UnionUnion FromIBossRushBuffInfoView(IBossRushBuffInfoViewT _ibossrushbuffinfoview)
	{
		return new IInformationViewType_UnionUnion
		{
			Type = IInformationViewType_Union.IBossRushBuffInfoView,
			Value = _ibossrushbuffinfoview
		};
	}

	public IDangoAbyssInformationViewT AsIDangoAbyssInformationView()
	{
		return As<IDangoAbyssInformationViewT>();
	}

	public static IInformationViewType_UnionUnion FromIDangoAbyssInformationView(IDangoAbyssInformationViewT _idangoabyssinformationview)
	{
		return new IInformationViewType_UnionUnion
		{
			Type = IInformationViewType_Union.IDangoAbyssInformationView,
			Value = _idangoabyssinformationview
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInformationViewType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInformationViewType_Union.IInformationViewType => IInformationViewType.Pack(builder, _o.AsIInformationViewType()).Value, 
			IInformationViewType_Union.ILevelPlayInformationView => ILevelPlayInformationView.Pack(builder, _o.AsILevelPlayInformationView()).Value, 
			IInformationViewType_Union.IBossRushBuffInfoView => IBossRushBuffInfoView.Pack(builder, _o.AsIBossRushBuffInfoView()).Value, 
			IInformationViewType_Union.IDangoAbyssInformationView => IDangoAbyssInformationView.Pack(builder, _o.AsIDangoAbyssInformationView()).Value, 
			_ => 0, 
		};
	}
}
