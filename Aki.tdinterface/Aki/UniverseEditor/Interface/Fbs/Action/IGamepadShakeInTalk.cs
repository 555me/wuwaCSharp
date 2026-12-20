using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGamepadShakeInTalk : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IGamepadShakeOptions? Options
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IGamepadShakeOptions).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IGamepadShakeInTalk GetRootAsIGamepadShakeInTalk(ByteBuffer _bb)
	{
		return GetRootAsIGamepadShakeInTalk(_bb, default);
	}

	public static IGamepadShakeInTalk GetRootAsIGamepadShakeInTalk(ByteBuffer _bb, IGamepadShakeInTalk obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGamepadShakeInTalk __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
