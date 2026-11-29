using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IEaseCurveType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEaseCurveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEaseCurveType.Preset;
			}
			return (EEaseCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEaseCurveType GetRootAsIEaseCurveType(ByteBuffer _bb)
	{
		return GetRootAsIEaseCurveType(_bb, default);
	}

	public static IEaseCurveType GetRootAsIEaseCurveType(ByteBuffer _bb, IEaseCurveType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEaseCurveType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IEaseCurveType> CreateIEaseCurveType(FlatBufferBuilder builder, EEaseCurveType Type = EEaseCurveType.Preset)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIEaseCurveType(builder);
	}

	public static void StartIEaseCurveType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EEaseCurveType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IEaseCurveType> EndIEaseCurveType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEaseCurveType>(builder.EndTable());
	}

	public IEaseCurveTypeT UnPack()
	{
		IEaseCurveTypeT easeCurveTypeT = new IEaseCurveTypeT();
		UnPackTo(easeCurveTypeT);
		return easeCurveTypeT;
	}

	public void UnPackTo(IEaseCurveTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IEaseCurveType> Pack(FlatBufferBuilder builder, IEaseCurveTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIEaseCurveType(builder, _o.Type);
	}
}
