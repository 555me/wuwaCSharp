using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStreamingSourceTriggerPointComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int Radius
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TStreamingSourceConfig StreamingSourceType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TStreamingSourceConfig.NONE;
			}
			return (TStreamingSourceConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IStreamingSourceTriggerPointComponent GetRootAsIStreamingSourceTriggerPointComponent(ByteBuffer _bb)
	{
		return GetRootAsIStreamingSourceTriggerPointComponent(_bb, default);
	}

	public static IStreamingSourceTriggerPointComponent GetRootAsIStreamingSourceTriggerPointComponent(ByteBuffer _bb, IStreamingSourceTriggerPointComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStreamingSourceTriggerPointComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StreamingSource<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IConditionalStreamingSource StreamingSourceAsIConditionalStreamingSource()
	{
		return this.StreamingSource<IConditionalStreamingSource>().Value;
	}

	public IFixedStreamingSource StreamingSourceAsIFixedStreamingSource()
	{
		return this.StreamingSource<IFixedStreamingSource>().Value;
	}
}
