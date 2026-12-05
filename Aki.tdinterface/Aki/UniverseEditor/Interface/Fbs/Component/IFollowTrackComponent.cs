using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowTrackComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public TFollowTrackEndOption EndTypeType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TFollowTrackEndOption.NONE;
			}
			return (TFollowTrackEndOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IFollowTrackComponent GetRootAsIFollowTrackComponent(ByteBuffer _bb)
	{
		return GetRootAsIFollowTrackComponent(_bb, default);
	}

	public static IFollowTrackComponent GetRootAsIFollowTrackComponent(ByteBuffer _bb, IFollowTrackComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowTrackComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EndType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IFollowTrackToFoundation EndTypeAsIFollowTrackToFoundation()
	{
		return this.EndType<IFollowTrackToFoundation>().Value;
	}

	public IFollowTrackToSplineDestination EndTypeAsIFollowTrackToSplineDestination()
	{
		return this.EndType<IFollowTrackToSplineDestination>().Value;
	}

	public IFollowTrackToStart EndTypeAsIFollowTrackToStart()
	{
		return this.EndType<IFollowTrackToStart>().Value;
	}

	public static Offset<IFollowTrackComponent> CreateIFollowTrackComponent(FlatBufferBuilder builder, bool Disabled = false, float Range = 0f, int SplineEntityId = 0, TFollowTrackEndOption EndType_type = TFollowTrackEndOption.NONE, int EndTypeOffset = 0, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddEndType(builder, EndTypeOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddRange(builder, Range);
		AddNullMask(builder, NullMask);
		AddEndTypeType(builder, EndType_type);
		AddDisabled(builder, Disabled);
		return EndIFollowTrackComponent(builder);
	}

	public static void StartIFollowTrackComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(1, range, 0.0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddEndTypeType(FlatBufferBuilder builder, TFollowTrackEndOption endTypeType)
	{
		builder.AddByte(3, (byte)endTypeType, (byte)0);
	}

	public static void AddEndType(FlatBufferBuilder builder, int endTypeOffset)
	{
		builder.AddOffset(4, endTypeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IFollowTrackComponent> EndIFollowTrackComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowTrackComponent>(builder.EndTable());
	}

	public IFollowTrackComponentT UnPack()
	{
		IFollowTrackComponentT followTrackComponentT = new IFollowTrackComponentT();
		UnPackTo(followTrackComponentT);
		return followTrackComponentT;
	}

	public void UnPackTo(IFollowTrackComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Range = Range;
		_o.SplineEntityId = SplineEntityId;
		_o.EndType = new TFollowTrackEndOptionUnion();
		_o.EndType.Type = EndTypeType;
		switch (EndTypeType)
		{
		case TFollowTrackEndOption.IFollowTrackToFoundation:
			_o.EndType.Value = (this.EndType<IFollowTrackToFoundation>().HasValue ? this.EndType<IFollowTrackToFoundation>().Value.UnPack() : null);
			break;
		case TFollowTrackEndOption.IFollowTrackToSplineDestination:
			_o.EndType.Value = (this.EndType<IFollowTrackToSplineDestination>().HasValue ? this.EndType<IFollowTrackToSplineDestination>().Value.UnPack() : null);
			break;
		case TFollowTrackEndOption.IFollowTrackToStart:
			_o.EndType.Value = (this.EndType<IFollowTrackToStart>().HasValue ? this.EndType<IFollowTrackToStart>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IFollowTrackComponent> Pack(FlatBufferBuilder builder, IFollowTrackComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFollowTrackEndOption endType_type = ((_o.EndType != null) ? _o.EndType.Type : TFollowTrackEndOption.NONE);
		int endTypeOffset = ((_o.EndType != null) ? TFollowTrackEndOptionUnion.Pack(builder, _o.EndType) : 0);
		return CreateIFollowTrackComponent(builder, _o.Disabled, _o.Range, _o.SplineEntityId, endType_type, endTypeOffset, _o.NullMask);
	}
}
