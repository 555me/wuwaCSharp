using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ITrackEffectType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETrackEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETrackEffectType.AutoChange;
			}
			return (ETrackEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITrackEffectType GetRootAsITrackEffectType(ByteBuffer _bb)
	{
		return GetRootAsITrackEffectType(_bb, default);
	}

	public static ITrackEffectType GetRootAsITrackEffectType(ByteBuffer _bb, ITrackEffectType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrackEffectType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITrackEffectType> CreateITrackEffectType(FlatBufferBuilder builder, ETrackEffectType Type = ETrackEffectType.AutoChange)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndITrackEffectType(builder);
	}

	public static void StartITrackEffectType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ETrackEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ITrackEffectType> EndITrackEffectType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrackEffectType>(builder.EndTable());
	}

	public ITrackEffectTypeT UnPack()
	{
		ITrackEffectTypeT trackEffectTypeT = new ITrackEffectTypeT();
		UnPackTo(trackEffectTypeT);
		return trackEffectTypeT;
	}

	public void UnPackTo(ITrackEffectTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ITrackEffectType> Pack(FlatBufferBuilder builder, ITrackEffectTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateITrackEffectType(builder, _o.Type);
	}
}
