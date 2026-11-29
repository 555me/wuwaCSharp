using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDestroyAllChild : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDestroyAllChild GetRootAsIDestroyAllChild(ByteBuffer _bb)
	{
		return GetRootAsIDestroyAllChild(_bb, default);
	}

	public static IDestroyAllChild GetRootAsIDestroyAllChild(ByteBuffer _bb, IDestroyAllChild obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestroyAllChild __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static void StartIDestroyAllChild(FlatBufferBuilder builder)
	{
		builder.StartTable(0);
	}

	public static Offset<IDestroyAllChild> EndIDestroyAllChild(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestroyAllChild>(builder.EndTable());
	}

	public IDestroyAllChildT UnPack()
	{
		IDestroyAllChildT destroyAllChildT = new IDestroyAllChildT();
		UnPackTo(destroyAllChildT);
		return destroyAllChildT;
	}

	public void UnPackTo(IDestroyAllChildT _o)
	{
	}

	public static Offset<IDestroyAllChild> Pack(FlatBufferBuilder builder, IDestroyAllChildT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StartIDestroyAllChild(builder);
		return EndIDestroyAllChild(builder);
	}
}
