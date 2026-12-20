using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct TCsvWuWaGoLevelData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Key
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

	public int GridDatasLength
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

	public int RoleListLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static TCsvWuWaGoLevelData GetRootAsTCsvWuWaGoLevelData(ByteBuffer _bb)
	{
		return GetRootAsTCsvWuWaGoLevelData(_bb, default);
	}

	public static TCsvWuWaGoLevelData GetRootAsTCsvWuWaGoLevelData(ByteBuffer _bb, TCsvWuWaGoLevelData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvWuWaGoLevelData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IWuWaGoGridData? GridDatas(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoGridData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IWuWaGoRoleInfo? RoleList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IWuWaGoRoleInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
