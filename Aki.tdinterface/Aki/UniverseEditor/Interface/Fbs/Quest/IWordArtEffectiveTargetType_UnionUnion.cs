using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWordArtEffectiveTargetType_UnionUnion
{
	public IWordArtEffectiveTargetType_Union Type { get; set; }

	public object Value { get; set; }

	public IWordArtEffectiveTargetType_UnionUnion()
	{
		Type = IWordArtEffectiveTargetType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IWordArtEffectiveTargetTypeT AsIWordArtEffectiveTargetType()
	{
		return As<IWordArtEffectiveTargetTypeT>();
	}

	public static IWordArtEffectiveTargetType_UnionUnion FromIWordArtEffectiveTargetType(IWordArtEffectiveTargetTypeT _iwordarteffectivetargettype)
	{
		return new IWordArtEffectiveTargetType_UnionUnion
		{
			Type = IWordArtEffectiveTargetType_Union.IWordArtEffectiveTargetType,
			Value = _iwordarteffectivetargettype
		};
	}

	public INumberWordArtEffectiveTargetTypeT AsINumberWordArtEffectiveTargetType()
	{
		return As<INumberWordArtEffectiveTargetTypeT>();
	}

	public static IWordArtEffectiveTargetType_UnionUnion FromINumberWordArtEffectiveTargetType(INumberWordArtEffectiveTargetTypeT _inumberwordarteffectivetargettype)
	{
		return new IWordArtEffectiveTargetType_UnionUnion
		{
			Type = IWordArtEffectiveTargetType_Union.INumberWordArtEffectiveTargetType,
			Value = _inumberwordarteffectivetargettype
		};
	}

	public static int Pack(FlatBufferBuilder builder, IWordArtEffectiveTargetType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IWordArtEffectiveTargetType_Union.IWordArtEffectiveTargetType => IWordArtEffectiveTargetType.Pack(builder, _o.AsIWordArtEffectiveTargetType()).Value, 
			IWordArtEffectiveTargetType_Union.INumberWordArtEffectiveTargetType => INumberWordArtEffectiveTargetType.Pack(builder, _o.AsINumberWordArtEffectiveTargetType()).Value, 
			_ => 0, 
		};
	}
}
