using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IBlueprintConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BlueprintConfigLength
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

	public static IBlueprintConfig GetRootAsIBlueprintConfig(ByteBuffer _bb)
	{
		return GetRootAsIBlueprintConfig(_bb, default);
	}

	public static IBlueprintConfig GetRootAsIBlueprintConfig(ByteBuffer _bb, IBlueprintConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlueprintConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Record_String_IBlueprintItem? BlueprintConfig(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(Record_String_IBlueprintItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
