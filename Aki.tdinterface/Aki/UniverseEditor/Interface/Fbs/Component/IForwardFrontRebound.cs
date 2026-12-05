using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IForwardFrontRebound : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EReboundOptionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EReboundOptionType.ForwardFront;
			}
			return (EReboundOptionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? ReboundPoint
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

	public static IForwardFrontRebound GetRootAsIForwardFrontRebound(ByteBuffer _bb)
	{
		return GetRootAsIForwardFrontRebound(_bb, default);
	}

	public static IForwardFrontRebound GetRootAsIForwardFrontRebound(ByteBuffer _bb, IForwardFrontRebound obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IForwardFrontRebound __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IForwardFrontRebound> CreateIForwardFrontRebound(FlatBufferBuilder builder, EReboundOptionType Type = EReboundOptionType.ForwardFront, Offset<IVectorInfo> ReboundPointOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddReboundPoint(builder, ReboundPointOffset);
		AddType(builder, Type);
		return EndIForwardFrontRebound(builder);
	}

	public static void StartIForwardFrontRebound(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EReboundOptionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddReboundPoint(FlatBufferBuilder builder, Offset<IVectorInfo> reboundPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, reboundPointOffset.Value, 0);
	}

	public static Offset<IForwardFrontRebound> EndIForwardFrontRebound(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IForwardFrontRebound>(builder.EndTable());
	}

	public IForwardFrontReboundT UnPack()
	{
		IForwardFrontReboundT forwardFrontReboundT = new IForwardFrontReboundT();
		UnPackTo(forwardFrontReboundT);
		return forwardFrontReboundT;
	}

	public void UnPackTo(IForwardFrontReboundT _o)
	{
		_o.Type = Type;
		_o.ReboundPoint = (ReboundPoint.HasValue ? ReboundPoint.Value.UnPack() : null);
	}

	public static Offset<IForwardFrontRebound> Pack(FlatBufferBuilder builder, IForwardFrontReboundT _o)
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
		Offset<IVectorInfo> reboundPointOffset = ((_o.ReboundPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.ReboundPoint));
		return CreateIForwardFrontRebound(builder, _o.Type, reboundPointOffset);
	}
}
