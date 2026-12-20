using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISubScreenPresetInitData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESubScreenInitDataType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESubScreenInitDataType.Preset;
			}
			return (ESubScreenInitDataType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string SubScreenKey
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

	public ESubScreenInitPreset AnchorType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESubScreenInitPreset.Left;
			}
			return (ESubScreenInitPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISubScreenPresetInitData GetRootAsISubScreenPresetInitData(ByteBuffer _bb)
	{
		return GetRootAsISubScreenPresetInitData(_bb, default);
	}

	public static ISubScreenPresetInitData GetRootAsISubScreenPresetInitData(ByteBuffer _bb, ISubScreenPresetInitData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISubScreenPresetInitData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
