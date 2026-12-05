using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string ComponentsByEntity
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityConfig GetRootAsIEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsIEntityConfig(_bb, default);
	}

	public static IEntityConfig GetRootAsIEntityConfig(ByteBuffer _bb, IEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetComponentsByEntityBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetComponentsByEntityArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<IEntityConfig> CreateIEntityConfig(FlatBufferBuilder builder, StringOffset ComponentsByEntityOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddComponentsByEntity(builder, ComponentsByEntityOffset);
		return EndIEntityConfig(builder);
	}

	public static void StartIEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddComponentsByEntity(FlatBufferBuilder builder, StringOffset componentsByEntityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, componentsByEntityOffset.Value, 0);
	}

	public static Offset<IEntityConfig> EndIEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityConfig>(builder.EndTable());
	}

	public IEntityConfigT UnPack()
	{
		IEntityConfigT entityConfigT = new IEntityConfigT();
		UnPackTo(entityConfigT);
		return entityConfigT;
	}

	public void UnPackTo(IEntityConfigT _o)
	{
		_o.ComponentsByEntity = ComponentsByEntity;
	}

	public static Offset<IEntityConfig> Pack(FlatBufferBuilder builder, IEntityConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset componentsByEntityOffset = ((_o.ComponentsByEntity == null) ? default(StringOffset) : builder.CreateString(_o.ComponentsByEntity));
		return CreateIEntityConfig(builder, componentsByEntityOffset);
	}
}
