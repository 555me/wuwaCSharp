using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct TransformValue : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPosAndRot? Value
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static TransformValue GetRootAsTransformValue(ByteBuffer _bb)
	{
		return GetRootAsTransformValue(_bb, default);
	}

	public static TransformValue GetRootAsTransformValue(ByteBuffer _bb, TransformValue obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TransformValue __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
