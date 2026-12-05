using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFixedPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportType.FixedPos;
			}
			return (ETeleportType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPosA? TargetPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFixedPos GetRootAsIFixedPos(ByteBuffer _bb)
	{
		return GetRootAsIFixedPos(_bb, default);
	}

	public static IFixedPos GetRootAsIFixedPos(ByteBuffer _bb, IFixedPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFixedPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFixedPos> CreateIFixedPos(FlatBufferBuilder builder, ETeleportType Type = ETeleportType.FixedPos, Offset<IPosA> TargetPosOffset = default(Offset<IPosA>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTargetPos(builder, TargetPosOffset);
		AddType(builder, Type);
		return EndIFixedPos(builder);
	}

	public static void StartIFixedPos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IPosA> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetPosOffset.Value, 0);
	}

	public static Offset<IFixedPos> EndIFixedPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFixedPos>(builder.EndTable());
	}

	public IFixedPosT UnPack()
	{
		IFixedPosT fixedPosT = new IFixedPosT();
		UnPackTo(fixedPosT);
		return fixedPosT;
	}

	public void UnPackTo(IFixedPosT _o)
	{
		_o.Type = Type;
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
	}

	public static Offset<IFixedPos> Pack(FlatBufferBuilder builder, IFixedPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.TargetPos));
		return CreateIFixedPos(builder, _o.Type, targetPosOffset);
	}
}
