using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IWoodenOxenAndFlowingHorsesPerformConfig : IFlatbufferObject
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

	public IVectorInfo? RelativeRot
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

	public static IWoodenOxenAndFlowingHorsesPerformConfig GetRootAsIWoodenOxenAndFlowingHorsesPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsIWoodenOxenAndFlowingHorsesPerformConfig(_bb, default);
	}

	public static IWoodenOxenAndFlowingHorsesPerformConfig GetRootAsIWoodenOxenAndFlowingHorsesPerformConfig(ByteBuffer _bb, IWoodenOxenAndFlowingHorsesPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWoodenOxenAndFlowingHorsesPerformConfig __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IWoodenOxenAndFlowingHorsesPerformConfig> CreateIWoodenOxenAndFlowingHorsesPerformConfig(FlatBufferBuilder builder, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), StringOffset MontageOffset = default(StringOffset), Offset<IVectorInfo> RelativeRotOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRelativeRot(builder, RelativeRotOffset);
		AddMontage(builder, MontageOffset);
		AddOffset(builder, OffsetOffset);
		return EndIWoodenOxenAndFlowingHorsesPerformConfig(builder);
	}

	public static void StartIWoodenOxenAndFlowingHorsesPerformConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, offsetOffset.Value, 0);
	}

	public static void AddMontage(FlatBufferBuilder builder, StringOffset montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, montageOffset.Value, 0);
	}

	public static void AddRelativeRot(FlatBufferBuilder builder, Offset<IVectorInfo> relativeRotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, relativeRotOffset.Value, 0);
	}

	public static Offset<IWoodenOxenAndFlowingHorsesPerformConfig> EndIWoodenOxenAndFlowingHorsesPerformConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWoodenOxenAndFlowingHorsesPerformConfig>(builder.EndTable());
	}

	public IWoodenOxenAndFlowingHorsesPerformConfigT UnPack()
	{
		IWoodenOxenAndFlowingHorsesPerformConfigT woodenOxenAndFlowingHorsesPerformConfigT = new IWoodenOxenAndFlowingHorsesPerformConfigT();
		UnPackTo(woodenOxenAndFlowingHorsesPerformConfigT);
		return woodenOxenAndFlowingHorsesPerformConfigT;
	}

	public void UnPackTo(IWoodenOxenAndFlowingHorsesPerformConfigT _o)
	{
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.Montage = Montage;
		_o.RelativeRot = (RelativeRot.HasValue ? RelativeRot.Value.UnPack() : null);
	}

	public static Offset<IWoodenOxenAndFlowingHorsesPerformConfig> Pack(FlatBufferBuilder builder, IWoodenOxenAndFlowingHorsesPerformConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		StringOffset montageOffset = ((_o.Montage == null) ? default(StringOffset) : builder.CreateString(_o.Montage));
		Offset<IVectorInfo> relativeRotOffset = ((_o.RelativeRot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.RelativeRot));
		return CreateIWoodenOxenAndFlowingHorsesPerformConfig(builder, offsetOffset, montageOffset, relativeRotOffset);
	}
}
