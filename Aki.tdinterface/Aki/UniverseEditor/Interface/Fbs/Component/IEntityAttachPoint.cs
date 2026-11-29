using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IEntityAttachPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Name
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? AttachPoint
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

	public static IEntityAttachPoint GetRootAsIEntityAttachPoint(ByteBuffer _bb)
	{
		return GetRootAsIEntityAttachPoint(_bb, default);
	}

	public static IEntityAttachPoint GetRootAsIEntityAttachPoint(ByteBuffer _bb, IEntityAttachPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityAttachPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IEntityAttachPoint> CreateIEntityAttachPoint(FlatBufferBuilder builder, StringOffset NameOffset = default(StringOffset), Offset<IVectorInfo> AttachPointOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAttachPoint(builder, AttachPointOffset);
		AddName(builder, NameOffset);
		return EndIEntityAttachPoint(builder);
	}

	public static void StartIEntityAttachPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddName(FlatBufferBuilder builder, StringOffset nameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, nameOffset.Value, 0);
	}

	public static void AddAttachPoint(FlatBufferBuilder builder, Offset<IVectorInfo> attachPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, attachPointOffset.Value, 0);
	}

	public static Offset<IEntityAttachPoint> EndIEntityAttachPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityAttachPoint>(builder.EndTable());
	}

	public IEntityAttachPointT UnPack()
	{
		IEntityAttachPointT entityAttachPointT = new IEntityAttachPointT();
		UnPackTo(entityAttachPointT);
		return entityAttachPointT;
	}

	public void UnPackTo(IEntityAttachPointT _o)
	{
		_o.Name = Name;
		_o.AttachPoint = (AttachPoint.HasValue ? AttachPoint.Value.UnPack() : null);
	}

	public static Offset<IEntityAttachPoint> Pack(FlatBufferBuilder builder, IEntityAttachPointT _o)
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
		StringOffset nameOffset = ((_o.Name == null) ? default(StringOffset) : builder.CreateString(_o.Name));
		Offset<IVectorInfo> attachPointOffset = ((_o.AttachPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.AttachPoint));
		return CreateIEntityAttachPoint(builder, nameOffset, attachPointOffset);
	}
}
