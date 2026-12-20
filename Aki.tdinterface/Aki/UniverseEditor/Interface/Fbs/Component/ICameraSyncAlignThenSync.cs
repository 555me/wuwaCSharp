using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICameraSyncAlignThenSync : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECameraSyncActiveProcess Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECameraSyncActiveProcess.AlignThenSync;
			}
			return (ECameraSyncActiveProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ICameraSyncAlignThenSync GetRootAsICameraSyncAlignThenSync(ByteBuffer _bb)
	{
		return GetRootAsICameraSyncAlignThenSync(_bb, default);
	}

	public static ICameraSyncAlignThenSync GetRootAsICameraSyncAlignThenSync(ByteBuffer _bb, ICameraSyncAlignThenSync obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraSyncAlignThenSync __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
