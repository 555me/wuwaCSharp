using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRotatorComponent : IFlatbufferObject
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

	public string Content
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string Icon
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? RotatorSpeed
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? LocationOffset
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RotationOffset
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? RotationMapping
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsLocalSpace
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsRotatorSelf
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IEventRotator? InteractAction
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IEventRotator).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsLockZ
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsRecovery
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(30);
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

	public static IRotatorComponent GetRootAsIRotatorComponent(ByteBuffer _bb)
	{
		return GetRootAsIRotatorComponent(_bb, default);
	}

	public static IRotatorComponent GetRootAsIRotatorComponent(ByteBuffer _bb, IRotatorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRotatorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetIconBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetIconArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IRotatorComponent> CreateIRotatorComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset ContentOffset = default(StringOffset), StringOffset IconOffset = default(StringOffset), Offset<IVectorInfo> RotatorSpeedOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> LocationOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationOffsetOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotationMappingOffset = default(Offset<IVectorInfo>), bool IsLocalSpace = false, int EntityId = 0, bool IsRotatorSelf = false, Offset<IEventRotator> InteractActionOffset = default(Offset<IEventRotator>), bool IsLockZ = false, bool IsRecovery = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddInteractAction(builder, InteractActionOffset);
		AddEntityId(builder, EntityId);
		AddRotationMapping(builder, RotationMappingOffset);
		AddRotationOffset(builder, RotationOffsetOffset);
		AddLocationOffset(builder, LocationOffsetOffset);
		AddRotatorSpeed(builder, RotatorSpeedOffset);
		AddIcon(builder, IconOffset);
		AddContent(builder, ContentOffset);
		AddNullMask(builder, NullMask);
		AddIsRecovery(builder, IsRecovery);
		AddIsLockZ(builder, IsLockZ);
		AddIsRotatorSelf(builder, IsRotatorSelf);
		AddIsLocalSpace(builder, IsLocalSpace);
		AddDisabled(builder, Disabled);
		return EndIRotatorComponent(builder);
	}

	public static void StartIRotatorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddContent(FlatBufferBuilder builder, StringOffset contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, contentOffset.Value, 0);
	}

	public static void AddIcon(FlatBufferBuilder builder, StringOffset iconOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, iconOffset.Value, 0);
	}

	public static void AddRotatorSpeed(FlatBufferBuilder builder, Offset<IVectorInfo> rotatorSpeedOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, rotatorSpeedOffset.Value, 0);
	}

	public static void AddLocationOffset(FlatBufferBuilder builder, Offset<IVectorInfo> locationOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, locationOffsetOffset.Value, 0);
	}

	public static void AddRotationOffset(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rotationOffsetOffset.Value, 0);
	}

	public static void AddRotationMapping(FlatBufferBuilder builder, Offset<IVectorInfo> rotationMappingOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, rotationMappingOffset.Value, 0);
	}

	public static void AddIsLocalSpace(FlatBufferBuilder builder, bool isLocalSpace)
	{
		builder.AddBool(7, isLocalSpace, false);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(8, entityId, 0);
	}

	public static void AddIsRotatorSelf(FlatBufferBuilder builder, bool isRotatorSelf)
	{
		builder.AddBool(9, isRotatorSelf, false);
	}

	public static void AddInteractAction(FlatBufferBuilder builder, Offset<IEventRotator> interactActionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, interactActionOffset.Value, 0);
	}

	public static void AddIsLockZ(FlatBufferBuilder builder, bool isLockZ)
	{
		builder.AddBool(11, isLockZ, false);
	}

	public static void AddIsRecovery(FlatBufferBuilder builder, bool isRecovery)
	{
		builder.AddBool(12, isRecovery, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IRotatorComponent> EndIRotatorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRotatorComponent>(builder.EndTable());
	}

	public IRotatorComponentT UnPack()
	{
		IRotatorComponentT rotatorComponentT = new IRotatorComponentT();
		UnPackTo(rotatorComponentT);
		return rotatorComponentT;
	}

	public void UnPackTo(IRotatorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Content = Content;
		_o.Icon = Icon;
		_o.RotatorSpeed = (RotatorSpeed.HasValue ? RotatorSpeed.Value.UnPack() : null);
		_o.LocationOffset = (LocationOffset.HasValue ? LocationOffset.Value.UnPack() : null);
		_o.RotationOffset = (RotationOffset.HasValue ? RotationOffset.Value.UnPack() : null);
		_o.RotationMapping = (RotationMapping.HasValue ? RotationMapping.Value.UnPack() : null);
		_o.IsLocalSpace = IsLocalSpace;
		_o.EntityId = EntityId;
		_o.IsRotatorSelf = IsRotatorSelf;
		_o.InteractAction = (InteractAction.HasValue ? InteractAction.Value.UnPack() : null);
		_o.IsLockZ = IsLockZ;
		_o.IsRecovery = IsRecovery;
		_o.NullMask = NullMask;
	}

	public static Offset<IRotatorComponent> Pack(FlatBufferBuilder builder, IRotatorComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset contentOffset = ((_o.Content == null) ? default(StringOffset) : builder.CreateString(_o.Content));
		StringOffset iconOffset = ((_o.Icon == null) ? default(StringOffset) : builder.CreateString(_o.Icon));
		Offset<IVectorInfo> rotatorSpeedOffset = ((_o.RotatorSpeed == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RotatorSpeed));
		Offset<IVectorInfo> locationOffsetOffset = ((_o.LocationOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LocationOffset));
		Offset<IVectorInfo> rotationOffsetOffset = ((_o.RotationOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RotationOffset));
		Offset<IVectorInfo> rotationMappingOffset = ((_o.RotationMapping == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RotationMapping));
		Offset<IEventRotator> interactActionOffset = ((_o.InteractAction == null) ? default(Offset<IEventRotator>) : IEventRotator.Pack(builder, _o.InteractAction));
		return CreateIRotatorComponent(builder, _o.Disabled, contentOffset, iconOffset, rotatorSpeedOffset, locationOffsetOffset, rotationOffsetOffset, rotationMappingOffset, _o.IsLocalSpace, _o.EntityId, _o.IsRotatorSelf, interactActionOffset, _o.IsLockZ, _o.IsRecovery, _o.NullMask);
	}
}
