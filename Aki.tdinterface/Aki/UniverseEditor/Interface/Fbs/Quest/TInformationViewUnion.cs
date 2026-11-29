using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TInformationViewUnion
{
	public TInformationView Type { get; set; }

	public object Value { get; set; }

	public TInformationViewUnion()
	{
		Type = TInformationView.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IBossRushBuffInfoViewT AsIBossRushBuffInfoView()
	{
		return As<IBossRushBuffInfoViewT>();
	}

	public static TInformationViewUnion FromIBossRushBuffInfoView(IBossRushBuffInfoViewT _ibossrushbuffinfoview)
	{
		return new TInformationViewUnion
		{
			Type = TInformationView.IBossRushBuffInfoView,
			Value = _ibossrushbuffinfoview
		};
	}

	public IDangoAbyssInformationViewT AsIDangoAbyssInformationView()
	{
		return As<IDangoAbyssInformationViewT>();
	}

	public static TInformationViewUnion FromIDangoAbyssInformationView(IDangoAbyssInformationViewT _idangoabyssinformationview)
	{
		return new TInformationViewUnion
		{
			Type = TInformationView.IDangoAbyssInformationView,
			Value = _idangoabyssinformationview
		};
	}

	public ILevelPlayInformationViewT AsILevelPlayInformationView()
	{
		return As<ILevelPlayInformationViewT>();
	}

	public static TInformationViewUnion FromILevelPlayInformationView(ILevelPlayInformationViewT _ilevelplayinformationview)
	{
		return new TInformationViewUnion
		{
			Type = TInformationView.ILevelPlayInformationView,
			Value = _ilevelplayinformationview
		};
	}

	public static int Pack(FlatBufferBuilder builder, TInformationViewUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TInformationView.IBossRushBuffInfoView => IBossRushBuffInfoView.Pack(builder, _o.AsIBossRushBuffInfoView()).Value, 
			TInformationView.IDangoAbyssInformationView => IDangoAbyssInformationView.Pack(builder, _o.AsIDangoAbyssInformationView()).Value, 
			TInformationView.ILevelPlayInformationView => ILevelPlayInformationView.Pack(builder, _o.AsILevelPlayInformationView()).Value, 
			_ => 0, 
		};
	}
}
