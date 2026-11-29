using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantAnimDataType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantAnimationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantAnimationType.Idle;
			}
			return (EGiantAnimationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantAnimDataType GetRootAsIGiantAnimDataType(ByteBuffer _bb)
	{
		return GetRootAsIGiantAnimDataType(_bb, default);
	}

	public static IGiantAnimDataType GetRootAsIGiantAnimDataType(ByteBuffer _bb, IGiantAnimDataType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantAnimDataType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantAnimDataType> CreateIGiantAnimDataType(FlatBufferBuilder builder, EGiantAnimationType Type = EGiantAnimationType.Idle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGiantAnimDataType(builder);
	}

	public static void StartIGiantAnimDataType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantAnimationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGiantAnimDataType> EndIGiantAnimDataType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantAnimDataType>(builder.EndTable());
	}

	public IGiantAnimDataTypeT UnPack()
	{
		IGiantAnimDataTypeT giantAnimDataTypeT = new IGiantAnimDataTypeT();
		UnPackTo(giantAnimDataTypeT);
		return giantAnimDataTypeT;
	}

	public void UnPackTo(IGiantAnimDataTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGiantAnimDataType> Pack(FlatBufferBuilder builder, IGiantAnimDataTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantAnimDataType(builder, _o.Type);
	}
}
