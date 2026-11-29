using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISlideRailEnd : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSlideRailEnd EndTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSlideRailEnd.NONE;
			}
			return (TSlideRailEnd)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISlideRailEnd GetRootAsISlideRailEnd(ByteBuffer _bb)
	{
		return GetRootAsISlideRailEnd(_bb, default);
	}

	public static ISlideRailEnd GetRootAsISlideRailEnd(ByteBuffer _bb, ISlideRailEnd obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISlideRailEnd __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EndTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAiFollowerSlideRailEnd EndTargetAsIAiFollowerSlideRailEnd()
	{
		return this.EndTarget<IAiFollowerSlideRailEnd>().Value;
	}

	public IPlayerSlideRailEnd EndTargetAsIPlayerSlideRailEnd()
	{
		return this.EndTarget<IPlayerSlideRailEnd>().Value;
	}

	public static Offset<ISlideRailEnd> CreateISlideRailEnd(FlatBufferBuilder builder, TSlideRailEnd EndTarget_type = TSlideRailEnd.NONE, int EndTargetOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEndTarget(builder, EndTargetOffset);
		AddEndTargetType(builder, EndTarget_type);
		return EndISlideRailEnd(builder);
	}

	public static void StartISlideRailEnd(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEndTargetType(FlatBufferBuilder builder, TSlideRailEnd endTargetType)
	{
		builder.AddByte(0, (byte)endTargetType, (byte)0);
	}

	public static void AddEndTarget(FlatBufferBuilder builder, int endTargetOffset)
	{
		builder.AddOffset(1, endTargetOffset, 0);
	}

	public static Offset<ISlideRailEnd> EndISlideRailEnd(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISlideRailEnd>(builder.EndTable());
	}

	public ISlideRailEndT UnPack()
	{
		ISlideRailEndT slideRailEndT = new ISlideRailEndT();
		UnPackTo(slideRailEndT);
		return slideRailEndT;
	}

	public void UnPackTo(ISlideRailEndT _o)
	{
		_o.EndTarget = new TSlideRailEndUnion();
		_o.EndTarget.Type = EndTargetType;
		switch (EndTargetType)
		{
		case TSlideRailEnd.IAiFollowerSlideRailEnd:
			_o.EndTarget.Value = (this.EndTarget<IAiFollowerSlideRailEnd>().HasValue ? this.EndTarget<IAiFollowerSlideRailEnd>().Value.UnPack() : null);
			break;
		case TSlideRailEnd.IPlayerSlideRailEnd:
			_o.EndTarget.Value = (this.EndTarget<IPlayerSlideRailEnd>().HasValue ? this.EndTarget<IPlayerSlideRailEnd>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISlideRailEnd> Pack(FlatBufferBuilder builder, ISlideRailEndT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSlideRailEnd endTarget_type = ((_o.EndTarget != null) ? _o.EndTarget.Type : TSlideRailEnd.NONE);
		int endTargetOffset = ((_o.EndTarget != null) ? TSlideRailEndUnion.Pack(builder, _o.EndTarget) : 0);
		return CreateISlideRailEnd(builder, endTarget_type, endTargetOffset);
	}
}
