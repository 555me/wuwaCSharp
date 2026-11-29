using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcStandPos : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Yaw
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcStandPos GetRootAsIPasserbyNpcStandPos(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcStandPos(_bb, default);
	}

	public static IPasserbyNpcStandPos GetRootAsIPasserbyNpcStandPos(ByteBuffer _bb, IPasserbyNpcStandPos obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcStandPos __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcStandPos> CreateIPasserbyNpcStandPos(FlatBufferBuilder builder, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), int Yaw = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddYaw(builder, Yaw);
		AddOffset(builder, OffsetOffset);
		return EndIPasserbyNpcStandPos(builder);
	}

	public static void StartIPasserbyNpcStandPos(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, offsetOffset.Value, 0);
	}

	public static void AddYaw(FlatBufferBuilder builder, int yaw)
	{
		builder.AddInt(1, yaw, 0);
	}

	public static Offset<IPasserbyNpcStandPos> EndIPasserbyNpcStandPos(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcStandPos>(builder.EndTable());
	}

	public IPasserbyNpcStandPosT UnPack()
	{
		IPasserbyNpcStandPosT passerbyNpcStandPosT = new IPasserbyNpcStandPosT();
		UnPackTo(passerbyNpcStandPosT);
		return passerbyNpcStandPosT;
	}

	public void UnPackTo(IPasserbyNpcStandPosT _o)
	{
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.Yaw = Yaw;
	}

	public static Offset<IPasserbyNpcStandPos> Pack(FlatBufferBuilder builder, IPasserbyNpcStandPosT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIPasserbyNpcStandPos(builder, offsetOffset, _o.Yaw);
	}
}
