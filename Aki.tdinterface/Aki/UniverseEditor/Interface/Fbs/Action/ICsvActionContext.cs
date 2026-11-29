using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICsvActionContext : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Type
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

	public static ICsvActionContext GetRootAsICsvActionContext(ByteBuffer _bb)
	{
		return GetRootAsICsvActionContext(_bb, default);
	}

	public static ICsvActionContext GetRootAsICsvActionContext(ByteBuffer _bb, ICsvActionContext obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICsvActionContext __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ICsvActionContext> CreateICsvActionContext(FlatBufferBuilder builder, StringOffset TypeOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, TypeOffset);
		return EndICsvActionContext(builder);
	}

	public static void StartICsvActionContext(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, typeOffset.Value, 0);
	}

	public static Offset<ICsvActionContext> EndICsvActionContext(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICsvActionContext>(builder.EndTable());
	}

	public ICsvActionContextT UnPack()
	{
		ICsvActionContextT csvActionContextT = new ICsvActionContextT();
		UnPackTo(csvActionContextT);
		return csvActionContextT;
	}

	public void UnPackTo(ICsvActionContextT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICsvActionContext> Pack(FlatBufferBuilder builder, ICsvActionContextT _o)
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
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		return CreateICsvActionContext(builder, typeOffset);
	}
}
