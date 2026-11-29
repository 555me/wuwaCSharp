using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExitVehicleTeleport : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EExitVehicleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EExitVehicleType.Launch;
			}
			return (EExitVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Pos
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

	public IVectorInfo? Rot
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IExitVehicleTeleport GetRootAsIExitVehicleTeleport(ByteBuffer _bb)
	{
		return GetRootAsIExitVehicleTeleport(_bb, default);
	}

	public static IExitVehicleTeleport GetRootAsIExitVehicleTeleport(ByteBuffer _bb, IExitVehicleTeleport obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExitVehicleTeleport __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IExitVehicleTeleport> CreateIExitVehicleTeleport(FlatBufferBuilder builder, EExitVehicleType Type = EExitVehicleType.Launch, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRot(builder, RotOffset);
		AddPos(builder, PosOffset);
		AddType(builder, Type);
		return EndIExitVehicleTeleport(builder);
	}

	public static void StartIExitVehicleTeleport(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EExitVehicleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, posOffset.Value, 0);
	}

	public static void AddRot(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotOffset.Value, 0);
	}

	public static Offset<IExitVehicleTeleport> EndIExitVehicleTeleport(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExitVehicleTeleport>(builder.EndTable());
	}

	public IExitVehicleTeleportT UnPack()
	{
		IExitVehicleTeleportT exitVehicleTeleportT = new IExitVehicleTeleportT();
		UnPackTo(exitVehicleTeleportT);
		return exitVehicleTeleportT;
	}

	public void UnPackTo(IExitVehicleTeleportT _o)
	{
		_o.Type = Type;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.Rot = (Rot.HasValue ? Rot.Value.UnPack() : null);
	}

	public static Offset<IExitVehicleTeleport> Pack(FlatBufferBuilder builder, IExitVehicleTeleportT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		Offset<IVectorInfo> rotOffset = ((_o.Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rot));
		return CreateIExitVehicleTeleport(builder, _o.Type, posOffset, rotOffset);
	}
}
