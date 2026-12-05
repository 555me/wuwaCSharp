using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TSlideRailEndUnion
{
	public TSlideRailEnd Type { get; set; }

	public object Value { get; set; }

	public TSlideRailEndUnion()
	{
		Type = TSlideRailEnd.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAiFollowerSlideRailEndT AsIAiFollowerSlideRailEnd()
	{
		return As<IAiFollowerSlideRailEndT>();
	}

	public static TSlideRailEndUnion FromIAiFollowerSlideRailEnd(IAiFollowerSlideRailEndT _iaifollowersliderailend)
	{
		return new TSlideRailEndUnion
		{
			Type = TSlideRailEnd.IAiFollowerSlideRailEnd,
			Value = _iaifollowersliderailend
		};
	}

	public IPlayerSlideRailEndT AsIPlayerSlideRailEnd()
	{
		return As<IPlayerSlideRailEndT>();
	}

	public static TSlideRailEndUnion FromIPlayerSlideRailEnd(IPlayerSlideRailEndT _iplayersliderailend)
	{
		return new TSlideRailEndUnion
		{
			Type = TSlideRailEnd.IPlayerSlideRailEnd,
			Value = _iplayersliderailend
		};
	}

	public static int Pack(FlatBufferBuilder builder, TSlideRailEndUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TSlideRailEnd.IAiFollowerSlideRailEnd => IAiFollowerSlideRailEnd.Pack(builder, _o.AsIAiFollowerSlideRailEnd()).Value, 
			TSlideRailEnd.IPlayerSlideRailEnd => IPlayerSlideRailEnd.Pack(builder, _o.AsIPlayerSlideRailEnd()).Value, 
			_ => 0, 
		};
	}
}
