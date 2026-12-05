using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFightMusicsSwitchType_UnionUnion
{
	public IFightMusicsSwitchType_Union Type { get; set; }

	public object Value { get; set; }

	public IFightMusicsSwitchType_UnionUnion()
	{
		Type = IFightMusicsSwitchType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFightMusicsSwitchTypeT AsIFightMusicsSwitchType()
	{
		return As<IFightMusicsSwitchTypeT>();
	}

	public static IFightMusicsSwitchType_UnionUnion FromIFightMusicsSwitchType(IFightMusicsSwitchTypeT _ifightmusicsswitchtype)
	{
		return new IFightMusicsSwitchType_UnionUnion
		{
			Type = IFightMusicsSwitchType_Union.IFightMusicsSwitchType,
			Value = _ifightmusicsswitchtype
		};
	}

	public IFightMusicsSwitchByTagListT AsIFightMusicsSwitchByTagList()
	{
		return As<IFightMusicsSwitchByTagListT>();
	}

	public static IFightMusicsSwitchType_UnionUnion FromIFightMusicsSwitchByTagList(IFightMusicsSwitchByTagListT _ifightmusicsswitchbytaglist)
	{
		return new IFightMusicsSwitchType_UnionUnion
		{
			Type = IFightMusicsSwitchType_Union.IFightMusicsSwitchByTagList,
			Value = _ifightmusicsswitchbytaglist
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFightMusicsSwitchType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFightMusicsSwitchType_Union.IFightMusicsSwitchType => IFightMusicsSwitchType.Pack(builder, _o.AsIFightMusicsSwitchType()).Value, 
			IFightMusicsSwitchType_Union.IFightMusicsSwitchByTagList => IFightMusicsSwitchByTagList.Pack(builder, _o.AsIFightMusicsSwitchByTagList()).Value, 
			_ => 0, 
		};
	}
}
