using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TUiStyleOfLevelDUnion
{
	public TUiStyleOfLevelD Type { get; set; }

	public object Value { get; set; }

	public TUiStyleOfLevelDUnion()
	{
		Type = TUiStyleOfLevelD.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUiStyleGiantSubtitleOfLevelDT AsIUiStyleGiantSubtitleOfLevelD()
	{
		return As<IUiStyleGiantSubtitleOfLevelDT>();
	}

	public static TUiStyleOfLevelDUnion FromIUiStyleGiantSubtitleOfLevelD(IUiStyleGiantSubtitleOfLevelDT _iuistylegiantsubtitleofleveld)
	{
		return new TUiStyleOfLevelDUnion
		{
			Type = TUiStyleOfLevelD.IUiStyleGiantSubtitleOfLevelD,
			Value = _iuistylegiantsubtitleofleveld
		};
	}

	public IUiStylePlayPianoOfLevelDT AsIUiStylePlayPianoOfLevelD()
	{
		return As<IUiStylePlayPianoOfLevelDT>();
	}

	public static TUiStyleOfLevelDUnion FromIUiStylePlayPianoOfLevelD(IUiStylePlayPianoOfLevelDT _iuistyleplaypianoofleveld)
	{
		return new TUiStyleOfLevelDUnion
		{
			Type = TUiStyleOfLevelD.IUiStylePlayPianoOfLevelD,
			Value = _iuistyleplaypianoofleveld
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUiStyleOfLevelDUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUiStyleOfLevelD.IUiStyleGiantSubtitleOfLevelD => IUiStyleGiantSubtitleOfLevelD.Pack(builder, _o.AsIUiStyleGiantSubtitleOfLevelD()).Value, 
			TUiStyleOfLevelD.IUiStylePlayPianoOfLevelD => IUiStylePlayPianoOfLevelD.Pack(builder, _o.AsIUiStylePlayPianoOfLevelD()).Value, 
			_ => 0, 
		};
	}
}
