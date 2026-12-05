using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWoodenOxenAndFlowingHorsesPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleType.Gongduola;
			}
			return (EVehicleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Montage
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

	public IWoodenOxenAndFlowingHorsesPerformConfig? MountPerformLeft
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig? MountPerformRight
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig? DismountPerformLeft
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig? DismountPerformRight
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IWoodenOxenAndFlowingHorsesPerformConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWoodenOxenAndFlowingHorsesPerform GetRootAsIWoodenOxenAndFlowingHorsesPerform(ByteBuffer _bb)
	{
		return GetRootAsIWoodenOxenAndFlowingHorsesPerform(_bb, default);
	}

	public static IWoodenOxenAndFlowingHorsesPerform GetRootAsIWoodenOxenAndFlowingHorsesPerform(ByteBuffer _bb, IWoodenOxenAndFlowingHorsesPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenOxenAndFlowingHorsesPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMontageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMontageArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IWoodenOxenAndFlowingHorsesPerform> CreateIWoodenOxenAndFlowingHorsesPerform(FlatBufferBuilder builder, EVehicleType Type = EVehicleType.Gongduola, StringOffset MontageOffset = default(StringOffset), Offset<IWoodenOxenAndFlowingHorsesPerformConfig> MountPerformLeftOffset = default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>), Offset<IWoodenOxenAndFlowingHorsesPerformConfig> MountPerformRightOffset = default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>), Offset<IWoodenOxenAndFlowingHorsesPerformConfig> DismountPerformLeftOffset = default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>), Offset<IWoodenOxenAndFlowingHorsesPerformConfig> DismountPerformRightOffset = default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDismountPerformRight(builder, DismountPerformRightOffset);
		AddDismountPerformLeft(builder, DismountPerformLeftOffset);
		AddMountPerformRight(builder, MountPerformRightOffset);
		AddMountPerformLeft(builder, MountPerformLeftOffset);
		AddMontage(builder, MontageOffset);
		AddType(builder, Type);
		return EndIWoodenOxenAndFlowingHorsesPerform(builder);
	}

	public static void StartIWoodenOxenAndFlowingHorsesPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMontage(FlatBufferBuilder builder, StringOffset montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montageOffset.Value, 0);
	}

	public static void AddMountPerformLeft(FlatBufferBuilder builder, Offset<IWoodenOxenAndFlowingHorsesPerformConfig> mountPerformLeftOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, mountPerformLeftOffset.Value, 0);
	}

	public static void AddMountPerformRight(FlatBufferBuilder builder, Offset<IWoodenOxenAndFlowingHorsesPerformConfig> mountPerformRightOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, mountPerformRightOffset.Value, 0);
	}

	public static void AddDismountPerformLeft(FlatBufferBuilder builder, Offset<IWoodenOxenAndFlowingHorsesPerformConfig> dismountPerformLeftOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, dismountPerformLeftOffset.Value, 0);
	}

	public static void AddDismountPerformRight(FlatBufferBuilder builder, Offset<IWoodenOxenAndFlowingHorsesPerformConfig> dismountPerformRightOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, dismountPerformRightOffset.Value, 0);
	}

	public static Offset<IWoodenOxenAndFlowingHorsesPerform> EndIWoodenOxenAndFlowingHorsesPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodenOxenAndFlowingHorsesPerform>(builder.EndTable());
	}

	public IWoodenOxenAndFlowingHorsesPerformT UnPack()
	{
		IWoodenOxenAndFlowingHorsesPerformT woodenOxenAndFlowingHorsesPerformT = new IWoodenOxenAndFlowingHorsesPerformT();
		UnPackTo(woodenOxenAndFlowingHorsesPerformT);
		return woodenOxenAndFlowingHorsesPerformT;
	}

	public void UnPackTo(IWoodenOxenAndFlowingHorsesPerformT _o)
	{
		_o.Type = Type;
		_o.Montage = Montage;
		_o.MountPerformLeft = (MountPerformLeft.HasValue ? MountPerformLeft.Value.UnPack() : null);
		_o.MountPerformRight = (MountPerformRight.HasValue ? MountPerformRight.Value.UnPack() : null);
		_o.DismountPerformLeft = (DismountPerformLeft.HasValue ? DismountPerformLeft.Value.UnPack() : null);
		_o.DismountPerformRight = (DismountPerformRight.HasValue ? DismountPerformRight.Value.UnPack() : null);
	}

	public static Offset<IWoodenOxenAndFlowingHorsesPerform> Pack(FlatBufferBuilder builder, IWoodenOxenAndFlowingHorsesPerformT _o)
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
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset montageOffset = ((_o.Montage == null) ? default(StringOffset) : builder.CreateString(_o.Montage));
		Offset<IWoodenOxenAndFlowingHorsesPerformConfig> mountPerformLeftOffset = ((_o.MountPerformLeft == null) ? default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>) : IWoodenOxenAndFlowingHorsesPerformConfig.Pack(builder, _o.MountPerformLeft));
		Offset<IWoodenOxenAndFlowingHorsesPerformConfig> mountPerformRightOffset = ((_o.MountPerformRight == null) ? default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>) : IWoodenOxenAndFlowingHorsesPerformConfig.Pack(builder, _o.MountPerformRight));
		Offset<IWoodenOxenAndFlowingHorsesPerformConfig> dismountPerformLeftOffset = ((_o.DismountPerformLeft == null) ? default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>) : IWoodenOxenAndFlowingHorsesPerformConfig.Pack(builder, _o.DismountPerformLeft));
		Offset<IWoodenOxenAndFlowingHorsesPerformConfig> dismountPerformRightOffset = ((_o.DismountPerformRight == null) ? default(Offset<IWoodenOxenAndFlowingHorsesPerformConfig>) : IWoodenOxenAndFlowingHorsesPerformConfig.Pack(builder, _o.DismountPerformRight));
		return CreateIWoodenOxenAndFlowingHorsesPerform(builder, _o.Type, montageOffset, mountPerformLeftOffset, mountPerformRightOffset, dismountPerformLeftOffset, dismountPerformRightOffset);
	}
}
