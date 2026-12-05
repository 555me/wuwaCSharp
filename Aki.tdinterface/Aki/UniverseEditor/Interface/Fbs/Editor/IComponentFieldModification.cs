using System;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IComponentFieldModification : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Enable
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

	public EComponent Type
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EComponent.AirWallSpawnerComponent;
			}
			return (EComponent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Field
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

	public string Value
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IComponentFieldModification GetRootAsIComponentFieldModification(ByteBuffer _bb)
	{
		return GetRootAsIComponentFieldModification(_bb, default);
	}

	public static IComponentFieldModification GetRootAsIComponentFieldModification(ByteBuffer _bb, IComponentFieldModification obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IComponentFieldModification __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetFieldBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetFieldArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetValueBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetValueArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IComponentFieldModification> CreateIComponentFieldModification(FlatBufferBuilder builder, bool Enable = false, EComponent Type = EComponent.AirWallSpawnerComponent, StringOffset FieldOffset = default(StringOffset), StringOffset ValueOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddValue(builder, ValueOffset);
		AddField(builder, FieldOffset);
		AddType(builder, Type);
		AddEnable(builder, Enable);
		return EndIComponentFieldModification(builder);
	}

	public static void StartIComponentFieldModification(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddEnable(FlatBufferBuilder builder, bool enable)
	{
		builder.AddBool(0, enable, false);
	}

	public static void AddType(FlatBufferBuilder builder, EComponent type)
	{
		builder.AddByte(1, (byte)type, (byte)0);
	}

	public static void AddField(FlatBufferBuilder builder, StringOffset fieldOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, fieldOffset.Value, 0);
	}

	public static void AddValue(FlatBufferBuilder builder, StringOffset valueOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, valueOffset.Value, 0);
	}

	public static Offset<IComponentFieldModification> EndIComponentFieldModification(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IComponentFieldModification>(builder.EndTable());
	}

	public IComponentFieldModificationT UnPack()
	{
		IComponentFieldModificationT componentFieldModificationT = new IComponentFieldModificationT();
		UnPackTo(componentFieldModificationT);
		return componentFieldModificationT;
	}

	public void UnPackTo(IComponentFieldModificationT _o)
	{
		_o.Enable = Enable;
		_o.Type = Type;
		_o.Field = Field;
		_o.Value = Value;
	}

	public static Offset<IComponentFieldModification> Pack(FlatBufferBuilder builder, IComponentFieldModificationT _o)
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
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset fieldOffset = ((_o.Field == null) ? default(StringOffset) : builder.CreateString(_o.Field));
		StringOffset valueOffset = ((_o.Value == null) ? default(StringOffset) : builder.CreateString(_o.Value));
		return CreateIComponentFieldModification(builder, _o.Enable, _o.Type, fieldOffset, valueOffset);
	}
}
