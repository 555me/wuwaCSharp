using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IDeployConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsShowDeploySettings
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

	public bool IsEnableInputDeployFolder
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DefaultEntityDeployConfigByLevelIdLength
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

	public bool IsUseEntityDeployFolder
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DefaultActorDeployConfigByLevelIdLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool IsUseActorDeployFolder
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsUsePackId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int DefaultEntityPackIdByLevelIdLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PostProcessComponentsLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IDeployConfig GetRootAsIDeployConfig(ByteBuffer _bb)
	{
		return GetRootAsIDeployConfig(_bb, default);
	}

	public static IDeployConfig GetRootAsIDeployConfig(ByteBuffer _bb, IDeployConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDeployConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Record_Int_IEntityDeployConfig? DefaultEntityDeployConfigByLevelId(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_IEntityDeployConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_IActorDeployConfig? DefaultActorDeployConfigByLevelId(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_IActorDeployConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Record_Int_Int? DefaultEntityPackIdByLevelId(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return default(Record_Int_Int).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IComponentFieldModification? PostProcessComponents(int j)
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return default(IComponentFieldModification).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
