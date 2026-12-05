using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IElementalBoxTargetRelativePos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EElementalBoxTargetPosType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
			}
			return (EElementalBoxTargetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? RelativePos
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IElementalBoxTargetRelativePos GetRootAsIElementalBoxTargetRelativePos(ByteBuffer _bb)
	{
		return GetRootAsIElementalBoxTargetRelativePos(_bb, default);
	}

	public static IElementalBoxTargetRelativePos GetRootAsIElementalBoxTargetRelativePos(ByteBuffer _bb, IElementalBoxTargetRelativePos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IElementalBoxTargetRelativePos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IElementalBoxTargetRelativePos> CreateIElementalBoxTargetRelativePos(FlatBufferBuilder builder, EElementalBoxTargetPosType Type = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos, Offset<IVectorInfo> RelativePosOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRelativePos(builder, RelativePosOffset);
		AddType(builder, Type);
		return EndIElementalBoxTargetRelativePos(builder);
	}

	public static void StartIElementalBoxTargetRelativePos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EElementalBoxTargetPosType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRelativePos(FlatBufferBuilder builder, Offset<IVectorInfo> relativePosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, relativePosOffset.Value, 0);
	}

	public static Offset<IElementalBoxTargetRelativePos> EndIElementalBoxTargetRelativePos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IElementalBoxTargetRelativePos>(builder.EndTable());
	}

	public IElementalBoxTargetRelativePosT UnPack()
	{
		IElementalBoxTargetRelativePosT elementalBoxTargetRelativePosT = new IElementalBoxTargetRelativePosT();
		UnPackTo(elementalBoxTargetRelativePosT);
		return elementalBoxTargetRelativePosT;
	}

	public void UnPackTo(IElementalBoxTargetRelativePosT _o)
	{
		_o.Type = Type;
		_o.RelativePos = (RelativePos.HasValue ? RelativePos.Value.UnPack() : null);
	}

	public static Offset<IElementalBoxTargetRelativePos> Pack(FlatBufferBuilder builder, IElementalBoxTargetRelativePosT _o)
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
		Offset<IVectorInfo> relativePosOffset = ((_o.RelativePos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RelativePos));
		return CreateIElementalBoxTargetRelativePos(builder, _o.Type, relativePosOffset);
	}
}
