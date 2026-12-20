using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct ICameraFlowTemplateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ListLength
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

	public static ICameraFlowTemplateConfig GetRootAsICameraFlowTemplateConfig(ByteBuffer _bb)
	{
		return GetRootAsICameraFlowTemplateConfig(_bb, default);
	}

	public static ICameraFlowTemplateConfig GetRootAsICameraFlowTemplateConfig(ByteBuffer _bb, ICameraFlowTemplateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraFlowTemplateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICameraTemplate? List(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(ICameraTemplate).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
