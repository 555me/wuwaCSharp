using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWordArtEffectiveTargetType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWordArtEffectiveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWordArtEffectiveTargetType.Number;
			}
			return (EWordArtEffectiveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWordArtEffectiveTargetType GetRootAsIWordArtEffectiveTargetType(ByteBuffer _bb)
	{
		return GetRootAsIWordArtEffectiveTargetType(_bb, default);
	}

	public static IWordArtEffectiveTargetType GetRootAsIWordArtEffectiveTargetType(ByteBuffer _bb, IWordArtEffectiveTargetType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWordArtEffectiveTargetType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWordArtEffectiveTargetType> CreateIWordArtEffectiveTargetType(FlatBufferBuilder builder, EWordArtEffectiveTargetType Type = EWordArtEffectiveTargetType.Number)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWordArtEffectiveTargetType(builder);
	}

	public static void StartIWordArtEffectiveTargetType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWordArtEffectiveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWordArtEffectiveTargetType> EndIWordArtEffectiveTargetType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWordArtEffectiveTargetType>(builder.EndTable());
	}

	public IWordArtEffectiveTargetTypeT UnPack()
	{
		IWordArtEffectiveTargetTypeT wordArtEffectiveTargetTypeT = new IWordArtEffectiveTargetTypeT();
		UnPackTo(wordArtEffectiveTargetTypeT);
		return wordArtEffectiveTargetTypeT;
	}

	public void UnPackTo(IWordArtEffectiveTargetTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWordArtEffectiveTargetType> Pack(FlatBufferBuilder builder, IWordArtEffectiveTargetTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWordArtEffectiveTargetType(builder, _o.Type);
	}
}
