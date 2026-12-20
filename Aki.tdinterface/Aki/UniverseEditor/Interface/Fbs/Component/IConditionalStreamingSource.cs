using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionalStreamingSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStreamingSourceMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStreamingSourceMode.Fixed;
			}
			return (EStreamingSourceMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StreamingSourceConfigsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IConditionalStreamingSource GetRootAsIConditionalStreamingSource(ByteBuffer _bb)
	{
		return GetRootAsIConditionalStreamingSource(_bb, default);
	}

	public static IConditionalStreamingSource GetRootAsIConditionalStreamingSource(ByteBuffer _bb, IConditionalStreamingSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionalStreamingSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IConditionalStreamingSourceConfig? StreamingSourceConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionalStreamingSourceConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
