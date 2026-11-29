using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPullingFoundationType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPullingFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPullingFoundation.CategoryMatching;
			}
			return (EPullingFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPullingFoundationType GetRootAsIPullingFoundationType(ByteBuffer _bb)
	{
		return GetRootAsIPullingFoundationType(_bb, default);
	}

	public static IPullingFoundationType GetRootAsIPullingFoundationType(ByteBuffer _bb, IPullingFoundationType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPullingFoundationType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPullingFoundationType> CreateIPullingFoundationType(FlatBufferBuilder builder, EPullingFoundation Type = EPullingFoundation.CategoryMatching)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPullingFoundationType(builder);
	}

	public static void StartIPullingFoundationType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPullingFoundation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPullingFoundationType> EndIPullingFoundationType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPullingFoundationType>(builder.EndTable());
	}

	public IPullingFoundationTypeT UnPack()
	{
		IPullingFoundationTypeT pullingFoundationTypeT = new IPullingFoundationTypeT();
		UnPackTo(pullingFoundationTypeT);
		return pullingFoundationTypeT;
	}

	public void UnPackTo(IPullingFoundationTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPullingFoundationType> Pack(FlatBufferBuilder builder, IPullingFoundationTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPullingFoundationType(builder, _o.Type);
	}
}
