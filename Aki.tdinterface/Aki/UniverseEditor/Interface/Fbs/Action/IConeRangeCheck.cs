using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IConeRangeCheck : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERangeCheckType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERangeCheckType.Cone;
			}
			return (ERangeCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? CenterOffset
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Radius
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float Height
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IConeRangeCheck GetRootAsIConeRangeCheck(ByteBuffer _bb)
	{
		return GetRootAsIConeRangeCheck(_bb, default);
	}

	public static IConeRangeCheck GetRootAsIConeRangeCheck(ByteBuffer _bb, IConeRangeCheck obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConeRangeCheck __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IConeRangeCheck> CreateIConeRangeCheck(FlatBufferBuilder builder, ERangeCheckType Type = ERangeCheckType.Cone, Offset<IVectorInfo> CenterOffsetOffset = default(Offset<IVectorInfo>), float Radius = 0f, float Height = 0f)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddHeight(builder, Height);
		AddRadius(builder, Radius);
		AddCenterOffset(builder, CenterOffsetOffset);
		AddType(builder, Type);
		return EndIConeRangeCheck(builder);
	}

	public static void StartIConeRangeCheck(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ERangeCheckType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenterOffset(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, centerOffsetOffset.Value, 0);
	}

	public static void AddRadius(FlatBufferBuilder builder, float radius)
	{
		builder.AddFloat(2, radius, 0.0);
	}

	public static void AddHeight(FlatBufferBuilder builder, float height)
	{
		builder.AddFloat(3, height, 0.0);
	}

	public static Offset<IConeRangeCheck> EndIConeRangeCheck(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConeRangeCheck>(builder.EndTable());
	}

	public IConeRangeCheckT UnPack()
	{
		IConeRangeCheckT coneRangeCheckT = new IConeRangeCheckT();
		UnPackTo(coneRangeCheckT);
		return coneRangeCheckT;
	}

	public void UnPackTo(IConeRangeCheckT _o)
	{
		_o.Type = Type;
		_o.CenterOffset = (CenterOffset.HasValue ? CenterOffset.Value.UnPack() : null);
		_o.Radius = Radius;
		_o.Height = Height;
	}

	public static Offset<IConeRangeCheck> Pack(FlatBufferBuilder builder, IConeRangeCheckT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> centerOffsetOffset = ((_o.CenterOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.CenterOffset));
		return CreateIConeRangeCheck(builder, _o.Type, centerOffsetOffset, _o.Radius, _o.Height);
	}
}
