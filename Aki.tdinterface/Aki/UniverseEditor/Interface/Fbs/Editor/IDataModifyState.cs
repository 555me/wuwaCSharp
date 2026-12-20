using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public struct IDataModifyState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Uid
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

	public EDataChangeType UpdateType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EDataChangeType.None;
			}
			return (EDataChangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IDataModifyState GetRootAsIDataModifyState(ByteBuffer _bb)
	{
		return GetRootAsIDataModifyState(_bb, default);
	}

	public static IDataModifyState GetRootAsIDataModifyState(ByteBuffer _bb, IDataModifyState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDataModifyState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
