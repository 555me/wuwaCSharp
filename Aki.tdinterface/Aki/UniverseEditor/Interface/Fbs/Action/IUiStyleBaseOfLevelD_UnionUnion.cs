using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUiStyleBaseOfLevelD_UnionUnion
{
	public IUiStyleBaseOfLevelD_Union Type { get; set; }

	public object Value { get; set; }

	public IUiStyleBaseOfLevelD_UnionUnion()
	{
		Type = IUiStyleBaseOfLevelD_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUiStyleBaseOfLevelDT AsIUiStyleBaseOfLevelD()
	{
		return As<IUiStyleBaseOfLevelDT>();
	}

	public static IUiStyleBaseOfLevelD_UnionUnion FromIUiStyleBaseOfLevelD(IUiStyleBaseOfLevelDT _iuistylebaseofleveld)
	{
		return new IUiStyleBaseOfLevelD_UnionUnion
		{
			Type = IUiStyleBaseOfLevelD_Union.IUiStyleBaseOfLevelD,
			Value = _iuistylebaseofleveld
		};
	}

	public IUiStyleGiantSubtitleOfLevelDT AsIUiStyleGiantSubtitleOfLevelD()
	{
		return As<IUiStyleGiantSubtitleOfLevelDT>();
	}

	public static IUiStyleBaseOfLevelD_UnionUnion FromIUiStyleGiantSubtitleOfLevelD(IUiStyleGiantSubtitleOfLevelDT _iuistylegiantsubtitleofleveld)
	{
		return new IUiStyleBaseOfLevelD_UnionUnion
		{
			Type = IUiStyleBaseOfLevelD_Union.IUiStyleGiantSubtitleOfLevelD,
			Value = _iuistylegiantsubtitleofleveld
		};
	}

	public IUiStylePlayPianoOfLevelDT AsIUiStylePlayPianoOfLevelD()
	{
		return As<IUiStylePlayPianoOfLevelDT>();
	}

	public static IUiStyleBaseOfLevelD_UnionUnion FromIUiStylePlayPianoOfLevelD(IUiStylePlayPianoOfLevelDT _iuistyleplaypianoofleveld)
	{
		return new IUiStyleBaseOfLevelD_UnionUnion
		{
			Type = IUiStyleBaseOfLevelD_Union.IUiStylePlayPianoOfLevelD,
			Value = _iuistyleplaypianoofleveld
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUiStyleBaseOfLevelD_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUiStyleBaseOfLevelD_Union.IUiStyleBaseOfLevelD => IUiStyleBaseOfLevelD.Pack(builder, _o.AsIUiStyleBaseOfLevelD()).Value, 
			IUiStyleBaseOfLevelD_Union.IUiStyleGiantSubtitleOfLevelD => IUiStyleGiantSubtitleOfLevelD.Pack(builder, _o.AsIUiStyleGiantSubtitleOfLevelD()).Value, 
			IUiStyleBaseOfLevelD_Union.IUiStylePlayPianoOfLevelD => IUiStylePlayPianoOfLevelD.Pack(builder, _o.AsIUiStylePlayPianoOfLevelD()).Value, 
			_ => 0, 
		};
	}
}
