using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircuitConnectLinkageGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorDisk MainDisk
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorDisk.Disk0;
			}
			return (ETurntableConnectorDisk)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LinkedDisksLength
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

	public static ICircuitConnectLinkageGroup GetRootAsICircuitConnectLinkageGroup(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectLinkageGroup(_bb, default);
	}

	public static ICircuitConnectLinkageGroup GetRootAsICircuitConnectLinkageGroup(ByteBuffer _bb, ICircuitConnectLinkageGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectLinkageGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ETurntableConnectorDisk LinkedDisks(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return ETurntableConnectorDisk.Disk0;
		}
		return (ETurntableConnectorDisk)__p.bb.Get(__p.__vector(num) + j);
	}
}
