using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayPianoGameplay : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RangeEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayPianoGameplay GetRootAsIPlayPianoGameplay(ByteBuffer _bb)
	{
		return GetRootAsIPlayPianoGameplay(_bb, default);
	}

	public static IPlayPianoGameplay GetRootAsIPlayPianoGameplay(ByteBuffer _bb, IPlayPianoGameplay obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayPianoGameplay __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayPianoGameplay> CreateIPlayPianoGameplay(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int SplineEntityId = 0, int RangeEntityId = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRangeEntityId(builder, RangeEntityId);
		AddSplineEntityId(builder, SplineEntityId);
		AddType(builder, Type);
		return EndIPlayPianoGameplay(builder);
	}

	public static void StartIPlayPianoGameplay(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(1, splineEntityId, 0);
	}

	public static void AddRangeEntityId(FlatBufferBuilder builder, int rangeEntityId)
	{
		builder.AddInt(2, rangeEntityId, 0);
	}

	public static Offset<IPlayPianoGameplay> EndIPlayPianoGameplay(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayPianoGameplay>(builder.EndTable());
	}

	public IPlayPianoGameplayT UnPack()
	{
		IPlayPianoGameplayT playPianoGameplayT = new IPlayPianoGameplayT();
		UnPackTo(playPianoGameplayT);
		return playPianoGameplayT;
	}

	public void UnPackTo(IPlayPianoGameplayT _o)
	{
		_o.Type = Type;
		_o.SplineEntityId = SplineEntityId;
		_o.RangeEntityId = RangeEntityId;
	}

	public static Offset<IPlayPianoGameplay> Pack(FlatBufferBuilder builder, IPlayPianoGameplayT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlayPianoGameplay(builder, _o.Type, _o.SplineEntityId, _o.RangeEntityId);
	}
}
