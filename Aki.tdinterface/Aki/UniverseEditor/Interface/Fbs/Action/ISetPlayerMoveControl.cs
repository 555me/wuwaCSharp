using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetPlayerMoveControl : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Left
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Right
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Forward
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Back
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetPlayerMoveControl GetRootAsISetPlayerMoveControl(ByteBuffer _bb)
	{
		return GetRootAsISetPlayerMoveControl(_bb, default);
	}

	public static ISetPlayerMoveControl GetRootAsISetPlayerMoveControl(ByteBuffer _bb, ISetPlayerMoveControl obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetPlayerMoveControl __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetPlayerMoveControl> CreateISetPlayerMoveControl(FlatBufferBuilder builder, int Left = 0, int Right = 0, int Forward = 0, int Back = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBack(builder, Back);
		AddForward(builder, Forward);
		AddRight(builder, Right);
		AddLeft(builder, Left);
		return EndISetPlayerMoveControl(builder);
	}

	public static void StartISetPlayerMoveControl(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddLeft(FlatBufferBuilder builder, int left)
	{
		builder.AddInt(0, left, 0);
	}

	public static void AddRight(FlatBufferBuilder builder, int right)
	{
		builder.AddInt(1, right, 0);
	}

	public static void AddForward(FlatBufferBuilder builder, int forward)
	{
		builder.AddInt(2, forward, 0);
	}

	public static void AddBack(FlatBufferBuilder builder, int back)
	{
		builder.AddInt(3, back, 0);
	}

	public static Offset<ISetPlayerMoveControl> EndISetPlayerMoveControl(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetPlayerMoveControl>(builder.EndTable());
	}

	public ISetPlayerMoveControlT UnPack()
	{
		ISetPlayerMoveControlT setPlayerMoveControlT = new ISetPlayerMoveControlT();
		UnPackTo(setPlayerMoveControlT);
		return setPlayerMoveControlT;
	}

	public void UnPackTo(ISetPlayerMoveControlT _o)
	{
		_o.Left = Left;
		_o.Right = Right;
		_o.Forward = Forward;
		_o.Back = Back;
	}

	public static Offset<ISetPlayerMoveControl> Pack(FlatBufferBuilder builder, ISetPlayerMoveControlT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetPlayerMoveControl(builder, _o.Left, _o.Right, _o.Forward, _o.Back);
	}
}
