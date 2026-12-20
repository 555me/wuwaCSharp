using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IActivateSpecifiedPieceConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IJigsawConfig? Jigsaw
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IJigsawConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string SelfState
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

	public static IActivateSpecifiedPieceConfig GetRootAsIActivateSpecifiedPieceConfig(ByteBuffer _bb)
	{
		return GetRootAsIActivateSpecifiedPieceConfig(_bb, default);
	}

	public static IActivateSpecifiedPieceConfig GetRootAsIActivateSpecifiedPieceConfig(ByteBuffer _bb, IActivateSpecifiedPieceConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActivateSpecifiedPieceConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
