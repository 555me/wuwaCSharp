using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFinishDungeon : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSuccess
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

	public static IFinishDungeon GetRootAsIFinishDungeon(ByteBuffer _bb)
	{
		return GetRootAsIFinishDungeon(_bb, default);
	}

	public static IFinishDungeon GetRootAsIFinishDungeon(ByteBuffer _bb, IFinishDungeon obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFinishDungeon __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFinishDungeon> CreateIFinishDungeon(FlatBufferBuilder builder, bool IsSuccess = false)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddIsSuccess(builder, IsSuccess);
		return EndIFinishDungeon(builder);
	}

	public static void StartIFinishDungeon(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddIsSuccess(FlatBufferBuilder builder, bool isSuccess)
	{
		builder.AddBool(0, isSuccess, false);
	}

	public static Offset<IFinishDungeon> EndIFinishDungeon(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFinishDungeon>(builder.EndTable());
	}

	public IFinishDungeonT UnPack()
	{
		IFinishDungeonT finishDungeonT = new IFinishDungeonT();
		UnPackTo(finishDungeonT);
		return finishDungeonT;
	}

	public void UnPackTo(IFinishDungeonT _o)
	{
		_o.IsSuccess = IsSuccess;
	}

	public static Offset<IFinishDungeon> Pack(FlatBufferBuilder builder, IFinishDungeonT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIFinishDungeon(builder, _o.IsSuccess);
	}
}
