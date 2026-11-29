using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideRailEndType_UnionUnion
{
	public ISlideRailEndType_Union Type { get; set; }

	public object Value { get; set; }

	public ISlideRailEndType_UnionUnion()
	{
		Type = ISlideRailEndType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISlideRailEndTypeT AsISlideRailEndType()
	{
		return As<ISlideRailEndTypeT>();
	}

	public static ISlideRailEndType_UnionUnion FromISlideRailEndType(ISlideRailEndTypeT _isliderailendtype)
	{
		return new ISlideRailEndType_UnionUnion
		{
			Type = ISlideRailEndType_Union.ISlideRailEndType,
			Value = _isliderailendtype
		};
	}

	public IPlayerSlideRailEndT AsIPlayerSlideRailEnd()
	{
		return As<IPlayerSlideRailEndT>();
	}

	public static ISlideRailEndType_UnionUnion FromIPlayerSlideRailEnd(IPlayerSlideRailEndT _iplayersliderailend)
	{
		return new ISlideRailEndType_UnionUnion
		{
			Type = ISlideRailEndType_Union.IPlayerSlideRailEnd,
			Value = _iplayersliderailend
		};
	}

	public IAiFollowerSlideRailEndT AsIAiFollowerSlideRailEnd()
	{
		return As<IAiFollowerSlideRailEndT>();
	}

	public static ISlideRailEndType_UnionUnion FromIAiFollowerSlideRailEnd(IAiFollowerSlideRailEndT _iaifollowersliderailend)
	{
		return new ISlideRailEndType_UnionUnion
		{
			Type = ISlideRailEndType_Union.IAiFollowerSlideRailEnd,
			Value = _iaifollowersliderailend
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISlideRailEndType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISlideRailEndType_Union.ISlideRailEndType => ISlideRailEndType.Pack(builder, _o.AsISlideRailEndType()).Value, 
			ISlideRailEndType_Union.IPlayerSlideRailEnd => IPlayerSlideRailEnd.Pack(builder, _o.AsIPlayerSlideRailEnd()).Value, 
			ISlideRailEndType_Union.IAiFollowerSlideRailEnd => IAiFollowerSlideRailEnd.Pack(builder, _o.AsIAiFollowerSlideRailEnd()).Value, 
			_ => 0, 
		};
	}
}
