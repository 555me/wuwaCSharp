using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetBehaviorIsPaused : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsPaused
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetBehaviorIsPaused GetRootAsISetBehaviorIsPaused(ByteBuffer _bb)
	{
		return GetRootAsISetBehaviorIsPaused(_bb, default);
	}

	public static ISetBehaviorIsPaused GetRootAsISetBehaviorIsPaused(ByteBuffer _bb, ISetBehaviorIsPaused obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetBehaviorIsPaused __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetBehaviorIsPaused> CreateISetBehaviorIsPaused(FlatBufferBuilder builder, bool IsPaused = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsPaused(builder, IsPaused);
		return EndISetBehaviorIsPaused(builder);
	}

	public static void StartISetBehaviorIsPaused(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsPaused(FlatBufferBuilder builder, bool isPaused)
	{
		builder.AddBool(0, isPaused, false);
	}

	public static Offset<ISetBehaviorIsPaused> EndISetBehaviorIsPaused(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetBehaviorIsPaused>(builder.EndTable());
	}

	public ISetBehaviorIsPausedT UnPack()
	{
		ISetBehaviorIsPausedT setBehaviorIsPausedT = new ISetBehaviorIsPausedT();
		UnPackTo(setBehaviorIsPausedT);
		return setBehaviorIsPausedT;
	}

	public void UnPackTo(ISetBehaviorIsPausedT _o)
	{
		_o.IsPaused = IsPaused;
	}

	public static Offset<ISetBehaviorIsPaused> Pack(FlatBufferBuilder builder, ISetBehaviorIsPausedT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISetBehaviorIsPaused(builder, _o.IsPaused);
	}
}
