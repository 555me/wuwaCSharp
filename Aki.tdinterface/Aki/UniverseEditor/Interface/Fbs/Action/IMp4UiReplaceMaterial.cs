using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4UiReplaceMaterial : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPlayMovieProgramSpecialConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			}
			return (EPlayMovieProgramSpecialConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mp4UiReplaceMaterial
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

	public static IMp4UiReplaceMaterial GetRootAsIMp4UiReplaceMaterial(ByteBuffer _bb)
	{
		return GetRootAsIMp4UiReplaceMaterial(_bb, default);
	}

	public static IMp4UiReplaceMaterial GetRootAsIMp4UiReplaceMaterial(ByteBuffer _bb, IMp4UiReplaceMaterial obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMp4UiReplaceMaterial __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMp4UiReplaceMaterialBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMp4UiReplaceMaterialArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMp4UiReplaceMaterial> CreateIMp4UiReplaceMaterial(FlatBufferBuilder builder, EPlayMovieProgramSpecialConfigType Type = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial, StringOffset Mp4UiReplaceMaterialOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMp4UiReplaceMaterial(builder, Mp4UiReplaceMaterialOffset);
		AddType(builder, Type);
		return EndIMp4UiReplaceMaterial(builder);
	}

	public static void StartIMp4UiReplaceMaterial(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EPlayMovieProgramSpecialConfigType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMp4UiReplaceMaterial(FlatBufferBuilder builder, StringOffset mp4UiReplaceMaterialOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, mp4UiReplaceMaterialOffset.Value, 0);
	}

	public static Offset<IMp4UiReplaceMaterial> EndIMp4UiReplaceMaterial(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMp4UiReplaceMaterial>(builder.EndTable());
	}

	public IMp4UiReplaceMaterialT UnPack()
	{
		IMp4UiReplaceMaterialT mp4UiReplaceMaterialT = new IMp4UiReplaceMaterialT();
		UnPackTo(mp4UiReplaceMaterialT);
		return mp4UiReplaceMaterialT;
	}

	public void UnPackTo(IMp4UiReplaceMaterialT _o)
	{
		_o.Type = Type;
		_o.Mp4UiReplaceMaterial = Mp4UiReplaceMaterial;
	}

	public static Offset<IMp4UiReplaceMaterial> Pack(FlatBufferBuilder builder, IMp4UiReplaceMaterialT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset mp4UiReplaceMaterialOffset = ((_o.Mp4UiReplaceMaterial == null) ? default(StringOffset) : builder.CreateString(_o.Mp4UiReplaceMaterial));
		return CreateIMp4UiReplaceMaterial(builder, _o.Type, mp4UiReplaceMaterialOffset);
	}
}
