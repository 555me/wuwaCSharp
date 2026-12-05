using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct INumberWordArtEffectiveTargetType : IFlatbufferObject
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

	public bool ShowUiMotion
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INumberWordArtEffectiveTargetType GetRootAsINumberWordArtEffectiveTargetType(ByteBuffer _bb)
	{
		return GetRootAsINumberWordArtEffectiveTargetType(_bb, default);
	}

	public static INumberWordArtEffectiveTargetType GetRootAsINumberWordArtEffectiveTargetType(ByteBuffer _bb, INumberWordArtEffectiveTargetType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INumberWordArtEffectiveTargetType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<INumberWordArtEffectiveTargetType> CreateINumberWordArtEffectiveTargetType(FlatBufferBuilder builder, EWordArtEffectiveTargetType Type = EWordArtEffectiveTargetType.Number, bool ShowUiMotion = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddShowUiMotion(builder, ShowUiMotion);
		AddType(builder, Type);
		return EndINumberWordArtEffectiveTargetType(builder);
	}

	public static void StartINumberWordArtEffectiveTargetType(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EWordArtEffectiveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowUiMotion(FlatBufferBuilder builder, bool showUiMotion)
	{
		builder.AddBool(1, showUiMotion, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<INumberWordArtEffectiveTargetType> EndINumberWordArtEffectiveTargetType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INumberWordArtEffectiveTargetType>(builder.EndTable());
	}

	public INumberWordArtEffectiveTargetTypeT UnPack()
	{
		INumberWordArtEffectiveTargetTypeT numberWordArtEffectiveTargetTypeT = new INumberWordArtEffectiveTargetTypeT();
		UnPackTo(numberWordArtEffectiveTargetTypeT);
		return numberWordArtEffectiveTargetTypeT;
	}

	public void UnPackTo(INumberWordArtEffectiveTargetTypeT _o)
	{
		_o.Type = Type;
		_o.ShowUiMotion = ShowUiMotion;
		_o.NullMask = NullMask;
	}

	public static Offset<INumberWordArtEffectiveTargetType> Pack(FlatBufferBuilder builder, INumberWordArtEffectiveTargetTypeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateINumberWordArtEffectiveTargetType(builder, _o.Type, _o.ShowUiMotion, _o.NullMask);
	}
}
