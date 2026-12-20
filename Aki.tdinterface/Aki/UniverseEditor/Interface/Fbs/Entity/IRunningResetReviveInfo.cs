using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IRunningResetReviveInfo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ResetDatasLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ReviveDatasLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRunningResetReviveInfo GetRootAsIRunningResetReviveInfo(ByteBuffer _bb)
	{
		return GetRootAsIRunningResetReviveInfo(_bb, default);
	}

	public static IRunningResetReviveInfo GetRootAsIRunningResetReviveInfo(ByteBuffer _bb, IRunningResetReviveInfo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningResetReviveInfo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IInstEntityData? ResetDatas(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IInstEntityData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IInstEntityData? ReviveDatas(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IInstEntityData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
