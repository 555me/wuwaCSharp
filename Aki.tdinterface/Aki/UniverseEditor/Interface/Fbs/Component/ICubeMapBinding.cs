using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICubeMapBinding : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string CubeMapActorKey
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

	public string CubeMapPath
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

	public static ICubeMapBinding GetRootAsICubeMapBinding(ByteBuffer _bb)
	{
		return GetRootAsICubeMapBinding(_bb, default);
	}

	public static ICubeMapBinding GetRootAsICubeMapBinding(ByteBuffer _bb, ICubeMapBinding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICubeMapBinding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCubeMapActorKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetCubeMapActorKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetCubeMapPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetCubeMapPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICubeMapBinding> CreateICubeMapBinding(FlatBufferBuilder builder, StringOffset CubeMapActorKeyOffset = default(StringOffset), StringOffset CubeMapPathOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCubeMapPath(builder, CubeMapPathOffset);
		AddCubeMapActorKey(builder, CubeMapActorKeyOffset);
		return EndICubeMapBinding(builder);
	}

	public static void StartICubeMapBinding(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCubeMapActorKey(FlatBufferBuilder builder, StringOffset cubeMapActorKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, cubeMapActorKeyOffset.Value, 0);
	}

	public static void AddCubeMapPath(FlatBufferBuilder builder, StringOffset cubeMapPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, cubeMapPathOffset.Value, 0);
	}

	public static Offset<ICubeMapBinding> EndICubeMapBinding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICubeMapBinding>(builder.EndTable());
	}

	public ICubeMapBindingT UnPack()
	{
		ICubeMapBindingT cubeMapBindingT = new ICubeMapBindingT();
		UnPackTo(cubeMapBindingT);
		return cubeMapBindingT;
	}

	public void UnPackTo(ICubeMapBindingT _o)
	{
		_o.CubeMapActorKey = CubeMapActorKey;
		_o.CubeMapPath = CubeMapPath;
	}

	public static Offset<ICubeMapBinding> Pack(FlatBufferBuilder builder, ICubeMapBindingT _o)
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
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cubeMapActorKeyOffset = ((_o.CubeMapActorKey == null) ? default(StringOffset) : builder.CreateString(_o.CubeMapActorKey));
		StringOffset cubeMapPathOffset = ((_o.CubeMapPath == null) ? default(StringOffset) : builder.CreateString(_o.CubeMapPath));
		return CreateICubeMapBinding(builder, cubeMapActorKeyOffset, cubeMapPathOffset);
	}
}
