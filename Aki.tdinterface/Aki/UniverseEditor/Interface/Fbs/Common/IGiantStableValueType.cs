using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantStableValueType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantStableValueType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantStableValueType.Region;
			}
			return (EGiantStableValueType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantStableValueType GetRootAsIGiantStableValueType(ByteBuffer _bb)
	{
		return GetRootAsIGiantStableValueType(_bb, default);
	}

	public static IGiantStableValueType GetRootAsIGiantStableValueType(ByteBuffer _bb, IGiantStableValueType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantStableValueType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantStableValueType> CreateIGiantStableValueType(FlatBufferBuilder builder, EGiantStableValueType Type = EGiantStableValueType.Region)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIGiantStableValueType(builder);
	}

	public static void StartIGiantStableValueType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantStableValueType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IGiantStableValueType> EndIGiantStableValueType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantStableValueType>(builder.EndTable());
	}

	public IGiantStableValueTypeT UnPack()
	{
		IGiantStableValueTypeT giantStableValueTypeT = new IGiantStableValueTypeT();
		UnPackTo(giantStableValueTypeT);
		return giantStableValueTypeT;
	}

	public void UnPackTo(IGiantStableValueTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IGiantStableValueType> Pack(FlatBufferBuilder builder, IGiantStableValueTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantStableValueType(builder, _o.Type);
	}
}
