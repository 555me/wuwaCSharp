using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcDeathInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IMontageId? Montage
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IMontageId).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string MaterialDa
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcDeathInteract GetRootAsINpcDeathInteract(ByteBuffer _bb)
	{
		return GetRootAsINpcDeathInteract(_bb, default);
	}

	public static INpcDeathInteract GetRootAsINpcDeathInteract(ByteBuffer _bb, INpcDeathInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcDeathInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMaterialDaBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMaterialDaArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<INpcDeathInteract> CreateINpcDeathInteract(FlatBufferBuilder builder, Offset<IMontageId> MontageOffset = default(Offset<IMontageId>), StringOffset MaterialDaOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMaterialDa(builder, MaterialDaOffset);
		AddMontage(builder, MontageOffset);
		return EndINpcDeathInteract(builder);
	}

	public static void StartINpcDeathInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMontage(FlatBufferBuilder builder, Offset<IMontageId> montageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, montageOffset.Value, 0);
	}

	public static void AddMaterialDa(FlatBufferBuilder builder, StringOffset materialDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, materialDaOffset.Value, 0);
	}

	public static Offset<INpcDeathInteract> EndINpcDeathInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcDeathInteract>(builder.EndTable());
	}

	public INpcDeathInteractT UnPack()
	{
		INpcDeathInteractT npcDeathInteractT = new INpcDeathInteractT();
		UnPackTo(npcDeathInteractT);
		return npcDeathInteractT;
	}

	public void UnPackTo(INpcDeathInteractT _o)
	{
		_o.Montage = (Montage.HasValue ? Montage.Value.UnPack() : null);
		_o.MaterialDa = MaterialDa;
	}

	public static Offset<INpcDeathInteract> Pack(FlatBufferBuilder builder, INpcDeathInteractT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IMontageId> montageOffset = ((_o.Montage == null) ? default(Offset<IMontageId>) : IMontageId.Pack(builder, _o.Montage));
		StringOffset materialDaOffset = ((_o.MaterialDa == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDa));
		return CreateINpcDeathInteract(builder, montageOffset, materialDaOffset);
	}
}
