using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWuWaGoRoleInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWuWaGoRoleType RoleType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWuWaGoRoleType.AircraftSoldiers;
			}
			return (EWuWaGoRoleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Position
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

	public IVectorInfo? Rotation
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

	public static IWuWaGoRoleInfo GetRootAsIWuWaGoRoleInfo(ByteBuffer _bb)
	{
		return GetRootAsIWuWaGoRoleInfo(_bb, default);
	}

	public static IWuWaGoRoleInfo GetRootAsIWuWaGoRoleInfo(ByteBuffer _bb, IWuWaGoRoleInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWuWaGoRoleInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWuWaGoRoleInfo> CreateIWuWaGoRoleInfo(FlatBufferBuilder builder, EWuWaGoRoleType RoleType = EWuWaGoRoleType.AircraftSoldiers, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRotation(builder, RotationOffset);
		AddPosition(builder, PositionOffset);
		AddRoleType(builder, RoleType);
		return EndIWuWaGoRoleInfo(builder);
	}

	public static void StartIWuWaGoRoleInfo(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddRoleType(FlatBufferBuilder builder, EWuWaGoRoleType roleType)
	{
		builder.AddByte(0, (byte)roleType, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, rotationOffset.Value, 0);
	}

	public static Offset<IWuWaGoRoleInfo> EndIWuWaGoRoleInfo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWuWaGoRoleInfo>(builder.EndTable());
	}

	public IWuWaGoRoleInfoT UnPack()
	{
		IWuWaGoRoleInfoT wuWaGoRoleInfoT = new IWuWaGoRoleInfoT();
		UnPackTo(wuWaGoRoleInfoT);
		return wuWaGoRoleInfoT;
	}

	public void UnPackTo(IWuWaGoRoleInfoT _o)
	{
		_o.RoleType = RoleType;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
	}

	public static Offset<IWuWaGoRoleInfo> Pack(FlatBufferBuilder builder, IWuWaGoRoleInfoT _o)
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
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		return CreateIWuWaGoRoleInfo(builder, _o.RoleType, positionOffset, rotationOffset);
	}
}
